# AI 신전 MVP 설정

## 화면 오브젝트

`SampleScene`에 Canvas와 EventSystem을 두고, Canvas 아래에 제물 `TMP_Dropdown`(GPU, RAM, 전기, USB), 기도문 `TMP_InputField`, 시작 `Button`, 상태 `TMP_Text`, 결과 `TMP_Text`를 배치한다. 빈 `Ritual` GameObject에 `RitualController`를 붙여 각 필드를 연결한다. 선택적으로 제단 오브젝트의 `Animator`를 연결하고 `Ritual` 트리거를 만든다.

## 흐름

버튼 한 번당 서버에 POST 한 번만 보낸다. 서버는 직전 기록 5개와 현재 제물을 한 번의 Gemini 요청에 넣는다. 성공한 판결만 `Application.persistentDataPath/ritual-history.json`에 최대 20개 보관한다. 기도문과 제물은 클라이언트 파일에 평문으로 저장되므로 공개 PC 사용 시 삭제 기능을 후속 단계에 추가한다.

## 서버 실행

Node.js 18 이상에서 `GEMINI_API_KEY` 환경 변수를 설정하고 `Server` 폴더에서 `npm start`를 실행한다. 키는 Unity 에셋, PlayerPrefs, 빌드, 저장소에 넣지 않는다. `RitualController`의 URL은 기본적으로 로컬 서버를 가리킨다. 배포 시 인증, 요청 제한, HTTPS를 갖춘 서버로 교체해야 한다. 무료 사용 가능 모델과 할당량은 Google AI Studio에서 확인한다.

## 다음 단계

씬 UI와 Animator를 연결하고 Editor Play 모드에서 성공·오류 경로를 확인한다. 이후 제물별 아이콘과 애니메이션, 기록 목록 UI, 접근성, 배포 서버를 추가한다.
