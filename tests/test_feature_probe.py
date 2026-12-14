"""Compile independent synthetic assemblies; never patch/copy a game binary."""
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys

import pytest

ROOT = Path(__file__).resolve().parents[1]
FLAGS = subprocess.CREATE_NO_WINDOW if os.name == 'nt' else 0
pytestmark = pytest.mark.skipif(os.name != 'nt', reason='Windows metadata helper')

def run(args):
    return subprocess.run([str(a) for a in args], capture_output=True, timeout=30, creationflags=FLAGS)

@pytest.fixture(scope='module')
def fixture_tools(tmp_path_factory):
    directory = tmp_path_factory.mktemp('feature-assemblies')
    prepared = run(['powershell.exe', '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', ROOT / 'tools/prepare-compatibility.ps1', '-Python', sys.executable])
    assert prepared.returncode == 0, (prepared.stdout + prepared.stderr).decode(errors='replace')
    compiler = Path(os.environ['SystemRoot']) / 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
    helper = ROOT / 'artifacts/compatibility'
    generator = helper / 'FixtureAssembly.exe'
    built = run([compiler, '/nologo', '/target:exe', f'/out:{generator}', f'/reference:{helper / "Mono.Cecil.dll"}', ROOT / 'tests/fixtures/FeatureAssembly.cs'])
    assert built.returncode == 0, built.stdout.decode(errors='replace')
    spec = {'schema': 1, 'assemblies': ['Fixture.dll'], 'features': {
        'privacy': {'methods': ['Fixture|Demo.Core|GetHidden'], 'fields': ['Fixture|Demo.Core|Hidden'],
                    'writers': ['Fixture|Demo.Core|Hidden']},
        'chat': {'methods': ['Fixture|Demo.Core|Send'], 'packets': ['Fixture|Demo.Packet'],
                 'route': 'Fixture|Demo.Core|Route', 'channel': 3},
        'reactions': {'route': 'Fixture|Demo.Core|Route', 'channel': 6},
        'pats': {'route': 'Fixture|Demo.Core|Route', 'channel': 8,
                 'renumbered_route_local_type': 'mscorlib|System.UInt64'}}}
    contract = directory / 'contract.json'
    contract.write_text(json.dumps(spec))
    def build(mode):
        path = directory / mode
        path.mkdir(exist_ok=True)
        binary = path / 'Fixture.dll'
        generated = run([generator, binary, mode])
        assert generated.returncode == 0
        return path, hashlib.sha256(binary.read_bytes()).hexdigest()
    def inspect(path):
        result = run([helper / 'FeatureProbe.exe', path, contract])
        return result.returncode, json.loads(result.stdout)
    baseline, digest = build('baseline')
    code, features = inspect(baseline)
    assert code == 0
    return build, inspect, digest, features

@pytest.mark.parametrize('mode', ['unrelated', 'metadata', 'other_channel', 'rebuild'])
def test_changed_binary_with_unchanged_features_remains_compatible(fixture_tools, mode):
    build, inspect, digest, baseline = fixture_tools
    path, changed_digest = build(mode)
    assert changed_digest != digest
    code, features = inspect(path)
    assert code == 0 and features == baseline

@pytest.mark.parametrize('mode,affected', [('privacy', 'privacy'), ('field_type', 'privacy'), ('writer', 'privacy'),
    ('channel', 'chat'), ('route', 'chat'), ('routing', 'chat'), ('packet', 'chat')])
def test_feature_changes_and_transitive_helpers_require_review(fixture_tools, mode, affected):
    build, inspect, _, baseline = fixture_tools
    path, _ = build(mode)
    code, features = inspect(path)
    assert code == 0 and features[affected] != baseline[affected]

def test_missing_field_and_malformed_binary_fail_closed(fixture_tools):
    build, inspect, _, _ = fixture_tools
    path, _ = build('missing')
    assert inspect(path) == (2, {'error': 'feature_probe_failed'})

    (path / 'Fixture.dll').write_bytes(b'synthetic invalid executable')
    assert inspect(path) == (2, {'error': 'feature_probe_failed'})


def test_shipped_reaction_contract_binds_senders_receiver_and_item_semantics(fixture_tools, tmp_path):
    compiler = Path(os.environ['SystemRoot']) / 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
    helper = ROOT / 'artifacts/compatibility/FeatureProbe.exe'
    contract = ROOT / 'src/bongo_chat/reaction-contract.json'
    empty = tmp_path / 'Empty.cs'
    empty.write_text('public class Empty {}')
    assert run([compiler, '/nologo', '/target:library', f'/out:{tmp_path / "Heathen.Steamworks.dll"}',
                empty]).returncode == 0

    def digest(*symbols, spec=contract):
        args = [compiler, '/nologo', '/target:library', '/optimize+', f'/out:{tmp_path / "Assembly-CSharp.dll"}']
        if symbols:
            args.append('/define:' + ';'.join(symbols))
        built = run([*args, ROOT / 'tests/fixtures/ReactionGame.cs'])
        assert built.returncode == 0, built.stdout.decode(errors='replace')
        result = run([helper, tmp_path, spec])
        assert result.returncode == 0, result.stdout
        return json.loads(result.stdout)['reactions']

    previous_spec = json.loads(contract.read_text())
    del previous_spec['features']['reactions']['methods_if_present']
    previous = tmp_path / 'previous.json'
    previous.write_text(json.dumps(previous_spec))
    legacy = digest()
    assert legacy == digest(spec=previous)
    senders = ('TARGET', 'COORDINATES')
    current = digest(*senders, 'CURRENT_RECEIVER')
    assert current != legacy
    for symbols in [
        (*senders, 'CURRENT_RECEIVER', 'CHANGE_TARGET'),
        (*senders, 'CURRENT_RECEIVER', 'CHANGE_COORDINATES'),
        (*senders, 'CURRENT_RECEIVER', 'CHANGE_EMOTE_SENDER'),
        (*senders, 'CURRENT_RECEIVER', 'CHANGE_ITEM_CONSTRUCTOR'),
        (*senders, 'CURRENT_RECEIVER', 'CHANGE_EMOTE_TYPE'),
        (*senders, 'CURRENT_RECEIVER', 'CHANGE_CONSUMABLE_TYPE'),
        (*senders, 'CURRENT_RECEIVER', 'CHANGE_TAG_HELPER'),
        ('TARGET', 'CURRENT_RECEIVER'), ('COORDINATES', 'CURRENT_RECEIVER'),
        ('CURRENT_RECEIVER',), senders,
    ]:
        assert digest(*symbols) not in {current, legacy}, symbols


@pytest.mark.parametrize('mode', ['pat_shift', 'pat_compact', 'pat_split', 'pat_compact_split',
                                  'pat_type', 'pat_parser', 'pat_branch', 'pat_channel'])
def test_pat_route_compares_target_type_identity_and_control_flow(fixture_tools, mode):
    build, inspect, _, baseline = fixture_tools
    path, _ = build(mode)
    code, features = inspect(path)
    assert code == 0
    assert (features['pats'] == baseline['pats']) == (mode in {'pat_shift', 'pat_compact'})
    for feature in ('chat', 'reactions', 'privacy'):
        assert features[feature] == baseline[feature]


@pytest.fixture(scope='module')
def automation_probe(fixture_tools, tmp_path_factory):
    build, _, _, _ = fixture_tools
    spec = tmp_path_factory.mktemp('automation-spec') / 'spec.json'
    spec.write_text(json.dumps({'schema': 2, 'assemblies': ['Fixture.dll'],
        'pinned_assemblies': ['mscorlib.dll'],
        'features': {'automation': {'types': ['Fixture|Demo.Automation']}}}))
    def inspect(mode):
        path, digest = build(mode)
        result = run([ROOT / 'artifacts/compatibility/FeatureProbe.exe', path, spec])
        return result.returncode, json.loads(result.stdout), digest
    return inspect


@pytest.mark.parametrize('mode', ['unrelated', 'metadata', 'rebuild'])
def test_automation_allows_unrelated_changes_but_binds_new_module_identity(automation_probe, mode):
    code, baseline, digest = automation_probe('baseline')
    changed_code, changed, changed_digest = automation_probe(mode)
    assert code == changed_code == 0 and digest != changed_digest
    assert baseline['features'] == changed['features']
    assert baseline['modules']['Fixture.dll'] != changed['modules']['Fixture.dll']


@pytest.mark.parametrize('mode', ['auto_field', 'auto_callback', 'auto_virtual', 'auto_initializer', 'auto_exception'])
def test_automation_tracks_protection_callback_iterator_initializer_and_exception_changes(automation_probe, mode):
    code, baseline, _ = automation_probe('baseline')
    changed_code, changed, _ = automation_probe(mode)
    assert code == changed_code == 0
    assert baseline['features'] != changed['features']


def test_automation_refuses_dependency_outside_verified_modules(automation_probe):
    code, result, _ = automation_probe('auto_external')
    assert code == 2 and result == {'error': 'automation_dependency_unverified'}


@pytest.mark.parametrize('mode', ['baseline', 'auto_external', 'missing', 'corrupt'])
def test_optional_dependency_is_required_only_when_referenced(fixture_tools, tmp_path, mode):
    build, _, _, _ = fixture_tools
    path, _ = build('baseline' if mode == 'baseline' else 'auto_external')
    dependency = path / 'Unknown.dll'
    if mode == 'missing':
        dependency.unlink()
    elif mode in {'baseline', 'corrupt'}:
        dependency.write_bytes(b'synthetic unreadable metadata')
    spec = tmp_path / 'spec.json'
    spec.write_text(json.dumps({'schema': 2, 'assemblies': ['Fixture.dll'],
        'pinned_assemblies': ['mscorlib.dll'], 'optional_pinned_assemblies': ['Unknown.dll'],
        'features': {'automation': {'types': ['Fixture|Demo.Automation']}}}))
    result = run([ROOT / 'artifacts/compatibility/FeatureProbe.exe', path, spec])
    data = json.loads(result.stdout)
    if mode in {'baseline', 'auto_external'}:
        assert result.returncode == 0
        assert ('Unknown.dll' in data['modules']) == (mode == 'auto_external')
    else:
        assert result.returncode == 2
        assert data == {'error': 'automation_dependency_unverified' if mode == 'missing' else 'feature_probe_failed'}
