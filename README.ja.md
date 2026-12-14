# EZSoftBone

[English](README.md) | [简体中文](README.zh-Hans.md) | [日本語](README.ja.md) | [한국어](README.ko.md)  
[GitHub で見る](https://github.com/EZhex1991/EZSoftBone)  

EZSoftBone は Unity 向けのシンプルな運動シミュレーターです。髪、しっぽ、胸、スカートなどの柔らかい物体の揺れを表現できます。

対応する Unity の最低バージョン：`2022.3`。

役に立ったと感じたら、Asset Store でご購入いただけます。  
- [AssetStore](https://assetstore.unity.com/packages/slug/425260)  
- [AssetStoreChina](https://assetstore.u3d.cn/packages/tools/physics/assetstore-package-20007189)

PayPal での[寄付](https://paypal.me/EZhex1991)もいつでも歓迎します。

返金をご希望の場合は、Invoice Number を ezhex1991@outlook.com までお送りください。**理由を問わず返金に応じます**。

チュートリアル動画：
- [Youtube](https://www.youtube.com/playlist?list=PLQq-xGF_CK-c5uPueOy_U7k3S5MIB32KJ)
- [BiliBili](https://space.bilibili.com/57392896/favlist?fid=1267164296&ftype=create)

![EZSoftBone](Documentation~/Images/EZSoftBone_2.gif)
![EZSoftBone](Documentation~/Images/EZSoftBone_3.gif)

- すべての種類のコライダーに対応（MeshCollider を含む）
- 網状構造に対応（布のようなシミュレーション）
- `EZSoftBoneMaterial` で挙動を調整でき、複数の `EZSoftBone` で再利用可能
- `EZSoftBoneColliderBase` を継承して独自のコライダーを作成可能
- 風のシミュレーション：再利用可能な `EZSoftBoneForce` アセットで駆動する `EZSoftBoneForceField` コンポーネント

## EZSoftBone

![EZSoftBone](Documentation~/Images/EZSoftBone_Inspector.png)

- Root Bones：ルートボーンの Transform のリスト。
- End Bones：末端ボーンの Transform のリスト。階層の走査はこれらのボーンで止まります。ボーン自身はシミュレーションされますが、その子はシミュレーションされません。（ボーン階層の一部に異なるパラメーターを設定したい場合に使用します）
- Material：使用するシミュレーションマテリアル（`EZSoftBoneMaterial`）。指定しない場合、実行時にデフォルトのマテリアルが使用されます。
- Structure
  - Start Depth：シミュレーションが有効になり始める階層の深さ。
  - Sibling Constraints：同じ深さのノード同士にかける拘束。
    - None：同階層の拘束なし。（チェーン状のシミュレーション）
    - Rooted：同じルートボーンの下にある同じ深さのノードを拘束します。（ルートボーンごとに独立した網になります）
    - Unified：システム全体で同じ深さのノードを拘束します。（すべての RootBones がひとつの網になります）
  - Length Unification：ボーンチェーンの全長の計算方法。パラメーターの分布はこの値に依存します。
    - None：各ボーンチェーンを個別に計算します。（分岐点では最も長い子チェーンの長さを使用）
    - Rooted：各ルートボーンは、その下にある最も長い子チェーンの長さを使用します。
    - Unified：システム全体で最も長い子チェーンの長さを使用します。
  - Sibling Rotation Constraints：同階層の拘束でノードの回転も動かすかどうか。
  - Branch Rotation：複数の子を持つボーン（分岐点）を、子の静止時の平均方向からシミュレーション後の平均方向へ回転させます。ボーン自身の軸まわりのねじれは再現されず、ボーンのまわりに均等に広がった子は互いに打ち消し合って回転しません。デフォルトはオフで、その場合、分岐点はアニメーションの回転を保ちます。
  - Closed Siblings：閉じたループ状の拘束を有効にします。
- Collision
  - Collision Layers：衝突判定に参加する `EZSoftBoneCollider` のレイヤー。Extra Colliders はレイヤーで絞り込まれません。
  - Extra Colliders：通常の Unity コライダーをシミュレーションに参加させます。もともと古いコードとの互換性のために追加されたものですが、実用的な場面があるため残しています。
  - Radius：ボーンの衝突球の半径。
  - Radius Curve：衝突球の半径の分布。
- Gravity
  - Gravity：このボーンシステムにかかる重力。Gravity、Force Module の出力、Custom Force にはオブジェクトのワールドスケール（`lossyScale` の絶対値の最大成分。Radius と同じ係数）が掛けられるため、どのスケールでも同じ見た目になります。
  - Gravity Aligner：重力の基準となる Transform を指定します。実際の重力の強さは、Aligner の Y 軸とワールドの Y 軸の内積と負の相関があります。
    - *例：ワールド回転が 0 の GameObject を作成してキャラクターの頭の下に置き、髪の Gravity Aligner に指定します。キャラクターが直立しているときは髪にほとんど重力がかからず、横になったりうつむいたりすると重力の影響が大きくなります。*
    - Transform のワールド回転をリセットするコンテキストメニューについては、こちらを参照してください：[EZTransformContextMenu](https://github.com/EZhex1991/EZEditorTools/blob/main/Editor/General/EZTransformContextMenu.cs)
- Force
  - Force Module：ボーンにかける外力（`EZSoftBoneForceField`）。風のシミュレーションに使えます。[EZSoftBoneForceField](#ezsoftboneforcefield) を参照してください。
  - Force Scale：Force Module の出力にかける倍率。
- References
  - Simulate Space：シミュレーション計算の基準となる Transform を指定します。ボーンがある物体と一緒に動き、相対的に静止している必要がある場合に使用します。
    - *例：走っている車の中に座っているキャラクターの髪は、車に対して相対的に静止しているべきです。*
- Performance **（実装未完了）**
  - Delta Time Mode
    - Delta Time：`UnityEngine.Time.deltaTime`。
    - Unscaled Delta Time：`UnityEngine.Time.unscaledDeltaTime`。
    - Constant：ユーザーが指定する固定のタイムステップ。
  - Sleep Threshold：速度がこの値より小さいノードは静止しているとみなされます。値はスケール 1 を基準とし、オブジェクトのワールドスケールに応じて調整されます。高フレームレートで異常な振動を抑えるために調整してください。

### 実行時に構造を変更する

ボーン構造は `Awake` で一度だけ構築されます。実行時に次のような変更を行った後は、`InitStructures()` を呼び出してください。このメソッドは再構築の前に現在の姿勢を元に戻すため、シミュレーション中に呼び出しても安全です。

- `rootBones`、`endBones`、`startDepth`、`siblingConstraints`、`closedSiblings`、`lengthUnification`、`simulateSpace` の変更
- ボーン階層の変更（子ボーンの追加・削除、子ボーンのアクティブ化・非アクティブ化）
- `AddComponent` で追加したコンポーネントの設定後

Material、Radius、Gravity、Force などのその他の設定は、変更するとすぐに反映されます。

### カスタムフォース

`customForce` にデリゲートを設定すると、独自の力を加えられます。引数はボーンの正規化された長さ（ルートが 0、先端が 1）で、ワールド空間の力を返します。この力は Gravity と Force Module の出力に加算されるため、Resistance とワールドスケールの影響も受けます。

```csharp
softBone.customForce = normalizedLength => Vector3.up * normalizedLength;
```

### テレポート

ボーンの速度は移動量から計算されるため、キャラクターをテレポートさせるとボーンが激しく揺れます。テレポートの直後に `ResetSimulation()` を呼び出すと、ボーンを現在の姿勢にリセットし、速度を 0 にできます。

### 実行順序

`EZSoftBone` は `[DefaultExecutionOrder(1000)]` を使用しているため、ほとんどのスクリプトの後に実行され、それらの `LateUpdate` で加えられた移動（キャラクターコントローラー、カメラ、IK など）を反映できます。`LateUpdate` でボーンの位置を読み取るスクリプト（たとえば髪の先にオブジェクトを付けるもの）は、EZSoftBone の後に実行する必要があります。Project Settings > Script Execution Order で設定した値はこのデフォルト値より優先されます。なお、このデフォルト値はその一覧には表示されません。

## EZSoftBoneMaterial

Assets/Create/EZSoftBone/SBMat

![EZSoftBoneMaterial](Documentation~/Images/EZSoftBoneMaterial_Inspector.png)

- Damping：値が大きいほど速度が早く減衰し、動きが「ふわっと」した印象になります。
- Stiffness：値が大きいほど元の形を保ちやすくなり、構造が硬く感じられます。
- Resistance：外力への抵抗。値が大きいほど Gravity と Force Module の影響が小さくなります。
- Slackness：値が大きいほどボーンチェーンの長さが変わりやすくなり、伸びやすくなります。

各パラメーターには、ボーン階層での値の分布を決める Curve があります。パラメーターに Curve を掛けた値は 0〜1 に制限されます。

## EZSoftBoneCollider

![EZSoftBoneCollider](Documentation~/Images/EZSoftBoneCollider_Inspector.png)

- Reference Collider：あらゆる種類の Unity コライダーを参照できます。**EZSoftBoneCollider は参照するコライダーと同じ GameObject 上にある必要はありません。** Sphere、Capsule、Box コライダーには専用の計算を使用し、その他の種類（非凸の MeshCollider や TerrainCollider を含む）には `Physics.ComputePenetration` を使用します。非凸メッシュは表面として扱われるため、すでにメッシュの内部に完全に入り込んだボーンは押し出されません。パフォーマンスと安定性のため、プリミティブのコライダーの使用をおすすめします。
- Margin：衝突のマージン
- Inside Mode：内側での衝突の設定。Sphere、Capsule、Box コライダーのみ対応

衝突はボーンのノード上でのみ計算され、ノード間の線分では計算されません。そのため、細いコライダーは 2 つのノードの間をすり抜けることがあります。モデル側でボーンの配置を調整する（長いチェーンにボーンを増やすなど）か、Radius を大きくしてください。

## EZSoftBoneForceField

`EZSoftBoneForce` アセットを、これを Force Module として参照するすべての `EZSoftBone` に適用するコンポーネントです。力はコンポーネントのローカル Z 軸の方向にかかるため、GameObject を回転させると風向きを変えられます。

- Conductivity：ボーンチェーンに沿った力の伝わる遅れ。値が大きいほど、力がボーンの先端に届くのが遅くなり、波のような動きになります。
- Force：力を提供する `EZSoftBoneForce` アセット。その場で展開して編集できます。
- Use Unscaled Time：`Time.unscaledDeltaTime` で力の時間を進めるため、`Time.timeScale` が 0 のときも力が変化し続けます。Unscaled Delta Time を使用するボーンと組み合わせて使ってください。

## EZSoftBoneForce

Assets/Create/EZSoftBone/SBForce

![EZSoftBoneForce_Curve](Documentation~/Images/EZSoftBoneForce_Inspector_Curve.png)
![EZSoftBoneForce_Perlin](Documentation~/Images/EZSoftBoneForce_Inspector_Perlin.png)

- Force：基本となる力の大きさ。（Force Field のローカル Z 軸の方向にかかります）
- Turbulence：乱流ベクトルの大きさ。
- Turbulence Mode：
  - Curve：爆発のような効果に適しています。
    - Turbulence Time Cycle：カーブによる乱流の周期。
    - Turbulence Curve：各軸の乱流の変化カーブ。
  - Perlin：自然な風のシミュレーションに適しています。
    - Frequency：各軸の乱流ノイズの周波数。
