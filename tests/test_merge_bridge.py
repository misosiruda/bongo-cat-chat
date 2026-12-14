"""File IPC and the actual async adapter, with a synthetic server; no game calls."""
import hashlib
import json
import os
from pathlib import Path
import threading
import time

import pytest

from bongo_chat.auto_merge import AutoMerge
from bongo_chat.merge_bridge import BridgeAdapter, BridgeChannel, observation, read_json, shared_reader, replace_observation


def raw_snapshot():
    return dict(protocol=1,epoch='a'*32,pid=42,captured_utc_ms=int(time.time()*1000),generation=1,
        group='cosmetics',available_group='cosmetics',ready=True,reason='ready',favorites_allowed=False,
        events_excluded=True,selected_units=0,exchanges=0,selection='',selection_attempt='',
        can_select=True,exchanging=False,available_exchanges=180,receipt=None,pending_attempt='',
        spent=0,test_budget=2,per_request_limit=1)


@pytest.mark.parametrize('flag', ['armed', 'pending', 'unknown'])
@pytest.mark.parametrize('enabled', [True, False])
def test_chest_interlock_is_explained_before_merge_start(flag, enabled):
    from types import SimpleNamespace
    raw = raw_snapshot()
    raw.update(available_exchanges=None, can_select=None,
               chest=dict(armed=False, pending=False, unknown=False, enabled=enabled))
    raw['chest'][flag] = True
    def forbidden(*args):
        pytest.fail('An interlocked observation must not send a command')
    adapter = SimpleNamespace(observe=lambda: observation(raw), begin_run=forbidden)
    runner = AutoMerge(adapter)
    runner.tick()
    assert runner.reason == 'chest_active'
    assert not runner.start(10) and not runner.snapshot()['can_start']
    assert runner.maximum() is None
    raw['chest'][flag] = False
    raw.update(available_exchanges=12, can_select=True)
    runner.tick()
    assert runner.reason == 'ready' and runner.maximum() == 12
    assert not runner.active  # Releasing the chest lock never starts merging.


def test_chest_interlock_does_not_replace_other_unready_reasons():
    raw = raw_snapshot()
    raw.update(ready=False, reason='inventory_refreshing', chest={'armed': True})
    value = observation(raw)
    assert not value.ready and value.reason == 'inventory_refreshing'


@pytest.mark.parametrize('changed,expected', [
    ({'pid':99}, 'bridge_snapshot_mismatch'),
    ({'epoch':'different'}, 'bridge_snapshot_mismatch'),
    ({'protocol':2}, 'bridge_snapshot_mismatch'),
    ({'captured_utc_ms':0}, 'observation_stale'),
])
def test_snapshot_identity_errors_are_not_reported_as_only_delayed(tmp_path, changed, expected):
    channel = object.__new__(BridgeChannel)
    channel.session = tmp_path
    channel.config = dict(epoch='a'*32, pid=42)
    (tmp_path/'snapshot.json').write_text(json.dumps(dict(raw_snapshot(), **changed)))
    with pytest.raises(ValueError, match='^'+expected+'$'):
        channel.snapshot()


class FileServer:
    def __init__(self,path,interactive=False,chest=False):
        self.path=path;self.state=raw_snapshot();self.requests=[];self.seen=set();self.pending=None
        self.stopping=threading.Event()
        self.drop_responses=set()
        self.heartbeat_sequence=0
        helper=b'synthetic helper, never loaded'
        (path/('BongoCatChat.MergeBridge.Live.dll' if interactive else 'BongoCatChat.MergeBridge.Shared.dll')).write_bytes(helper)
        config=dict(protocol=1,epoch='a'*32,token='b'*64,pid=42,process_start_ticks=1,test_budget=2,
                    helper_sha256=hashlib.sha256(helper).hexdigest())
        if interactive:
            config.update(mode='interactive',test_budget=0)
            self.state.update(mode='interactive',test_budget=0,run_attempt='',command_sequence=0)
        if chest:
            self.state['chest'] = dict(supported=True, armed=False, enabled=False, pending=False,
                unknown=False, reason='ready', legacy_detected=True, legacy_taken_over=False,
                attempted=0, own_confirmed=0, failed=0, remote_requested=0,
                own=True, others=False, min_delay=3.0, max_delay=8.0)
        (path/'session.json').write_text(json.dumps(config))
        self.publish()
        self.thread=threading.Thread(target=self.run,daemon=True);self.thread.start()

    def write(self,name,value):
        temp=self.path/(name+'.server.tmp');temp.write_text(json.dumps(value));replace_observation(temp,self.path/name)

    def publish(self):
        self.state.update(captured_utc_ms=int(time.time()*1000),generation=self.state['generation']+1)
        self.write('snapshot.json',self.state)

    def run(self):
        while not self.stopping.wait(.02):
            try:
                try:h=read_json(self.path/'heartbeat.json')
                except (OSError,ValueError):h=None
                if (h and h['sequence'] > self.heartbeat_sequence and h['epoch']==self.state['epoch']
                        and h['chest_run_attempt']==self.state.get('chest',{}).get('run_attempt')):
                    self.heartbeat_sequence=h['sequence']
                    self.requests.append(dict(h,op='chest_heartbeat'))
                if self.pending and time.monotonic()>=self.pending[1]:
                    self.state.update(exchanging=False,selected_units=0,exchanges=0,selection='',
                        pending_attempt='',available_exchanges=179,can_select=True,
                        receipt=dict(attempt=self.pending[0],completed=1,finished=True,failed=False))
                    self.pending=None
                try:r=read_json(self.path/'request.json')
                except (OSError,ValueError):r=None
                if r and r['id'] not in self.seen:
                    self.seen.add(r['id']);self.requests.append(r)
                    operation = r.get('operation_id', r['id'])
                    if self.state.get('mode') == 'interactive':
                        assert r['sequence'] > self.state['command_sequence']
                        self.state['command_sequence'] = r['sequence']
                        if r['op'] in {'select','merge'}:
                            assert r['run_attempt'] and r['run_attempt'] == self.state['run_attempt']
                            assert self.state['spent'] < self.state['test_budget']
                    if r['op']=='begin':
                        self.state.update(run_attempt=operation,test_budget=self.state['spent']+r['limit'],receipt=None)
                    elif r['op']=='select':
                        self.state.update(selected_units=10,exchanges=1,selection=operation,selection_attempt=operation,
                                          available_exchanges=None,can_select=None,receipt=None)
                    elif r['op']=='merge':
                        assert r['count']==1 and r['expected_group']==self.state['group']
                        assert r['selection']==self.state['selection']
                        self.state.update(exchanging=True,pending_attempt=operation,spent=self.state['spent']+1)
                        self.pending=(operation,time.monotonic()+.15)
                    elif r['op']=='group':
                        self.state.update(group=r['group'],available_group=r['group'],available_exchanges=193)
                    elif r['op']=='stop':
                        self.state.update(selected_units=0,exchanges=0,selection='',can_select=True)
                        if self.state.get('mode')=='interactive':
                            self.state.update(run_attempt='',test_budget=self.state['spent'])
                    elif r['op']=='chest_start':
                        assert not self.state['chest']['legacy_detected'] or r['replace_legacy'] or self.state['chest']['legacy_taken_over']
                        self.state['chest'].update(r['chest_settings'],armed=True,enabled=True,reason='running',legacy_taken_over=True,
                                                   run_attempt=operation)
                    elif r['op']=='chest_stop':
                        self.state['chest'].update(armed=False,enabled=False,reason='user_stopped')
                    self.publish()
                    if r['op'] not in self.drop_responses:
                        self.write('response.json',dict(id=r['id'],epoch=r['epoch'],ok=True))
                else:self.publish()
            except OSError:pass  # File sharing race: the next observation stays timestamped.

    def close(self):
        self.stopping.set();self.thread.join(1)


def until(predicate,timeout=5):
    end=time.monotonic()+timeout
    while time.monotonic()<end:
        if predicate():return
        time.sleep(.03)
    raise AssertionError('condition did not arrive')


@pytest.mark.skipif(os.name!='nt',reason='Windows session file locks')
def test_real_ipc_adapter_serializes_two_single_merges_then_stops_at_test_budget(tmp_path):
    server=FileServer(tmp_path)
    adapter=BridgeAdapter(channel=BridgeChannel(tmp_path,verify_target=lambda config:None))
    runner=AutoMerge(adapter)
    try:
        until(lambda:adapter.observe().ready)
        assert runner.maximum()==180
        assert not server.requests  # Maximum never selects or consumes.
        assert runner.start(180)
        def finished():runner.tick();return not runner.active
        until(finished)
        assert runner.completed==2 and runner.reason=='test_budget_exhausted'
        assert [r['op'] for r in server.requests]==['select','merge','select','merge']
        assert all(r['count']==1 for r in server.requests if r['op']=='merge')
        assert not runner.start(1)
    finally:runner.close();server.close()


@pytest.mark.skipif(os.name!='nt',reason='Windows session file locks')
def test_single_writer_lock_and_async_group_selection(tmp_path):
    server=FileServer(tmp_path)
    adapter=BridgeAdapter(channel=BridgeChannel(tmp_path,verify_target=lambda config:None))
    try:
        with pytest.raises(RuntimeError,match='bridge_client_in_use'):
            BridgeChannel(tmp_path,verify_target=lambda config:None)
        until(lambda:adapter.observe().ready)
        runner=AutoMerge(adapter)
        assert runner.set_group('emotes')
        until(lambda:adapter.observe().ready and adapter.observe().category=='emotes')
        assert runner.maximum()==193
        assert [r['op'] for r in server.requests]==['group']
    finally:adapter.close();server.close()


def test_snapshot_age_is_not_refreshed_and_budget_is_separate_from_inventory():
    raw=raw_snapshot();raw.update(captured_utc_ms=100000,spent=2,available_exchanges=180)
    value=observation(raw,clock=lambda:50,wall=lambda:101)
    assert value.captured_at==49 and value.execution_budget_remaining==0
    assert value.available_exchanges==180
    with pytest.raises(ValueError):observation(raw,wall=lambda:102)


@pytest.mark.parametrize('patch',[{'spent':3},{'spent':True},{'test_budget':3},{'per_request_limit':2},{'available_group':'emotes'}])
def test_unverified_snapshot_rejected(patch):
    raw=raw_snapshot();raw.update(patch)
    with pytest.raises(ValueError):observation(raw)


@pytest.mark.skipif(os.name!='nt',reason='Windows file sharing contract')
def test_reader_does_not_block_atomic_snapshot_replacement(tmp_path):
    path=tmp_path/'snapshot.json'
    path.write_bytes(b'{"generation":1}')
    replacement=tmp_path/'snapshot.tmp'
    with shared_reader(path) as held:
        for generation in range(2,102):
            replacement.write_text(json.dumps({'generation':generation}))
            replace_observation(replacement,path)
            assert read_json(path)['generation']==generation
        assert json.loads(held.read())=={'generation':1}
    assert read_json(path)=={'generation':101}


@pytest.mark.parametrize('name', ['snapshot.json', 'session.json', 'response.json', 'contract.json'])
def test_shared_json_reader_preserves_size_and_object_validation(tmp_path, name):
    path=tmp_path/name
    path.write_bytes(b'\xef\xbb\xbf{"ready":true}')
    assert read_json(path)=={'ready':True}
    path.write_bytes(b'[]')
    with pytest.raises(ValueError,match='invalid_bridge_file'):read_json(path)
    for size in (16383, 16384):
        path.write_bytes(b'{"ready":true}'.ljust(size))
        assert read_json(path)=={'ready':True}
    path.write_bytes(b'{"ready":true}'.ljust(16385))
    with pytest.raises(ValueError,match='oversized_bridge_file'):read_json(path)
