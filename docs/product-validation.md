# Windows 앱 검증 기록

## 2026-12-02 · 이슈 #75 기존 상자 연결 방식 복구

비교 기준은 1.0.4의 `6f79b5ae6b9fbfb73ac080a54922859aad186bd3`다. 개발 PC의 Steam 빌드 27063069에서 파일 검사 실패를 재현한 뒤, 새 의존성·기능 지문과 원본 포인트 예약 순서, 공통 연결 모듈의 변경된 합성 구조를 반영했다. 제보자의 빌드는 원문에 없어 동일하다고 단정하지 않는다. 네이티브 주입·연결 부트스트랩은 그대로 사용하며 게임 파일 수정·실행 중 모듈 교체·실제 소비 시험은 하지 않았다.

- **앱 경로 287건 통과:** `pytest -q`로 `test_merge_connection.py`, `test_merge_bridge.py`, `test_auto_chest.py`, `test_auto_merge.py`, `test_auto_merge_desktop.py`, `test_connection_recovery.py`, `test_game_recovery.py`, `test_environment.py`, `test_bug_report.py`를 실행했다. 설정·연결·파일 IPC·자동화·복구와 한국어/영어 Qt 화면을 포함한다. Qt offscreen/disable-gpu 조건이며 108.34초, 실패·생략 0건이다.
- **검사기·설치 계약·포장 무결성 132건 통과:** `pytest -q tests/test_feature_probe.py tests/test_merge_install.py tests/test_distribution.py::test_packaged_merge_contract_matches_source_and_rejects_drift`를 실행했다. 현재 프로필과 이전 네 프로필, 새 의존성의 누락·변조·지문 혼합·검사 중 변경·사용하지 않는 의존성, 모의 원본 게임을 포함한다. 73.79초, 실패·생략 0건이다.
- **최종 C# 모의 게임 재검증:** 공통 모듈의 지연 실행 보호를 추가한 뒤 `pwsh -NoProfile -File tools/merge_bridge/test-bridge.ps1`를 다시 실행했다. 구버전은 기본 48·대화형 656·상자 58개, 현재 구조는 기본 48·대화형 656·상자 70개 검사가 통과했다. 현재 구조의 14개 트랜잭션 경계 시나리오에서 145개 검사가 통과했다. 내 일반·감정표현 상자의 예약 거절/성공/실패 정산, 전달 전 실패의 예약 해제, 전달 가능 후 미확인·무재전송, 다른 사람 상자의 접수·중복 방지, 응답의 요청별 연결과 보호 상태 변경을 확인했다. Python 검사와 포함 관계가 있어 별도 총계로 합산하지 않는다.
- **설치 파일을 읽는 정적 검증:** 최종 Bridge SHA-256 `a14730500204a75cf44762037308cb57af2113fe0941310b42f12b53e6c20786`으로 배포용 소스를 준비하고 `validate_assets`, `validate_game_files`의 20개 모듈 검사, `compile_helper` 및 `MergePrepare.exe`의 멤버 참조 해석을 통과했다. 기존 Auto Chest DLL을 제외한 임시 복사본도 파일·기능 검사를 통과했다. 이것은 실제 순정 게임 실행 검증이 아니다.
- **독립 검수:** 문서와 구현을 각각 검수했다. 지연된 요청의 다른 응답 오인, 응답 연결 후 무관한 handle의 간섭, 요청 직전 개별 아이템 보호 변경 누락을 수정하고 해당 회귀를 추가했다. GitHub 지정 승인·실게임 인수와 별개다.

로컬 검사는 상자·합성 공통 변경과 호출부, 복구·제보·포장 소비자를 따라 선택했다. 전체 suite·후보 앱 빌드·설치 패키지 검증은 최신 PR 커밋의 필수 Windows CI에서 별도로 확인하며 결과는 [PR #76](https://github.com/misosiruda/bongo-cat-chat/pull/76)에 연결한다. 이전 진단 전용 커밋의 CI는 이번 복구 구현의 통과 근거로 재사용하지 않는다. 실제 게임의 연결 준비 상태 도달, 내 상자의 실제 개봉·포인트 전후, 다른 사람 상자의 실제 요청 접수와 보상, 장시간·최소화 인수는 남아 있다.

## 2026-11-16 · 1.0.0 전환 후보

공개 dev34를 기준으로 버전·제품 표기·Windows 설치 버전 갱신·현행 안내를 정리했다. 전체 1,233개와 하위 검사 19개, 실제 후보 빌드·오프라인 실행·별도 설치·dev34 실행기 로직의 적용/복귀를 확인했다. 운영 서명·공개 게시와 실제 게임 소비는 수행하지 않았다. [기준·검사·보존·남은 단계](release-1.0.0-validation.md)를 따른다. 아래 과거 검증 기록은 당시 범위 그대로 보존한다.

## 2026-12-14 · #81 배포 계약 검증 중 Qt 시험 종료 순서

[PR #83](https://github.com/misosiruda/bongo-cat-chat/pull/83)의 `9702679` Windows 전체 시험은 [첫 실행](https://github.com/misosiruda/bongo-cat-chat/actions/runs/49188463682/job/151317818169)과 [실패 작업 재실행](https://github.com/misosiruda/bongo-cat-chat/actions/runs/49188463682/job/151319645131) 모두 결과 XML 생성 전에 종료됐다. 로컬에서 같은 순서의 앞 216건은 통과했다. 마지막 진행 표시 전후의 차단 목록·제보 화면 시험을 조사했고, 같은 정리 방식을 쓰는 프로필 화면도 확인했다. 두 번의 CI 중단 원인은 확정되지 않았다.

로컬에서 차단 목록과 프로필 시험 각 한 건의 Qt `destroyed` 신호를 추적했다. 두 경우 모두 시험 정리가 끝나도록 삭제가 보류됐고, 보류 이벤트를 처리하자 창 → 프로필 → 페이지 순서로 해제됐다. [기존 공용 정리 함수](https://github.com/misosiruda/bongo-cat-chat/pull/68)를 두 곳에 적용해 시험 정리 중 페이지가 프로필보다 먼저 해제되는지 확인한다. 기존 채팅 해제 순서 회귀 시험, 차단 목록·제보·프로필, 앞서 중단된 구간과 Windows 전체 검사를 다시 확인한다. 검사 개수·판정 조건, 제품 UI와 GPU 설정, CI 절차는 유지한다.

수정 후 같은 두 시험에서 페이지 → 창 → 프로필 순서로 정리 종료 전에 해제됐다. 앞 216건과 프로필 18건, 기존 해제 순서 시험 1건을 함께 실행해 235건이 통과했다. Qt 그래픽 로그는 이 실행에도 남았으므로 메시지 자체로 종료 원인을 판단하지 않는다. Windows 전체 결과는 [PR #83](https://github.com/misosiruda/bongo-cat-chat/pull/83)의 최종 커밋에서 확인한다.

## 2026-11-16 · dev34 배포 전 Qt 검증 보완

PR #67 병합 커밋 `520a3c1`은 로컬 전체 1218개와 하위 검사 19개, PR 및 main의 전체 Windows CI·패키징을 통과했다. 그러나 배포 후보 [43803553089](https://github.com/misosiruda/bongo-cat-chat-release/actions/runs/43803553089)는 첫 시도에서 최소 창 입력창 위치 검사 1개가 실패했고, 실패 작업을 한 번 재실행한 두 번째 시도는 테스트 도중 결과 XML 없이 종료됐다. 이 두 실패의 직접 원인을 로그만으로 확정하지 않으며 해당 후보는 공개하지 않았다.

오프라인 Qt의 `destroyed` 신호를 관찰해 기존 테스트 정리가 **profile → page** 순서임을 확인했다. 이는 [Qt의 사용자 지정 프로필 수명 조건](https://doc.qt.io/qtwebengine/qwebenginepage.html#QWebEnginePage-1)에 맞지 않는다. 테스트 공용 정리 함수를 만들어 WebChannel을 분리하고 **page → profile** 순서로 실제 삭제를 처리하며, 순서를 회귀 검사한다. 최소 크기 검사는 Qt 창 크기 요청 후 Chromium viewport가 실제 400 × 500이 됐는지 기다린다. 입력창 경계·스크롤 높이 조건은 유지하고 실패 시 실제 크기를 출력한다. 제품 코드·GPU 설정·CI 워크플로·검사 선택/생략 조건은 변경하지 않는다.

보완 후 `pytest -q tests/test_desktop.py tests/test_pat_desktop.py tests/test_merge_connection.py tests/test_bug_report.py --junitxml=artifacts/issue66-review/qt-lifecycle.xml`은 **122 passed / 111.04초**, 실패·생략 0개였다. 실제 Qt 창·WebChannel·페이지/프로필 해제·복복/스크롤·상자/합성 연결 안내를 포함한다. 공용 fixture의 나머지 소비자와 전체 검사는 이 수정의 PR/main/배포 후보 Windows CI에서 확인한다. 이전 소스의 전체 통과를 이번 수정의 전체 결과로 재사용하지 않는다.

## 2026-11-16 · 이슈 #66 검수와 dev34 배포 준비

구현 커밋 `0d4323f`를 이슈 요구사항과 다시 대조했다. 작업자가 복복을 `put_nowait`로 보내더라도 공용 큐를 먼저 채운 뒤에는 다음 채팅/연결 상태 전달이 실패할 수 있었다. 실제 Controller와 같은 2048개 제한 큐에 소비자 없이 연속 복복을 넣은 회귀 검사에서 수정 전 **1 failed, 5 passed**를 확인했다. 복복 전달을 큐의 절반 미만에서만 허용해 일반 채팅·상태·결과용 여유를 남기도록 수정했다. 과부하 때 복복 일부가 누락될 수 있음을 사용 안내에도 명시했다.

수정 후 `python -m pytest -q tests/test_pat_worker.py tests/test_worker.py tests/test_pats.py tests/test_callback.py tests/test_reactions.py --tb=short`은 **115 passed / 1.93초**였다. 정상 수신 시 원래 수신 시각 유지와 일반 채팅 전달, 미지원 계약·복복 전달 실패·실제 제한 큐의 폭주를 확인했다. 버전을 `0.1.0.dev34`로 올리고 한국어·영어 설치/업데이트/복복 사용 안내를 준비했다. 원격 PR 및 병합 커밋의 필수 CI와 서명·게시 검증은 각 실행에서 별도로 확인한다.

dev34 최종 소스에서 위 5개 파일과 `test_pat_desktop.py`, `test_reaction_desktop.py`, `test_environment.py`, `test_localization.py`, `test_updates.py`, `test_release_requests.py`, `test_distribution.py`를 함께 실행해 **266 passed / 36.07초**를 확인했다. Qt offscreen/disable-gpu 조건과 `artifacts/issue66-review/affected.xml`에 결과를 남겼다. 수신 큐·실제 Qt·반응·호환성·번역·버전·업데이트/배포 소비자까지 검사했으며 기존 실행과 겹치므로 합산하지 않는다. 원격 전체 검사·패키징을 생략하는 근거로 쓰지 않는다.

추가 UI 검수에서 `+N쌍` 요약이 처음 나타나면 맨 아래에 붙어 있던 대화가 22px 떨어지는 문제를 Qt 회귀 검사로 재현했다. 이전 숨김 배열 대신 현재 요약 DOM의 실제 표시 상태와 다음 표시 상태를 비교해, 요약 등장/제거의 높이 변경도 스크롤 보존 범위에 포함했다. 중간 메시지 앵커뿐 아니라 맨 아래 상태 유지도 회귀 검사에 추가했다.

수정 후 `test_pat_desktop.py`, `test_scroll_desktop.py`, `test_reaction_desktop.py`는 **29 passed / 38.20초**였고 헤드리스 Edge 4종 화면 검사도 모두 통과했다. 결과는 `artifacts/issue66-review/scroll-final.xml`과 `screenshots/`에 있다. PR 최초 Ready 자동 Code Review의 같은 지적도 이 수정으로 처리했다. Security 추가 실행이나 별도 수동 CI는 요청하지 않았다.

## 2026-11-16 · 이슈 #66 로비 복복 슬림 배너

비교 기준은 `11c0c827ecb9ae52ff1abb842ff3175b649707e1`이다. 기존 작업 폴더의 무인 복구 관련 미커밋 변경을 보존하기 위해 별도 `codex/issue66-pat-alerts` 브랜치/작업 폴더에서 구현했다. [이슈 #66](https://github.com/misosiruda/bongo-cat-chat/issues/66)의 최대 3행 슬림 배너, 방향별 연속 횟수, 1초 무입력 뒤 1초 페이드, 페이드 중 ×1 재시작, 활성 초과 쌍 요약, 독립 설정을 반영했다. [사용·수신·개인정보와 검증 한계](pat-alerts.md)를 함께 기록했다.

- **전체 회귀:** 공통 수신·Controller·화면·설정 경로가 바뀌어 `QT_QPA_PLATFORM=offscreen`, `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`, NSIS 3.13의 `BONGO_TEST_NSIS_PATH` 조건에서 `python -m pytest -q --tb=short --junitxml=artifacts/pat-alerts/pytest.xml`을 실행했다. **1208 passed, 19 subtests passed / 344.45초**, 실패·생략 0개였다. 모의 게임/자동화, 기존 채팅·반응·입퇴장·알림, 호환성, 설치·업데이트 소비자 검사를 포함한다.
- **최종 집중 검사:** 전체 실행 이후 복복 표시 지원 가드·빈 화면 처리와 숨겨진 쌍의 승격/재시작·작업자 혼잡 회귀를 보완했다. `python -m pytest -q tests/test_pats.py tests/test_pat_worker.py tests/test_pat_desktop.py tests/test_reaction_desktop.py tests/test_environment.py tests/test_localization.py --tb=short --junitxml=artifacts/pat-alerts/final-focused.xml`은 **115 passed / 29.98초**, 실패·생략 0개였다. 변경이 복복 표시 가드와 검사 보강에 한정돼 전체 suite를 다시 실행하지 않았다. 전체 실행과 겹치므로 합산하지 않는다. Qt SharedImageManager 진단은 있었으나 테스트 실패는 없었고 제품 GPU 설정은 변경하지 않았다.
- **실제 UI 코드 화면:** `python tests/browser_pat_check.py`로 헤드리스 Edge의 1240 × 840 및 400 × 500, 밝은/어두운 테마 4종 모두 통과했다. 3행 제한·초과 3쌍 요약·만료·이름 말줄임/숫자 영역·가로 넘침·읽던 메시지 상대 위치·입력 초안을 확인했다. 합성 이벤트와 임시 DB를 사용했고 실제 로비에는 접속하지 않았다. 스크린샷 4장은 `artifacts/pat-alerts/slim-*.png`에 있다.
- **게임 메타데이터의 읽기 전용 확인:** 이번 작업 폴더의 `FeatureProbe.exe`로 설치된 게임의 `pat-contract.json` 지문을 계산했다. 지원 지문 `16aa68171ffd543a615a333e94692f36d7c266048951a1d8ada14c5f13fd8835`와 일치하고 `verify_pat_compatibility=True`를 확인했다. 결과는 `artifacts/pat-alerts/compatibility.json`이다. 게임 실행 코드 호출이나 게임 파일 변경은 없다. 미지원/누락/잘못된 복복 계약은 기존 채팅 허용을 유지하면서 복복만 끄는 합성 검사도 통과했다.
- **정적 검사:** Python `compileall`, `node --check src/bongo_chat/ui/app.js`, `git diff --check`를 통과했다. 패키지 데이터와 PyInstaller 입력에 새 계약 파일을 포함하고 기존 배포 묶음 검사에도 소스 일치 항목을 추가했다.

구현 전 사용자가 확인한 7회 클릭/7건 수신과 239건 수신 관찰은 이슈의 기존 실게임 증거다. 이번 제품 구현의 다른 참가자 → 나/제3자 간 실제 입력 인수, 서로 다른 PC·순정 설치, 장시간 실행으로 확대하지 않는다. 실제 게임 조작·송신·아이템 소비, 실행 중 앱/게임 재시작·설치 교체, 설치 파일 빌드·공개 릴리스·원격 CI는 수행하지 않았다.

## 2026-11-13 · 무인 복구와 마지막 로비 재참여

- 실제 게임 build 26538670에서 사용자가 마지막 로비 자동 참여를 끈 뒤 게임의 현재 로비, 저장된 마지막 로비, Chat의 열린 세션을 비교했다. 진행 중인 개봉 요청이 없는 상태에서 Chat과 게임을 정상 종료하고, 두 프로세스가 종료된 상태에서 자동 참여를 켰다. 로비 인수 없이 Steam으로 실행해 Chat이 꺼진 상태에서 원래 로비를 두 번 관측했다. 새 Chat도 같은 계정·로비에 새 세션으로 연결됐으며 기존 자동 시작 설정으로 상자 실행이 재개됐다. 이 순서는 수동으로 수행한 실게임 확인이다.
- 구현 후 모의 장애로는 연결 지연 기준, 원래 계정·로비·게임 수명, 합성 잔여 횟수, 개봉 결과 대기, 직접 중지, 보호 설정 변경, 재시작 반복 방지를 검사했다. C# 모의 게임에서 이전 실행이 요청한 상대 상자와 새 상자가 동시에 준비돼 있을 때 새 상자만 요청하고, 이전 상자의 새 준비 주기는 다시 처리하는지 확인했다. 새 기능이 실제 서버 장애를 감지하고 합성을 재개하는 종단 시험은 남아 있다.

- 배포 검수 중 복구 인계 파일·상자 기록 읽기를 수정했다. 잘린 인계 파일, 과도한 JSON 중첩, 크기 초과는 Chat을 같은 설치 버전으로 다시 열고 자동화를 보류한다. 상자 상태의 결과 대기·미확인 값이 누락되거나 불리언 형식이 달라져도 게임 재시작을 보류한다. `tests/test_game_recovery.py`, `tests/test_updates.py`, `tests/test_auto_merge.py`, `tests/test_connection_recovery.py`에서 161개 통과, 실패·생략 0개였다. 이번 검수는 모의 환경에서 진행했다.

- 모의 합성·개봉에서 최초 관찰 시 로비 미확인 후 다른 로비에 접속한 두 경우와 상자 일시 정지 중 로비를 옮긴 경우에 원래 실행의 복구가 허가되는 결함을 재현했다. 수정 후 세 경우 모두 인계를 거부하고 새 로비에서 별도로 시작한 개봉은 그 로비에 귀속된다. 복구·공유 연결·합성·상자·업데이트 검사 5개 파일에서 201개 통과, 실패·생략 0개였다. 이 검수에서는 게임의 실제 소비 요청을 보내지 않았다.

## 2026-11-13 · dev33 상자 개봉 응답 지연

dev32에서 내 상자 실패 응답이 기록된 뒤에도 자동 개봉이 중단된 사례를 조사했다. 모의 게임에서 응답을 31초 보류하자 dev32의 실행이 종료됐다. dev33은 기존 요청을 유지하고 응답 처리 후 다음 상자를 자동으로 연다.

- `tools/merge_bridge/test-bridge.ps1`의 상자 검사 52개가 통과했다. 가상 시계로 121초 동안 추가 요청이 없는지, 늦은 실패와 성공 뒤 다음 준비 구간에서 개봉하는지, 이전 요청의 중복 응답이 다음 요청에 영향을 주는지 검사했다. 대기 중 직접 중지하면 늦은 결과만 기록했고, 결과 파일을 쓸 수 없을 때는 실행을 중단했다. 같은 모의 실행의 공용 연결 검사 45개와 대화형 연결 검사 653개도 통과했다.
- `pytest -q`로 상자·연결 복구·공유 연결·합성 화면·번역·배포·업데이트 테스트 파일 7개를 실행해 169개가 통과했다. Qt 화면에서 응답 지연 안내와 중지 버튼, 실패 응답 뒤 실행 상태 복귀를 확인했다.
- Windows 앱 묶음의 자산을 소스와 대조하고 `tools/verify_review_bundle.py`로 오프라인 화면 기동을 확인했다. 묶음의 상자 모듈을 현재 PC의 게임 메타데이터와 대조해 컴파일했다. 실제 게임에서 소비하거나 실행 중인 모듈을 교체하는 시험은 수행하지 않았다.

## 2026-11-09 · dev30 의존성 사전 검사와 복구 안내

비교 기준은 공개 dev29 / `87f347b1ac8b0167dbac6c04ee7cb4b8dfe480c4`다. 사용자에게서 #58 제보자가 게임 재설치 후 연결을 복구했다는 확인을 받았다. 설치 전후 파일을 직접 비교한 기록은 아니며 특정 DLL의 실제 누락·손상이나 기존 도우미의 책임을 확정하지 않는다. [조사 기록](issue-58-dependencies.md)에 격리 재현과 사용자 확인을 구분했다.

- **연결·진단·실제 오프라인 Qt:** `QT_QPA_PLATFORM=offscreen`, `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`에서 `pytest -q tests/test_merge_install.py tests/test_bug_report.py tests/test_merge_connection.py tests/test_localization.py --junitxml=artifacts/issue58/affected.xml`은 **162 passed / 87.16초**, 실패·생략 0개였다. 누락·변조·권한 실패가 프로세스 접근 전에 차단되는지, 기존 기록 보존과 복구 후 검증, 새 연결/기존 실패 기록 분류, 한국어·영어 상자/합성 화면과 버그 제보를 검사했다.
- **영향받는 소비자:** 같은 Qt 조건과 NSIS 3.13의 `BONGO_TEST_NSIS_PATH`로 `pytest -q tests/test_feature_probe.py tests/test_auto_chest.py tests/test_auto_merge.py tests/test_connection_recovery.py tests/test_distribution.py tests/test_release_requests.py tests/test_updates.py --junitxml=artifacts/issue58/consumers.xml`은 **224 passed / 50.05초**, 실패·생략 0개였다. 호환성 메타데이터·자동화 보호·복구·버전·설치/업데이트 소비자를 포함한다.
- **실제 지원 파일의 읽기 전용 확인:** Steam의 설치된 depot manifest와 `System.Numerics.dll`의 크기·SHA-1이 일치하고, 계약 SHA-256과도 일치함을 확인했다. 별도 게임 파일 복사본에서 정상 검증 → 의존성 누락/변조 시 각각 안전한 오류 → 복원 후 정상 검증을 확인했다. 상세 결과는 `artifacts/issue58/dependency-validation.json`이다.
- **검사 범위:** Python의 연결 사전 검사·오류 분류·고정 메시지와 계약 파일을 변경했다. C# 게임 모듈·네이티브 bootstrap·소비 정책은 변경하지 않았다. 영향이 연결·진단·자동화/배포 소비자로 한정돼 로컬 전체 suite는 반복하지 않는다. 최종 PR/main/배포 후보에서 필수 전체 Windows CI·패키징 검사를 별도로 확인한다. Qt SharedImageManager 진단은 남았지만 테스트 실패는 없었으며 제품 GPU 설정은 변경하지 않았다.

한국어·영어 릴리스 노트에 설치·업데이트·게임 파일 복구 방법을 기록했다. 실제 게임/사용 중 설치 변경·재시작·상자·합성·포인트 소비는 수행하지 않는다. 사용자 PC의 재설치는 사용자가 전달한 인수 결과이며 이번 자동 시험으로 수행한 것으로 세지 않는다.

## 2026-11-09 · dev29 초기화 실패 진단·상태 보완

공개 dev28 / `fb21be6092940e02f5e05f41a5c38f3dceb54870`을 기준으로 #56의 초기화 관리 예외를 별도 오류로 구분하고, 제한된 실패 단계·예외 종류를 기존 버그 제보에 포함했다. 콜백 등록 성공 전에 초기화 완료 상태가 남던 순서도 수정했다. [조사 기록](issue-56-initialization.md)과 한국어·영어 [dev29 설치 안내](releases/0.1.0.dev29.md)에 원인 미확정과 업데이트 후 사용자의 한 번의 게임 재실행 필요성을 명시했다.

- **전체 회귀:** 네이티브 부트스트랩·공통 연결·C# 초기화가 바뀌어 `QT_QPA_PLATFORM=offscreen`, `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`, NSIS 3.13의 `BONGO_TEST_NSIS_PATH` 조건에서 `pytest -q --junitxml=artifacts/issue56/full.xml`을 실행했다. **1091 passed / 299.24초**, 실패·생략 0개였다. 이 실행 뒤 GC 고정 순서, 네이티브 정수 반환 상위 비트, 본문 진입 전 단계 표시를 추가 보완했으므로 최종 head 전체 검사로 표현하지 않는다.
- **최종 영향 범위 재검사:** 위 보완 뒤 `pytest -q tests/test_merge_bootstrap.py tests/test_merge_install.py tests/test_merge_connection.py tests/test_bug_report.py tests/test_localization.py --junitxml=artifacts/issue56/final-focused.xml`은 **165 passed / 69.36초**, 실패·생략 0개였다. 실제 Windows x64 명령어 실행, C# 합성 게임, 기록 재사용·재로드 차단, 진단 허용 목록·복사·URL 제한, 한국어·영어 오프라인 Qt 안내를 포함한다. 전체 실행과 겹치므로 합산하지 않는다. Qt SharedImageManager 진단은 남았지만 검사 실패는 없었고 제품 GPU 설정은 변경하지 않았다.
- **지원 런타임 대조:** 현재 지원 게임 메타데이터 대상 컴파일·참조 확인 후, 게임 Mono를 로드한 별도 테스트 프로세스 자체에서 정상 초기화와 세 가지 주입 실패를 검사했다. 최종 소스로 네 경우 모두 예상 결과를 확인했다. `artifacts/issue56/final-isolated-mono-validation.json`에 보존하며 실제 게임 연결이나 제보 PC 재현으로 세지 않는다.
- **정적·배포 검사 구분:** Python 컴파일·JavaScript 문법·diff 형식을 검사했다. 최종 PR과 병합 커밋의 필수 Windows CI, 실제 패키징·설치/제거·공개 업데이트 검사는 별도로 확인한다. 로컬 전체 검사는 영향이 넓어 한 번 수행했고, 이후 제한된 보완은 영향받는 연결·진단 소비자 검사로 재확인했다.

기존 Auto Chest 설치 이력만으로 #56 원인을 확정하지 않는다. 실행 중 게임·실제 설치·개인 로그·ledger를 변경하지 않았고 실제 개봉·합성·포인트 소비도 수행하지 않았다. 새 진단으로 제보 PC의 실패 단계를 확인하는 인수가 남아 있으며 #56을 자동 종료하지 않는다.

## 2026-11-09 · dev28 출하 후보 검사

버전을 `0.1.0.dev28`로 지정하고 한국어·영어 릴리스 노트에 설치 파일·설치 버튼 순서·첫 실행·기존 설치 업데이트·버그 제보·수집 정보와 한계를 기록했다. 자체 검수에서 진단이 마지막 채팅 상태의 `connected`만 읽는 것을 발견해, 실제 UI와 같은 freshness 판정을 사용하도록 수정했다. 오래된 연결 상태가 정상 연결로 제보되지 않는 회귀 검사를 추가했다.

`QT_QPA_PLATFORM=offscreen`, `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`, NSIS 3.13의 `BONGO_TEST_NSIS_PATH` 조건에서 `pytest -q tests/test_bug_report.py tests/test_desktop.py tests/test_localization.py tests/test_updates.py tests/test_distribution.py tests/test_release_requests.py --junitxml=artifacts/release-dev28/affected-final.xml`은 **154 passed / 49.14초**, 실패·생략 0개였다. 제보·공통 UI·번역·버전/배포·업데이트와 설치 도구 소비자를 다시 검사했다. 아래 초기 구현의 전체 1077개 결과는 버전·freshness 수정 전 기록이며 최종 head의 전체 통과로 재사용하지 않는다. 최종 PR과 배포 후보의 필수 Windows CI에서 전체 suite·실제 패키징·오프라인 EXE 검증을 별도로 수행한다.

PR #55의 최초 Windows CI는 **1077 passed, 1 failed / 404.07초**였다. 실패는 520×700 제보 창에서 상세 진단을 펼친 직후의 버튼 위치 검사다. 로컬 30회 비교에서는 즉시 측정과 두 프레임 후 측정 모두 통과해 CI 실패의 실제 좌표는 재현하지 못했다. 네이티브 창 크기 변경이 Chromium viewport에 반영되고 두 프레임이 지난 뒤 측정하도록 검사 동기화를 보완했다. 한국어·영어 각각에서 닫기·복사·GitHub 버튼의 화면 내부 배치와 hit test를 검사하며, 실패 시 좌표도 출력한다. 제품 CSS는 변경하지 않았다. 최종 `tests/test_bug_report.py tests/test_desktop.py tests/test_localization.py`는 **75 passed / 46.04초**, 생략 0개였다. 최초 CI 결과와 30회 관측은 `artifacts/release-dev28/pr-first-failure.json`, `report-layout-observation.json`에 보존한다. 변경 head의 필수 CI 결과는 별도로 확인한다.

JavaScript 문법과 diff 형식을 확인했다. 실제 게임/기존 설치 변경·소비·외부 GitHub 제보 등록은 수행하지 않는다. 원래 오류의 사용자 PC 원인을 확정한 릴리스가 아니며, 기존 초기화 결과 미확인·소비 중복 방지 보호를 유지한다.

## 2026-11-09 · GitHub 버그 제보와 연결 진단

비교 기준은 공개 dev27의 `f0803a30b92ae496bbec62f7368abca3f854a148`이다. `codex/bug-report`의 후속 로컬 소스에 설정·상자·합성 화면의 제보 버튼, 안전한 진단 미리보기, GitHub 작성 화면 열기와 진단 복사를 추가했다. 버전은 아직 `0.1.0.dev27`이며 공개 설치본에 이 기능이 포함됐다는 의미는 아니다. 수집·전송 정책은 [D-041](decisions.md#d-041-사용자가-진단을-확인한-뒤-github에서-버그를-제보한다)과 [개인정보 안내](privacy-policy.md)를 따른다.

- **진단 경계:** 최근 연결 실패 3회의 허용된 단계·상태·오류와 숫자형 초기화 결과만 수집한다. 모의 계정/로비 ID·대화·경로·토큰·스택·원본 예외·메모리 주소를 넣어도 본문에 포함되지 않음을 검사했다. 잘못된 타입·범위·알 수 없는 문자열을 거부하며, 화면이 임의 URL이나 본문을 보내도 백엔드가 보관한 미리보기만 복사하거나 연다. 기존 연결 기록·ledger는 변경하지 않고 미확인 모듈을 다시 로드하지 않는다.
- **실제 오프라인 Qt:** 세 진입점의 미리보기, 복사한 본문과 GitHub URL에 담긴 본문의 일치, 브라우저 실패 후 복사 가능, 만료된 미리보기·종료 뒤 요청 차단, 제보 중 업데이트 재시작 보류, 한국어·영어를 검사했다. 브라우저 실행은 가짜 핸들러로 대체했고 외부 이슈를 작성하지 않았다. 520×700 및 420×500 화면의 닫기·복사·GitHub 버튼을 합성 데이터 화면으로 확인했다. 캡처는 Git에서 제외한 `artifacts/bug-report-regular.png`, `bug-report-compact.png`에 있다.
- **검사 실행 중 발견한 Qt 정리 문제:** 최초 전체 실행과 화면 집중 실행 두 번이 기존 `qt_chat` fixture 준비 중 `Qt6WebChannel.dll` 접근 위반으로 종료됐다. fixture 종료 시 등록 객체를 해제하고 예약된 창 삭제를 처리하도록 보완했다. 이후 제보·아바타·기존 화면·번역 검사 `pytest -q tests/test_bug_report.py tests/test_default_avatars.py tests/test_desktop.py tests/test_localization.py`는 **87 passed / 47.86초**였다. 앞선 중단을 통과로 세지 않는다.
- **최종 전체 검사:** `QT_QPA_PLATFORM=offscreen`, `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`, 검증된 NSIS 3.13 경로의 `BONGO_TEST_NSIS_PATH` 조건에서 `pytest -q --junitxml=artifacts/bug-report-full-final.xml`은 **1077 passed / 279.64초**, 실패·생략 0개였다. 공통 Controller·UI와 Qt fixture 정리가 바뀌어 연결·소비 보호·채팅·업데이트·개인정보·실제 NSIS 컴파일러 통합 검사까지 전체 범위를 실행했다. 위 87개 검사와 겹치므로 합산하지 않는다. Qt SharedImageManager 진단은 남았지만 검사는 통과했으며 제품의 GPU 설정은 변경하지 않았다.
- **정적 검사:** 변경 Python 소스·검사의 `compileall`, `node --check src/bongo_chat/ui/app.js`, `git diff --check`가 통과했다. 한국어·영어 README, 사용법·결정·개인정보 안내를 갱신했다.

이번 실행은 제보 PC의 오류 원인 확정이나 해결 증거가 아니다. 실제 GitHub 로그인·최종 등록, 실제 게임 연결·재시작·설치 변경·소비, 다른 PC 인수는 수행하지 않았다. C# 제품 소스·호환성 계약·소비 재전송 정책은 변경하지 않았다. 원격 CI·설치 파일 빌드·병합·후속 릴리스 배포도 이번 기능 작업에서는 수행하지 않았다.

## 2026-11-09 · dev27 출하 후보 검사

연결 오류 수정과 버전 `0.1.0.dev27`을 반영한 최종 로컬 소스에서 자동화·IPC·bootstrap·복구·Qt·번역 관련 9개 테스트 파일은 **277 passed / 107.52초**, 버전·배포 요청·업데이트 관련 3개 파일은 **81 passed / 9.42초**였다. 두 실행 모두 생략 0개이며, Qt 검사는 `QT_QPA_PLATFORM=offscreen`, `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu` 조건이다. JavaScript 문법·Python 컴파일·diff 형식도 확인했다. 상세 결과는 Git에서 제외한 `artifacts/release-dev27/automation-final.xml`, `version-release-tests.xml`에 보관한다.

로컬 검사는 변경 영향이 있는 연결·소비 보호와 버전/업데이트 소비자까지 선택했다. 전체 pytest와 패키징·설치 파일·오프라인 renderer 검증은 필수 원격 Windows CI와 병합 커밋의 별도 배포 후보에서 수행하며 이 로컬 기록으로 통과를 대신하지 않는다. 한국어·영어 릴리스 노트와 설치 문서를 갱신했다. 실제 게임·사용 중인 설치 변경, 상자·합성·포인트 소비, 제보 PC 원인 확정은 수행하지 않았다.

## 2026-11-09 · 연결 오류 분류와 사용자·개발 조치 구분

같은 브랜치의 첫 응답 지연 수정에 이어, 재실행 후에도 반복될 수 있는 오류를 발생 단계별로 나눴다. 저장 경로·폴더 생성·기록 읽기/쓰기·모듈 검사·기존 세션 호환성/종료·응답 형식/대상·재연결/중지 확인을 구분한다. 미분류 오류에는 원인을 단정하지 않는다. [사용자 조치와 개발 항목](auto-chest.md#사용자-조치와-개발에서-해결할-항목)에 코드·안내·완료/남은 작업을 기록했다.

- 실제 Windows 임시 경로에 ACL을 가진 폴더를 생성하고, 이미 있는 경로와 없는 상위 경로의 실패가 재실행 안내로 합쳐지지 않는지 확인했다. 권한 거부·공간 부족·파일 읽기 실패는 합성 오류로 분리 검사했고, 기존 기록·ledger 보존을 확인했다. 실제 사용자 프로필 권한이나 설치 파일은 변경하지 않았다.
- 합성 Mono 목록의 순환·읽기 실패·초기화 상태 읽기 실패를 모듈 실제 잔류와 구분했다. 가짜 bootstrap으로 최초 연결 성공·응답 지연·관리 초기화 실패·실행 결과 미확인을 검사하고, 다시 연결해도 모듈 로드 시도는 한 번이며 소비 요청이 없음을 확인했다.
- snapshot의 프로토콜·프로세스·연결 ID 불일치를 시간 만료와 구분했다. 재연결 중 상태 갱신/상자 중지 응답 유실에는 명령을 재전송하지 않는다. 상자·합성 Qt 화면의 원인별 문구·오류 코드·시작 차단과 한 번의 완전 종료가 필요한 오류/개발 확인 오류의 구분을 검사했다.
- `QT_QPA_PLATFORM=offscreen`, `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`에서 `pytest -q tests/test_merge_install.py tests/test_merge_connection.py tests/test_merge_bridge.py tests/test_merge_bootstrap.py tests/test_auto_chest.py tests/test_auto_merge.py tests/test_auto_merge_desktop.py tests/test_connection_recovery.py tests/test_localization.py`는 **272 passed / 102.12초**, 생략 0개였다. C# 모의 게임·Windows bootstrap fixture를 포함하며 실제 게임 모듈 로드는 없다. Qt SharedImageManager 진단은 있었지만 테스트 실패는 없었다.
- 마지막 상자 결과 미확인 안내·오류 코드와 도우미 안내 회귀를 추가한 뒤 `pytest -q tests/test_auto_chest.py tests/test_localization.py`는 **50 passed / 10.94초**였다. 이어 초기화 결과 기록의 읽기/파싱 실패가 재실행 요구로 바뀌지 않도록 보완하고 `pytest -q tests/test_merge_install.py -k 'reconnect or response or attachment or initial_attach'`로 **31 passed, 43 deselected / 3.46초**를 확인했다. 선택 제외는 미실행 검사이며 통과 수에 포함하지 않는다. 세 검사 집합은 겹치므로 합산하지 않는다.
- 최종 Python `compileall`, JavaScript `node --check`, `git diff --check`를 확인했다. 로컬 상세 결과는 `artifacts/chest-error-classification-final.xml`, `artifacts/chest-error-messages-final.xml`, `artifacts/chest-error-records-final.xml`에 보관한다.

공유 IPC의 실패 분류까지 변경돼 연결 설치뿐 아니라 상자/합성 소비 보호·복구·Qt 소비자까지 검사 범위를 넓혔다. 무관한 채팅·배포 전체 suite와 원격 CI는 실행하지 않았다. C# 제품 소스·호환성 계약·권한 상승·게임 파일·실행 중 설치·ledger 삭제·소비 명령 재전송은 변경하지 않았다. 최초 렌더 의존 제거, 링크 경로 지원, 초기화 예외의 상세 진단, 실제 제보 PC 인수와 설치 파일 빌드/배포는 남아 있다.

## 2026-11-09 · 첫 응답 지연과 재연결 오류 안내

비교 기준은 `bf69d2708b86d2f7ead92f5c5c611bc266ed1b75`(dev26)이며, 수정 전 기본 checkout은 추적·비추적 변경 없이 깨끗했다. 게임과 앱을 재실행해도 연결 안내가 반복된다는 제보를 바탕으로 기존 연결의 첫 snapshot 지연 경로를 조사했다. 제보 PC의 정확한 오류·버전·로그는 확보되지 않았으며 실제 원인을 확정한 기록이 아니다.

- 기준 커밋의 `connect` 함수를 격리된 테스트 프로세스에서 실행해 지연 응답·기존 상자 실행·시간 초과 구분 회귀 3개가 모두 `bridge_session_unavailable` 때문에 실패하는 것을 확인했다. 실제 게임 대신 가짜 프로세스/파일 채널과 제어된 시계를 사용했다.
- 후속 소스는 기존 모듈의 응답만 최대 5초 확인하고, 초기화 성공 뒤 응답 지연과 초기화 결과 미확인을 구분한다. 종료 상태·소스 변경·대상 변경 거부, 기존 실행의 중지, 기록 보존과 모듈 재설치 금지를 검사했다. 상자와 합성 Qt 화면에서 원인별 안내·오류 코드·시작 차단 및 응답 지연 안내의 영어 전환을 확인했다.
- `QT_QPA_PLATFORM=offscreen`, `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`로 `pytest -q tests/test_merge_install.py tests/test_merge_connection.py tests/test_merge_bridge.py tests/test_auto_chest.py tests/test_auto_merge.py tests/test_auto_merge_desktop.py tests/test_connection_recovery.py tests/test_localization.py`를 실행해 **213 passed / 87.76초**, 생략 0개였다. Qt SharedImageManager 진단은 있었으나 검사 실패는 없었다.
- 위 실행 중 초기화 성공 기록이 없는 연결의 시간 초과 분류를 추가 보완했다. 변경된 설치 경로 전체인 `tests/test_merge_install.py`를 최종 소스로 다시 실행해 **45 passed / 23.82초**, 생략 0개였다. 두 실행은 겹치므로 합산하지 않는다. C# 모의 게임·상자 fixture는 이 설치 검사에 포함되며 실제 소비가 아니다.
- Python `compileall`, `node --check src/bongo_chat/ui/app.js`, `git diff --check`를 통과했다. 로컬 원본 결과는 Git에서 제외한 `artifacts/chest-connection-response-tests.xml`, `artifacts/chest-connection-install-final.xml`에 있다.

변경 범위는 연결 시 관측 대기·오류 분류와 두 자동화 화면의 안내다. 영향을 받는 설치·IPC·복구·상자/합성 실행·Qt UI·번역을 검사했고, 무관한 채팅/배포 전체 suite와 원격 CI는 실행하지 않았다. C# 제품 소스·호환성 계약·소비 요청 규칙은 변경하지 않았다. 실행 중 게임/설치 변경·게임 재시작·실제 개봉/합성/포인트 소비·제보 PC 재현·설치 파일 빌드/배포는 수행하지 않았다. 운영 설명은 [상자 연결 오류 복구](auto-chest.md#2026-11-09-첫-응답-지연과-재연결-안내)를 따른다.

## 2026-11-05 · dev26 상자·합성 기능 호환성

상자·합성·인벤토리 기능 계약으로 검사하고 중복 전체 DLL 해시 제한을 제거했다. 현재 build 26431657의 읽기 전용 정적 지문과 실제 설치 메타데이터 대상 컴파일·참조 해석을 확인했다. 독립 합성 어셈블리에서 무관한 변경 허용, 보호·콜백·반복자·초기화·예외 처리 변경 차단을 검사하며 모의 게임/IPC의 기존 소비 보호도 유지한다. [상세 범위](automation-feature-compatibility.md)를 참고한다. 실제 게임 모듈 로드·파일 변경·재시작·상자/합성/포인트 소비는 수행하지 않았다.

## 2026-11-05 dev25 검수·배포 준비

사용자가 연결 복구·끊김 예방 수정의 검수 후 병합·배포를 승인했다. 소비 전 실패와 응답 유실 구분, 같은 실행의 heartbeat 소유권, 중지/게임/계정/보호 설정 변경, 결과 미확인 보호를 자체 검수했다. 버전을 `0.1.0.dev25`로 올리고 한국어·영어 설치 안내와 업데이트 후 사용자가 게임을 한 번 직접 재실행해야 한다는 설명을 추가했다.

기능 구현의 전체 회귀는 아래 **963 passed, 5 skipped** 기록을 따른다. 버전·배포 문서 준비 후 실제 NSIS 3.13 경로를 지정한 상자·합성·파일 IPC·연결 복구·서명/배포 요청 집중 검사는 **169 passed / 81.72초**, 생략 0개였다. Windows CI·자동 리뷰·공개 릴리스 검증은 이 로컬 결과와 별도로 확인한다. 실제 소비 시험이나 실행 중 게임/설치 교체는 수행하지 않는다.

PR #52의 최초 Code Review가 선택 후 보호 설정 변경으로 실행이 종료될 때 선택 재료와 실행 권한이 남는 P2를 지적했다. 파일 IPC 회귀 검사에서 수정 전 해제 대기 실패를 재현했다. 최종 종료 시 미전송 큐를 취소하고, 진행 중인 소비 요청이 없으면 자체 선택·권한을 해제하도록 수정했다. 전송 전 명시적인 거부도 같은 정리를 수행하며 일시 복구 대기·미확인 결과는 유지한다. 두 실패 경로에서 소비 0회, 선택·권한 해제와 다음 명시적 시작을 확인했다. 최종 관련 Python/Qt 검사는 **104 passed / 32.24초**다. 최초 Security Review는 완료 상태지만 상세 결과는 GitHub 요약에 노출되지 않아 무결점 보안 판정으로 기록하지 않는다.

## 2026-11-05 연결 끊김 예방 후속 검증

사용자가 연결 끊김 자체를 줄이도록 추가 지시해 렌더링 의존·heartbeat 응답 대기·파일 공유 경합·불필요한 집계를 수정했다. 아래는 앞선 자동 복구 작업에 이어 수행한 **모의 실행과 정적 컴파일** 기록이다. 현재 설치의 Unity 메타데이터에서 `UnitySynchronizationContext.Post`, `Exec`, `ExecuteTasks` 경로를 읽기만 했으며 새 모듈을 실행 중 게임에 로드하지 않았다.

- **렌더링 분리:** 모의 Unity 메인 스레드에서 첫 렌더 콜백으로 컨텍스트를 확보하고 이후 렌더 호출 없이 작업 큐를 처리해 snapshot 세대 증가를 확인했다. 메인 루프를 200ms 멈춰도 대기 작업은 하나였으며 게임 처리 스레드가 바뀌지 않았다. 실제 최소화/백그라운드 게임의 실행 보장은 아니다.
- **독립 heartbeat:** 명령 RPC에 heartbeat가 들어가지 않으며 응답 없이도 세 번의 heartbeat와 신선한 관측이 유지됨을 검사했다. 1.7초 snapshot 조회 장애 중에도 동일 실행의 heartbeat가 지속됐다. C#은 다른 실행·오래된 신호·동일 순번의 재사용·중지 후 신호를 거부하고 신호 경과 시간을 lease에서 차감하는지 검사했다.
- **Windows 파일 공유:** 기존 독자/교체 조합과 삭제 공유만 추가한 독자/기존 교체 조합은 파일을 열어 둔 조건에서 모두 첫 교체가 WinError 5로 실패했다. 삭제 공유 독자와 `ReplaceFileW` 조합은 **100회 연속 교체**를 통과했다. 기존 독자는 최초 내용을 유지하고 새 독자는 매번 최신 세대를 읽었다. Python 검사와 C# 실제 Windows 파일 API fixture에서 각각 확인했다. 소비 명령/ledger를 같은 방식으로 바꾸지는 않았다.
- **불필요한 조회 제거:** 상자가 실행 중일 때 합성 가능 수량은 null로 발행하고 중복 아이템 전체 조회 호출 수가 늘지 않음을 모의 게임에서 확인했다. 원본 소비 전 검사는 유지한다.
- 최종 C# fixture는 기본 **43개**, interactive **651개**, 상자 **43개** 확인을 통과했다. 실제 지원 게임 메타데이터 참조 컴파일과 stripped runtime 멤버 검사도 통과했다. 컴파일러의 기존 `ReadOnlySpan`/`Queue` 메타데이터 경고는 남았으며 실행 중 설치에는 적용하지 않았다.
- 관련 파일 IPC Python 검사는 **20 passed / 21.83초**였다. 최종 전체 회귀는 `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu` 조건에서 **963 passed, 5 skipped / 213.85초**였다. 생략된 5개는 `BONGO_TEST_NSIS_PATH` 미설정으로 인한 실제 NSIS 컴파일러 통합 검사다. Qt SharedImageManager 진단은 남았지만 테스트 실패는 없었으며 제품 GPU 설정은 변경하지 않았다. 두 검사 집합은 겹치므로 합산하지 않는다. JavaScript 문법과 `git diff --check`도 통과했다.

로컬 근거는 `artifacts/` 아래의 `prevention-focused.xml`, `prevention-full.xml`, `prevention-full.log`, `prevention-fixture.log`, `prevention-build.log`, `connection-prevention-sharing.json`이다. 실행 중 게임·설치본·실제 세션 ledger는 보존했다. 개봉·아이템/포인트 소비·게임 재시작·실제 최소화·장시간 사용·설치본 배포는 수행하지 않았다. 최초 렌더 콜백 전 연결, 게임 메인 루프 전체 정지·PC 절전·게임 종료까지 무중단으로 보장하지 않는다.

## 2026-11-05 상자·합성 연결 자동 복구

수정 전 실행 중인 dev24를 명령 전송 없이 약 20초 읽었다. 80개 표본에서 79개의 서로 다른 snapshot 갱신을 확인했으며 데이터 경과 시간은 5~267ms였다. 합성 준비 상태는 계속 ready=true였지만 상자는 game_unavailable, armed=false, pending=false, unknown=false로 남아 있었다. 설치된 소스·계약·해당 게임 수명의 모듈 해시는 서로 일치했다. 최초 중지 예외의 상세 기록이 없어 그 원인이 인벤토리 갱신이었다고 확정하지는 않는다.

사용자 지시에 따라 인벤토리 준비와 연결 생존 상태를 분리했다. 같은 앱·게임 수명의 기존 상자 실행은 조회/lease 장애 동안 새 요청을 보류하고 정확한 실행 ID의 heartbeat 복구로 이어간다. 합성은 작업 ID·상한·선택을 유지하고, 실제 응답이 유실된 경우 파일 IPC에서 원래 결과를 확인한다. 명시적인 미실행 응답 또는 전송 전 실패만 재시도한다. 사용자 중지·대상/보호 옵션 변경·결과 미확인과 결과 대기 30초 제한은 유지한다.

- 실제 파일 IPC 모의 서버에서 인벤토리 갱신 중 heartbeat, 1.5초 이상 상태 읽기 장애 후 복구, 장애 중 사용자 중지, 시작 응답 유실 후 실행 ID 확인, 합성 응답 파일 유실 후 원래 결과 확인, 확실히 미전송된 선택 재시도와 중지 취소를 검사했다.
- C# 모의 게임은 기본 연결 34개, interactive 642개, 상자 39개 검사를 통과했다. 다른 실행의 heartbeat 거부, lease 만료 중 소비 0, 인벤토리 갱신 중 heartbeat/중지, 통신 ID와 작업 ID 분리, 미확인 결과 보호를 포함한다. 모두 합성 자료다.
- 현재 설치의 검증된 게임 메타데이터를 참조한 모듈 컴파일과 stripped runtime 참조 검사를 통과했다. 생성물은 저장소의 artifacts 아래에만 두었으며 게임에 로드하지 않았다.
- 실제 Qt renderer에서 복구 대기 문구·영문 전환·중지 버튼을 검사했다. 소프트웨어 렌더링 조건의 회귀 결과는 아래 최종 실행 기록을 따른다.

전체 회귀는 **957 passed, 5 skipped / 200.31초**였다. 생략된 5개는 `BONGO_TEST_NSIS_PATH`가 설정되지 않은 NSIS 컴파일러 통합 검사다. 이후 잘못된 결과 형식 방어, 전송 직전 실행 ID 재검사, 앱 종료 시 자체 선택 해제, 확실히 미전송된 합성의 중지 처리를 보완하고 최종 관련 Python/Qt 검사 **140 passed / 45.07초**를 확인했다. 두 검사 집합은 겹치므로 합산하지 않는다. Qt의 SharedImageManager GPU 진단 메시지가 출력됐지만 검사 실패는 없었고 제품 GPU 설정은 바꾸지 않았다. 최종 JavaScript 문법과 `git diff --check`도 통과했다. 로컬 결과는 `artifacts/connection-recovery-full.xml`, `artifacts/connection-recovery-final-focused.xml`에 보관한다.

실행 중 게임·설치 앱·실제 세션 ledger는 변경하지 않았다. 실제 개봉·포인트/아이템 소비·게임 재시작·새 설치본 배포·장시간 실제 게임 인수는 수행하지 않았다. 새 모듈은 이후 설치본 적용과 사용자의 게임 재실행이 필요하다.

## 2026-11-04 상대에게 붙이는 로컬 별명

합성 SteamID와 임시 SQLite DB를 사용해 동명이인 구분, 같은 상대의 게임 이름 변경, 로비 이동, 앱 재실행, 로그인 계정 전환을 검사했다. 별명을 지우면 기존 발언·입퇴장 안내에서 각각의 원래 이름이 복원된다. 별명을 붙인 상대를 차단해도 기존 차단 필터가 적용된다.

오프라인 Qt 화면에서 참여자 메뉴의 별명 저장·취소·해제, 반응 이름표, 길이 오류 후 수정, 계정 전환 시 편집 취소를 확인했다. 별명 테스트 12개와 한·영 문구 검사 1개가 통과했다. 실제 게임 로비에서의 확인과 설치본 배포는 이번 검증 범위 밖이다.

Windows에서 NSIS 검사를 포함해 최종 전체 테스트 940개가 모두 통과했다(247.15초). 앞선 실행에서는 모의 아이템 합성 UI의 완료 대기가 한 차례 시간 초과됐고, 단독 재실행과 최종 전체 실행에서 모두 통과했다.

dev24 배포 검수에서는 별명 편집 중 실제로 대기하는 자동 업데이트와 화면의 재시작 카운트다운을 일치시켰다. 편집을 마친 뒤 새 카운트다운이 끝나야 재시작하는 Qt 회귀 검사를 추가했다. 버전 변경 후 별명·언어·배포 요청 집중 검사 32개가 통과했다.

## 2026-11-04 dev23 배포 준비

사용자가 자동 시작·연결 복구 수정의 배포를 승인해 버전을 0.1.0.dev23으로 올리고 한·영 설치·업데이트·게임 직접 재실행 안내를 추가했다. 시작 연결 스레드 생성 등 동기 예외도 Qt poll로 누출되지 않게 한 번 실패로 처리하고 자동 재시도하지 않는 검사를 추가했다. 아래 922개 전체 회귀는 이 예외 처리 추가 전 결과이며 이후 상자·공유 IPC·연결·번역·서명/배포 집중 검증은 **98 passed, 5 skipped / 37.88초**이며 최종 CI 결과와 별도로 구분한다. 실행 중 게임·기존 설치·ledger는 보존하며 실제 소비 시험은 하지 않는다.


## 2026-11-04 공개 dev22 이후: 앱 실행 시 상자 시작·공유 연결 오류 복구

사용자가 앱 실행 시 상자 자동 개봉을 함께 시작하는 설정과, 아이템 합성에도 있던 “연결 후 시간이 지나면 끊김”을 보고했다. `start_on_launch` 선택은 기존 상자 설정과 한 SQLite 값으로 저장한다. 기본 OFF, 다음 앱 실행부터 한 번만 자동 연결·시작하며 중지·오류·수동 재연결·동시 합성 이후 재시도/자동 재개하지 않는다. 기존 도우미의 현재 게임 전환 확인·미확인 결과·오프라인/읽기 전용 제한을 유지했다. 실제 Qt에서 저장, 다음 실행 재구성, 기존 도우미 확인 대기와 중지, 영어 UI, 도우미 없는 모의 IPC의 단일 시작·heartbeat·중지 후 재연결을 확인했다.

실제 현재 연결을 명령 없이 20초 읽기만 했다. 99개 snapshot이 약 10~265ms 이내의 신선한 상태로 갱신됐지만 모두 ready=false, reason=bridge_observation_failed였다. 1회 읽기 PermissionError는 별도로 기록했다. 모듈 종료나 snapshot 만료와 구분한다. 모의 게임에서 FetchingItems=true 상태를 잠깐 거쳐 정상으로 복귀해도 오류가 남는 현상을 수정 전 check_2 실패로 재현했다. 정상 RequireGame 검사 뒤 일시 조회 오류만 해제하며 일반 명령 오류·미확인 결과는 유지한다. 연결 조회가 정상으로 돌아와도 중지된 상자를 자동 재개하지 않는 검사도 추가했다. 실제 오류를 처음 발생시킨 정확한 이벤트나 다른 종류의 끊김까지 확정한 것은 아니다.

최종 전체 Python 회귀는 **922 passed, 5 skipped / 205.13초**다. 집중 상자·공유 IPC·합성·번역은 **120 passed / 21.44초**, 초기 기존 Qt 관련 67개와 후속 80개 검사도 통과했다(집합 중복, 합산하지 않음). Qt GPU context/shared-image 진단은 첫 실행과 --disable-gpu 별도 실행 모두에서 발생했으며 로그를 유지했다. 제품 GPU 설정은 변경하지 않았고 실제 GPU 화면 인수로 확대하지 않는다. 마지막 C# fixture는 기존 32개·interactive 633개·상자 30개 확인을 통과했다. 실제 설치 게임의 전체 파일 프로필 검증·메타데이터 참조 컴파일·stripped runtime 멤버 확인도 별도 폴더에서 통과했다.

로컬 근거는 artifacts/chest-launch-*.log, artifacts/chest-launch-live-connection-observation.json, artifacts/chest-launch-metadata-only/verification.json이다. 기존 세션·ledger·게임/설치 파일은 보존했다. 실제 개봉·포인트 소비·추가 합성·새 모듈 실제 로드·게임 재시작은 수행하지 않았다. 이 변경은 후속 개발 브랜치의 미배포 소스이며, 공개 dev22와 현재 실행 중인 연결 모듈에는 아직 반영되지 않았다. 새 모듈을 배포한 뒤 실제 장시간 사용 인수는 별도다.


## 2026-11-04 dev22 자체 검수·배포 준비

사용자가 검수 후 문제 없으면 병합·배포하도록 승인했다. 자체 검수에서 게임 프레임 정지 후 도착한 heartbeat가 만료된 lease를 연장할 수 있던 경계를 수정했다. `Heartbeat`와 `Tick` 모두 만료 시 실행을 해제하며 새 시작만 다시 허가한다. 또한 시작 준비 중 단축키 조회 실패가 발생해도 armed 상태가 남지 않도록 허가를 마지막에 적용하고, C#에서 숫자 문자열·누락 옵션을 거부한다. Python은 매우 큰 정수의 대기 시간 입력도 예외 누출 없이 거부한다.

수정 후 전체 회귀는 **906 passed, 5 skipped / 199.38초**, C#은 기존 test 25개·interactive 626개·상자 30개 확인을 통과했다. 지연 heartbeat·준비 실패·잘못된 숫자 형식에는 모의 소비가 없음을 확인했다. 현재 설치 메타데이터 참조 컴파일과 stripped 멤버 검사도 통과했다. 한·영 dev22 설치·자동 개봉 안내를 작성하고 현재 다운로드 안내를 dev22로 갱신했다. 이전 dev21의 실제 게임 연결·892개 CI 결과를 dev22 검증으로 전용하지 않았다.

PR #49의 최초 Code Review가 기존 도우미 전환 체크가 재연결 후에도 남는 P2를 지적했다. 공유 연결의 단조 증가 revision을 renderer에 전달하고 연결 시도마다 전환 체크를 해제했다. 자동 합성 패널에서 재연결하고 중간 connecting 화면을 관측하지 못한 경우에도 다시 확인해야 한다. 실제 Qt/모의 IPC로 시작·중지 후 새 게임 상태·공유 연결 재연결을 검사했으며 상자/연결/합성 UI/번역 집중 **46 passed / 25.98초**다. 게임·계정 식별자를 renderer에 추가하지 않았다.

Windows CI의 이 회귀 시험은 테스트 스레드의 직접 publish와 모의 서버 백그라운드 publish가 같은 임시 파일에 동시 쓰기를 하여 WinError 32로 한 번 실패했다(다른 911개 통과). 테스트의 직접 publish를 제거하고 백그라운드 단일 작성자가 새 상태를 발행할 때까지 조회로 대기하도록 수정했다. 상자/IPC/연결 집중 **33 passed / 17.22초**이며 Playwright에서도 재연결 뒤 전환 체크 해제·시작 비활성, 두 화면 폭의 가로 넘침/콘솔 오류 0을 확인했다. 제품의 IPC 요청 재시도나 파일 접근 제한을 완화한 변경이 아니다.

실제 개봉·포인트 소비·추가 합성·게임 재시작·게임 파일 변경은 수행하지 않았다. GitHub PR 검사·자동 리뷰·후보 빌드·서명/게시 결과는 해당 PR과 릴리스 실행에서 별도로 확인한다. 아래 로컬 구현 단계 기록과 공개 게시 결과를 구분한다.

## 2026-11-04 상자 자동 개봉 통합 (로컬 dev22)

사용자가 Auto Chest 전체 기능 통합을 승인했다. 앱의 상자 패널·기기별 설정·기존 도우미 전환 확인·명시적 시작/중지·단축키·요청별 내 상자 결과·원격 요청 집계와 자동 합성/업데이트 재시작 보호를 구현했다. [사용법·구현·호환성 경계](auto-chest.md)를 따른다. 원본 저장소의 미커밋 변경과 기존 게임 파일·설정·소비 ledger는 보존했다.

정적 검사는 현재 설치 파일과 기록된 원본 백업의 모든 메서드 선언/IL 비교(기존 Auto Chest의 두 hook만 차이), 이전 검토본 대비 합성 관련 세 타입 전체 IL 동일, 현재 상자·exchanger·원격 요청 경로 분석을 포함한다. 현재 설치와 원본 백업 메타데이터 각각을 참조해 자체 모듈 컴파일을 통과했고, 현재 런타임의 stripped 멤버 참조 검사도 통과했다. 실제 게임에 새 모듈을 로드하거나 상자를 열지 않았다.

C# 모의 게임은 기존 test 모드 25개, interactive 모드 626개, 새 상자 모드 25개 확인을 각각 통과했다. 새 상자 모드는 지연·단일 요청·중복 콜백·실패·새 ready 구간·중지 중 결과·단축키·lease 만료·숨김·원격 요청·기존 도우미 전환/재활성화·미확인 시간 초과를 검사했다. 이 확인 수를 Python 테스트 수와 합산하지 않는다.

실제 Qt/QWebChannel 패널과 모의 파일 IPC에서 설정 저장→연결→전환 확인→시작→패널 닫기→사이드바 중지·영어 전환·합성 시작/업데이트 차단을 확인했다. 추가 검사 도중 한 번 중지 상태 확인이 시간 초과됐으며 원인은 확정하지 않았다. 별도로 중지 acknowledgement 유실 뒤 신선한 stopped snapshot으로 복구하는 경로와 알려진 시작 거부 후 자동 재시도 없이 다시 시작할 수 있는 경로를 보강·회귀 검사했다. 오류 뒤 heartbeat를 보내거나 소비 요청을 다시 보내지 않는다. Qt offscreen에서는 GPU/공유 이미지 진단이 발생했으므로 Qt 캡처를 시각적 근거로 사용하지 않았다.

Browser 플러그인이 없어 Playwright/Chrome headless에서 1240×840·400×650으로 실제 UI 자산과 합성 응답을 렌더링했다. 페이지 제목·본문·설정 저장·전환 확인·시작·중지·스크롤 가능한 패널을 확인했고, 두 폭에서 가로 넘침과 페이지/콘솔 오류는 0이었다. 화면을 직접 검토해 두 자동화 메뉴 간 간격을 보완했다. 브라우저의 연결/실행 표시는 합성 자료이며 실제 Qt/IPC 검사와 구분한다.

최종 전체 Python 회귀는 **905 passed, 5 skipped / 200.87초**다. 오프스크린 Qt에 `--disable-gpu`를 적용했으나 공유 이미지의 네이티브 진단은 남았고, 페이지 JavaScript 오류와 구분했다. 새 상자 집중 17개도 통과했다. 비동기 시작 시험이 앱의 낙관적 `armed` 표시 대신 모의 서버의 실제 처리 완료를 기다리도록 대기 조건을 수정한 뒤 전체를 재검사했다.

`dist/auto-chest-dev22-final/BongoCatChat/`의 미서명 로컬 빌드, 배포 감사(차단 항목 0·의존성 누락/불일치 0), 패키징 앱의 오프라인 실행(renderer=true·console_errors=[]·Steam 미연결·exit 0)을 통과했다. 번들 UI 자산·자체 bridge 소스/계약·개인정보 안내가 checkout과 일치함을 검사했다. 미확인 결과에는 게임과 앱을 모두 다시 실행하도록 안내한다. 작업 마지막 설치 게임 파일 13개의 해시는 시작 시의 읽기 전용 기준과 같았다.

실제 포인트 소비·개봉·보상·상대 화면·실제 기존 도우미 전환·네이티브 단축키·순정/다른 PC·장시간 실행 인수는 미수행이다. 게임 실행/종료·재시작·설치 파일 수정·로비 이동·메시지 송신·공개 릴리스도 수행하지 않았다.

## 2026-10-30 앱 내 자동 합성 연결과 추가 소비 없는 확인

사용자가 실제 앱 UI에서 사용할 수 있도록 마무리를 요청했고 실제 아이템을 소비하는 추가 시험은 금지했다. 사이드바 패널의 **게임에 연결** 버튼으로 검증된 모듈을 연결하고 그룹·수량·최대값을 조회하도록 완성했다. 연결 시 최초 허용량은 0회이며 **자동 합성 시작**을 눌러야 이번 실행의 상한을 허용한다. 앱 재실행·재연결로 자동 시작하거나 미확인 결과를 재시도하지 않는다. 명시적 연결은 백그라운드에서 수행하고 실패 이유를 한국어·영어로 안내한다.

실제 Qt/QWebChannel 패널에서 게임 연결, 캐릭터·모자·봉고 181회와 이모티콘·UI 테마 193회 조회, 각각 최대값 입력, 그룹 변경, 같은 세션 재연결을 확인했다. 조회 도구는 `snapshot`·`group`만 허용하며 소비 관련 요청을 거부한다. 새 모듈의 소비·허용량·선택·대기는 모두 0, 이전 시험 ledger는 2였다. 마지막 재검사에서도 게임 파일 12개가 그대로이며 실행 중인 게임 수명을 유지했다. 모듈/실행 파일의 해시와 최종 UI 파일이 일치했다.

Python/Qt 집중 96개·신규 연결 검사 3개, 기존 기능/연결/UI 회귀 143개, 마지막 화면 정리 후 관련 24개가 통과했다(집합 간 중복이 있으므로 합산하지 않음). C# 가짜 게임은 기존 시험 모드 25개, interactive 모드 626개 확인을 통과했다. 소비 3회는 모의 자료에만 수행했으며 실제 게임에 요청하지 않았다. 별도 Mono 프로세스 로딩, 로컬 실행 파일 빌드, 배포 파일 검사(차단 항목 0), 패키징된 앱의 offline renderer/JS 오류 0도 확인했다.

Browser 플러그인 부재로 Playwright/Chrome을 사용해 1240×840·400×500, 연결 상태·두 그룹·최대값·상한 초기화·고정 중지·한영·테마·초안 보존을 확인했다. 페이지 오류와 가로 넘침이 없었고 화면을 직접 검토했다. 브라우저 수량은 모의 자료다. Qt offscreen 캡처 중 일부는 GPU/렌더링 지연으로 빈 화면 또는 이전 프레임을 반환해 시각적 증거에서 제외했다.

로컬 개발 실행 파일을 열었지만 Windows 입력 도구는 사용자 입력을 감지해 클릭을 보류했다. 이를 패키징 앱의 실제 게임 버튼·소비까지 확인한 것으로 확대하지 않는다. 공개 설치본 변경·새 릴리스 게시·순정/다른 PC 인수는 수행하지 않았다. 현재 지원 빌드와 사용법은 [자동 합성 구현 기록](item-auto-merge.md)을 따른다.

## 2026-10-29 승인 후 내부 합성 모듈 개발·실제 호출

사용자가 내부 연결 모듈 개발·설치를 허용했다. 원본 중복 선택으로 재료 10개를 선택하고 합성 1회를 요청하는 흐름을 두 그룹에서 각각 1회 검증했다. 이모티콘·UI 테마 요청 완료 확인 후 캐릭터·모자·봉고 요청을 보냈다. 해당 원본 교환 콜백의 성공과 교환 종료로 **2회 요청·2회 성공**을 확인했고 요청당 1회·전체 최대 2회 제한을 지켰다. 수동 합성 화면은 닫힌 상태였다. 최종 선택 재료·대기 교환은 0개이며 처리기를 해제했다.

최초 가능 횟수는 캐릭터·모자·봉고 180회, 이모티콘·UI 테마 193회였다. 즐겨찾기 포함은 꺼짐·이벤트 제외는 켜짐이었다. 각 그룹 시험 후 관측은 각각 180회·192회이며 새 재고에서 품질별로 재산출한 값이다. 개별 재고·보상 종류·팝업을 독립 대조한 것으로 확대하지 않는다. 로드한 관리 모듈은 게임 종료까지 메모리에 남을 수 있다. 게임 설치 파일·기존 Auto Chest·로비·게임 실행 수명은 변경하지 않았다.

집중 Python/Qt 83개, 별도 C# 가짜 게임 25개 확인, 기존 번역·Qt·업데이트·알림·반응·프로필·스크롤 회귀 145개 검사가 통과했다. 후속 작업자·UI·번역 변경에 해당하는 29개 검사도 재통과했다(앞선 수와 합산하지 않음). 집중 검사는 파일 IPC 작업자에서 단일 합성 두 번 후 시험 예산으로 중단하는 경로와 native bootstrap 8개 정상·실패 경로를 포함한다. 같은 Mono 런타임의 별도 프로세스에서도 모듈 로딩·Install이 통과했다. Qt offscreen GPU 진단은 페이지 JavaScript 오류와 구분한다.

Playwright/Chrome의 1240×840·400×500 화면에서 앱 그룹 선택·상한 초기화·최대값·중지·한영 전환·초안 보존을 확인했다. 스크린샷 검사에서 가로 넘침이 없고 페이지 콘솔 오류는 0건이었다. 실제 재고와 구분되는 합성 자료를 사용했다. 종료 후 읽기 전용 확인에서 게임 관련 12개 파일 해시가 모두 같고 게임이 실행 중이었으며, 종료 snapshot generation 540·ledger 2·완료 2·선택 0·대기 0이 유지됐다.

실제 호출 DLL과 이후 기대 그룹·옵션 검사·파일 공유 충돌 보강 소스의 검증 수준은 [구현 기록](item-auto-merge.md)에 구분한다. 최종 앱 UI → 실제 게임 전체 인수, 순정·다른 PC·장시간·최소화·업데이트·독립 재고 대조·설치본 배포는 남아 있다. 아래 정적 조사·부분 구현 절은 이번 실연동 전의 기록이다.

## 2026-10-29 원본 합성 함수 호출 경로 조사

**후속 실제 게임 확인:** 사용자가 이 PC에서 게임을 실행한 뒤, 읽기 전용 메모리 조회로 닫힌 합성 화면의 관리자 인스턴스·보호 옵션·슬롯 상태를 확인했다. 즐겨찾기 포함 꺼짐, 이벤트 제외 켜짐, 선택 슬롯 0개, 합성 진행 없음이었다. 화면 자동 입력은 투명 창의 대상 판정 실패로 재시도 1회 후 중단했다. 실제 함수 호출·합성 요청은 0회다. 소비 시험 제한은 요청당 1회, 이번 확인 전체 최대 2회이며 제품 상한 변경과 구분한다. [조회 방법·한계](item-auto-merge-invocation.md#후속-실행-중인-게임의-읽기-전용-확인)를 참고한다. 아래 ‘프로세스 없음’은 앞선 정적 조사 시점의 기록이다.

게임 build `25936063`의 관련 4개 관리 어셈블리에서 788개 타입·4,343개 메서드 선언과 외부 연결 후보를 정적으로 조사했다. 기존 named pipe IPC는 탭 수 수신·버프 정보 송신, 명령행은 로비 입장용이며 합성 함수 호출 경로는 확인되지 않았다. 설치된 Mono API export도 다른 프로세스의 게임 인스턴스를 직접 호출하는 API가 아니다. 기존 Auto Chest는 `MainCat.Update()`에 연결된 별도 패치이며 현재 helper에 합성 명령은 없다.

로컬 원본 백업과 설치 DLL의 메서드 선언·IL 문자열을 비교한 차이는 Auto Chest 연결의 두 메서드였고, 조사한 합성·IPC 메서드 본문은 같았다. 씬 파일에서 합성 관리자가 `Steam / SteamApi`의 별도 컴포넌트이며 초기 active인 것을 확인했다. 실제 비표시 실행 성공을 검증한 것은 아니다. 조사 당시 게임 프로세스는 없었으며 게임 실행·IPC 요청·함수 호출·아이템 소비는 하지 않았다. 상세 근거·해시·한계는 [호출 조사](item-auto-merge-invocation.md)에 기록한다. 이번 조사는 정적 분석·문서 변경이며 아래의 과거 합성·Qt 검사 결과를 실제 게임 함수 호출 증거로 사용하지 않는다.

## 2026-10-29 아이템 자동 합성 부분 구현

이슈 #43의 사이드바·패널·실행 상태 제어를 합성 어댑터로 검사했다. 신규 경로·번역 61개, 기존 Qt·업데이트·스크롤·알림·반응·프로필 회귀 132개 검사가 통과했다. 별도 Playwright/Chrome에서 1240×840 및 400×500, 접힌 사이드바, 고정 중지 버튼, 한·영·라이트·다크 상태와 초안 보존을 검사했으며 브라우저 콘솔 오류는 없었다. Qt offscreen GPU 진단 경고는 [상세 기록](item-auto-merge.md)에 남겼다.

같은 날 후속 요청으로 현재 보유분 기준 가능 횟수·숫자 입력·**최대값으로 설정**을 추가했다. 버튼은 최신 관측을 읽어 입력값만 변경하며 자동 합성을 시작하지 않는다. 수량 미확인·0회·실행 중·미확인 결과일 때 비활성화한다. 집중 검사 명령을 다시 실행해 **72 passed**를 확인했다(앞선 61개를 포함하며 합산하지 않음). 로컬 Playwright/Chrome의 1240×840·400×500 화면에서 137회 입력, 23회로 수량 변경 후 재설정, 7회 직접 입력, 키보드 Enter, 추가 게임 입력 없음, 좁은 화면의 가로 넘침 없음을 확인했다. 브라우저 콘솔 오류는 0건이다. 실제 인벤토리 조회는 여전히 미구현이며 테스트 수량은 합성 자료다.

**실제 게임 연동은 미구현이고 기본 시작 경로는 차단되어 있다.** 게임은 사용자의 다른 노트북에서 실행 중이어서 이 작업 PC에서 화면·입력·실제 합성 결과를 검증하지 않았다. 테스트 자료를 실제 아이템 보존·보상 수령·설치본 인수로 확대하지 않는다. 소스 변경만 있으며 커밋·배포·실제 아이템 소비 시험은 하지 않았다.

합성 그룹 구분 후속 수정에서는 정적 코드의 `MatchesCurrentTab`·`IsCosmetic`·`ExchangeGroup`과 교환 레시피에 따라 캐릭터·모자·봉고 및 이모티콘·UI 테마 두 그룹을 명시했다. 현재 탭과 합성 그룹을 별도로 표시하고 그룹이 다른 가능 횟수를 거부하며, 그룹 변경 시 이전 입력 상한을 비운다. 집중 검사 **79 passed**와 Playwright/Chrome의 1240×840·400×500 화면 검사를 통과했다. 모자 탭의 cosmetics 23회에서 이모티콘의 emotes 5회로 바꿀 때 수량 혼용·자동 입력 전달·게임 입력이 없었으며 콘솔 오류는 0건이다. 앞선 61·72개 검사와 중복되며 실제 인벤토리 수량이 아니다.

## 2026-10-29 로비 제목 변경 반영 #40

최신 원격 main `70d1baf6fddf3b4b7ca6e7d68234ef5372571bf0`에서 분리한 `fix/lobby-title-sync` 작업 트리에서 수정했다. 제목을 조회하더라도 최초 session 이름만 화면에 반환하던 경로를 보완했다. 정상 제목 변경 시 현재 연결 구간만 갱신하고, 같은 연결의 빈 응답은 마지막 정상 제목을 유지한다. 저장 실패 중에는 신선한 현재 제목 표시와 저장 오류/송신 차단을 분리하며, 새로고침에서 현재 구간의 최신 제목을 저장한다. D-032와 [동작 안내](windows-app.md#로비-제목-변경)를 따른다.

- 수정 전 신규 서비스 검사 13개를 실행해 **12 failed, 1 passed**를 확인했다. 이전 제목 고정·최초 빈 제목·재열기 오류와 새 저장 경로의 부재를 검출한 결과이며 실제 게임 재현이 아니다.
- 수정 후 서비스·대화·입퇴장·차단 집중 검사 **150 passed / 4.40초**, 실제 Qt·QWebChannel 집중 검사 **3 passed / 5.31초**를 확인했다. 이후 읽기 전용·이전 방 저장 실패 경계를 추가하고 Qt 새로고침 검사를 실제 버튼 클릭으로 보완했다.
- 최종 전체 검사: **766 passed, 실패·생략 0개 / 152.77초**. 아래 환경과 명령으로 실행했으며 NSIS 통합 검사를 포함한다. 새 회귀 케이스는 `tests/test_room_titles.py`의 15개와 `tests/test_room_title_desktop.py`의 3개다. 집중 검사 수와 전체 검사 수는 합산하지 않는다.

```powershell
$env:PYTHONIOENCODING='utf-8'
$env:QT_QPA_PLATFORM='offscreen'
$env:QTWEBENGINE_CHROMIUM_FLAGS='--disable-gpu'
$env:BONGO_TEST_NSIS_PATH='<검증된 NSIS 3.13 경로>'
<Python 3.13.16 가상환경>/Scripts/python.exe -B -m pytest -q --tb=short --show-capture=no -p no:cacheprovider --junitxml=<작업 산출물>/full-pytest.xml
```

Qt offscreen의 `SharedImageManager::ProduceMemory` 네이티브 진단이 출력됐으며 전체 테스트 실패는 없었다. GPU 가속을 사용하는 실사용 환경을 검증한 것으로 확대하지 않는다. 제품의 렌더링·보안 설정은 변경하지 않았다.

Browser plugin not available. 기존 Playwright와 설치된 Edge를 사용해 `127.0.0.1` 임시 서버의 실제 제품 HTML/CSS/JS를 가상 브리지·실제 서비스·임시 SQLite에 연결했다. 1240×840 및 480×800, 밝음/어두움 네 조합에서 페이지 URL·제목·비어 있지 않은 화면·오류 오버레이 없음·제목 갱신·DB 저장·초안/검색/스크롤 보존·빈 응답 보존·재로드를 확인했다. 긴 한글/HTML 형태 제목은 일반 텍스트로 표시됐고 가로 넘침이 없었다. 최종 브라우저 콘솔 오류·경고는 모두 0건이며 정상 제목과 좁은 창 사이드바 캡처를 육안 확인했다.

첫 보조 브라우저 검사는 좁은 창에서 닫힌 `inert` 검색창을 직접 채우는 절차로 실패했다. 실제 검색 열기 버튼을 사용하도록 고쳤고, CSP에 차단되는 문자열 평가 대기를 CSS 전환 완료 확인으로 바꿔 네 조합을 다시 통과했다. 제품의 `inert`·CSP를 완화하지 않았다. 화면 캡처·보조 검사 스크립트·JUnit은 저장소 밖의 작업 산출물에 보관한다.

기존 작업 트리와 설치본은 보존했다. 실제 Steam 초기화·게임 실행·실사용 로비 송신·사용자 DB 접근·설치본 교체·공개 배포는 수행하지 않았다. 방장 변경 → Steam 조회값 변경 → 앱 표시의 실제 시간, QA 제보 설치본 버전·게임 빌드, 순정/다른 PC/장시간 인수는 남아 있다.

## 2026-10-28 입퇴장 안내와 채팅 차단 결합 검수

#37의 실제 병합 커밋 `e35456f672929fdd60ed22dca10b2649dff68578`을 차단 브랜치에 반영했다. 별도 `presence_events`·공유 순번·구버전 롤백 호환성을 유지하면서 입퇴장 감지·기존 안내 조회에도 계정별 앱 차단을 적용했다. 차단 시 이름 확인을 기다리던 후보를 버리고, 차단 중 관찰한 지연 표본이 해제 뒤 안내로 저장되지 않도록 원래 관찰 시각을 검사한다. 현재 구성원에서 빠진 퇴장 대상도 계정 차단 목록으로 판단한다.

- `tests/test_blocking.py tests/test_presence.py tests/test_presence_desktop.py tests/test_presence_rollback.py -q --tb=short --show-capture=no`: **57 passed / 6.13초**. 차단/해제·목록 읽기 실패·기준 표본 재설정·지연 입장·보관 로비의 퇴장 안내·실제 Qt 화면·구버전 복귀를 확인했다.
- `QT_QPA_PLATFORM=offscreen`, `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`, `BONGO_TEST_NSIS_PATH=<dist/tooling/nsis-3.13 절대 경로>`에서 `.venv/Scripts/python.exe -m pytest -q --tb=short --show-capture=no --junitxml=<작업 산출물>/combined-pytest.xml`: **747 passed / 147.27초, 실패·skip 0개**. Qt SharedImageManager 진단은 남았다.
- 결합 후 개인정보 안내 문구를 맞춘 뒤 `tests/test_distribution.py tests/test_localization.py -q --tb=short --show-capture=no`: **31 passed / 2.69초**.
- 최종 경계 검토에서 차단 중 관찰한 입장 표본이 늦게 도착하고 이름도 해제 후 확인되는 경우 안내가 재생되는 실패를 먼저 재현했다(`test_delayed_membership_observed_while_blocked_does_not_replay[True]`). 입장 후보의 최초 관찰 시각을 이벤트까지 보존하도록 보완했다. 이후 `tests/test_blocking.py tests/test_presence.py tests/test_presence_desktop.py tests/test_presence_rollback.py tests/test_core.py tests/test_worker.py tests/test_notifications.py tests/test_scroll_service.py -q --tb=short --show-capture=no`: **228 passed / 10.13초**. 위 전체 747개 검사 이후의 수정이며 최종 전체 검사는 원격 CI와 구분해 확인한다.
- 합성 Playwright/Edge의 한 줄 목록·메뉴 검사를 재실행해 1240×840 / 400×500, 한영·밝음/어두움·차단·키보드·포커스·연결 변경을 확인했다. `tests/browser_profile_check.py`도 1240×840 / 960×540 / 400×500, 9개 캡처에서 통과했고 두 검사 모두 콘솔 오류·경고 0건이다. Steam 프로토콜은 mock이고 게임은 연결하지 않았다.
- PR #38 최초 Ready 자동 Code Review·Security는 `4d451fc6b3bf91c5999ca3805ae8adf740caccc0`에서 지적 없이 완료됐다. 위 결합 수정은 이후의 자체 검수·로컬 검사이며 최초 자동 리뷰가 결합 수정까지 검사했다고 표현하지 않는다. 최종 head의 원격 CI는 PR에서 별도로 확인한다.

#37 병합 선행 조건은 충족했지만 사용자 요청에 따라 배포 보류를 유지한다. 버전·태그·릴리스·업데이트 manifest·실사용 설치본을 변경하지 않았고 실제 게임 인수도 수행하지 않았다.

## 2026-10-28 채팅 차단 출하 검수

최종 한 줄 참여자 UI를 포함한 `feat/steam-id-chat-blocking`에서 전체 회귀 검사를 다시 실행했다. `QT_QPA_PLATFORM=offscreen`, `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu` 조건의 `.venv/Scripts/python.exe -m pytest -q --tb=short --show-capture=no --junitxml=<작업 산출물>/shipping-pytest.xml` 결과는 **709 passed, 5 skipped / 125.89초**다. skip은 NSIS 환경 변수 미지정에 따른 설치기 통합 검사다.

`BONGO_TEST_NSIS_PATH=dist/tooling/nsis-3.13`의 절대 경로를 지정한 `tests/test_windows_signing.py -k nsis`는 **4 passed / 6.27초**, `test_installer_update_choice_is_shared_and_preserved`는 **1 passed / 8.66초**였다. 별도 임시 설치 대상·서명 test double을 사용했으며 실사용 설치본을 바꾸지 않았다. Python compileall, `node --check src/bongo_chat/ui/app.js`, `git diff --check`도 통과했다. Qt offscreen의 SharedImageManager 진단은 남았다.

사용자 요청에 따라 공개 배포를 보류한다. 로비 입·퇴장 안내 #37 병합은 향후 배포 선행 조건이며, 이 검증 결과는 해당 변경과 합친 결과가 아니다. 결정 번호는 #37의 D-030과 겹치지 않도록 차단 정책을 D-031로 지정했다. 게임·Steam·실사용 데이터 연결은 수행하지 않았다.

## 2026-10-28 참여자 목록 한 줄 정리

후속 UI 피드백에 따라 참여자 목록을 높이 48px의 `고양이 · 이름 · ⋯` 한 줄로 줄였다. Steam ID·프로필 열기·차단/해제는 ⋯ 메뉴에 묶고 차단한 상대만 작은 상태 표시를 붙인다. 긴 이름은 목록에서 말줄임하고 메뉴에서 전체 이름을 확인한다. 메뉴는 창 밖으로 잘리지 않도록 배치하며 계정·로비·연결 구간 변경이나 대상 퇴장 시 닫는다.

- 실제 Qt·QWebChannel 차단/프로필·언어 검사: `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`에서 `pytest tests/test_profile_desktop.py tests/test_blocking.py tests/test_localization.py -q --tb=short --show-capture=no`, **55 passed / 9.58초**. Qt offscreen의 SharedImageManager 진단은 기존처럼 남았다.
- Browser plugin not available 조건에서 Playwright/Edge와 합성 로컬 서버를 사용했다. 1240×840 및 400×500의 한 줄 높이·말줄임·메뉴 위치, 라이트/다크·한국어/영어, 정확한 ID 차단, Enter/방향키/Escape, 포커스 복귀, 바깥 클릭·같은 버튼으로 닫기, 프로필 갱신과 연결 구간 변경을 확인했다. 콘솔 오류·경고 0건이며 화면 캡처는 저장소 밖에 보관했다.
- 메뉴 진입 경로를 반영한 `tests/browser_profile_check.py --browser <Edge> --output <작업 산출물>/compact-profiles`도 통과했다. 1240×840 / 960×540 / 400×500의 라이트·다크 화면 9개, Enter/Space, 초안·검색·스크롤 보존, 프로필 갱신 포커스와 이전 연결 구간 요청 거절을 확인했다. 콘솔 오류·경고는 0건이며 Steam 프로토콜은 mock으로 처리했다.
- 게임·Steam·실사용 데이터 연결과 설치본 배포는 수행하지 않았다. 변경 범위는 참여자 목록·메뉴와 관련 접근성·번역·회귀 검사다.


## 2026-10-28 게임 숨김 분리와 Steam ID 채팅 차단

[요구사항과 정책](chat-blocking.md), D-031에 따라 게임 숨김을 수신 조건에서 제거하고 계정별 `blocked_users`를 추가했다. 참여자 버튼과 설정의 ID 입력·해제를 제공하며 같은 계정의 모든 로비·검색·알림·반응·기록에 적용한다. 기존 게임 숨김 목록은 자동 이전하지 않는다.

- 소프트웨어 렌더링 환경(`QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`)의 `.venv/Scripts/python.exe -m pytest -q --tb=short --show-capture=no`: **709 passed, 5 skipped / 126.95초**. NSIS 경로 환경 변수가 없는 설치기 통합 5개를 건너뛰었다. Qt offscreen의 `SharedImageManager` 진단은 남았으며 GPU 경로 인수와 구분한다.
- 초기 화면 검사에서 새 차단 버튼이 기존 `.participant-profile` 선택자를 공유하던 문제를 발견해 별도 `.block-action`으로 분리했다. 테스트의 화면 재로드 완료 대기도 보완한 뒤 실제 Qt 브리지·기존 프로필 검사 **19 passed / 7.02초**를 확인했다. 이 검사는 위 전체 실행보다 앞선 집중 검사이며 합산하지 않는다.
- Browser plugin not available. 기존 Playwright와 설치된 Edge를 사용해 로컬 합성 HTTP 화면과 실제 `ChatService`·SQLite를 연결했다. 게임 숨김 `True`·미확인 상태에서 채팅 표시, 키보드 차단, 인접 SteamID64·동명이인 분리, 직접 입력, uint64 초과 거절, 저장 실패 시 이전 목록 유지, 해제, 재로드, 다른 로비의 신규 저장 차단을 확인했다. 초안·검색·포커스를 보존했다.
- 합성 차단 화면: 1240×840 / 400×680, 한국어·영어, 라이트·다크. 페이지 URL·제목·내용·오류 오버레이 없음·스크린샷·가로 넘침 없음·콘솔 오류/경고 0건을 확인했다. 사용자 데이터 대신 명시적인 샘플 이름·합성 ID·문장만 사용했다. 스크린샷과 임시 검증 코드는 저장소 밖의 작업 산출물 폴더에 보관했다.
- `tests/browser_scroll_check.py --browser <Edge> --output <작업 산출물>/scroll`: 7개 시나리오 통과, 1280×800 / 480×800, 콘솔 오류·경고 0건. `tests/browser_profile_check.py`는 1240×840 / 960×540 / 400×500에서 라이트·다크·Enter/Space와 9개 화면을 검사했고 오류·경고 0건이었다.

- 최종 검토에서 작업자가 콜백의 원래 `observed`를 그대로 전달하도록 유지하고 이를 작업자 회귀 검사에 고정했다. 차단·작업자·기록·검색·번역표 집중 검사 **134 passed / 3.56초**를 확인했다. 전체 709개 결과 이후의 변경이므로 합산하지 않는다.
- 설정 상단에 차단 항목을 넣으면 좁은 창에서 언어 선택이 첫 화면 밖으로 밀리는 회귀를 발견했다. 기존 언어·테마 순서를 유지하고 차단을 테마 아래로 옮겼다. 최종 Qt 차단·언어 검사 **37 passed / 2.44초**, 차단 브라우저 흐름 재검사, 언어 브라우저 6개 레이아웃 검사가 통과했다. 읽던 위치 변화는 0px, 브라우저 콘솔 오류는 0건이었다.
- 반응 브라우저 검사도 통과했다. 합성 반응 100개 순간 입력, 24개 동시 표시, 좁은 창 10개, 연속 80개 및 앱 차단 시 제거를 확인했고 콘솔 오류·경고는 0건이었다. 실제 게임 리소스·Steam 연결 없이 합성 PNG를 사용했다.
- `git diff --check` 통과. 변경한 읽기 전용 진단 스크립트 3개는 AST 구문 검사만 실행했다. 새 작업자 상태의 `members`·`lobby_verified`에 맞춰 진단 필드를 갱신했으며 실사용 진단을 실행한 것은 아니다.

실제 Steam 초기화·게임 조작·실사용 로비 전송·실사용 DB 열기·설치본 교체·빌드·커밋·공개 배포는 수행하지 않았다. 게임에서 고양이 숨김을 직접 조작한 실제 자연 수신, 다른 PC·순정 게임·장시간 운영 인수는 미검증이다. 과거 실제 숨김 조회 검증을 이번 분리 정책의 게임 인수로 대체하지 않는다.


## 2026-10-28 로비 입·퇴장 안내

`origin/main`의 `7658736`에서 별도 `feat/lobby-presence-notices` 워크트리를 만들고 [입·퇴장 안내](lobby-presence.md)를 구현했다. 기존 `C:\Project\bongo-cat-chat` 작업 폴더의 브랜치·파일을 수정하지 않았다. 아래 결과는 게임/Steam 작업자를 실행하지 않은 합성 검증이다.

- Python 3.13.16, pytest 9.1.1, PySide6 6.12.0. 기존 개발 환경의 Python 실행 파일을 재사용하되 작업 디렉터리와 `PYTHONPATH`는 새 워크트리로 지정했다. 실제 사용자 DB 대신 테스트별 임시 SQLite만 열었다.
- 집중 검사: `python -m pytest -q tests/test_presence.py tests/test_presence_desktop.py tests/test_core.py tests/test_worker.py tests/test_scroll_service.py tests/test_privacy.py tests/test_localization.py` → **156 passed / 8.38초**. 최초 실행에서 새 테스트 도우미의 중복 인자 오류 3건을 수정한 뒤의 결과다.
- 전체 검사: `python -m pytest -q` → **713 passed, 5 skipped / 138.12초**. 건너뛴 5개는 `BONGO_TEST_NSIS_PATH` 미지정으로 생략된 실제 NSIS 컴파일러 통합 검사다. 기본 Qt offscreen GPU 경로에서 D3D/Skia/SharedImage 진단이 출력됐지만 테스트 실패는 없었다. 제품 GPU 설정은 변경하지 않았다.
- 실제 Qt 렌더러·QWebChannel 검사에서 입장 → 퇴장 안내, HTML처럼 생긴 이름의 텍스트 표시, 이름 보존, 한·영 전환, 다시 로드, 읽던 위치와 초안 유지, 대화 검색 복귀, 숨김/해제 반영을 확인했다. 작업자 없음·송신 명령 없음·메시지 알림 경로 호출 없음도 확인했다.
- Browser 플러그인이 제공되지 않아 기존 Playwright 방식으로 Edge **156.0.4314.50**에서 실제 제품 화면을 확인했다. 로컬 fixture 주소 `http://127.0.0.1:63402/`, **1240×840 / 480×800**, 밝은/어두운 테마와 긴 이름 줄바꿈을 검사했다. 화면 식별, 비어 있지 않음, 오류 오버레이 없음, 입장 → 대화 → 퇴장, 언어·초안·검색·스크롤 유지, 새 메시지 배지 제외를 확인했고 앱 콘솔 오류/경고는 **0개**다. 테스트 서버는 종료했다. 최초 브라우저 검사의 새 메시지 배지 단언은 미읽음 일반 대화 60건을 먼저 읽도록 fixture 순서를 보완한 뒤 통과했다.
- `node --check src/bongo_chat/ui/app.js`, 변경 Python 파일의 `compileall`, `git diff --check`가 통과했다.
- 안내·개인정보 문서를 갱신한 후 `python -m pytest -q tests/test_distribution.py tests/test_localization.py`를 실행해 **31 passed / 2.66초**를 확인했다. 이 수치는 전체 suite 결과와 합산하지 않는다.

위 수치는 최초 구현 단계의 결과다. PR #37 리뷰에서 자동 업데이트 롤백과의 충돌을 지적받아 schema 2 전환을 제거했다. 최종 구현은 기존 schema 1·messages 형식을 유지하고 별도 presence_events 테이블을 추가한다. 실제 dev16 Store 원문 fixture와 bootstrap.run_app()으로 새 버전 DB 기록 후 조기 실패·구버전 선택·대화/초안/설정 읽기·추가 쓰기·새 버전 재열기까지 검사했다. 관련 집중 검사 tests/test_presence.py, tests/test_presence_rollback.py, tests/test_presence_desktop.py, tests/test_updates.py는 80 passed / 6.29초였다.

최종 전체 검사는 `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`, `BONGO_TEST_NSIS_PATH=C:\Project\bongo-cat-chat\dist\tooling\nsis-3.13` 조건의 `python -m pytest -q --junitxml=<저장소 밖 검증 폴더>/presence-shipping-tests.xml`로 **722 passed, 0 skipped, 0 failed / JUnit 150.62초**를 확인했다. NSIS 5개 검사도 실제 사용 설치본과 분리된 임시 fixture에서 실행했다. 최종 저장 구조로 Edge 화면 검사도 다시 통과했다(1240×840 / 480×800, 밝은/어두운 테마, 한·영 전환, 초안·검색·스크롤 유지, 미읽음 제외, 긴 이름 줄바꿈, 콘솔 오류/경고 0개). 검사 서버와 브라우저는 종료했다.

실제 사용자 데이터의 변환·복원, 실제 사용 설치본 교체·배포, 실제 로비 입·퇴장·빠른 방문·순정 설치·다른 PC·장시간 실행은 수행하지 않았다. PR의 자동 Windows 빌드 산출물은 검토용이며 공개 릴리스 게시와 구분한다.

## 2026-10-23 한·영 UI와 영문 README

PR #36 코드 리뷰의 저장소 복구 지적을 반영했다. 저장된 English 설정을 두고 최초 조회를 실패시키는 검사에서 새로고침이 오류를 잘못 해제하는 실패를 먼저 재현했다. 복구 시 언어를 다시 읽고, 실패 중에는 저장 오류·기존 값을 유지하며, 성공 시 저장된 언어와 Qt signal/view를 복원하도록 수정했다. 소프트웨어 렌더링 조건의 `pytest tests/test_localization.py tests/test_desktop.py -q --junitxml=artifacts/release-dev16/review-fix.xml`은 **55 passed / 49.63초**였다. Qt offscreen의 SharedImageManager 진단은 남았으며 기본 GPU 경로 인수와 구분한다.

dev16 준비 시 번역·고지 생성 검사를 다시 실행했다. `QT_QPA_PLATFORM=offscreen`, `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu` 조건의 `.venv/Scripts/python.exe -X utf8 -m pytest tests/test_localization.py tests/test_distribution.py -q --junitxml=artifacts/release-dev16/focused.xml`은 **31 passed / 6.39초**였다. 배포 번역표와 영어 개인정보 고지의 소스 일치 검사를 추가했으며 실제 동결 파일 검증 결과는 빌드 단계와 구분한다.

사용자가 선택한 한·영 UI와 영문 README 범위를 `feat/english-localization`의 로컬 소스에 구현했다. [번역 범위](localization.md)와 D-029/FR-19를 따른다. 187개 영어 문구, 로컬 언어 선택·저장·복구, 영문 README와 개인정보 고지를 추가했다. 대화·이름·초안은 원문을 유지하고, 공개 배포와 설치본 적용은 수행하지 않았다.

- 전체 `.venv/Scripts/python.exe -X utf8 -m pytest -q`: **686 passed, 5 skipped / 202.51초**. 건너뛴 5개는 NSIS 경로 환경 변수가 없는 설치기 통합 검사였다. 이후 `BONGO_TEST_NSIS_PATH=dist/tooling/nsis-3.13`의 절대 경로를 지정해 해당 5개만 실행하여 **5 passed / 30.29초**를 확인했다. 처음에는 실행 파일 경로를 지정해 경로 해석에 실패했으며, 컴파일러 폴더로 수정한 후 통과했다. 실제 인증서·기존 설치본 대신 격리된 fixture와 서명 test double을 사용한다.
- 후속 영어 고지 검사를 추가한 집중 실행: `tests/test_localization.py`, `test_notice_collection_keeps_licences_and_excludes_unused_fmod`, 한·영 토스트 XML 검사 **15 passed / 2.73초**. 최종 언어 선택 키보드 포커스 복원 변경 후 `tests/test_localization.py` **12 passed / 1.63초**. 이 후속 검사 수를 전체 suite 결과에 합산하지 않는다.
- 시작 시 언어 설정 읽기 실패가 앱 시작 전체를 막지 않도록 보완한 뒤 `tests/test_localization.py tests/test_desktop.py` 최종 집중 검사 **55 passed / 54.80초**를 확인했다. 저장 오류 상태·송신 차단을 유지하면서 시스템 언어로 화면을 열고 기존 값을 덮어쓰지 않는다.
- Qt 실제 bridge·SQLite·렌더러: 시스템 언어 선택, 한↔영 전환, 창 제목, 재로드·Controller 재생성 후 유지, 저장 실패·잘못된 값 거부, 원문 이름/본문/초안과 검색 유지, 선택 제어의 포커스 복원을 검사했다. 기존 UI·반응·알림·프로필 집중 검사 72개도 통과했다.
- Chrome/Playwright의 합성 제품 화면: `tests/browser_localization_check.py`로 1240×840·960×540·400×500, 라이트·다크 설정창 **6개 조합**, 대화 및 설정의 수평 넘침·고정 닫기 버튼·삭제 확인 접근을 확인했다. 초기 화면·제목·주소 일치, 빈 화면/오류 오버레이 없음, **콘솔 오류 0개**, 언어 전환 뒤 읽던 메시지 앵커 오차 **0px**. 설정 저장 실패와 오프라인·연결 확인·읽기 전용·숨김 확인·미지원 게임·작업자 종료 및 업데이트 진행/실패/롤백 문구를 확인했다.
- 영어 선택을 저장한 별도 데이터 폴더에서 `python -m bongo_chat --offline --data-dir <격리 폴더> --smoke-report <검증 파일>`를 실행했다. **exit 0, renderer=true, console_errors=[], offline=true, steam_connected=false**였다. Qt offscreen의 GPU context/shared-image 진단 로그가 발생했으며, 이 결과를 실제 Windows GPU 화면 인수로 확대하지 않는다. 제품 GPU 설정은 변경하지 않았다.
- `git diff --check`와 새 문서의 로컬 링크 검사를 통과했다. 스크린샷·JUnit·오프라인 DB는 저장소 밖의 현재 작업 검증 폴더에 보관하며, 합성 자료만 사용했다.

게임 실행·실사용 송신·게임/Steam 종료·기존 사용자 DB 변경은 수행하지 않았다. 설치 마법사는 한국어를 유지한다. 공개 바이너리 빌드·코드 서명·릴리스 게시·실제 로비·영어 Windows 설치본·다른 PC 인수는 남아 있다.

## 2026-10-21 고양이 반응 파티클

사용자 승인 시안의 아래→위 2.2초 효과를 제품 수신·Qt 채팅창에 연결했다. 실제 게임 코드의 채널 6과 아이템 아이콘 참조, Steam 아이템 정의, 설치 게임의 스킨·모자·아이콘 이미지 읽기를 확인했다. 상세 범위와 재현 방법은 [반응 검증](reaction-particles.md), 식별정보 없는 수치는 [검증 데이터](evidence/2026-10-21-reaction-particles.json)에 기록한다.

- dev14 출하 전 최종 전체 pytest: **660 passed, 0 skipped, 0 failed / 174.78초**. 닉네임을 포함한 최종 소스에서 NSIS 3.13을 `BONGO_TEST_NSIS_PATH`에 지정해 설치 통합 검사도 수행했다. Qt는 `QT_QPA_PLATFORM=offscreen`, `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu` 조건이며 SharedImageManager 진단 로그가 남았다. 기본 GPU 경로 검증으로 확대하지 않는다. `pip check`와 `git diff --check`도 통과했다.
- 실제 Qt/QWebChannel/Controller와 합성 수신: 동일 사용자 5개 반응, 알림 호출 0회, 기록·초안 보존, 만료 정리, 지연된 브리지 응답의 재생 방지.
- Edge 제품 UI와 실제 로컬 게임 이미지: 개별 반복 6개, 순간 100개 중 최대 12개, 390px 화면 최대 5개, 상승 방향과 2.2초 수명, 기존 60개 메시지·스크롤·초안 보존, 숨김·검색·다크·움직임 줄이기, JS 오류 0건.
- 실제 자연 수신·게임 화면 비교·순정 게임/다른 PC·설치판 교체·공개 배포는 미검증이다. 실사용 로비로 메시지나 반응을 전송하지 않았다.

### 닉네임 이름표 후속 확인

사용자 추가 요청으로 파티클 아래에 최대 너비 112px·높이 22px, 11px 글자의 한 줄 이름표를 추가했다. 이름은 현재 허용된 발신자 프로필에서 읽고 텍스트로 표시한다. 짧은 이름·긴 한글·긴 영문·HTML 형태 문자열·줄바꿈을 포함한 이름 등 6개 표본에서 크기 제한·말줄임표·문자열 표시를 확인했다. Edge에서 390px 다크 화면, 입력 유지, 반응과 함께 제거, JS 오류 0건을 확인했다. 위 최종 전체 pytest와 Edge 반응 검사는 이름표 변경 후 결과다. 상세 로컬 결과와 캡처는 `artifacts/reactions/nicknames/`, 출하 전 결과는 `artifacts/release-dev14/`에 있다.

## 초기 Windows 개발판

검증일: 2026-10-13 / Windows x64 / 기존 Auto Chest Opener 패치 환경 / Bongo Cat 빌드 `25723683`.

PR #3의 `db78bda`에서 시작해 실제 저장소·원본 PoC·프로필 관찰 자료를 확인했다. 이 문서는 디자인 시안의 38개 UI 검사와 별개다. 게임·Steam 재시작, 로비 변경, 게임 파일 수정, DLL 주입·패치, 게임 메모리 쓰기는 하지 않았다. 순정 환경 인수나 일반 배포 승인을 의미하지 않는다.

## 2026-10-20 이슈 #32 기본 아바타

사용자는 캐릭터·모자 중 하나라도 해제하면 프로필 아이콘이 비어 퇴장한 이용자처럼 보인다고 제보했다. 이번 PC에서는 게임 실행이 불가능하다는 사용자 조건에 따라 Bongo Cat·Steam을 초기화하지 않고 아래 검사를 수행했다.

- **수정 전·후 합성 비교:** 원격 main `be9c8ff`의 작업자는 스킨 아이템 이름이 없으면 아바타 생성을 건너뛴다. 기본 캐릭터+모자, 양쪽 미착용은 수정 전 이미지 요청이 없었고 수정 후 각각 `Cat`+모자, `Cat`+모자 없음으로 요청된다. 캐릭터 착용+모자 미착용, 모두 착용은 기존에도 요청되며 수정 후 유지됐다. 모자만 해제한 제보의 실제 발생 조건은 게임에서 재현하지 못했으므로 별도 원인을 확정하지 않는다.
- **설치 파일 정적 확인:** 게임 빌드 `25936063`의 `CatCosmetics.Unequip`는 로비 슬롯에 `-1`을 기록하고 `CatCosmeticsMultiplayer.EquipCosmetic`은 이를 해제로 처리한다. `Cat.SetSkin(null)`의 기본 필드와 로비 프리팹의 참조를 대조해 정지 기본 스프라이트가 `CatLeft`·`CatRight`임을 확인했다. Mono.Cecil/UnityPy로 파일만 읽었으며 게임 어셈블리를 로드·실행하거나 파일을 수정하지 않았다.
- **설치 리소스 정적 합성:** 기본 `Cat`/착용 예시 `Black`과 모자 없음/`BongoCatHat`의 네 조합 모두 256×256의 비어 있지 않은 이미지를 생성했다. 실제 게임 화면 대조가 아니며 게임 그림·바이너리를 저장소나 배포물에 추가하지 않았다.
- **집중 회귀 검사:** `tests/test_default_avatars.py`, `tests/test_avatars.py`, `tests/test_worker.py` **48 passed in 19.75s**. 명시적 `-1`과 누락·잘못된 값·정의 실패 구분, 네 조합의 서로 다른 합성 PNG, 해제·재착용 및 캐시 복원, 기존 메시지·참여자 목록의 실제 Qt 이미지 로드와 갱신을 확인했다. 송신·실제 Steam 호출은 없다.
- **dev13 전체 검사:** 별도 작업 폴더의 고정 의존성 가상환경에서 `pytest -q --tb=short --junitxml=artifacts/issue-32/pytest.xml` **626 passed in 200.15s**, 실패·생략 0개. NSIS 3.13을 `BONGO_TEST_NSIS_PATH`에 지정해 설치 통합 검사를 포함했다. `pip check`, 변경 Python 컴파일, `git diff --check`도 통과했다. Qt의 SharedImageManager 진단 로그는 남았으며 기본 GPU 경로 검증으로 확대하지 않는다.

Qt는 `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu` 및 오프스크린 조건이다. 제품 GPU 설정은 바꾸지 않았다. 실제 로비 착용 변경, 설치 앱과 게임의 시각 대조, 다른 PC·순정 환경·장시간 인수는 남아 있다. 이 조건을 유지한 소스 수정·검수·병합·배포·이슈 종료는 사용자가 요청했으며, 종료를 실제 게임 재현 검증 완료로 표현하지 않는다.

## 2026-10-16 줄바꿈 메시지 수신 누락 수정

사용자가 게임에는 보이는 여러 줄 메시지가 앱에서는 누락된다고 제보했다. `4356a7b` 기준 `validate_text`는 LF·탭만 허용하고 CR을 금지된 제어 문자로 분류했다. 따라서 정상 JSON 본문에 Windows CRLF 또는 단독 CR이 있으면 `Steam.pump`가 메시지 전체를 거부해 저장·화면에 도달하지 못했다. 합성 패킷으로 이 경로를 재현했으며 사용자 원문 패킷을 수집하지 않아 제보 메시지의 실제 줄바꿈 바이트는 확정하지 않았다.

- CR을 허용하고 수신·저장·자기 에코 비교의 원문을 보존한다. 화면에서만 CRLF·CR을 LF로 바꾼다. Qt WebEngine에 단독 CR을 그대로 전달하면 줄이 나뉘지 않는 현상도 오프라인 렌더러에서 확인했다.
- 수정 전 프로토콜·저장·콜백 회귀 검사는 **6 failed, 10 passed**였다. 실패 6개는 CRLF·CR의 전체 메시지 거부였다. 수신 검사만 고친 중간 상태에서는 화면의 단독 CR 줄바꿈 검사 1개가 실패했고, 표시 변환까지 적용한 관련 검사는 **19 passed**였다.
- 화면 수정 후 관련 검사 **221 passed in 61.32s**. LF·CRLF·CR, 빈 줄·탭·한글·이모지, 50 UTF-16 단위를 넘는 수신, 저장소 재열기·검색, 정확한 자기 에코 병합, 화면의 실제 줄 간격·검색 강조를 확인했다. 다른 제어 문자·잘못된 유니코드·빈 메시지 차단, 송신 상한, 숨김·울음 필터, 작업자·스크롤 회귀도 포함한다.

격리 작업 디렉터리에서 기존 개발 가상환경을 사용한 최종 명령:

```powershell
$env:QTWEBENGINE_CHROMIUM_FLAGS='--disable-gpu'
& C:\Project\bongo-cat-chat\.venv\Scripts\python.exe -m pytest -q tests/test_core.py tests/test_callback.py tests/test_meow_filter.py tests/test_privacy.py tests/test_worker.py tests/test_desktop.py tests/test_scroll_service.py tests/test_scroll_desktop.py --tb=short --show-capture=no
node --check src/bongo_chat/ui/app.js
git diff --check
```

JavaScript 문법·diff 공백 검사도 통과했다. Qt 검사는 오프스크린·GPU 가속을 끈 테스트 프로세스에서 실행했으며 Chromium의 SharedImageManager 진단 로그는 남았다. 제품 GPU 설정은 변경하지 않았다. 실제 게임·Steam 송수신, 제보 입력의 원본 패킷 대조, 설치본 교체·릴리스 게시·기본 GPU 화면 인수는 수행하지 않았다. 기존에 거부되어 저장되지 않은 메시지는 복원할 수 없다.

### 금지 규칙의 도입 이유와 허용 범위 재검토

금지 규칙의 도입 배경을 확인하기 위해 `git blame`, 파일 변경 이력, 최초 [구현 커밋 ecf6f3a](https://github.com/misosiruda/bongo-cat-chat/commit/ecf6f3a5123df44c62c6e3f259daaab8fa27ef9d), [PR #4](https://github.com/misosiruda/bongo-cat-chat/pull/4)의 본문·일반 댓글·리뷰·인라인 댓글과 당시 EC-13을 조사했다.

- 확인된 목적은 잘못된 JSON·허용하지 않은 제어문자·비정상 유니코드의 방어적 검증이다. `Cc`·`Cs`를 일괄 차단하고 LF·탭을 예외로 둔 최초 코드가 이후 그대로 유지됐다. 당시 테스트는 LF 왕복·NUL·단독 서로게이트 거부를 확인했으며 CRLF 사례는 없었다.
- 확인한 기록에는 CR만 금지해야 하는 특정 취약점·게임 제약·사용자 결정이 없다. Windows 줄바꿈 예외가 빠진 것으로 판단하지만 작성 당시의 정확한 의도를 확정할 수는 없다. 당시 보안 리뷰 완료 표시는 이 CR 예외를 개별 검토했다는 증거로 사용하지 않는다.
- 현재 송신과 Qt 브리지는 JSON 직렬화를 사용하고, 작업자 전달은 객체 큐, DB 저장은 파라미터 바인딩, 화면은 텍스트 노드를 사용한다. 채팅 본문을 줄 단위 명령·HTTP 헤더·진단 로그에 삽입하는 경로는 확인되지 않았다. 허용되는 CR은 정상 JSON을 해석한 뒤의 문자열이며 JSON 문자열에 이스케이프 없이 들어온 CR/LF는 계속 거부한다.
- 마지막 경계를 회귀 검사 3개로 추가하고 송신 바이트에서 CR/LF가 이스케이프되는지도 확인했다. `& C:\Project\bongo-cat-chat\.venv\Scripts\python.exe -m pytest -q tests/test_core.py tests/test_callback.py tests/test_meow_filter.py --tb=short`는 **140 passed in 1.42s**였다. 이 후속 검사에서 제품 코드의 허용 범위를 추가로 넓히지는 않았다.

## 2026-10-16 이슈 24 제품 알림 연결

이슈 [#24](https://github.com/misosiruda/bongo-cat-chat/issues/24)의 작업 표시줄 알림·WinRT 토스트·독립 설정을 제품 수신에 연결했다. 최초 base `a2fd477`에서 시작하고, 이슈 #23을 병합한 최신 main `dffe75b`에 통합했다. 기존 작업·제품 설치·실사용 기록은 보존했다. 사용자 지시에 따라 **Bongo Cat을 실행하지 않았고 Steam 작업자·실사용 로비 송신도 시작하지 않았다.**

| 검사 | 결과 | 경계 |
| --- | --- | --- |
| 전체 자동 검사 | **570 passed**, 건너뜀 없음 | Windows/Qt/SQLite·설치 엔진·실제 NSIS 컴파일 포함. OS 발송은 대체 |
| 알림 정책·Windows 어댑터 집중 검사 | 61 passed | 새 수신, 포커스×4조합, 필터·중복·미저장·빈도·종료·설정·WinRT 초기 등록 오류 |
| 실제 Qt HTML/QWebChannel | 전체 검사에 포함 | 설정 왕복·재로딩·실패 복구·초안 보존·OS 오류와 저장 오류 분리 |
| 제품 브라우저 검사 | 통과, console 오류 0 | 1536×1024·1240×840·960×540·480×800·400×500. 라이트/다크·Space 설정 네 조합·스크롤·닫기·초안/검색 보존 |
| 프로필 브라우저 회귀 | 통과, console 오류·경고 0 | 1240×840·960×540·400×500, Enter/Space·포커스. 외부 프로토콜 대체 |
| 실제 Windows API 합성 수신 | 네 설정 조합에서 기록 **0/1/1/0건** 및 정리 확인 | 제품 Controller.poll→필터→정책→실제 WinRT/Flash API. 최소화·앱 비활성 유지. 개인 등록과 충돌하지 않게 AUMID만 고유 시험 값으로 대체 |
| 이전 소스와 새 설정 DB | 통과 | `a2fd477` ChatService를 새 bool 키가 있는 합성 DB로 실행, 기존 조회·테마·키 보존 확인. 구버전 설치본 롤백 인수는 아님 |
| 의존성·라이선스 | pip check 통과 | WinRT 5개 3.2.1/MIT 메타데이터 확인. wheel에 전문이 없어 upstream commit/SHA-256 고정 LICENSE 추가 |
| 최종 검토 묶음 | 빌드·고지·동결 화면 통과 | 실제 EXE의 PYZ와 동봉 WinRT 네이티브 확장을 개발 site-packages 없는 인터프리터로 읽어 XML/토스트 구성. 실제 OS 발송 없음 |
| 실제 Setup/제거 | 격리 설치·재설치·시작·제거 통과 | 별도 test identity·임시 APPDATA/LOCALAPPDATA 사용. 고정 제품 AUMID·런처 바로가기, 오프라인 renderer=true/console_errors=[]/steam_connected=false, 합성 DB 바이트 보존 확인. 기존 제품 등록은 변경하지 않음 |

실제 합성 시험에서 첫 `ToastNotifier.Setting`이 `0x80070490`으로 실패했다. 최초 `Show` 후 Enabled가 되는 것을 대조하고 이 오류만 정상 발송 경로로 넘기도록 수정했다. 권한 거부 등 다른 오류는 발송하지 않으며 OS 설정을 변경하지 않는다. `create_toast_notifier_with_id`, `remove_group_with_id` 오버로드도 실제 projection에서 확인했다.

Qt 오프스크린 검사에서 Chromium SharedImage/GLES 초기화 경고가 stderr에 있었다. 최종 테스트 실패나 제품 JavaScript console 오류는 없었다. 이를 GPU·배너·깜빡임 육안 인수로 설명하지 않는다. Browser 플러그인/skill이 없어 저장소 Playwright와 설치된 Edge/Chromium을 사용했다.

```powershell
$env:QTWEBENGINE_CHROMIUM_FLAGS='--disable-gpu'
$env:BONGO_TEST_NSIS_PATH='<검증한 NSIS 3.13 폴더>'
.venv/Scripts/python.exe -m pytest -q --tb=short
.venv/Scripts/python.exe -m pytest -q tests/test_windows_notifications.py tests/test_notifications.py --tb=short
.venv/Scripts/python.exe tests/browser_check.py --browser '<로컬 msedge.exe>' --output '<저장소 외부 폴더>'
.venv/Scripts/python.exe tests/browser_profile_check.py --browser '<로컬 msedge.exe>' --output '<저장소 외부 폴더>'
.venv/Scripts/python.exe -m pip check
node --check src/bongo_chat/ui/app.js
git diff --check
pwsh -NoProfile -File packaging/build.ps1 -OutputRoot dist/notification-integrated -AllowUnsigned
.venv/Scripts/python.exe tools/verify_review_bundle.py --bundle dist/notification-integrated/BongoCatChat --evidence '<저장소 외부 폴더>'
pwsh -NoProfile -File packaging/build-setup.ps1 -Bundle dist/notification-integrated/BongoCatChat -NsisPath '<NSIS 3.13>' -OutputRoot dist/notification-integrated-setup -TestIdentity -AllowUnsigned
```

네이티브 합성 시험은 저장소 외부 일회성 코드에서 제품 Controller와 가상 상태·메시지를 연결했다. 기본 제품 바로가기는 수정하지 않았고 자기 시험 바로가기·알림 그룹만 정리했다. 로컬 원본 산출물·스크린샷은 공개하지 않으며 [식별정보 없는 결과](evidence/2026-10-16-product-notifications.json)만 기록한다.

실제 설치본의 고정 제품 AUMID로 받는 배너·깜빡임 육안 확인, Windows 아이콘 표시 대조, Windows 알림 OFF·방해 금지·Windows 10·다른 PC·게임 자연 수신은 미검증이다. 클릭 활성화는 구현하지 않았다. 기존 설치본 교체·공개 릴리스·병합·이슈 종료는 이 결과와 별개다. [정책·등록·정리 안내](notifications.md).

### 출하 자체 검수 보완

후속 출하·검수 요청에서는 시작 시 설정 조회 오류를 키 미존재로 취급해 기본 ON이 될 수 있는 경계를 수정했다. 시작 조회 실패 때 두 알림을 보류하고, 수동 새로고침의 저장소 복구가 성공하면 저장된 두 값을 원자적으로 다시 읽는다. 각 키의 조회 실패 2개 회귀 검사를 추가해 저장된 OFF·기존 메시지가 보존됨을 확인했다.

```powershell
.venv/Scripts/python.exe -m pytest -q tests/test_notifications.py tests/test_core.py tests/test_notification_desktop.py tests/test_windows_notifications.py --tb=short
# 130 passed in 10.46s
```

앞선 전체 570개와 패키지 검사는 `134083a` 기준이며, 보완 소스의 집중 130개 결과와 구분한다. 게임 실행·작업자·실사용 수신 시험은 추가하지 않았다.

최초 Ready 자동 Code Review는 `b3a0ee2`에서 이전 프로세스가 남긴 토스트 정리 누락(P2)을 지적했다. 현재 프로세스가 새 알림을 제출하지 않았더라도 최초 상태 동기화·첫 옵션 OFF·종료 경계에서 자기 그룹 정리를 한 번 수행하도록 보완했다. 정리 실패의 반복 방지와 새 수신 계속 처리를 포함한 회귀 4개를 추가했다. 같은 집중 명령은 보완 후 **134 passed**로 통과했다. 리뷰 대상 SHA와 후속 수정 SHA를 동일하다고 표현하지 않는다.

후속 `4480805`의 로컬 전체 검사는 **576 passed in 126.97s**였지만 [원격 CI](https://github.com/misosiruda/bongo-cat-chat/actions/runs/38856717514)는 **575 passed, 1 failed**였다. 기존 스크롤 검사의 기록 350건 생성 중 Qt 이벤트 루프를 처리하지 않아 2.5초 상태 유효기간이 지나면 남은 합성 수신이 차단되는 조건을 확인했다. 저장마다 10ms 지연을 넣은 외부 재현 검사에서도 기록이 154건에 그치고 같은 UI 대기 조건이 실패했다. 대량 합성 기록 생성마다 시험 상태를 갱신하도록 `test_scroll_desktop.py`만 보정한 뒤 동일 지연 검사에서 기록 351건과 자기 송신 의도 1건, 총 352건이 유지되며 **1 passed**였다. 제품의 상태 유효기간·수신 차단·UI 인수 조건은 바꾸지 않았다.

보정 소스의 동일 전체 명령은 **576 passed in 124.19s**, 건너뜀 없음이었다. 실제 Windows API 합성 시험에서도 별도 프로세스가 남긴 시험 토스트가 새 Controller의 최초 동기화에서 제거됨을 확인했다. 원격 CI·자동 리뷰·실제 병합 상태는 이 로컬 검증으로 대신하지 않는다.

그다음 `057e1be`의 [원격 CI](https://github.com/misosiruda/bongo-cat-chat/actions/runs/38857841440)는 스크롤 검사가 통과했지만 기존 서비스 페이지 검사에서 같은 상태 만료가 발생해 **575 passed, 1 failed**였다. 저장마다 15ms 지연을 넣어 기록 157건·조회 0건과 같은 실패를 재현했다. 기존 서비스 단위 fixture도 다른 이력·프로필 검사처럼 명시적인 시계를 사용하도록 보정했다. 상태 만료 검사는 별도로 3초를 진행하는 자체 시계를 유지한다. Qt 대량 기록 헬퍼는 `test_desktop.py`로 모아 미저장 기록 검사에도 적용했다.

외부 지연 주입 검사 세 경우(연속 이력·미저장 이력·서비스 페이지)는 **3 passed in 12.39s**였다. 서비스 페이지는 230건 저장·최신 100건 조회를 확인했다. 최종 보정 소스의 전체 검사는 **576 passed in 109.00s**, 건너뜀 없음이었다. 두 CI 실패와 후속 결과를 구분하며 테스트 대기 시간·제품 유효기간·UI 기대값을 완화하지 않았다.

## 2026-10-16 이슈 #23 Steam 프로필 열기

원격 `main`의 `f587a30588be6c823725da251afa084a7f99feaa`에서 `feat/steam-profile` 브랜치를 만들어 실제 제품의 참여자 목록과 메시지 이름·아바타에 `Steam 프로필 열기`를 구현했다. [이슈 #23](https://github.com/misosiruda/bongo-cat-chat/issues/23)에 기록된 기존 진단 코드의 실제 URI 시험과 이번 제품 통합 검사를 구분한다.

**이번 PC에서는 사용자 요청으로 Bongo Cat을 실행하지 않았다.** 자동 검사는 합성 계정·대화·임시 DB를 사용하고 Steam 작업자와 실제 OS 프로토콜 실행을 차단했다. 실제 제품 버튼 → Steam의 정확한 상대 프로필 표시는 미검증이다. 게임 파일·개인 대화 DB·설치본을 변경하거나 메시지·친구 요청을 보내지 않았다.

| 검사 | 확인 결과와 범위 |
| --- | --- |
| 새 서비스·Qt 검사 | `tests/test_profiles.py`, `tests/test_profile_desktop.py`의 65개 검사가 최종 전체 실행에서 통과. ASCII/uint64 문자열·고정 URI, 대상/context·숨김·오래된 연결·읽기 전용·부분 확인, 종료/재시작·재진입, OS False/OSError/RuntimeError 격리, 저장/송신 상태 보존, 실제 QWebChannel ID/context 전달, UI 갱신·포커스·본문 URL 차단 포함 |
| 프로필 브라우저 검사 | 실제 제품 HTML + 합성 브리지 + Chrome/Playwright. 참여자/메시지 진입점, 동명이인, Enter·Space·더블클릭, 보관 로비·generation 변경·표본 만료, 초안·검색·스크롤 보존 통과. 1240×840·960×540·400×500 × 라이트/다크, 캡처 9개. JavaScript 오류·경고 0개 |
| 기존 UI 브라우저 검사 | 5개 창 크기, 설정 배치 6개 조합, 모달 갱신 12개 표본 통과. JavaScript 오류 0개 |
| 기존 스크롤 브라우저 검사 | 1280×800·480×800에서 기존 회귀 7개 통과. JavaScript 오류·경고 0개 |
| 최종 전체 pytest | **477 passed, 5 skipped in 85.34s**. NSIS 경로 `BONGO_TEST_NSIS_PATH`를 지정하지 않아 실제 NSIS 컴파일러 통합 5개는 미실행. 제품 설치 파일 빌드 결과로 표현하지 않음 |
| 정적 검사 | `node --check src/bongo_chat/ui/app.js`, `git diff --check` 통과 |

Browser 플러그인/`browser` 스킬이 제공되지 않아 기존 로컬 Playwright·Chrome 경로를 사용했다. 검사 서버는 `127.0.0.1`의 임의 포트였으며 검사 종료 시 닫았다. 화면 캡처는 저장소 밖 `C:/Users/user/Documents/Codex/qa/bongo-profile-issue23-20261016/`에만 보관한다. 이미지에는 합성 대화만 있다. Qt는 기존 검사 조건인 `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`를 사용했고 제품 GPU 설정은 바꾸지 않았다. Qt 자체 GPU/mailbox 경고와 페이지 JavaScript 오류는 구분했다.

### 기존 설정창 검사의 크기 반영 경합

최초 전체 검사 두 번은 각각 `476 passed, 5 skipped, 1 failed`였다. 기존 `test_settings_close_stays_reachable_after_scroll_and_reopen`의 라이트 960×540 또는 400×500 조합이 시간 초과됐다. 설정창 6개 조합만 재실행하면 통과했다.

수정 전 원격 `main`을 저장소 밖 별도 복사본으로 풀고 선행 검사와 설정창 검사를 실행해 동일한 400×500 실패를 재현했다(`106 passed, 1 failed`, `--maxfail=1`). 실패 시 viewport는 400×500으로 반영됐지만 설정 내용은 이전 배치 기준으로 일부만 스크롤되어 확인 버튼이 화면 아래에 남았다. Qt의 비동기 viewport 반영 전에 같은 테마 확인이 즉시 끝날 수 있었다.

`tests/test_desktop.py`에서 요청한 `innerWidth/innerHeight`가 반영된 뒤 기존 스크롤 검사를 시작하도록 보정했다. 기존 좌표·hit test·초안·포커스 인수 조건은 유지했다. 이 보정 후 위 최종 전체 실행이 통과했다. 이번 프로필 기능과 별도 테스트 보정이며 실제 사용자 환경의 GPU/모달 깜빡임 문제를 해결했다는 의미는 아니다.

### 실행 명령과 남은 실제 인수

```powershell
$env:QTWEBENGINE_CHROMIUM_FLAGS = '--disable-gpu'
.venv/Scripts/python.exe -m pytest -q tests/test_profiles.py tests/test_profile_desktop.py tests/test_core.py tests/test_desktop.py tests/test_worker.py
.venv/Scripts/python.exe -m pytest -q
.venv/Scripts/python.exe tests/browser_profile_check.py --browser 'C:/Program Files/Google/Chrome/Application/chrome.exe' --output <저장소-외부-캡처-폴더>
.venv/Scripts/python.exe tests/browser_check.py --browser 'C:/Program Files/Google/Chrome/Application/chrome.exe' --output <저장소-외부-캡처-폴더>
.venv/Scripts/python.exe tests/browser_scroll_check.py --browser 'C:/Program Files/Google/Chrome/Application/chrome.exe' --output <저장소-외부-캡처-폴더>
node --check src/bongo_chat/ui/app.js
git diff --check
```

실제 제품 버튼에서 Steam의 정확한 프로필 표시, Steam 미등록 핸들러·로그인 만료·다른 PC·설치본 통합은 남아 있다. OS False/예외 검사는 대체 함수의 실패 격리를 입증하며 실제 Steam 표시 성공을 뜻하지 않는다. 친구 추가 버튼 클릭·관계 변경, 릴리스 게시·설치본 교체는 이번 작업 범위에 포함하지 않는다. [FR-16](product-spec.md), [D-025](decisions.md#d-025-현재-로비-상대의-steam-프로필을-외부-steam-창으로-연다)를 따른다.

### 최신 main 통합 출하 검수

후속 출하·검수 요청 시 원격 `main`에 PR #26의 알림 검증 문서·도구·정책 테스트가 추가돼 있었다. `a2fd477137a4180f32312e97ce9c7fb0b591248d`를 정상 merge로 보존·통합했고 제품 코드 충돌은 없었다. 통합 커밋 `aab71e47a9d0dc957430dc8345a4076df73f0f70`에서 전체 pytest를 다시 실행해 **500 passed, 5 skipped in 90.42s**를 확인했다. 추가된 알림 정책 테스트는 오프라인 검사이며 Windows 알림 도구나 게임을 실행하지 않았다. 건너뛴 검사는 동일한 NSIS 컴파일러 통합 5개다.

자체 검수에서는 문자열 ID/context·대상 허용, 외부 URI 권한 제한·OS 예외 격리, 수명주기·중복 실행·포커스 보존을 다시 확인했다. 앞선 `63253f0`의 [Windows CI](https://github.com/misosiruda/bongo-cat-chat/actions/runs/38852585261)는 테스트·대응 소스 검사·미서명 앱 빌드·동결 EXE 오프라인 렌더러·설치 파일 컴파일까지 성공했다. 최신 head의 CI·자동 리뷰와 실제 병합 상태는 [PR #25](https://github.com/misosiruda/bongo-cat-chat/pull/25)의 결과로 확인한다. 실제 Steam 프로필 표시 인수와 공개 릴리스는 이 소스 검수로 완료 처리하지 않는다.

## 2026-10-15: 앱 아이콘과 파비콘

원작 고양이에 보라색 말풍선을 더한 투명 마스터와 앱 로고·Windows ICO·파비콘을 추가했다. [디자인·참조·재생성](design/app-icon.md)에 파일과 생성 프롬프트를 기록했다. 이 검증은 로컬 오프라인 UI와 미서명 검토용 빌드에 한정한다.

- 실제 Qt WebEngine에서 로고 PNG와 파비콘을 로드하고, 창 아이콘의 16·20·24·32·40·48·64·96·128·256px 프레임을 확인했다. 라이트·다크 화면과 16~128px 크기별 밝은/어두운 배경을 캡처해 확인했다. 최초 offscreen GPU 캡처는 context lost로 빈 화면이었으며 검사 프로세스에만 `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`를 지정해 다시 캡처했다. 제품 GPU 설정은 변경하지 않았다.
- WebEngine 파일 허용 목록은 로고와 파비콘 두 파일만 확장했다. 저장소의 다른 파일 및 외부 HTTPS 이미지 차단 유지, JavaScript 콘솔 오류 0개, Steam 작업자 미실행을 확인했다.
- 기존 `tests/test_desktop.py -k test_actual_qt_bridge_history_theme_hide_ime` **1개 통과**. `tests/browser_check.py`는 로컬 Chrome에서 5개 화면 크기, 설정 배치 6개 경우와 모달 갱신 12개 표본 검사를 통과했으며 콘솔 오류는 없었다. 브라우저 검사 서버 두 곳에 신규 이미지 MIME·경로를 추가했다. 전체 테스트 묶음과 별도 스크롤 검사 전체를 다시 실행한 것은 아니다.
- `packaging/build.ps1`로 `dist/icon-preview-20261015/`에 앱·실행기를 빌드하고 `tools/verify_review_bundle.py`로 동봉 자산의 소스 일치·의존성 고지·동결 EXE 오프라인 렌더러를 확인했다. 배포 의존성 감사의 알려진 차단 항목은 0개다.
- `packaging/build-setup.ps1 -TestIdentity -AllowUnsigned`로 `dist/icon-preview-20261015-setup/`에 NSIS 설치 파일을 생성했다. 앱·실행기·설치 EXE에서 아이콘 10개 프레임의 SHA-256이 소스 ICO 프레임과 일치했다. 설치·제거 프로그램은 동일한 ICO로 컴파일했다. 이번에 설치·제거 실행이나 Explorer·작업 표시줄 캐시 갱신을 검증하지는 않았다.

원본 참조, 크기별 비교 이미지, Qt 화면, 빌드·검사 로그는 Git에서 제외되는 `artifacts/icon-design/`에 보관한다. 설치된 앱 교체·버전 상승·공개 릴리스는 수행하지 않았다.

## 2026-10-14: 이슈 #9 설정창 스크롤·깜빡임 대응

[이슈 #9](https://github.com/misosiruda/bongo-cat-chat/issues/9)의 영상에서 설정 내용 아래쪽으로 스크롤하면 제목과 닫기 버튼이 보이지 않는 상태를 확인했다. 수정 전 실제 Qt WebEngine에서도 삭제 확인을 화면에 넣으면 제목·닫기 버튼의 표시 영역 검사가 실패했다. 설정 전체를 스크롤하던 구조를 고정 헤더와 내부 스크롤 영역으로 나누고, 다시 열 때 스크롤·삭제 확인을 초기화했다.

- `tests/test_desktop.py`: 실제 Qt WebEngine·QWebChannel·임시 SQLite에서 1,240×840, 960×540, 최소 창 400×500과 라이트·다크를 조합한 회귀 검사 6개를 추가했다. 제목·닫기·삭제 확인의 실제 좌표와 hit test, 재진입 위치·초점, 초안·기록 보존을 확인했다. 기존 Qt 검사를 포함해 **16개 통과**.
- `tests/browser_check.py`: 로컬 Chrome/Playwright와 합성 대화로 같은 6개 경우를 검사했다. 휠 스크롤 뒤 닫기 버튼의 고정 좌표를 실제 클릭해 닫기, 재진입 후 Esc 닫기·설정 버튼으로 초점 복귀, 검색·초안·대화 스크롤 보존을 확인했다. 기존 1,536×1,024·480×800 검사도 통과했으며 **JavaScript 콘솔 오류 0개**. 화면 캡처는 Git 외부에 보관했다.
- `node --check src/bongo_chat/ui/app.js`, `git diff --check` 통과.

검증 명령은 아래와 같다. 공유 개발 환경의 Python만 재사용하고 `PYTHONPATH`와 작업 디렉터리는 이슈 전용 워크트리로 지정했다. Browser 플러그인이 없는 환경에서 기존 Playwright 검사 경로를 사용했다.

```powershell
$env:PYTHONPATH = Join-Path (Get-Location) 'src'
$env:QTWEBENGINE_CHROMIUM_FLAGS = '--disable-gpu'
C:/Project/bongo-cat-chat/.venv/Scripts/python.exe -m pytest -q tests/test_desktop.py
C:/Project/bongo-cat-chat/.venv/Scripts/python.exe tests/browser_check.py --browser 'C:/Program Files/Google/Chrome/Application/chrome.exe' --output <저장소-외부-캡처-폴더>
node --check src/bongo_chat/ui/app.js
git diff --check
```

게임·Steam 작업자는 시작하지 않았다. 실제 게임 송신·사용자 대화 삭제·업데이트 다운로드·설치판 재빌드·배포는 이 검증에 포함하지 않는다. Qt 오프스크린 실행의 GPU 초기화 경고는 위 JavaScript 오류 검사와 구분한다. 이번 결과는 소스의 UI 회귀 검사이며 공개 dev6 설치 파일이 교체됐다는 의미가 아니다.

### 추가 확인: 닫혔다 열리는 것처럼 보이는 모달

위 레이아웃 검사만으로 영상의 모달 깜빡임까지 해결됐다고 판단할 수 없다. 소스에는 모달을 주기적으로 닫고 다시 여는 처리가 없으며 화면 상태는 600ms마다 갱신한다. 배경 흐림을 제거하기 전 오프스크린 Qt에서 합성 대화를 갱신하며 12.06초 동안 69회 관찰했을 때 `open` 속성 변경·닫힘 표본은 모두 0개였다. 이 결과는 DOM 상태 관찰이며 영상 제보자의 환경을 직접 관찰한 결과가 아니다.

Windows Qt WebEngine에서 `backdrop-filter: blur()`를 사용하는 화면이 깜빡이고 녹화 중 악화됐다는 [별도 앱 개발자의 재현 보고](https://github.com/ankitects/anki/issues/4470)가 있다. 제품의 `dialog::backdrop`에도 같은 효과가 있어 유력한 원인 후보로 보고 제거했다. 설정·참여자 모달은 배경을 반투명 단색으로 어둡게 처리한다. 제품의 GPU 가속 설정은 변경하지 않았으며, 외부 보고만으로 이슈 #9의 원인을 확정하지 않는다.

- `tests/test_desktop.py`: 설정·참여자 모달을 각각 연 채 합성 발언·프로필·업데이트 상태를 6회씩 변경한다. 모달 상태·제목 hit test·초점 유지와 계산된 배경 필터가 `none`인지 확인했다. 앞선 16개를 포함해 **18개 통과**.
- `tests/browser_check.py`: 두 모달에서 합성 발언·프로필 갱신 **12개 표본** 동안 `open` 속성 변경 0개, 헤더 캡처 해시 동일, Esc 닫기를 확인했다. 기존 창 크기·테마 검사도 다시 통과했으며 JavaScript 콘솔 오류 0개다.
- GPU 가속을 끄지 않은 오프스크린 Qt 프레임 캡처는 D3D/Skia context 오류와 검은 프레임으로 실패했다. 그 프레임의 동일 해시는 시각 검증에 사용할 수 없다. 위 Qt 회귀 검사는 `--disable-gpu` 환경의 기능 검사이며, Chrome 캡처 역시 제보 PC의 Qt GPU 깜빡임 해소를 입증하지 않는다.

현재 완료 범위는 의심되는 합성 효과 제거와 기능 회귀 검사다. 설치판 재빌드·배포, 제보 PC의 실제 Qt 창에서 녹화·상태 갱신 중 깜빡임이 사라졌는지 확인하는 인수는 남아 있다.

## 구현과 증거

| 영역 | 이번에 확인한 것 | 증거 수준·한계 |
| --- | --- | --- |
| 실제 연결 | 현재 프로세스·Steam 계정·게임 로비·멤버 대응, 새로 찾은 숨김 사전 조회 | 현재 프로세스 한 곳. 재시작·다른 PC 아님 |
| 실제 프로필 | 이름·스킨·모자 데이터 연결, 관찰 시점 16개 프로필 이미지 합성 | 설치 리소스를 메모리에서 읽음. 게임 화면과 정확한 시각 대조는 미검증 |
| 연결 수명주기 | 로비·계정·PID 생성 시각별 구간과 재검증 구현, 종료 시 Steam Shutdown만 호출 | 전환은 합성 검사. 읽기 시험 전후 동일 게임 로비와 게임 실행 유지 확인 |
| 실제 송신 | 사용자 승인 두 문구를 각각 실제 Qt UI에서 1회 송신 | 총 2회. 아래 API/자기 수신/사용자 확인을 구분 |
| 실제 상대 수신 | 첫 UI 실행에서 상대 메시지 1건 저장, 두 번째에서 12건 표시·저장 | 원문·계정·방 ID는 비공개 DB에만 보관 |
| 영구 기록 | 자기 메시지 각각 1행, 앱 종료 후 SQLite 재열기 검색 각 1건, integrity check `ok` | 운영 장기 보존·대용량 부하 결과 아님 |
| 숨김 | 실제 캐시 읽기 연결. 기록·검색·프로필·새 저장 필터와 실패 시 차단 검사 | 제품 UI와 실제 게임 숨김 조작 대조는 아직 없음. 원본 PoC의 조작 결과와 분리 |
| UI | 실제 Qt/QWebChannel/SQLite 검사 + Chromium 두 창 크기 검사 | 한국어 조합 이벤트는 합성. 실제 OS IME 직접 입력은 미검증 |

읽기 전용 탐색은 주소를 저장하거나 이전 PoC 주소를 재사용하지 않았다. 첫 성공한 독립 탐색은 58.74초, 이어진 관찰은 15초였다. 그 구간의 프로필 16개·숨김 캐시 18개는 서로 다른 모집단이다. 캐시에 이전 참여자가 남을 수 있으므로 캐시 건수를 현재 로비 인원수로 표시하지 않는다. 해당 구간 채팅 콜백은 0개로, 실제 상대 수신 증거는 후속 UI 시험에서 얻었다.

## 사용자 승인 실제 송수신

| 시험 | 명시한 문구 | 실행·결과 |
| --- | --- | --- |
| 첫 승인 | `Bongo Cat Chat 앱 송수신 확인입니다` | UI 보내기 1회, Steam API `accepted`, 자기 수신 후보 병합, 앱 표시, DB 재열기 검색 1건 |
| 사용자 추가 요청 | `이 채팅이 보이면 야옹야옹 해주세요` | UI 보내기 1회, API `accepted`, 자기 수신 후보 병합, 앱 표시, DB 재열기 검색 1건 |

사용자가 현재 로비 시험을 허용했고, 첫 시험 이후 두 번째 문구를 **추가로 직접 요청**했다. 오류에 따른 자동 재전송이 아니다. 각 시험은 승인한 계정·로비·PID 생성 시각을 비공개 계획과 다시 비교했다. 보내기 전에 일회용 시도 표식을 기록했으며 같은 계획을 다시 실행하면 거부한다. 실제 UI는 오프스크린 Qt WebEngine에서 제품 `app.js` → QWebChannel → Controller → 작업자 → Steam으로 실행했다.

두 번째 요청 후 사용자가 **“채팅 잘 떴어”**라고 확인했다. 이는 게임 채팅 표시의 **사용자 확인**이며 상대 PC 화면을 도구로 직접 검사한 증거는 아니다. 두 번째 송신 후 45초 동안 상대 메시지 12건을 앱에서 표시·저장했으나 `야옹야옹`이 포함된 응답은 0건이었다. 따라서 그 특정 응답을 수신했다고 기록하지 않는다. 읽음 표시는 구현하지 않았다.

두 실행 모두 목적지·게임 프로세스가 유지됐고 앱 종료 후 게임이 실행 중이었다. 별도의 읽기 전용 종료 시험에서는 게임 메모리의 현재 로비가 종료 전후 같은지도 확인했다. 앱이 받기 전이나 실행을 종료한 동안의 대화를 복원하지 않는다.

## 오프라인 검사

### 2026-10-14 스크롤 회귀 수정

main `2cc8348`을 기준으로 정렬한 `fix/chat-scroll-history` 워크트리에서 다음 동작을 가상 메시지와 제품 렌더러로 검증했다. 기존 연결 초기화·Meow 필터를 유지했다. 실제 게임 송수신·상대 화면·설치된 개발판 인수를 뜻하지 않는다.

| 항목 | 결과와 검증 범위 |
| --- | --- |
| 읽던 위치 | 최신 100개 범위에서 새 수신 5개가 와도 같은 메시지·화면 내 위치 유지 |
| 수동 최신 도착 | 1,280×800·480×800에서 새 메시지 표시와 이동 버튼 해제 |
| 고정 이동 버튼 | 대화 중간에서 접근하고 실제 최신 메시지의 맨 아래로 이동 |
| 기록 끝 | 정확히 100개일 때 이전 기록 버튼 숨김, 빈 페이지로 이동하지 않음 |
| 연속 기록 | 위로 스크롤하면 이전 기록 추가, 1,000개 범위의 아래쪽에서 다음 범위 연결 |
| 과거 열람 중 수신·전송 | 범위 밖의 새 수신 안내, 내 전송 후 최신 구간과 상태 표시 |
| 방·검색 | 방 복귀·검색 해제의 범위와 메시지 위치 복원, 검색 대상 뒤의 대화 표시 |
| 숨김·격리 | 대화와 신규 표시에서 숨김 상대 제외. 다른 계정·로비·만료 기록·기존 Meow 기록을 메타데이터에서도 제외 |

실행한 검사:

- `python -m pytest -q`: 최신 main과 결합한 전체 **305개 통과**. 실제 Qt WebEngine·QWebChannel의 새 스크롤 검사, Meow 메타데이터 회귀 검사와 기존 제품 검사를 포함한다. `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`인 오프스크린 환경에서 실행했다. 초기 기준의 별도 실행에서 GPU mailbox 진단이 출력됐으며 테스트 실패나 제품 JavaScript 오류로 판정하지 않았다.
- `python tests/browser_scroll_check.py --browser <로컬 Chromium> --output <외부 검증 폴더>`: 가상 기록 최대 1,250개로 **7개 흐름 통과**, 콘솔 오류·경고 없음.
- `python tests/browser_check.py --browser <로컬 Chromium> --output <외부 검증 폴더>`: 기존 1,536×1,024·480×800·1,240×840·960×540·400×500 화면 검사, 설정 배치 6개 경우·모달 갱신 12개 표본 통과.
- `node --check src/bongo_chat/ui/app.js`, `git diff --check`: 통과.

PR 게시 전 로컬 검수에서 지연된 조회 응답이 이미 읽은 메시지의 표시를 다시 켜는 경우를 추가로 재현했다. 읽지 않은 상대 메시지의 최대 순번 `unseen_seq`를 현재 UI 확인 순번과 비교하도록 수정했다. `tests/test_scroll_desktop.py`에서 실제 QWebChannel 응답을 보류하고 수동 최신 도착·다시 위로 이동·응답 해제를 수행한 회귀 검사가 통과했다.

이 추가 수정 후 `python -m pytest tests/test_core.py tests/test_desktop.py tests/test_scroll_service.py tests/test_scroll_desktop.py -q` **91개 통과**, 스크롤 브라우저 검사 **7개 흐름 재통과**, JavaScript 구문 검사 통과를 확인했다. 위의 전체 305개 결과는 추가 수정 전 기준이며, 최신 코드의 영향 범위는 이 별도 결과로 구분한다.

새 창 크기·긴 메시지·실제 Windows 입력·설치 패키지와 실사용 Steam 연결의 조합은 추가 인수 범위다. DB schema와 송신 API 변경이 없어 이전 코드로 복귀해도 저장 기록을 변환할 필요는 없다. 화면 정책과 조회 계약은 같은 앱 묶음으로 반영해야 한다.

- `tests/test_core.py`: 엄격한 UTF-8 JSON·채널·길이·제어문자 검사, 원본 한글 52바이트의 해시, 자기 수신 순서·반복 발언·앱 이벤트 중복, 계정·로비·구간 분리, 숨김·미확인·오래된 표본, 저장 실패, 30일 보관, 직접 삭제, 230건 페이지 조회, 송신 직전 재검증.
- `tests/test_callback.py`: 네이티브 콜백 메모리를 해제 시 덮어써도 복사된 본문과 앱 UUID만 남는지 검사.
- `tests/test_memory.py`: 이전 프로세스 주소를 읽기 전에 차단, 읽기 실패와 빈 목록 구분, 선언된 필드 수를 넘어서 다른 타입의 메타데이터를 읽지 않는지 검사.
- `tests/test_desktop.py`: 실제 Qt 렌더러·QWebChannel·SQLite에서 한글/HTML처럼 생긴 본문을 텍스트로 표시, 테마·초안·사이드바·합성 IME·숨김 DOM 제거, JavaScript 콘솔 오류 검사.
- `tests/browser_check.py`: 1,536×1,024 및 480×800 Chromium 화면, 합성 대화 48건, 라이트·다크·시스템, 테마 전환의 초안·스크롤 보존, 사이드바·검색·숨김·조회 실패·합성 IME. 검사 전용 로컬 전송 대역이며 실제 Steam 검사가 아니다.

실행 명령과 최종 수치는 [식별정보 없는 결과 JSON](evidence/2026-10-13-product-validation.json)에 기록한다. 초기 시안의 검사 수를 제품 검사에 더하지 않는다.

출하 전 로컬 검수에서 로비 변경 응답과 추가 입력이 겹치는 초안 혼입, 삭제 확인 중 계정 변경, 조회 실패 후 이전 상대 대화 잔류를 수정했다. 실제 QWebChannel 응답 하나를 지연한 Qt 검사에서 이전 방 입력은 원래 방에 저장되고 새 방의 저장된 초안만 새 송신 요청에 들어가는지 확인했다. 이 검사의 송신은 로컬 큐까지만 실행하고 네이티브 작업자는 시작하지 않았다. 다른 방 삭제 중 자기 수신 대응 보존, 저장 성공 메시지의 미저장 중복 표시 방지, 생성에 실패했던 저장 세션 복구도 추가 검사했다. 수정 후 전체 `pytest` **49개**, JavaScript 문법·Python 컴파일, 두 창 크기의 브라우저 검사가 통과했다. 이어 보관 방 삭제 후 현재 방으로 돌아오는 사례를 추가하고 영향 범위 Qt 검사 **5개**가 통과했다. 나머지 45개는 동일 코드·환경의 결과를 재사용하며 중복을 제외한 검사 사례는 50개다. 추가 실제 송신은 하지 않았다.

PR #4의 최초 코드·보안 자동 리뷰는 `57dd8c2`를 대상으로 모두 완료됐다. 코드 리뷰의 P2 지적에 따라 저장 장애 후 복구 메시지가 미저장 메시지보다 먼저 표시되는 문제를 수정했다. 수정 전 회귀 검사 4개에서 순서 역전을 재현했고, 커밋된 SQLite 순번에 미저장 구간을 연결한 뒤 같은 검사들이 통과했다. 수신 시각 동일·역행·증가, 두 번의 장애 구간, 검색으로 기준 메시지가 제외되는 경우를 포함한다. 실제 Qt에서는 미저장 메시지가 목록 첫 행일 때 검색 결과에서 대화로 이동, 이전 100건 페이지, 최신 페이지 복귀도 확인했다.

수정 후 `.venv/Scripts/python -m pytest -q tests/test_core.py tests/test_desktop.py` **50개**와 JavaScript 문법·Python 컴파일 검사가 통과했다. 변경하지 않은 콜백·메모리 검사 4개는 앞선 결과를 재사용해 현재 고유 사례는 **54개**다. 오프스크린 Qt 종료 중 GPU context 경고와 JavaScript 콘솔 오류 검사는 구분한다. 수정 커밋의 검증은 로컬 재검증이며 최초 자동 리뷰가 최신 수정본까지 검사했다고 표현하지 않는다.

## 2026-10-14 클릭 울음 제외

사용자의 클릭 울음 숨김 요청에 따라 신규 수신·저장과 기존 대화·검색·미저장 표시에서 해당 문구를 제외했다. 기존 저장 행과 DB 스키마는 유지한다. 게시된 dev6 설치본에 반영된 결과로 해석하지 않는다.

- **게임 정적 분석:** 설치 빌드 `25902419`의 `Vfx.CatSpeech.get_MeowText`, `SendSpeech`, `SteamMultiplayer.SendSpeech`, `LobbyMessage` 필드를 읽었다. 빈 입력이 번역된 울음으로 바뀌며 일반 채팅과 같은 채널·본문만 전달되고 자동 울음 표시가 없음을 확인했다. 게임 DLL을 실행하거나 변경하지 않았다.
- **번역 리소스:** 설치된 `BongoCat` 테이블의 항목 `4796346370`에서 27개 언어·원문 19개·대소문자 통합 후 18개 문구를 확인했다. 장면과 고양이 프리팹의 `CatSpeech` 직렬화 데이터에서도 같은 항목 키를 확인했다. 필요한 울음 문구·빌드·DLL 해시만 [번역 기준 파일](../tests/fixtures/meow-localizations.json)에 기록하며 게임 바이너리·이용자 대화·식별자는 포함하지 않았다.
- **회귀 검사:** [울음 필터 검사](../tests/test_meow_filter.py)는 전체 언어, 일반 문장의 보존, 자기/상대 콜백 해제와 정상 수신 연속 처리, 저장 실패 시 미저장 노출 방지, 기존 DB 재열기·검색·100개 페이지 경계를 확인한다. 실제 Steam 호출은 사용하지 않는다.
- **실행:** `.venv/Scripts/python -m pytest -q tests/test_meow_filter.py tests/test_core.py tests/test_callback.py tests/test_desktop.py` → **114 passed**. Qt WebEngine GPU context 경고가 출력됐으며 검사 실패는 없었다.
- **출하 후보 재검증:** 최신 `main`의 `845c264`를 기준으로 울음 필터 변경만 옮긴 워크트리에서 Python 3.13.3으로 `C:/Project/bongo-cat-chat/.venv/Scripts/python -B -m pytest -q tests/test_meow_filter.py tests/test_core.py tests/test_callback.py tests/test_desktop.py`를 실행해 **114 passed (25.09s)**를 확인했다. 병행 중인 연결 초기화 변경은 포함하지 않았으며 Qt GPU 경고와 실제 화면 인수는 구분한다.
- **미검증:** 실제 게임 클릭·언어 전환·새 설치 파일 빌드/배포는 실행하지 않았다. 자동과 동일한 문구를 직접 입력하면 함께 숨겨지며, 이후 게임의 번역 변경은 목록 재확인이 필요하다.

## 패키징과 남은 인수

PyInstaller 묶음의 첫 실행은 `QtCore` DLL 로딩 오류로 실패했다. 진단용 콘솔 빌드에서 실제 오류를 확인했고, 빌드 PATH의 다른 도구가 제공한 ICU DLL이 잘못 수집된 것을 찾았다. 이 파일을 제외한 실행은 통과했다. 최종 빌드는 Windows와 빌드 Python 경로만 사용해 다시 분석하며, 예상하지 않은 ICU·게임 바이너리 동봉을 검사한다. 일반 배포 의존성 이용 조건 검토는 별도다.

고양이 이미지의 첫 패키징 시험은 0개 합성으로 실패했다. CPU 메타데이터와 UnityPy가 간접 import하는 `fmod_toolkit`의 DLL이 누락돼 있었다. PyPI 의존성의 파일을 패키징에 포함한 뒤 최종 EXE에서 **연결 ready·16개 프로필 중 16개 이미지 합성·읽기 전용 송신 차단·상대 메시지 3건 저장·JavaScript 오류 0개**를 확인했다. 게임의 DLL·추출 이미지를 동봉한 것이 아니다.

실제 읽기 전용 시험 당시 묶음은 614,617,346바이트였다. 출하 검수 수정본은 별도 `dist/reviewed/BongoCatChat`에 다시 빌드했으며 614,619,087바이트다. 두 묶음의 해시를 [결과 JSON](evidence/2026-10-13-product-validation.json)에 구분한다. 수정본의 세 UI 파일은 소스와 해시가 일치한다. 한글·공백이 있는 별도 로컬 경로에 다시 설치하고, 개발 도구가 없는 PATH와 설치 폴더를 작업 디렉터리로 사용해 EXE를 실행했다. 오프라인 렌더러 검사는 종료 코드 0으로 통과했다. 제거 후 EXE·의존 파일이 삭제되고 대화 DB·시험용 별도 파일은 보존됐다. 시작 메뉴 바로가기는 생성하지 않았다. 현재 PC의 이 결과와 **개발 도구가 없는 별도 Windows PC** 인수는 구분한다. 수정본 EXE의 실제 Steam 연결은 다시 시험하지 않았다.

메시지 순서 지적을 반영한 묶음은 `dist/review-fix/BongoCatChat`에 별도로 빌드했고 **614,619,784바이트**다. 이 묶음에서도 UI 소스 해시 일치, 한글·공백 경로 설치, 개발 도구를 제외한 PATH의 오프라인 EXE 종료 코드 0·JavaScript 오류 0개, 제거 후 DB·별도 파일 보존을 다시 확인했다. 게임 연결·송신은 다시 실행하지 않았으며 최초 실제 연결 묶음과 이 수정본의 해시·검증 범위를 JSON에서 분리한다.

출하 검수 중 기본 출력 폴더 재빌드는 기존 개발판이 실행 중이어서 DLL 잠금으로 실패했다. 실패 때 지워진 동일 버전 의존 파일 60개를 복구했고 기존 파일을 덮어쓰거나 실행 중인 창을 종료하지 않았다. 빌드 전에 해당 출력 폴더의 앱/렌더러 실행을 검사하는 방어를 추가했으며 실제 실행 중인 묶음에서 PyInstaller 시작 전 거부됨을 확인했다. 수정본은 다른 출력 폴더에 빌드해 설치·실행·제거를 검증했다.

개발판 UI의 검증 환경은 Windows 11, 실제 오프스크린 Qt WebEngine과 로컬 Chromium이다. Browser 플러그인이 없어 Playwright를 사용했으며 서버는 시험 중 `127.0.0.1`의 임시 포트에만 열렸다. 제품은 이 서버를 사용하지 않는다.

| UI 확인 | 결과 | 확인 근거 |
| --- | --- | --- |
| 페이지·제목 | 통과 | 실제 제품 HTML과 개발판 제목 |
| 빈 화면·오류 덮개 | 통과 | 대화 DOM 및 화면 캡처 직접 확인 |
| 콘솔 | 통과 | JavaScript 오류 0개. 오프스크린 Qt의 GPU 경고는 별개 |
| 테마·검색·초안·스크롤 | 통과 | 설정 변경·시스템 밝기 변경·검색·합성 IME 이후 상태 비교 |
| 숨김·실패 | 통과 | 숨김 후 메시지·새 메시지 안내 제거, 미확인 상태 전송 차단·연결 표시 |
| 좁은 창 | 통과 | 480×800에서 메뉴·서랍·입력창 접근 |

테마의 시스템 미디어 이벤트를 즉시 단정하던 시험은 비동기 상태 대기로 고쳤고, 실패 시에도 브라우저·SQLite를 닫도록 검사 도구를 수정했다. 디자인과 비교해 두 열 구성·보라색 강조·테마·사이드바를 유지했다. 시험 화면의 기본 윤곽은 합성 프로필이며 실제 게임 외형 확인을 대신하지 않는다. 캡처는 Git 외부에 둔다.

미검증 항목:

- 순정 게임 설치·다른 PC·다른 게임/Mono/Steam 버전.
- 실제 게임·Steam 재시작, 시작/종료 순서, 계정 교체, 네트워크 재연결.
- 실제 로비 이동·빠른 A→B→A 전환, 같은 방 재입장 후 지연 이벤트.
- 제품 UI에서 실제 숨김·해제, 숨김 중 송수신·재시작·게임 업데이트 호환성.
- 실제 Windows 한글 IME 직접 입력, 게임 화면의 이름·고양이 외형 대조와 특수 외형.
- 장시간 실행·대량 누적·실제 디스크 고갈·강제 종료 중 SQLite 복구.
- 별도 깨끗한 Windows PC의 설치·실행·삭제, 시작 메뉴 바로가기, 코드 서명·설치 마법사.
- 일반 배포 채택·개발자 연락·소스 라이선스·암호화/백업·전체 채팅 끄기/언어 필터 정책.

현재 dev6은 채팅·숨김·로비·프로필 기능 계약과 네이티브 ABI·실행 중 내부 구조를 확인한 경우 연결한다. 관리 DLL 전체 해시가 달라져도 관련 기능이 같으면 허용한다. 미확인 구조는 상대 대화와 송신을 막는다. [기능별 업데이트 검사 기록](game-update-compatibility.md)은 이전 빌드의 파일 해시 방식과 구분한다.

## 2026-10-14 모자 위치 수정

사용자가 제공한 게임·채팅 앱 비교 화면에서 모자가 몸통과 겹치는 문제를 확인했다. 기존 합성은 256×256 스킨 두 장과 모자를 같은 좌표에 순서대로 덮었다. 설치 리소스의 로비 고양이 프리팹을 읽으면 세 레이어 크기는 각각 128×128이고 몸통·앞발 위치는 약 `(-6.3, 9.8)`, 모자는 `(10, 45)`다. 256픽셀 원본 기준 상대 이동은 오른쪽 32.6픽셀·위쪽 70.4픽셀이며, 합성은 각각 33·70픽셀로 반올림한다. 자식 순서는 몸통 → 모자 → 앞발이다.

`avatars.py`는 이 배치와 순서를 설치 리소스에서 읽고 모자를 이동한 전체 영역을 정사각형 PNG로 축소한다. 아이템별 보정값이나 게임 이미지를 코드·배포물에 추가하지 않았다. 배치가 누락·중복되거나 회전·배율·앵커·레이어 크기가 지원 범위를 벗어나면 합성을 보류한다.

- `tests/test_avatars.py` **20개 통과**: 상대 좌표·Y축 변환·자식 순서, 모자와 앞발의 겹침 순서, 위쪽 이미지 경계 보존, 모자 없는 스킨의 픽셀 유지, 잘못된 배치·스프라이트 거부, 비동기 합성과 PNG 캐시를 합성 자료로 검사했다.
- `python -B -m pytest -q tests/test_avatars.py tests/test_core.py tests/test_desktop.py` **75개 통과**. 기존 채팅 코어와 오프스크린 Qt/QWebChannel/SQLite 검사를 포함한다. 워크트리를 작업 디렉터리로 사용하고 기존 개발 환경의 Python을 실행했다.
- 실제 설치 리소스의 `FireCat`·`SatanicIncarnation` 조합을 기존 방식과 수정 방식으로 합성해 제보와 같은 겹침을 재현하고 수정 후 위치를 이미지로 대조했다. 게임에서 새 메시지를 보내거나 실행 중인 앱을 교체한 시험이 아니다.
- 실제 `Avatars` 작업자에서도 같은 스킨과 모자 3종·모자 없음의 **4개 조합**이 모두 PNG로 합성됐고 `stage=ready`, 오류 없음으로 종료했다. Steam 작업자를 시작하지 않은 별도 오프라인 Qt 창에서 수정 PNG의 256×256 디코딩·대화 DOM 표시·JavaScript 오류 0개를 확인했다. 오프스크린 창 캡처에는 GPU context 오류가 발생했으므로 캡처 성공이나 실제 설치판 화면 인수로 기록하지 않는다.
- 비교 PNG는 Git에서 제외한 워크트리의 `research/private/2026-10-14-avatar-alignment/`에만 보관한다. 제보 화면의 다른 이용자 이름·대화·계정·로비 정보와 게임 그림을 커밋하지 않는다.

실행 중인 설치판에는 아직 반영하지 않았다. 모든 스킨·모자 조합, 회전·반전·동작·효과, 설치 파일 재빌드·업데이트 적용 및 실제 앱에서의 사용자 확인은 이 검증에 포함하지 않는다.

## 2026-10-14 초기 연결과 숨김 동기화 분리

[D-021](decisions.md#d-021-로비-연결과-숨김-동기화를-분리한다)에 따라 Steam 로비 발견·초안 입력, 실제 게임 로비 검증, 사용자별 숨김 확인을 분리했다. 이 절은 후속 소스와 별도 로컬 빌드의 검사이며 공개 dev6 설치본을 교체하거나 새 릴리스를 게시한 기록이 아니다. [식별정보 없는 측정·소스 지문·빌드 근거](evidence/2026-10-14-startup-latency.json)를 함께 본다.

현재 PC에서 변경 전 소스의 초기화 단계를 직접 측정한 결과 `ready`까지 61.55초, 주소 탐색 57.86초, 실제 숨김 사전 읽기 0.014초였다. 첫 측정은 Qt와 이미지 렌더링을 제외했다. 직접 타입 조회를 도입하기 전 검색 방식의 실제 작업자는 이미지 준비를 활성화한 읽기 전용 시험에서 로비 발견 0.81초, 실제 로비 검증·숨김 동기화 완료 33.41초, 세 검색 단계 11.19초·10.77초·10.42초였다. 최대 상태 갱신 간격은 0.81초였다. Qt 창 시작을 포함한 앱 전체 실행 시간이나 여러 PC의 성능 보장은 아니며 각 환경에서 반복 냉시작 측정은 남아 있다.

대용량 검색은 `MemoryScan.exe`로 옮겼고 Python이 기존 메타데이터·관리 도메인·루트 구조와 게임 프로세스 수명을 다시 확인한다. 검색 결과와 실제 게임 로비를 얻기 전에는 전송을 허용하지 않는다. 숨김 조회만 실패한 경우 상대 표시·신규 저장을 보류하면서 검증된 송신 경로는 유지한다. 이 시험에서는 실제 송신을 하지 않았다.

실행한 검사:

```powershell
.venv/Scripts/python -m pytest -q
node --check src/bongo_chat/ui/app.js
.venv/Scripts/python -m compileall -q src tools/probe_startup.py
.venv/Scripts/python tools/probe_startup.py --timeout 150 --avatars
.venv/Scripts/python tests/browser_check.py --browser 'C:\Program Files\Google\Chrome\Application\chrome.exe' --output artifacts/startup-ui
powershell -NoProfile -ExecutionPolicy Bypass -File packaging/build.ps1 -OutputRoot dist/early-lobby-connection
git diff --check
```

- 전체 `pytest` 181개가 85.38초에 통과했다. 실제 컴파일된 검색기의 합성 버퍼와 Python 기준 결과를 비교해 정렬·별칭·중첩·청크 경계·후보 상한을 확인했다. 잘못된 응답, 프로세스 수명 변경, 탐색 취소 시 자체 검색기 종료, 탐색 실패 시 Steam 유지도 검사했다.
- 서비스·Qt 검사는 로비 발견 중 초안 작성과 유지, 검증 전 송수신 차단, 숨김 조회 실패 중 검증된 송신 준비와 자기 수신 병합, 확인된 상대만 표시·저장, 로비 변경 시 이전 요청 폐기를 확인했다. 모의 송신과 실제 상대 게임 화면을 구분한다.
- Chrome의 1,536×1,024 및 480×800 검사가 통과했고 JavaScript 오류는 0개였다. 로비 확인 중 상태의 합성 화면을 직접 확인했다. 실제 게임 대화나 사용자를 화면 자료로 저장하지 않았다.
- 별도 PyInstaller 빌드에 검색기가 포함됐고 컴파일한 검색기와 SHA-256이 일치했다. 개발 도구를 PATH에서 제외한 오프스크린 Qt에서 `--offline --smoke-report`와 `--read-only --connection-report`가 각각 종료 코드 0으로 통과했다. 실제 읽기 전용 연결은 `ready`, 프로필·렌더링 12개, JavaScript 오류 0개, 저장 메시지 0개, 송신 비활성으로 확인됐다. 별도 데이터 폴더를 사용했다.
- 소스 진단의 송신·본문 해석·DB 생성·로비 변경·메모리 쓰기는 모두 0이었다. 검사 종료 후 게임이 유지됐고 남은 검색기 프로세스는 0개였다.

실제 새 송신·상대 화면, 숨김·해제 및 로비·계정 전환, 순정 설치·다른 PC·장시간 실행은 이번 변경에서 검증하지 않았다. 설치된 앱과 공개 릴리스는 변경하지 않았다.

## 2026-10-14 Mono 타입 목록 직접 조회로 초기화 단축

앞선 33.41초는 실제 로비 검증을 위한 전체 메모리 검색 대기였다. 상세 측정에서는 세 단계가 약 5.16 GiB를 읽었고 읽기 호출에 약 22.83초, 패턴 비교에 약 4.60초를 사용했다. 숨김 사전 조회 자체를 늦추는 것으로 해결되지 않아 직접 타입 조회를 도입했다. [측정 및 소스 지문](evidence/2026-10-14-catalog-startup.json)은 이전 검색기 기반 빌드 기록과 구분한다.

- 지원 Mono의 로드된 어셈블리 목록, 이미지별 타입 캐시, 타입별 도메인 vtable을 읽어 전체 메모리 검색 세 단계를 정상 경로에서 제거했다. 같은 게임 프로세스에서 기존 검색과 타입·vtable 위치가 같음을 대조했다. 주소는 출력·파일 저장하지 않았다.
- 게임 로비 대조와 숨김 필터를 유지한다. 두 탐색 방식 모두 기존 필드·정적 루트·같은 관리 도메인 검증을 통과해야 한다. 직접 조회가 초기화·동시 변경으로 실패하면 제한된 검색으로 대체하지만, 로드된 접근자 코드 불일치·프로세스 변경·취소는 우회하지 않는다.
- 고양이 이미지의 자원 해석은 검증 완료 상태를 발행한 뒤 시작한다. 빠른 타입 조회와 이미지 해석이 동시에 Python 실행 시간을 경쟁하던 지연을 제거했다.
- 실제 작업자를 새 프로세스로 세 번 실행했다. 아바타 기능을 켠 읽기 전용 조건에서 로비 검증·숨김 완료는 **0.7915 / 0.7162 / 0.7131초**, 상대 수신 허용 조건 성립은 **0.9947 / 0.9185 / 0.9227초**였다. 직접 탐색은 **0.0267~0.0307초**였고 전체 검색은 실행되지 않았다. Qt 시작 전 단계부터 잰 앱 전체 실행 시간은 아니다.
- 별도 데이터 폴더의 오프스크린 소스 Qt 앱은 import 전부터 검증·숨김 완료 화면까지 **2.811초**였다. 실제 게임 상태를 읽었지만 Steam 어댑터는 송신과 콜백 본문 해석을 차단했다. 저장 메시지·JavaScript 오류 모두 0개였다. 합성 데이터 검사와 구분하며 최종 설치 EXE의 성능으로 확대하지 않는다.
- 최종 `.venv/Scripts/python -m pytest -q`는 **208 passed in 81.88s**였다. 타입 목록 순환·중복·다른 이미지·크기 제한·도중 변경, vtable의 클래스·도메인 불일치와 변경, 접근자 코드 불일치, 취소·시간 제한, 대체 검색의 공통 검증을 검사했다. 작업자 검사는 일반 모드 송신 가능 상태가 이미지 시작 전에 발행되고 읽기 전용 모드는 계속 차단되는지 확인했다.

이번 변경에서는 실제 메시지 전송·상대 화면·게임 재시작·숨김/로비 전환을 시험하지 않았다. 세 작업자 시험은 같은 실행 중인 게임과 같은 PC를 사용하므로 반복 냉시작 또는 모든 환경의 1초 보장이 아니다. 새 설치 파일 빌드·기존 설치 교체·릴리스 게시도 수행하지 않았다. 앞 절의 EXE 검사는 이번 직접 조회 코드가 들어가기 전 결과다.

## 2026-10-14 최신 main 통합 후 출하 후보 검수

`97a6052`의 모자·설정창·클릭 울음 필터를 반영한 뒤 초기 연결 변경을 검수했다. 최종 런타임 커밋은 `e4e720b`이며, 아래 결과는 앞 절의 208개 검사와 별도다. [검증 데이터](evidence/2026-10-14-startup-shipping.json)에 실행 명령·커밋·런타임 트리·묶음 해시를 기록했다.

- 전체 `pytest`는 **285 passed, 1 failed (113.38s)**였다. 실패는 작은 창의 설정창 스크롤 가시성 검사 `test_settings_close_stays_reachable_after_scroll_and_reopen[light-size2]`의 Qt 대기 시간 초과다. GPU context 경고가 있었지만 직접 원인은 확정하지 못했다. 제품 코드 변경 없이 Qt 검사 전체를 재실행해 **19 passed (28.04s)**를 확인했다.
- 로컬 화면 검수에서 설정 안내가 이전의 숨김 실패 시 송신 차단 정책을 설명하는 것을 발견해 현재 동작으로 정정했다. 수정 후 Qt 검사 전체 **19 passed (28.64s)**와 브라우저 검사 5개 창 크기, 설정 배치 6개 경우, 모달 갱신 12개 표본이 통과했다. GPU 경고는 남았고 JavaScript 콘솔 오류는 0개다. 전체 검사가 한 번에 모두 성공했다고 표현하지 않는다.
- JavaScript 문법, Python 컴파일, diff 공백 검사가 통과했다. 합쳐진 최종 diff에서 탐색 취소·읽기 핸들 소유권·지원 ABI 제한·목적지 재검증·미확인 상대 본문 차단을 확인했다.
- 새 소스 작업자 1회는 로비 발견 **0.6097초**, 검증·숨김 완료 **0.7847초**, 상대 수신 허용 **0.9782초**였다. 직접 조회 **0.0329초**, 전체 검색 0회이며 송신·본문 해석·DB 생성·게임 쓰기·로비 변경은 0이다. 같은 실행 중인 게임/PC이며 Qt 시작 시간을 포함하지 않는다.
- `dist/connection-reviewed`에 최종 직접 조회 코드를 포함한 PyInstaller 개발용 묶음을 빌드했다. 포함된 설정 HTML·검색기와 소스/컴파일 산출물의 SHA-256 일치를 확인했다. 버전은 기존 `0.1.0.dev7`을 유지하며 새 릴리스로 게시하지 않았다.
- 개발 도구를 PATH에서 제외한 오프스크린 EXE의 오프라인 진단과 읽기 전용 실제 연결 진단이 종료 코드 0으로 통과했다. 연결은 `ready`, 프로필·렌더링 각 11개, 송신 비활성, JavaScript 오류 0개였다. 격리된 비공개 DB에 자연 수신 메시지 1건이 저장됐으며 원문·계정·방 식별자는 읽거나 게시하지 않았다. 빌드에는 미사용 QML assetdownloader 플러그인 및 `fmod.dll` 탐색 경고가 있었고 런타임 진단 실패는 없었다.

실제 송신·상대 화면, 실행 파일의 최초 화면까지 시간, 게임 재시작/냉시작, 숨김·로비·계정 전환, 다른 PC·순정 설치·장시간 실행은 미검증이다. 기존 설치본과 공개 릴리스는 변경하지 않았다. 자동 코드·보안 리뷰와 병합 여부는 이 로컬 검증 기록으로 대신하지 않는다.

## 2026-10-15 복수 Steam 게임 실행 시 로비 탐색 수정

사용자는 Bongo Cat과 다른 Steam 게임을 함께 실행하면 로비를 찾지 못한다고 제보했다. 기존 소스는 `GetFriendGamePlayed`의 App ID가 Bongo Cat이어야 로비를 인정했고, 그 조건을 통과해야 메모리 탐색을 시작했다. 따라서 다른 게임이 보고되면 Bongo Cat의 실제 로비를 읽을 기회도 없었다. [D-024](decisions.md#d-024-여러-steam-게임을-실행해도-bongo-cat의-로비를-직접-확인한다)에 따라 탐색 시작을 친구 게임 정보에서 분리하고 `LobbyData.Current`와 Steam 자기 참여를 연결·송신의 기준으로 사용한다.

검사 대상은 `6ff190985cca23bac67b158c514cef0005f14fda`에서 수정한 로컬 소스다. 원본 채팅·식별자·메모리 주소를 검증 기록에 포함하지 않는다.

- **수정 전 합성 재현:** 다른 게임·빈 친구 게임 정보·오래된 로비 정보와 탐색 시작/실패 상태를 포함한 검사에서 17개 실패, 54개 통과를 확인했다. 사용자 PC의 실제 두 게임 실행을 재현한 결과는 아니다.
- **수정 후 관련 검사:** `tests/test_core.py`, `test_worker.py`, `test_memory.py`, `test_environment.py`, `test_callback.py`, `test_mono_catalog.py`의 **141개가 통과**했다. Bongo Cat 로비만 조회·모의 송신, 다른 게임 정보 변경 시 연결 구간·초안 유지, 로비 없음/읽기 실패 시 보조 정보로 대체 금지, 자기 참여 해제와 로비·계정·프로세스 경합 차단, 메모리 탐색의 15초 재시도와 콜백 비우기를 확인했다.
- **현재 게임의 실제 읽기 전용 연결:** 수정 전 0.7486초, 수정 후 **0.5781초**에 로비 검증·숨김 동기화를 완료했다. 이때는 기존 코드도 연결됐으므로 제보된 복수 게임 오류의 실제 재현 증거로 취급하지 않는다.
- **실제 연결에 다른 게임 정보만 대입한 진단:** `Steam.reported_game`의 반환값만 합성 `(999, '0')`으로 바꾸고 실제 `tools/probe_startup.py --timeout 10` 작업자를 실행했다. 실제 Bongo Cat 메모리·Steam 계정·자기 참여 조회를 통해 `searching_lobby → ready`로 전환했고 **0.6910초**에 로비 검증·숨김 동기화를 완료했다. 실제 다른 게임을 추가 실행한 검사는 아니다.
- 위 두 수정 후 진단의 송신·채팅 본문 해석·DB 생성·로비 변경·게임 메모리 쓰기는 모두 0이었다. 게임 프로세스는 검사 종료 후에도 유지됐다. 측정은 Qt 창·아바타 준비를 제외한 같은 PC의 실행 중 게임 기준이다.
- **기본 환경 전체 검사:** `pytest -q`는 **411 passed, 1 failed, 5 skipped (115.21s)**였다. 실패는 설정창 스크롤 가시성 검사 `test_settings_close_stays_reachable_after_scroll_and_reopen[light-size1]`의 Qt 대기 시간 초과다. GPU context 경고가 함께 발생했다. 설정창의 여섯 경우만 다시 실행하면 4개 통과·2개 실패였고 `light-size2`도 시간 초과가 발생했다.
- **UI 실패 분리 검사:** 수정 전 HEAD의 추적 소스를 `artifacts/multi-game-head-baseline`에 추출해 같은 설정창 검사 6개를 실행하면 모두 통과했다. 수정 후 소스에서 검사 프로세스에만 `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`를 추가해도 **6개 모두 통과**했다. 기본 GPU 경로의 실패 원인은 확정하지 않았고 앱의 GPU 설정이나 UI 구현을 변경하지 않았다.
- **GPU 가속을 끈 테스트 프로세스의 전체 재검사:** `QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu` 조건에서 `pytest -q --tb=short --show-capture=no -rs`는 **412 passed, 5 skipped (97.02s)**였다. 건너뛴 5개는 `BONGO_TEST_NSIS_PATH`가 지정되지 않은 실제 NSIS 컴파일러 통합 검사다. 이 결과를 기본 GPU 환경의 전체 통과로 확대하지 않는다.
- **정적 검사:** 변경한 Python 소스·테스트의 `compileall`, `node --check src/bongo_chat/ui/app.js`, `git diff --check`가 통과했다.

아래 후속 시험에서 실제 두 게임 동시 실행 상태를 확인했다. 두 게임의 실행 순서·추가 실행·종료, 로비 이동·계정 전환, 메시지 송신·상대 화면, 다른 PC·순정 설치·장시간 인수는 남아 있다. 이 최초 소스 진단 시점에는 새 설치 파일 빌드·기존 설치 교체·공개 배포를 수행하지 않았다. 이후 출하 후보 버전을 `0.1.0.dev11`로 지정했다.

### 실제 Bongo Cat + Marvel’s Spider-Man Remastered 동시 실행 확인

같은 날 사용자가 스파이더맨 리마스터를 직접 실행한 뒤 읽기 전용 비교를 수행했다. `BongoCat.exe`와 `Spider-Man.exe`의 동시 실행을 확인했고 두 진단 종료 후에도 동일한 게임 프로세스가 유지됐다. Steam 친구 게임 정보는 두 검사 모두 App ID `1817070`과 로비 없음(`0`)을 반환했다. 실행 중인 스파이더맨의 설치 경로에 있는 appmanifest에서 이 App ID와 게임 이름을 대조했다. Steam 응답을 합성값으로 바꾸지 않았다.

| 대상 | 실제 관찰 결과 |
| --- | --- |
| 수정 전 HEAD의 로비 작업자 | 10초 관찰 동안 `no_lobby`, 실제 Bongo Cat 로비 검증에 도달하지 못함 |
| 수정 후 로비 작업자 | `searching_lobby → ready`, **0.5746초**에 실제 Bongo Cat 로비·숨김 동기화 완료 |
| 수정 후 연결 유지 | 검증 완료 후 **30.4313초**, 상태 표본 **59개**, 연결 해제 **0회**, 연결 구간 **1개** 유지 |

두 버전은 같은 지원 모듈과 실제 게임·Steam 상태를 사용하고 로비 작업자 코드만 비교했다. 수정 전 작업자는 `git show HEAD:src/bongo_chat/worker.py`의 원문을 별도 모듈로 읽었다. 실제 작업자의 `read_only=True`와 빈 명령 큐를 사용하고, 진단 어댑터에서 송신·채팅 본문 조회 진입점도 차단했다. 콜백은 본문을 읽지 않고 비웠다. 송신·본문 해석·DB 생성·로비 변경·게임 메모리 쓰기·차단된 함수 호출 시도는 모두 **0**이었다. Qt 화면과 아바타 준비는 포함하지 않았다.

식별정보를 제외한 상태·소스 SHA-256·공개 App ID·측정치는 [실제 동시 실행 검증 데이터](evidence/2026-10-15-multi-game-lobby.json)에 기록했다. 이 결과는 실행 중인 두 게임에서의 로비 발견·30초 연결 유지 검증이며, 메시지 송수신·상대 화면·추가 실행/종료 전환·새 설치본 검증은 아니다.

### dev11 출하 후보 검사

`QTWEBENGINE_CHROMIUM_FLAGS=--disable-gpu`와 검증된 NSIS 3.13 경로를 `BONGO_TEST_NSIS_PATH`로 지정해 전체 검사를 다시 실행했다. **417 passed in 118.85s**, 건너뛴 검사 0개였다. 앞서 생략된 실제 NSIS 컴파일러 통합 검사 5개를 포함한다. CI와 같은 소프트웨어 렌더링 조건이며, 기본 GPU 환경의 Qt 시간 초과 원인을 해결했다는 의미는 아니다. 제품의 GPU 설정은 변경하지 않았다. 로컬 원본 결과는 Git에서 제외한 `artifacts/release-dev11/pytest.xml`과 `pytest.log`에 보관한다.

## 2026-11-02 · 게임 업데이트 후 연결 복구

새 게임 build 26364842의 채팅·자동 합성 연결을 수정했다. 소스 읽기 전용 연결 30초·참여자/프로필 8개와 실제 Qt 자동 합성 두 그룹 조회·최대값·재연결을 확인했다. 실제 송신·소비 0회, 상세 근거·패키징·회귀 결과와 남은 인수는 [dev21 검증](game-update-2026-11-02.md)에 있다.
