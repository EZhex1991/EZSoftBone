# EZSoftBone

[English](README.md) | [简体中文](README.zh-Hans.md) | [日本語](README.ja.md) | [한국어](README.ko.md)  
[View it on GitHub](https://github.com/EZhex1991/EZSoftBone)  

EZSoftBone is a simple kinematic simulator for Unity, designed to simulate soft objects such as hair, tail, breast, skirt and more.

Minimum supported Unity version: `2022.3`.

If you find it helpful, you may purchase it on AssetStore  
- [AssetStore](https://assetstore.unity.com/packages/slug/425260)  
- [AssetStoreChina](https://assetstore.u3d.cn/packages/tools/physics/assetstore-package-20007189)

[Donations](https://paypal.me/EZhex1991) via PayPal are also always welcome.

Should you need a refund, send your Invoice Number to ezhex1991@outlook.com. **Refunds are accepted for any reason**.

Tutorial Videos: 
- [Youtube](https://www.youtube.com/playlist?list=PLQq-xGF_CK-c5uPueOy_U7k3S5MIB32KJ)
- [BiliBili](https://space.bilibili.com/57392896/favlist?fid=1267164296&ftype=create)

![EZSoftBone](Documentation~/Images/EZSoftBone_2.gif)
![EZSoftBone](Documentation~/Images/EZSoftBone_3.gif)

- Support all collider types (including MeshCollider)
- Support mesh-like structures (cloth-style simulation)
- Adjust simulation behaviour via `EZSoftBoneMaterial`, reusable across multiple `EZSoftBone` instances
- Create custom colliders by inheriting from `EZSoftBoneColliderBase`
- Wind simulation: `EZSoftBoneForceField` component driven by reusable `EZSoftBoneForce` assets

## EZSoftBone

![EZSoftBone](Documentation~/Images/EZSoftBone_Inspector.png)

- Root Bones: List of root bone Transforms.
- End Bones: List of end bone Transforms. Hierarchy traversal stops at these bones: they are still simulated, but their children are not. (used when parts of your soft-bone hierarchy require different parameter settings)
- Material: `EZSoftBoneMaterial`, assigned simulation material. If none is assigned, the default material will be used at runtime.
- Structure
  - Start Depth: Hierarchy depth at which simulation begins to take effect.
  - Sibling Constraints: Constraints applied between nodes sharing the same hierarchy depth.
    - None: No sibling constraints. (Chain simulation)
    - Rooted: Constrain nodes of equal depth under the same root bone. (Each root bone forms an independent mesh network)
    - Unified: Constrain equal-depth nodes across the whole system. (All RootBones together form one single mesh network)
  - Length Unification: Calculation rule for total bone-chain length; parameter distribution depends on this value.
    - None: Calculate each bone chain independently. (Use the longest child-chain length at branching points)
    - Rooted: Each root bone uses the longest child-chain length beneath itself.
    - Unified: Use the longest child-chain length found in the entire system.
  - Sibling Rotation Constraints: Whether sibling constraints also drive node rotation.
  - Branch Rotation: Rotate bones with multiple children (branch points) from their children's average rest direction to their average simulated direction. Twist around the bone axis is not recovered, and children spread evenly around the bone cancel out and produce no rotation. Off by default, in which case branch points keep their animated rotation.
  - Closed Siblings: Enable closed-loop circular constraints.
- Collision
  - Collision Layers: Layers of `EZSoftBoneCollider` components that participate in collision checks. Extra Colliders are not filtered by layer.
  - Extra Colliders: Lets ordinary Unity colliders participate in simulation. Originally added for legacy-code compatibility, kept due to practical use-cases.
  - Radius: Radius of bone collision spheres.
  - Radius Curve: Distribution profile for collision-sphere radius.
- Gravity
  - Gravity: Gravity magnitude applied to this bone system. Gravity, Force Module output and Custom Force are multiplied by the object's world scale (largest absolute axis of `lossyScale`, the same factor used for Radius), so the simulation looks the same at any scale.
  - Gravity Aligner: Assign a Transform as gravity reference frame. Effective gravity strength is inversely correlated with the dot-product between the aligner's Y-axis and world-space Y-axis.
    - *eg: Create a GameObject with zero world-space rotation, parent it under the character's head, and assign it as the hair-system Gravity Aligner. You will see the Gravity barely affects hair while the character stands upright, and gravity effect increases when the character lies down or bows their head.*
    - For a context-menu to reset a Transform's world rotation, refer to: [EZTransformContextMenu](https://github.com/EZhex1991/EZEditorTools/blob/main/Editor/General/EZTransformContextMenu.cs)
- Force
  - Force Module: `EZSoftBoneForceField`, external force applied to bones. (Can be used for wind simulation, see [EZSoftBoneForceField](#ezsoftboneforcefield))
  - Force Scale: Global scale multiplier for Force Module output.
- References
  - Simulate Space: Assign a Transform as reference frame for simulation calculations. Use this when soft bones need to move together with an object and stay relatively static.
    - *eg: For a character sitting inside a moving vehicle, hair should remain relatively static against the vehicle.*
- Performance **(Implementation Incomplete)**
  - Delta Time Mode
    - Delta Time: `UnityEngine.Time.deltaTime`.
    - Unscaled Delta Time: `UnityEngine.Time.unscaledDeltaTime`.
    - Constant: User-defined fixed time-step value.
  - Sleep Threshold: Nodes with velocity below this value are considered stationary. The value is defined at scale 1 and scaled with the object's world scale. Adjust this value at high frame-rates to suppress abnormal jitter.

### Changing the structure at runtime

The bone structure is built once in `Awake`. Call `InitStructures()` after any of the following changes at runtime; it restores the current pose before rebuilding, so it is safe to call while simulating:

- Changing `rootBones`, `endBones`, `startDepth`, `siblingConstraints`, `closedSiblings`, `lengthUnification` or `simulateSpace`
- Changing the bone hierarchy (adding or removing child bones, activating or deactivating child bones)
- Configuring a component added with `AddComponent`

Other settings such as Material, Radius, Gravity and Force take effect immediately.

### Custom force

Assign a delegate to `customForce` to add your own force. It receives the bone's normalized length (0 at the root, 1 at the tip) and returns a world-space force, which is added to Gravity and the Force Module output, so it is also affected by Resistance and world scale.

```csharp
softBone.customForce = normalizedLength => Vector3.up * normalizedLength;
```

### Teleporting

Bone velocity is derived from movement, so teleporting a character makes the bones swing violently. Call `ResetSimulation()` right after teleporting to reset the bones to their current pose with zero velocity.

### Execution order

`EZSoftBone` uses `[DefaultExecutionOrder(1000)]`, so it runs after most scripts and picks up movement applied in their `LateUpdate` (character controllers, cameras, IK). Scripts that read bone positions in `LateUpdate`, for example to attach objects to a hair tip, should run after it. A value set in Project Settings > Script Execution Order overrides this default; note that the default does not appear in that list.

## EZSoftBoneMaterial

Assets/Create/EZSoftBone/SBMat

![EZSoftBoneMaterial](Documentation~/Images/EZSoftBoneMaterial_Inspector.png)

- Damping: Higher values produce faster velocity decay, making motion appear more "floaty".
- Stiffness: Higher values preserve original shape better, making the structure feel stiffer.
- Resistance: External-force resistance. Higher values reduce influence from Gravity and Force-Module.
- Slackness: Higher values allow bone-chain length to change more easily, making chains easier to stretch.

Each parameter has an associated Curve, defining how values distribute across the bone hierarchy. The value multiplied by its curve is clamped to 0-1.

## EZSoftBoneCollider

![EZSoftBoneCollider](Documentation~/Images/EZSoftBoneCollider_Inspector.png)

- Reference Collider: All type of Unity Collider can be referenced, **An EZSoftBoneCollider does not need to reside on the same GameObject as its reference collider.** Sphere, Capsule and Box colliders use dedicated calculations; other types (including non-convex MeshCollider and TerrainCollider) use `Physics.ComputePenetration`. A non-convex mesh is treated as a surface, so bones that have already passed completely inside it will not be pushed out. Primitive colliders are recommended for performance and stability.
- Margin: Collision margin
- Inside Mode: Inside-collision behaviour setting, only supported on Sphere, Capsule and Box colliders

Collision is calculated on bone nodes only, not on the segments between them, so thin colliders may pass between two nodes. Adjust the bone layout in the model (for example, more bones on long chains) or increase Radius instead.

## EZSoftBoneForceField

Component that applies an `EZSoftBoneForce` asset to every `EZSoftBone` referencing it as Force Module. The force points along the component's local Z axis, so rotate the GameObject to change the wind direction.

- Conductivity: Delay of the force along the bone chain. Higher values make the force reach the bone tips later, producing a wave-like motion.
- Force: `EZSoftBoneForce` asset providing the force. It can be expanded and edited inline.
- Use Unscaled Time: Advance the force with `Time.unscaledDeltaTime`, so it keeps moving when `Time.timeScale` is 0. Enable it for soft bones using Unscaled Delta Time.

## EZSoftBoneForce

Assets/Create/EZSoftBone/SBForce

![EZSoftBoneForce_Curve](Documentation~/Images/EZSoftBoneForce_Inspector_Curve.png)
![EZSoftBoneForce_Perlin](Documentation~/Images/EZSoftBoneForce_Inspector_Perlin.png)

- Force: Base force magnitude. (applied along the force field's local Z-axis)
- Turbulence: Turbulence vector magnitude.
- Turbulence Mode:
  - Curve: Suitable for explosion-style effects.
    - Turbulence Time Cycle: Time cycle for curve-driven turbulence.
    - Turbulence Curve: Turbulence variation curve for each axis.
  - Perlin: Suitable for natural-wind simulation
    - Frequency: Turbulence noise frequency for each axis.
