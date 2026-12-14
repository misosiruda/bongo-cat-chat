import importlib.util
import hashlib
import io
import json
from pathlib import Path
import subprocess
import sys
import urllib.error
import zipfile

import pytest

ROOT = Path(__file__).resolve().parents[1]


def tool(name):
    spec = importlib.util.spec_from_file_location(name, ROOT / "tools" / f"{name}.py")
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


@pytest.mark.parametrize("filename,reason", [
    ("fmod.dll", "proprietary_fmod"), ("FMOD64.dll", "proprietary_fmod"),
    ("Qt6Graphs.dll", "unused_qt_gpl_module"),
    ("Qt6Quick3DUtils.dll", "unused_qt_gpl_module"),
    ("steam_api64.dll", "game_file"),
])
def test_audit_reports_blocked_components(tmp_path, filename, reason):
    (tmp_path / filename).write_bytes(b"inert fixture, not executable")
    report = tool("audit_distribution").inspect_bundle(tmp_path)
    assert report["known_blockers"] == [{"path": filename, "reason": reason}]
    assert len(report["native_files"][0]["sha256"]) == 64


def test_required_qt_modules_are_not_labelled_gpl_only(tmp_path):
    for name in ("Qt6Core.dll", "Qt6WebEngineCore.dll", "Qt6Pdf.dll", "Qt6Widgets.dll"):
        (tmp_path / name).write_bytes(b"inert")
    assert tool("audit_distribution").inspect_bundle(tmp_path)["known_blockers"] == []


@pytest.mark.parametrize("version", ["1.2", "1.2.3;code", "65536.0.0", "1.2.3.dev-1"])
def test_version_rejects_invalid_resources(version):
    with pytest.raises(ValueError):
        tool("windows_version").numeric_version(version)


def test_product_version_is_consistent(tmp_path):
    tool("windows_version").write_resources(tmp_path, "0.1.0.dev6")
    for name in ("BongoCatChat.txt", "BongoCatChatApp.txt", "FeatureProbe.Version.cs", "MemoryScan.Version.cs"):
        source = (tmp_path / name).read_text()
        assert "Bongo Cat Chat" in source and "0.1.0.dev6" in source
    assert 'AssemblyFileVersion("0.1.0.6")' in (tmp_path / "FeatureProbe.Version.cs").read_text()


def test_texture_decode_without_fmod():
    # A clean process avoids any already-imported UnityPy/FMOD masking the error.
    code = '''
import importlib.abc, runpy, sys
class NoAudio(importlib.abc.MetaPathFinder):
    def find_spec(self, fullname, *args):
        if fullname.split('.')[0] in ('fmod_toolkit', 'pyfmodex'):
            raise AssertionError('Audio dependency imported: ' + fullname)
sys.meta_path.insert(0, NoAudio())
runpy.run_path('packaging/hooks/disable_unity_audio.py')
import UnityPy
from UnityPy.export import Texture2DConverter, AudioClipConverter
from UnityPy.enums import TextureFormat, BuildTarget
pixel = bytes((20, 40, 60, 255))
image = Texture2DConverter.parse_image_data(pixel, 1, 1, TextureFormat.RGBA32,
                                           (2022, 3, 1, 0), BuildTarget.StandaloneWindows64)
assert image.convert('RGBA').tobytes() == pixel
assert not any(n.startswith(('fmod_toolkit', 'pyfmodex')) for n in sys.modules)
try:
    AudioClipConverter.extract_audioclip_samples(None)
except NotImplementedError:
    pass
else:
    raise AssertionError('Audio exports must fail explicitly')
'''
    result = subprocess.run([sys.executable, "-c", code], cwd=ROOT,
                            capture_output=True, text=True, timeout=60)
    assert result.returncode == 0, result.stdout + result.stderr


def test_notice_collection_keeps_licences_and_excludes_unused_fmod(tmp_path):
    result = subprocess.run([sys.executable, str(ROOT / "tools/collect_license_notices.py"),
                             "--output", str(tmp_path)], cwd=ROOT, capture_output=True, text=True, timeout=60)
    assert result.returncode == 0, result.stderr
    assert (tmp_path / "LICENSE.txt").read_bytes() == (ROOT / "LICENSE").read_bytes()
    text = (tmp_path / "THIRD-PARTY-NOTICES.txt").read_text(encoding="utf-8")
    assert "GNU LESSER GENERAL PUBLIC LICENSE" in text
    assert "Mono.Cecil 0.11.6" in text and "CPython 3.13." in text
    assert "fmod_toolkit 0.1.3" not in text and "pyfmodex 0.7.2" not in text
    assert 'SOURCES.md' in text and 'OpenSSL' in text and 'Mesa 11.2.2' in text
    assert 'PyWinRT-3.2.1-LICENSE.txt' in text and '2021-2025 David Lechner' in text
    assert (tmp_path / 'SOURCES.md').is_file()
    assert (tmp_path / 'PRIVACY.en.md').read_bytes() == (ROOT / 'docs/privacy-policy.en.md').read_bytes()
    chromium = (tmp_path / 'CHROMIUM-LICENSES.html').read_text(encoding='utf-8')
    assert 'Chromium' in chromium and 'Copyright' in chromium and 'ffmpeg' in chromium


@pytest.mark.parametrize('mirror_payload', [b'', b'<html>bad mirror</html>', b'x' * 64, OSError('offline')])
def test_source_download_uses_official_url_after_bad_mirror(tmp_path, monkeypatch, mirror_payload):
    module = tool('prepare_source_notices')
    payload = b'verified fixture source'
    row = {'file': 'fixture.tar.xz', 'url': 'https://download.qt.io/fixture.tar.xz',
           'bytes': len(payload), 'sha256': hashlib.sha256(payload).hexdigest()}
    calls = []
    def download(url, **kwargs):
        calls.append(url)
        if len(calls) == 1:
            if isinstance(mirror_payload, OSError):
                raise mirror_payload
            return io.BytesIO(mirror_payload)
        return io.BytesIO(payload)
    monkeypatch.setattr(module.urllib.request, 'urlopen', download)
    path = module.fetch(row, tmp_path)
    assert calls == ['https://qt.mirror.constant.com/fixture.tar.xz', row['url']]
    assert path.read_bytes() == payload
    assert not list(tmp_path.glob('*.partial'))


def test_source_download_rejects_both_bad_endpoints(tmp_path, monkeypatch):
    module = tool('prepare_source_notices')
    payload = b'verified'
    row = {'file': 'fixture.tar.xz', 'url': 'https://download.qt.io/fixture.tar.xz',
           'bytes': len(payload), 'sha256': hashlib.sha256(payload).hexdigest()}
    calls = []
    def download(url, **kwargs):
        calls.append(url)
        return io.BytesIO(b'corrupt!')  # Correct size, wrong hash on both endpoints.
    monkeypatch.setattr(module.urllib.request, 'urlopen', download)
    with pytest.raises(ValueError, match='checksum mismatch'):
        module.fetch(row, tmp_path)
    assert len(calls) == 2
    assert not (tmp_path / row['file']).exists()
    assert not list(tmp_path.glob('*.partial'))


def source_zip_fixture(payload=b'verified fixture source', member='fixture.tar.xz'):
    stream = io.BytesIO()
    with zipfile.ZipFile(stream, 'w') as archive:
        archive.writestr(member, payload)
        archive.writestr('../must-not-be-extracted.txt', 'not a source archive')
    zipped = stream.getvalue()
    row = {'file': 'fixture.tar.xz', 'url': 'https://download.qt.io/fixture.tar.xz',
           'bytes': len(payload), 'sha256': hashlib.sha256(payload).hexdigest(),
           'fallback_zip': {'url': 'https://example.com/pinned-sources.zip',
                            'file': 'sources.zip', 'bytes': len(zipped),
                            'sha256': hashlib.sha256(zipped).hexdigest(),
                            'member': 'fixture.tar.xz'}}
    return row, zipped


def test_source_download_restores_exact_member_after_upstream_404(tmp_path, monkeypatch):
    module = tool('prepare_source_notices')
    row, zipped = source_zip_fixture()
    calls = []
    def download(url, **kwargs):
        calls.append(url)
        if url != row['fallback_zip']['url']:
            raise urllib.error.HTTPError(url, 404, 'Not Found', {}, None)
        return io.BytesIO(zipped)
    monkeypatch.setattr(module.urllib.request, 'urlopen', download)
    path = module.fetch(row, tmp_path)
    assert calls == ['https://qt.mirror.constant.com/fixture.tar.xz',
                     row['url'], row['fallback_zip']['url']]
    assert path.read_bytes() == b'verified fixture source'
    assert list(tmp_path.iterdir()) == [path]
    assert not (tmp_path.parent / 'must-not-be-extracted.txt').exists()
    # Subsequent builds use the verified member without downloading either source.
    module.fetch(row, tmp_path)
    assert len(calls) == 3


def test_source_download_avoids_fallback_when_upstream_succeeds(tmp_path, monkeypatch):
    module = tool('prepare_source_notices')
    row, _ = source_zip_fixture()
    calls = []
    def download(url, **kwargs):
        calls.append(url)
        return io.BytesIO(b'verified fixture source')
    monkeypatch.setattr(module.urllib.request, 'urlopen', download)
    assert module.fetch(row, tmp_path).is_file()
    assert calls == ['https://qt.mirror.constant.com/fixture.tar.xz']


@pytest.mark.parametrize('failure', ['bundle_hash', 'bundle_truncated', 'bundle_oversize',
                                    'member_hash', 'member_size', 'member_missing', 'offline'])
def test_source_fallback_rejects_corruption_and_cleans_temporary_files(tmp_path, monkeypatch, failure):
    module = tool('prepare_source_notices')
    row, zipped = source_zip_fixture(member='different.tar.xz' if failure == 'member_missing' else 'fixture.tar.xz')
    if failure == 'bundle_hash':
        row['fallback_zip']['sha256'] = '0' * 64
    elif failure == 'bundle_truncated':
        zipped = zipped[:-1]
    elif failure == 'bundle_oversize':
        zipped += b'x'
    elif failure == 'member_hash':
        row['sha256'] = '0' * 64
    elif failure == 'member_size':
        row['bytes'] += 1
    def download(url, **kwargs):
        if url != row['fallback_zip']['url'] or failure == 'offline':
            raise OSError('unavailable')
        return io.BytesIO(zipped)
    monkeypatch.setattr(module.urllib.request, 'urlopen', download)
    with pytest.raises((OSError, ValueError)):
        module.fetch(row, tmp_path)
    assert not list(tmp_path.iterdir())


@pytest.mark.parametrize('change', [None, 18701, 65535, 65536, 65537, 'truncated', 'invalid_utf8', 'array',
                                    'missing', 'missing_digest', 'missing_payload', 'too_many_profiles',
                                    'probe_features_array', 'features_array', 'files_array',
                                    'old_schema', 'missing_files', 'missing_variant', 'source', 'payload'])
def test_packaged_merge_contract_matches_source_and_rejects_drift(tmp_path, monkeypatch, change):
    from bongo_chat.merge_bridge import read_packaged_contract
    monkeypatch.syspath_prepend(str(ROOT / 'tools'))
    module = tool('verify_review_bundle')
    expected = json.loads((ROOT / 'tools/merge_bridge/local-contract.json').read_text())
    if change in (18701, 'too_many_profiles'):
        # A small, fixed fixture keeps the growth example independent of future profiles.
        # The oversized profile count must fail even if it matches the checkout exactly.
        expected['profiles'] = expected['profiles'][:1] * (17 if change == 'too_many_profiles' else 1)
        source = tmp_path / 'source/tools/merge_bridge'
        source.mkdir(parents=True)
        (source / 'local-contract.json').write_text(json.dumps(expected), encoding='utf-8')
        (source / 'Bridge.cs').write_bytes((ROOT / 'tools/merge_bridge/Bridge.cs').read_bytes())
        monkeypatch.setattr(module, 'ROOT', tmp_path / 'source')
    contract = {'schema': expected['schema'], 'profiles': expected['profiles'], 'probe': expected['probe']}
    for name, key in [('Bridge.cs', 'source_sha256'), ('MergePrepare.exe', 'prepare_sha256'), ('Mono.Cecil.dll', 'cecil_sha256'), ('FeatureProbe.exe', 'probe_sha256'), ('feature-spec.json', 'spec_sha256')]:
        data = (ROOT / 'tools/merge_bridge/Bridge.cs').read_bytes() if name == 'Bridge.cs' else b'inert fixture'
        if name == 'feature-spec.json':data = json.dumps(expected['probe']).encode()
        (tmp_path / name).write_bytes(data)
        contract[key] = hashlib.sha256(data).hexdigest()
    if change == 'old_schema':contract['schema'] = 2
    if change == 'missing_files':contract['profiles'] = []
    if change == 'missing_variant':contract['profiles'][0]['files']['BongoCat_Data/Managed/BongoAutoChest.dll'].pop()
    if change == 'source':
        (tmp_path / 'Bridge.cs').write_bytes(b'changed source')
        contract['source_sha256'] = hashlib.sha256(b'changed source').hexdigest()
    if change == 'payload':(tmp_path / 'MergePrepare.exe').write_bytes(b'changed payload')
    if change == 'missing_payload':(tmp_path / 'MergePrepare.exe').unlink()
    if change == 'missing_digest':del contract['source_sha256']
    if change in ('probe_features_array', 'features_array', 'files_array'):
        target = contract['probe'] if change == 'probe_features_array' else contract['profiles'][0]
        key = 'files' if change == 'files_array' else 'features'
        target[key] = list(target[key])
    encoded = json.dumps(contract, separators=(',', ':')).encode() + b'\r\n'
    if isinstance(change, int):
        encoded = b'\xef\xbb\xbf' + encoded
        assert len(encoded) <= change
        encoded += b' ' * (change - len(encoded))
        assert len(encoded) == change and json.loads(encoded) == contract
    if change == 'truncated':
        encoded = encoded.rstrip()[:-1]
    if change == 'invalid_utf8':
        encoded = b'{"key":"\xff"}'
    if change == 'array':
        encoded = b'[]'
    if change in ('truncated', 'too_many_profiles'):
        assert len(encoded) < 65536
    path = tmp_path / 'contract.json'
    if change != 'missing':
        path.write_bytes(encoded)
    if change in (None, 18701, 65535, 65536):
        assert read_packaged_contract(tmp_path) == (contract, len(encoded))
        assert module.verify_merge_assets(tmp_path) == {
            'bytes': len(encoded), 'limit_bytes': 65536, 'remaining_bytes': 65536 - len(encoded)}
    elif change in (65537, 'truncated', 'invalid_utf8', 'array'):
        with pytest.raises(ValueError, match='oversized_bridge_file' if change == 65537 else None):
            read_packaged_contract(tmp_path)
        reason = 'exceeds 65536 bytes' if change == 65537 else 'unreadable by the app'
        with pytest.raises(ValueError, match=reason):
            module.verify_merge_assets(tmp_path)
    elif change == 'missing_payload':
        with pytest.raises(FileNotFoundError):
            module.verify_merge_assets(tmp_path)
    elif change in ('too_many_profiles', 'probe_features_array', 'features_array', 'files_array'):
        with pytest.raises(ValueError, match='violates the app schema'):
            module.verify_merge_assets(tmp_path)
    else:
        with pytest.raises(ValueError, match='Packaged merge'):
            module.verify_merge_assets(tmp_path)
