# EZSoftBone

[English](README.md) | [简体中文](README.zh-Hans.md) | [日本語](README.ja.md) | [한국어](README.ko.md)  
[View it on GitHub](https://github.com/EZhex1991/EZSoftBone)  

EZSoftBone是一个简单动力学模拟器，你可以用它实现自然的头发、尾巴、胸部、裙子等柔性物体的运动效果。

最低支持 Unity 版本：`2022.3`。
 
如果你觉得它对你有所帮助，你可以在下面的链接购买：
[AssetStore](https://assetstore.unity.com/packages/slug/425260)
[AssetStoreChina](https://assetstore.u3d.cn/packages/tools/physics/assetstore-package-20007189)

或者，你可以选择其他方式表示感谢 [Donate](Documentation~/Images/Donate.jpg)。

如果你需要退款，只需要发送你的购买凭据(Invoice Number)到我的邮箱ezhex1991@outlook.com即可。**任何理由的退款都会被接受**。

视频教程: 
- [Youtube](https://www.youtube.com/playlist?list=PLQq-xGF_CK-c5uPueOy_U7k3S5MIB32KJ)
- [BiliBili](https://space.bilibili.com/57392896/favlist?fid=1267164296&ftype=create)

![EZSoftBone](Documentation~/Images/EZSoftBone_2.gif)
![EZSoftBone](Documentation~/Images/EZSoftBone_3.gif)

- 支持所有碰撞体（包括MeshCollider）
- 支持网状结构（模拟布料）
- 通过独立的材质`EZSoftBoneMaterial`调节表现效果，可重用于多个`EZSoftBone`对象
- 可继承`EZSoftBoneColliderBase`创建自定义碰撞
- 风力模拟：`EZSoftBoneForceField`组件，配合可重用的`EZSoftBoneForce`资源

## EZSoftBone

![EZSoftBone](Documentation~/Images/EZSoftBone_Inspector.png)

- Root Bones: 骨骼根节点列表
- End Bones: 末端节点列表，遍历到这些节点时停止：节点本身仍参与模拟，其子节点不再参与（通常用在当你的柔性骨骼层级下面有一部分需要不同的参数时）
- Material: 使用的材质(`EZSoftBoneMaterial`)，如果不指定，运行时会自动使用默认材质
- Structure
  - Start Depth: 从第几个层级开始起作用
  - Sibling Constraints: 同级约束，让深度相同的节点相互产生作用
    - None: 无同级约束（链式结构）
    - Rooted: 约束同一个Root下深度相同的节点（每个RootBone是一个独立的网）
    - Unified: 约束整个系统中深度相同的节点（所有的RootBones形成一个网）
  - Length Unification: 树的总长度计算方式，参数的数值分布与该数值相关
    - None: 每个链单独计算（分叉点用最长子链的长度）
    - Rooted: 各Root使用其最长子链的长度
    - Unified: 使用整个系统中最长子链的长度
  - Sibling Rotation Constraints: 同级约束是否带动节点旋转
  - Branch Rotation: 有多个子节点的骨骼（分叉点）是否从各子节点静止方向的平均值旋转到模拟方向的平均值。不还原绕骨骼自身轴向的扭转；子节点围绕骨骼均匀分布时方向会相互抵消，不产生旋转。默认关闭，此时分叉点保持动画中的旋转
  - Closed Siblings: 是否使用闭合环状约束
- Collision
  - Collision Layers: 参与碰撞的`EZSoftBoneCollider`所在的层，Extra Colliders不受层的过滤
  - Extra Colliders: 让普通Collider也能起作用（本来是为了兼容老代码，不过有一定适用范围就保留了）
  - Radius: 骨骼的碰撞球大小
  - Radius Curve: 碰撞球大小的分布
- Gravity
  - Gravity: 应用于该骨骼的重力。重力、ForceModule输出和Custom Force都会乘以物体的世界缩放（`lossyScale`绝对值的最大分量，与Radius相同），使模拟效果不随物体大小变化
  - Gravity Aligner: 指定一个Transform作为重力的参考系，重力对骨骼系统的影响大小与参考系的Y轴和世界坐标系的Y轴的点乘成负相关  
    - *例：创建新物体保持其世界坐标下的旋转为0，拖拽到人物头部节点下，将其作为头发的Aligner，则人物站立时头发不受重力影响，躺下或低头时重力影响加大*
    - 创建菜单来轻松重置一个Transform的世界旋转，你可以参考这个页面：[EZTransformContextMenu](https://github.com/EZhex1991/EZEditorTools/blob/main/Editor/General/EZTransformContextMenu.cs)
- Force
  - Force Module: 应用于该骨骼的外力(`EZSoftBoneForceField`)，可用来模拟风，参考[EZSoftBoneForceField](#ezsoftboneforcefield)
  - Force Scale: 可以对ForceModule的输出进行缩放
- References:
  - Simulate Space: 指定一个Transform作为模拟计算的空间参考系，当骨骼系统需要和某个物体同时移动（相对静止）时使用  
    - *例：人坐在移动的车中，头发应保持相对静止*
- Performance **(未完成)**
  - Delta Time Mode
    - Delta Time: UnityEngine.Time.deltaTime
    - Unscaled Delta Time: UnityEngine.Time.unscaledDeltaTime
    - Constant: 可指定固定值
  - Sleep Threshold: 小于该值的速度会视为静止，数值以缩放为1时为准，会随物体的世界缩放调整（高帧率时调节该数值防止异常抖动）

### 运行时修改结构

骨骼结构只在`Awake`中构建一次。运行时发生以下修改后，需要调用一次`InitStructures()`；该方法会先还原当前姿态再重建，模拟过程中可以直接调用：

- 修改`rootBones`、`endBones`、`startDepth`、`siblingConstraints`、`closedSiblings`、`lengthUnification`或`simulateSpace`
- 修改骨骼层级（增删子骨骼、激活或禁用子骨骼）
- 通过`AddComponent`添加组件并完成配置后

Material、Radius、Gravity、Force等其他设置修改后立即生效

### 自定义力

给`customForce`赋值一个委托即可添加自定义的力。委托的参数是骨骼的归一化长度（根部为0，末端为1），返回一个世界空间的力，该力会与Gravity和Force Module的输出相加，因此同样受Resistance和世界缩放的影响

```csharp
softBone.customForce = normalizedLength => Vector3.up * normalizedLength;
```

### 瞬移

骨骼速度由位移推算，角色瞬移后骨骼会被剧烈甩动。瞬移后立即调用`ResetSimulation()`，可将骨骼重置为当前姿态并清零速度

### 执行顺序

`EZSoftBone`使用了`[DefaultExecutionOrder(1000)]`，会在大多数脚本之后执行，从而获取其他脚本在`LateUpdate`中施加的移动（角色控制器、相机、IK等）。在`LateUpdate`中读取骨骼位置的脚本（例如把物体挂在发梢上）应在它之后执行。Project Settings > Script Execution Order中设置的值会覆盖这个默认值；注意这个默认值不会显示在该列表中

## EZSoftBoneMaterial

Assets/Create/EZSoftBone/SBMat

![EZSoftBoneMaterial](Documentation~/Images/EZSoftBoneMaterial_Inspector.png)

- Damping: 阻力（数值越大速度衰减越快，显得更“飘”）
- Stiffness: 强度（数值越大形状越不容易改变，显得更“硬”）
- Resistance: 抗性（数值越大外力的作用越小，Gravity和ForceModule的效果降低）
- Slackness: 松弛度（数值越大长度越容易改变，更容易被拉伸）

每个数值对应一个Curve，代表不同骨骼位置的数值分布，数值与Curve相乘后的结果会被限制在0-1之间

## EZSoftBoneCollider

![EZSoftBoneCollider](Documentation~/Images/EZSoftBoneCollider_Inspector.png)

- Reference Collider: 所有类型的Collider都可以作为Reference，**EZSoftBoneCollider并不需要和它的ReferenceCollider在同一GameObject上**。Sphere、Capsule、Box使用专门的计算；其他类型（包括非凸MeshCollider和TerrainCollider）使用`Physics.ComputePenetration`。非凸网格按表面处理，已经完全穿入网格内部的骨骼不会被推出。出于性能和稳定性考虑，推荐使用基本形状的碰撞体
- Margin: 碰撞间距
- Inside Mode: 内部碰撞模式，仅支持Sphere、Capsule、Box

碰撞只在骨骼节点上计算，不计算节点之间的连线，较细的碰撞体可能从两个节点之间穿过。可以在模型中调整骨骼分布（例如在较长的骨骼链上增加骨骼），或加大Radius

## EZSoftBoneForceField

将`EZSoftBoneForce`资源施加到所有把它作为Force Module的`EZSoftBone`上。力的方向为该组件的本地Z轴，旋转物体即可改变风向

- Conductivity: 传导性，力沿骨骼链传递的延迟。数值越大，力到达骨骼末端越晚，形成波浪状的运动
- Force: 提供力的`EZSoftBoneForce`资源，可以直接展开编辑
- Use Unscaled Time: 使用`Time.unscaledDeltaTime`推进力的时间，`Time.timeScale`为0时力仍会变化，配合使用Unscaled Delta Time的骨骼使用

## EZSoftBoneForce

Assets/Create/EZSoftBone/SBForce

![EZSoftBoneForce_Curve](Documentation~/Images/EZSoftBoneForce_Inspector_Curve.png)
![EZSoftBoneForce_Perlin](Documentation~/Images/EZSoftBoneForce_Inspector_Perlin.png)

- Force: 基础力的大小（沿ForceField的本地Z轴方向）
- Turbulence: 动荡大小
- Turbulence Mode:
  - Curve:（可用来模拟爆炸）
    - Turbulence Time Cycle: 动荡周期
    - Turbulence Curve: 各方向的动荡曲线
  - Perlin:（可用来模拟自然风）
    - Frequency: 各方向上动荡频率
