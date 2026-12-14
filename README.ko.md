# EZSoftBone

[English](README.md) | [简体中文](README.zh-Hans.md) | [日本語](README.ja.md) | [한국어](README.ko.md)  
[GitHub에서 보기](https://github.com/EZhex1991/EZSoftBone)  

EZSoftBone은 Unity용 간단한 운동 시뮬레이터로, 머리카락, 꼬리, 가슴, 치마 등 부드러운 물체의 흔들림을 표현할 수 있습니다.

지원하는 최소 Unity 버전: `2022.3`.

도움이 되었다면 Asset Store에서 구매하실 수 있습니다.  
- [AssetStore](https://assetstore.unity.com/packages/slug/425260)  
- [AssetStoreChina](https://assetstore.u3d.cn/packages/tools/physics/assetstore-package-20007189)

PayPal을 통한 [후원](https://paypal.me/EZhex1991)도 언제나 환영합니다.

환불이 필요하시면 Invoice Number를 ezhex1991@outlook.com으로 보내 주세요. **어떤 이유든 환불해 드립니다**.

튜토리얼 영상:
- [Youtube](https://www.youtube.com/playlist?list=PLQq-xGF_CK-c5uPueOy_U7k3S5MIB32KJ)
- [BiliBili](https://space.bilibili.com/57392896/favlist?fid=1267164296&ftype=create)

![EZSoftBone](Documentation~/Images/EZSoftBone_2.gif)
![EZSoftBone](Documentation~/Images/EZSoftBone_3.gif)

- 모든 종류의 콜라이더 지원(MeshCollider 포함)
- 그물 형태의 구조 지원(천과 같은 시뮬레이션)
- `EZSoftBoneMaterial`로 동작을 조정하며, 여러 `EZSoftBone`에서 재사용 가능
- `EZSoftBoneColliderBase`를 상속하여 사용자 정의 콜라이더 작성 가능
- 바람 시뮬레이션: 재사용 가능한 `EZSoftBoneForce` 에셋으로 구동되는 `EZSoftBoneForceField` 컴포넌트

## EZSoftBone

![EZSoftBone](Documentation~/Images/EZSoftBone_Inspector.png)

- Root Bones: 루트 본 Transform 목록.
- End Bones: 끝 본 Transform 목록. 계층 탐색은 이 본에서 멈춥니다. 본 자체는 시뮬레이션되지만 그 자식은 시뮬레이션되지 않습니다. (본 계층의 일부에 다른 파라미터를 적용해야 할 때 사용합니다)
- Material: 사용할 시뮬레이션 머티리얼(`EZSoftBoneMaterial`). 지정하지 않으면 런타임에 기본 머티리얼이 사용됩니다.
- Structure
  - Start Depth: 시뮬레이션이 적용되기 시작하는 계층 깊이.
  - Sibling Constraints: 같은 깊이의 노드 사이에 적용하는 제약.
    - None: 형제 제약 없음. (체인 시뮬레이션)
    - Rooted: 같은 루트 본 아래에서 깊이가 같은 노드를 제약합니다. (루트 본마다 독립된 그물이 됩니다)
    - Unified: 시스템 전체에서 깊이가 같은 노드를 제약합니다. (모든 RootBones가 하나의 그물이 됩니다)
  - Length Unification: 본 체인 전체 길이의 계산 방식. 파라미터 분포는 이 값에 따라 달라집니다.
    - None: 각 본 체인을 개별적으로 계산합니다. (분기점에서는 가장 긴 자식 체인의 길이를 사용)
    - Rooted: 각 루트 본은 그 아래에서 가장 긴 자식 체인의 길이를 사용합니다.
    - Unified: 시스템 전체에서 가장 긴 자식 체인의 길이를 사용합니다.
  - Sibling Rotation Constraints: 형제 제약이 노드의 회전도 움직일지 여부.
  - Branch Rotation: 자식이 여러 개인 본(분기점)을 자식들의 정지 상태 평균 방향에서 시뮬레이션된 평균 방향으로 회전시킵니다. 본 자체 축을 중심으로 한 비틀림은 복원되지 않으며, 본 주위에 고르게 퍼진 자식들은 서로 상쇄되어 회전하지 않습니다. 기본값은 꺼짐이며, 이 경우 분기점은 애니메이션의 회전을 유지합니다.
  - Closed Siblings: 닫힌 고리 형태의 제약을 사용합니다.
- Collision
  - Collision Layers: 충돌 검사에 참여하는 `EZSoftBoneCollider`의 레이어. Extra Colliders는 레이어로 걸러지지 않습니다.
  - Extra Colliders: 일반 Unity 콜라이더를 시뮬레이션에 참여시킵니다. 원래는 이전 코드와의 호환을 위해 추가되었지만, 실제로 쓰이는 경우가 있어 유지하고 있습니다.
  - Radius: 본 충돌 구의 반지름.
  - Radius Curve: 충돌 구 반지름의 분포.
- Gravity
  - Gravity: 이 본 시스템에 적용되는 중력. Gravity, Force Module 출력, Custom Force에는 오브젝트의 월드 스케일(`lossyScale` 절댓값의 최대 성분, Radius와 같은 계수)이 곱해지므로, 어떤 스케일에서도 같은 모습으로 시뮬레이션됩니다.
  - Gravity Aligner: 중력의 기준이 되는 Transform을 지정합니다. 실제 중력의 세기는 Aligner의 Y축과 월드 Y축의 내적과 음의 상관관계가 있습니다.
    - *예: 월드 회전이 0인 GameObject를 만들어 캐릭터 머리 아래에 두고, 머리카락의 Gravity Aligner로 지정합니다. 캐릭터가 똑바로 서 있을 때는 머리카락에 중력이 거의 작용하지 않고, 눕거나 고개를 숙이면 중력의 영향이 커집니다.*
    - Transform의 월드 회전을 초기화하는 컨텍스트 메뉴는 다음을 참고하세요: [EZTransformContextMenu](https://github.com/EZhex1991/EZEditorTools/blob/main/Editor/General/EZTransformContextMenu.cs)
- Force
  - Force Module: 본에 적용되는 외력(`EZSoftBoneForceField`). 바람 시뮬레이션에 사용할 수 있습니다. [EZSoftBoneForceField](#ezsoftboneforcefield)를 참고하세요.
  - Force Scale: Force Module 출력에 곱하는 배율.
- References
  - Simulate Space: 시뮬레이션 계산의 기준이 되는 Transform을 지정합니다. 본이 어떤 물체와 함께 움직이며 상대적으로 정지해 있어야 할 때 사용합니다.
    - *예: 움직이는 차 안에 앉아 있는 캐릭터의 머리카락은 차에 대해 상대적으로 정지해 있어야 합니다.*
- Performance **(구현 미완료)**
  - Delta Time Mode
    - Delta Time: `UnityEngine.Time.deltaTime`.
    - Unscaled Delta Time: `UnityEngine.Time.unscaledDeltaTime`.
    - Constant: 사용자가 지정하는 고정 타임스텝.
  - Sleep Threshold: 속도가 이 값보다 작은 노드는 정지한 것으로 간주합니다. 값은 스케일 1을 기준으로 하며, 오브젝트의 월드 스케일에 맞춰 조정됩니다. 높은 프레임 레이트에서 비정상적인 떨림을 줄이려면 이 값을 조정하세요.

### 런타임에 구조 변경하기

본 구조는 `Awake`에서 한 번만 만들어집니다. 런타임에 다음과 같은 변경을 한 뒤에는 `InitStructures()`를 호출하세요. 이 메서드는 다시 만들기 전에 현재 자세를 되돌리므로, 시뮬레이션 중에 호출해도 안전합니다.

- `rootBones`, `endBones`, `startDepth`, `siblingConstraints`, `closedSiblings`, `lengthUnification`, `simulateSpace` 변경
- 본 계층 변경(자식 본 추가·삭제, 자식 본 활성화·비활성화)
- `AddComponent`로 추가한 컴포넌트의 설정을 마친 후

Material, Radius, Gravity, Force 등 그 밖의 설정은 변경하는 즉시 적용됩니다.

### 사용자 정의 힘

`customForce`에 델리게이트를 지정하면 직접 만든 힘을 추가할 수 있습니다. 인자는 본의 정규화된 길이(루트가 0, 끝이 1)이며, 월드 공간의 힘을 반환합니다. 이 힘은 Gravity와 Force Module 출력에 더해지므로 Resistance와 월드 스케일의 영향도 받습니다.

```csharp
softBone.customForce = normalizedLength => Vector3.up * normalizedLength;
```

### 순간이동

본의 속도는 이동량으로 계산되므로, 캐릭터를 순간이동시키면 본이 크게 흔들립니다. 순간이동 직후 `ResetSimulation()`을 호출하면 본을 현재 자세로 초기화하고 속도를 0으로 만들 수 있습니다.

### 실행 순서

`EZSoftBone`은 `[DefaultExecutionOrder(1000)]`을 사용하므로 대부분의 스크립트보다 나중에 실행되어, 그 스크립트들이 `LateUpdate`에서 적용한 이동(캐릭터 컨트롤러, 카메라, IK 등)을 반영합니다. `LateUpdate`에서 본 위치를 읽는 스크립트(예: 머리카락 끝에 오브젝트를 붙이는 스크립트)는 EZSoftBone보다 나중에 실행되어야 합니다. Project Settings > Script Execution Order에서 설정한 값이 이 기본값보다 우선합니다. 참고로 이 기본값은 해당 목록에 표시되지 않습니다.

## EZSoftBoneMaterial

Assets/Create/EZSoftBone/SBMat

![EZSoftBoneMaterial](Documentation~/Images/EZSoftBoneMaterial_Inspector.png)

- Damping: 값이 클수록 속도가 빨리 줄어들어, 움직임이 더 "떠 있는" 느낌이 됩니다.
- Stiffness: 값이 클수록 원래 형태를 잘 유지하여, 구조가 더 단단하게 느껴집니다.
- Resistance: 외력에 대한 저항. 값이 클수록 Gravity와 Force Module의 영향이 줄어듭니다.
- Slackness: 값이 클수록 본 체인의 길이가 쉽게 변하여, 더 잘 늘어납니다.

각 파라미터에는 본 계층에서 값의 분포를 정하는 Curve가 있습니다. 파라미터에 Curve를 곱한 값은 0~1로 제한됩니다.

## EZSoftBoneCollider

![EZSoftBoneCollider](Documentation~/Images/EZSoftBoneCollider_Inspector.png)

- Reference Collider: 모든 종류의 Unity 콜라이더를 참조할 수 있습니다. **EZSoftBoneCollider는 참조하는 콜라이더와 같은 GameObject에 있을 필요가 없습니다.** Sphere, Capsule, Box 콜라이더는 전용 계산을 사용하고, 그 밖의 종류(볼록하지 않은 MeshCollider와 TerrainCollider 포함)는 `Physics.ComputePenetration`을 사용합니다. 볼록하지 않은 메시는 표면으로 처리되므로, 이미 메시 안쪽으로 완전히 들어간 본은 밀려나지 않습니다. 성능과 안정성을 위해 기본 도형 콜라이더 사용을 권장합니다.
- Margin: 충돌 여백
- Inside Mode: 내부 충돌 설정. Sphere, Capsule, Box 콜라이더만 지원

충돌은 본의 노드에서만 계산되며 노드 사이의 선분에서는 계산되지 않으므로, 가는 콜라이더는 두 노드 사이를 통과할 수 있습니다. 모델에서 본 배치를 조정하거나(예: 긴 체인에 본 추가) Radius를 키우세요.

## EZSoftBoneForceField

`EZSoftBoneForce` 에셋을 이 컴포넌트를 Force Module로 참조하는 모든 `EZSoftBone`에 적용하는 컴포넌트입니다. 힘은 컴포넌트의 로컬 Z축 방향으로 작용하므로, GameObject를 회전시켜 바람의 방향을 바꿀 수 있습니다.

- Conductivity: 본 체인을 따라 힘이 전달되는 지연. 값이 클수록 힘이 본 끝에 늦게 도달하여, 물결 같은 움직임이 생깁니다.
- Force: 힘을 제공하는 `EZSoftBoneForce` 에셋. 그 자리에서 펼쳐 편집할 수 있습니다.
- Use Unscaled Time: `Time.unscaledDeltaTime`으로 힘의 시간을 진행하므로, `Time.timeScale`이 0일 때도 힘이 계속 변합니다. Unscaled Delta Time을 사용하는 본과 함께 사용하세요.

## EZSoftBoneForce

Assets/Create/EZSoftBone/SBForce

![EZSoftBoneForce_Curve](Documentation~/Images/EZSoftBoneForce_Inspector_Curve.png)
![EZSoftBoneForce_Perlin](Documentation~/Images/EZSoftBoneForce_Inspector_Perlin.png)

- Force: 기본 힘의 크기. (Force Field의 로컬 Z축 방향으로 작용)
- Turbulence: 난류 벡터의 크기.
- Turbulence Mode:
  - Curve: 폭발 같은 효과에 적합합니다.
    - Turbulence Time Cycle: 커브로 구동되는 난류의 주기.
    - Turbulence Curve: 각 축의 난류 변화 커브.
  - Perlin: 자연스러운 바람 시뮬레이션에 적합합니다.
    - Frequency: 각 축의 난류 노이즈 주파수.
