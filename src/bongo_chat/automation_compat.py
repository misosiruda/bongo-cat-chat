"""Read-only, bounded feature validation shared by chest and merge installation."""
import hashlib
import json
import os
import re
import subprocess

FEATURES = {'merge', 'chest', 'inventory'}
MANAGED = 'BongoCat_Data/Managed/'
LEGACY = MANAGED + 'BongoAutoChest.dll'
NUMERICS = MANAGED + 'System.Numerics.dll'
NATIVE = {'BongoCat.exe', 'MonoBleedingEdge/EmbedRuntime/mono-2.0-bdwgc.dll',
          'BongoCat_Data/Plugins/x86_64/steam_api64.dll'}


def digest(value):
    return isinstance(value, str) and re.fullmatch('[0-9a-f]{64}', value) is not None


def require(condition):
    if not condition:
        raise ValueError


def checked_contract(contract):
    """No partial profiles, arbitrary paths, omitted features or permissive defaults."""
    try:
        spec, profiles = contract['probe'], contract['profiles']
        require(contract['schema'] == 6 and spec['schema'] == 2)
        require(isinstance(spec['features'], dict) and set(spec['features']) == FEATURES)
        require(spec['assemblies'] == ['Assembly-CSharp.dll', 'System.Core.dll'])
        pins = spec['pinned_assemblies']
        require(isinstance(pins, list) and 1 <= len(pins) <= 32)
        require(len(set(pins)) == len(pins))
        # JObject's value reader needs BigInteger even for our small JSON numbers.
        require('System.Numerics.dll' in pins)
        optional = spec['optional_pinned_assemblies']
        require(isinstance(optional, list) and 'BongoAutoChest.dll' in optional)
        require(len(set(pins + optional)) == len(pins + optional) <= 32)
        require(not set(pins + optional) & set(spec['assemblies']))
        require(all(isinstance(n, str) and re.fullmatch(r'[A-Za-z0-9_.-]+\.dll', n) for n in pins + optional))
        required = NATIVE | {MANAGED + n for n in pins} | {LEGACY}
        allowed = required | {MANAGED + n for n in optional}
        require(isinstance(profiles, list) and 1 <= len(profiles) <= 16)
        for profile in profiles:
            require(isinstance(profile, dict) and set(profile) == {'features', 'files'})
            require(isinstance(profile['features'], dict) and isinstance(profile['files'], dict))
            require(set(profile['features']) == FEATURES and all(digest(v) for v in profile['features'].values()))
            require(required <= set(profile['files']) <= allowed)
            for name, values in profile['files'].items():
                require(isinstance(values, list) and 1 <= len(values) <= 16)
                require(all(digest(v) or (name == LEGACY and v is None) for v in values))
        return spec, profiles
    except (KeyError, TypeError, ValueError):
        raise RuntimeError('bridge_assets_missing') from None


def file_hashes(root, names, optional=()):
    result = {}
    for name in sorted(names):
        try:
            # Bound each input, including malformed installations.
            with (root / name).open('rb') as stream:
                data = stream.read(64 * 1024 * 1024 + 1)
            if len(data) > 64 * 1024 * 1024:
                raise RuntimeError('bridge_dependency_incompatible' if name == NUMERICS else 'unsupported_game_files')
            result[name] = hashlib.sha256(data).hexdigest()
        except FileNotFoundError:
            if name != LEGACY and name not in optional:
                raise RuntimeError('bridge_dependency_missing' if name == NUMERICS else 'merge_game_files_missing') from None
            result[name] = None
        except OSError:
            raise RuntimeError('bridge_dependency_unreadable' if name == NUMERICS else 'merge_game_files_unreadable') from None
    return result


def validate_game_files(root, contract, assets=None, *, diagnostics=None):
    from .merge_install import asset_directory
    assets = assets or asset_directory()
    spec, profiles = checked_contract(contract)
    common = NATIVE | {MANAGED + n for n in spec['pinned_assemblies']} | {LEGACY}
    names = common | {MANAGED + n for n in spec['assemblies']}
    optional = {MANAGED + n for n in spec['optional_pinned_assemblies']}
    before = file_hashes(root, names)
    candidates = [p for p in profiles if all(before[n] in p['files'][n] for n in common)]
    if not candidates:
        if any(all(before[n] in p['files'][n] for n in common if n != NUMERICS)
               for p in profiles):
            raise RuntimeError('bridge_dependency_incompatible')
        raise RuntimeError('unsupported_game_files')
    extra = set().union(*(p['files'] for p in candidates)) - names
    extra_errors = {}
    for name in sorted(extra):
        try:
            before.update(file_hashes(root, {name}, optional))
        except RuntimeError as error:
            extra_errors[name] = str(error)
    candidates = [p for p in candidates if all(n in before and before[n] in values
                                               for n, values in p['files'].items())]
    if not candidates:
        if extra_errors:
            raise RuntimeError(next(iter(extra_errors.values())))
        if any(before.get(n) is None for n in extra):
            raise RuntimeError('merge_game_files_missing')
        raise RuntimeError('unsupported_game_files')
    try:
        if json.loads((assets / 'feature-spec.json').read_text(encoding='utf-8-sig')) != spec:
            raise RuntimeError('bridge_binary_changed')
        # Only failures are reported. Track the actual run, since a second
        # file read can raise precisely the same error as the first one.
        if diagnostics is not None:
            diagnostics['feature_check'] = 'failed'
        process = subprocess.run([str(assets / 'FeatureProbe.exe'), str(root / 'BongoCat_Data/Managed'),
                                  str(assets / 'feature-spec.json')], capture_output=True, timeout=20,
                                 creationflags=subprocess.CREATE_NO_WINDOW if os.name == 'nt' else 0)
        if process.returncode not in (0, 2) or len(process.stdout) > 16384:
            raise ValueError
        observed = json.loads(process.stdout)
        if process.returncode == 2:
            if observed == {'error': 'automation_dependency_unverified'}:
                raise RuntimeError('automation_dependency_unverified')
            raise ValueError
        if not isinstance(observed, dict):
            raise ValueError
        modules, features = observed['modules'], observed['features']
        if not isinstance(modules, dict) or not isinstance(features, dict):
            raise ValueError
        known_modules = {n[len(MANAGED):] for n, v in before.items() if n.startswith(MANAGED) and v is not None}
        if (set(observed) != {'modules', 'features'} or not set(modules) <= known_modules
                or not all(isinstance(v, str) and re.fullmatch(r'[0-9a-f]{8}(?:-[0-9a-f]{4}){3}-[0-9a-f]{12}', v)
                           for v in modules.values()) or set(features) != FEATURES
                or not all(digest(v) for v in features.values())):
            raise ValueError
    except (OSError, ValueError, KeyError, TypeError, RecursionError, subprocess.SubprocessError):
        raise RuntimeError('automation_probe_failed') from None
    if diagnostics is not None:
        diagnostics['feature_check'] = 'inconclusive'
    if {n: before[n] for n in names} != file_hashes(root, names):
        raise RuntimeError('automation_files_changed')
    matching = [p for p in candidates if features == p['features']]
    if not matching:
        if diagnostics is not None:
            diagnostics['feature_check'] = 'mismatch'
        raise RuntimeError('unsupported_automation_features')
    for profile in matching:
        used = set(profile['files']) | {MANAGED + n for n in spec['assemblies']}
        expected_modules = {n[len(MANAGED):] for n in used if n.startswith(MANAGED) and before[n] is not None}
        if set(modules) == expected_modules:
            before = {n: before[n] for n in used}
            if before != file_hashes(root, used, optional):
                raise RuntimeError('automation_files_changed')
            break
    else:
        if diagnostics is not None:
            diagnostics['feature_check'] = 'failed'
        raise RuntimeError('automation_probe_failed')
    if diagnostics is not None:
        diagnostics.pop('feature_check', None)
    # Hashes here bind one validated observation to compilation/attachment;
    # they are not a second support allowlist.
    return {'files': before, 'modules': modules, 'features': features}
