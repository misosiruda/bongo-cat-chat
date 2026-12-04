"""Independent pat and emote switches in the product Qt view."""
import time

import pytest

from test_core import received
from test_desktop import js, qt_chat, wait_until
from test_pat_desktop import connect, incoming, row_count
from test_reactions import PNG, reaction


@pytest.mark.parametrize('disabled', ['pats', 'reactions'])
def test_other_lobby_effect_and_chat_stay_visible(qt_chat, disabled):
    app, controller, page = qt_chat
    service = connect(app, controller, page)
    profiles = dict(service.state['profiles'])
    profiles['fixture-peer'] = dict(profiles['fixture-peer'], avatar=PNG)
    service.update(dict(service.state, profiles=profiles))
    js(app, page, "document.querySelector('#settings-button').click()")
    js(app, page, f"document.querySelector('#{disabled}-enabled').click()")
    wait_until(app, lambda: controller.store.setting(f'{disabled}_enabled') is False)
    js(app, page, "document.querySelector('#settings-dialog form[method=dialog] button').click()")

    received(service, '효과 설정 후에도 받는 메시지')
    incoming(service)
    service.receive_reaction(reaction(service, kind='emote', item=123, image=PNG, observed=time.monotonic()))
    if disabled == 'reactions':
        wait_until(app, lambda: js(app, page, "document.querySelector('.pat-count')?.textContent === '×1'"))
        assert js(app, page, "document.querySelector('.pat-copy').textContent") == '두부가 모카를 복복복 하고 있습니다.'
        incoming(service)
        wait_until(app, lambda: js(app, page, "document.querySelector('.pat-count')?.textContent === '×2'"))
        assert row_count(app, page) == 1
    else:
        wait_until(app, lambda: js(app, page, "document.querySelectorAll('.reaction-item').length === 1"))

    wait_until(app, lambda: js(app, page, "document.querySelector('#message-scroll').textContent.includes('효과 설정 후에도 받는 메시지')"))
    absent = '.pat-row' if disabled == 'pats' else '.reaction-particle'
    assert js(app, page, f"document.querySelectorAll('{absent}').length") == 0
