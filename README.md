<!-- HERO (centered banner) -->
<h1 align="center">VR Drum</h1>
<p align="center"><em>A VR drumming simulator for free play, rhythm practice, and immersive percussion training.</em></p>

<p align="center">
  <a href="https://www.youtube.com/watch?v=rJCgCjOqx0k">
    <img src="https://img.youtube.com/vi/rJCgCjOqx0k/hqdefault.jpg" alt="Watch the trailer" width="70%">
  </a>
</p>

---

## About the Project (WIP)
**VR Drum**(Drum Master)은  
VR 환경에서 실제 드럼 연주 경험을 그대로 옮겨오는 것을 목표로 제작한  
**교육·연습 시뮬레이션 게임**입니다.

- 자유 연주  
- 곡 연주(리듬 게임)  
- 연습 모드  

등을 통해 “드럼을 친다”는 감각을 VR 상에서 체험하도록 설계했습니다.

현재는 **VR HMD가 없어 추가 개발이 어려운 상태**이며,  
완성된 프로토타입과 초기 시스템들을 정리해 두기 위해  
WIP 형태로 GitHub에 공개합니다.

---

## Core Features (Implemented)

### 1. 실시간 연주 시스템  
- 드럼 스틱 끝이 드럼에 닿을 때 타격 판정  
- 애니메이션 + 사운드 재생  
- 하이햇 / 베이스드럼은 컨트롤러 트리거로 조작  
- Grab 토글로 스틱을 손에 고정

---

### 2. 리듬 게임(노트 판정)  
- 드럼 앞쪽에서 해당 악기와 같은 색상의 노트가 접근  
- 적절한 타이밍에 연주 시 **Hit**, 늦거나 빠르면 **Miss**  
- Hit/Miss 이벤트를 UI 및 콤보 시스템과 연계

---

### 3. 음악 싱크 / 노트 타이밍 처리  
- `AudioSettings.dspTime` 기반 정확한 음악 시간 추적  
- 코루틴 Delay 대신 Update 루프에서 직접 시간 계산  
- CSV 기반 노트 데이터 로딩  
  - 특정 비트마다 노트 정보 저장  
  - 8분음표처럼 세부 리듬은 BPM 조정으로 처리

---

## Technical Implementation (Prototype)
- Unity VR Interaction Toolkit 기반  
- Trigger Collider 판정으로 타격 감지  
- `DrumManager` 이벤트 기반 Hit/Miss 처리  
- CSV → Note Object 변환  
- 스틱 Grab/Release Toggle  
- 콤보 계산 및 UI 반응  
- 기본적인 노트 이동/삭제 루프

## Project Status
**Status: WIP / Development Paused**  
VR 장비 부재로 현재 추가 기능 개발은 중단된 상태입니다.  
(필요시 언제든 재개 가능하도록 코드 정리 및 업로드함)

## Development Purpose
이 프로젝트는 Unity 기반 VR 개발 경험을 확장하고,  
리듬게임/악기 시뮬레이션의 핵심 시스템을 직접 구현하는 것을 목표로 제작되었습니다.

특히:
- VR 상호작용  
- 타격 판정  
- 음악 싱크  
- 노트 스폰/삭제  
- CSV 기반 데이터 파이프라인  

등의 기술을 하나의 프로젝트에 통합하여  
실전 VR 개발 경험을 쌓는 것이 핵심 목적이었습니다.
