# Changelog

## [1.9.0] - 2026-12-14

### Breaking Changes

- Raised the minimum supported Unity version to 2022.3. The demo scenes and presets are now saved with Unity 2022.3 and cannot be opened reliably in older versions.
- Renamed `SetRestState()` to `ResetSimulation()`. It resets the simulated positions and velocities and never changes the rest pose, which the old name suggested. Update calls to `SetRestState()`.
- The `material` setter now behaves like `sharedMaterial` (same convention as `Renderer.material`): after `material = A`, reading `material` returns a copy owned by the component instead of asset A itself, so changes no longer affect other components sharing A. Use `sharedMaterial` to modify A directly.
- `EZSoftBone` now runs with `[DefaultExecutionOrder(1000)]`, after most scripts, so movement applied in other `LateUpdate` scripts is no longer one frame behind. Scripts that read bone positions in `LateUpdate` should run after it. A value set in Project Settings > Script Execution Order overrides it.
- Forces (Gravity, Force Module and Custom Force) are now multiplied by the uniform world scale (largest absolute axis of `lossyScale`, matching Radius) instead of the per-axis `localScale`. This fixes reversed forces on mirrored (negative-scale) objects, wrong directions on rotated non-uniformly scaled objects, and parent scale being ignored. Unchanged for objects with positive uniform scale and unscaled parents.

### Added

- Added the `Branch Rotation` option (off by default): bones with multiple children rotate from their children's average rest direction to their average simulated direction, so meshes skinned to branch points bend with the simulation.
- Added the `globalScale` property.
- Added `Use Unscaled Time` to `EZSoftBoneForceField`, so forces can keep moving when `Time.timeScale` is 0.
- Added demo scripts: `EZSoftBoneDemoHint` shows usage hints on screen (also in edit mode), and `EZSoftBoneDemoMover` moves an object back and forth along its local X axis by a relative offset range, so it can still be dragged freely. They are compiled into their own `EZhex1991.EZSoftBone.Demo` assembly.
- Added Japanese (`README.ja.md`) and Korean (`README.ko.md`) README, with a language bar at the top of every README.
- Documented runtime structure changes (`InitStructures()`), custom forces (`customForce`), teleporting (`ResetSimulation()`), execution order, Collision Layers and End Bones behaviour, and that collision is calculated on bone nodes only.

### Changed

- Renamed `README_CN.md` to `README.zh-Hans.md` to use standard language codes (BCP 47).
- Updated the Asset Store link.
- The English, Japanese and Korean README now link donations to PayPal (https://paypal.me/EZhex1991); the Chinese README keeps the existing donation image.
- Generic collision (Extra Colliders and non-primitive reference colliders) now uses `Physics.ComputePenetration`, pushing bones out to the surface in one step instead of moving them out gradually.
- `EZSoftBoneCollider` now supports non-convex MeshCollider (surface contact only) and other collider types such as TerrainCollider.
- Inside Mode on non-primitive colliders now logs a warning once instead of changing the `Inside Mode` setting.
- Sleep Threshold is now scaled with the world scale, so sleeping behaves the same at any object size.
- Accessing `material` in edit mode now logs a warning once and returns `sharedMaterial` instead of creating a copy.
- `InitStructures()` now restores the current pose before rebuilding at runtime, so it can be called directly while simulating. Previously, bones rebuilt in a simulated pose recorded it as their rest pose.
- Split the force documentation into `EZSoftBoneForceField` and `EZSoftBoneForce`, and fixed typos in the README.

### Fixed

- Fixed Box collider spacing being distorted when the collider's Transform is rotated by angles other than multiples of 90 degrees.
- Fixed Box collider Inside Mode flipping bones back and forth when the spacing exceeded half the box size.
- Fixed Box collider Outside Mode pushing bones toward a farther face on non-uniformly scaled boxes.
- Fixed Sphere collider Inside Mode ignoring the collider's Transform scale.
- Fixed an exception thrown while iterating colliders when an `EZSoftBoneCollider` referenced a non-convex MeshCollider.
- Fixed Extra Colliders on inactive GameObjects still affecting bones.
- Fixed material values multiplied by curves outside 0-1 making the simulation unstable; the results are now clamped to 0-1.
- Fixed `material` still returning the previously assigned material after `sharedMaterial` was changed.
- Fixed a clone created with `Instantiate` silently falling back to the default material when the original, whose `material` had been accessed, was destroyed. The clone now takes its own copy in `Awake`.
- Fixed runtime material copies and the default material being written into the serialized material field, which could leak them into saved scenes. Runtime copies are now marked `HideFlags.DontSave`, and `sharedMaterial` returns the default material without assigning it.
- Fixed the default material being created without `HideFlags.DontSave` and renamed on every access.
- Fixed changing `startDepth` at runtime affecting reverting and simulation before `InitStructures()` was called.
- Fixed the inspector refreshing the radius with the previous values, and only refreshing the first object when multiple objects were selected.
- Fixed the material inspector keeping a stale target after Undo, prefab revert or script assignment, which could apply edits to the previously referenced material.
- Fixed the force field gizmo using `Time.time` instead of the force field's own time, so it did not show the force actually applied.
## [1.8.3] - 2026-12-10

### Fixed

- Prevented invalid force values when the force time cycle is zero.
- Added safeguards for missing force modules, invalid colliders, and degenerate collision directions.
- Prevented Gravity Aligner floating-point errors.
- Released runtime-created material instances when they are no longer needed.

## [1.8.2] - 2026-11-24

### Changed

- Synchronized the shared nested editor drawer implementation.

## [1.8.1] - 2026-11-19

### Changed

- Raised the minimum supported Unity version to 2020.3.

## [1.8.0] - 2026-11-19

### Changed

- Migrated the package to the Unity Package Manager layout.
- Renamed the package identifier to `ezhex1991.ezsoftbone`.
- Moved demo content to `Samples~/Demo`.
- Moved documentation images to `Documentation~/Images`.
- Preserved Sample asset `.meta` files to keep Prefab and asset references valid.
- Updated Runtime and Editor assembly definitions.
- Updated README documentation and package metadata.

## [1.7.1] - 2026-10-19

### Changed

- Force module Rewritten
- Calculate force into speed instead of position
- Average speed with the last frame
- Removed unused parameter `iteration`
- **Performance** parameter section marked as Incomplete

## [1.6.1] - 2020-04-06

### Fixed

- EZNestedEditorAttribute was incompatible with EZSoftBoneMaterial (Default-Material editing should be disabled)

### Changed

- Nodes can be moved freely if their depth is less than `startDepth`
- Modified property order in the Inspector

### Added

- Custom `startDepth` can be specified via the function `RevertTransforms(int startDepth)`

## [1.6.0] - 2020-03-26

### Changed

- EZSoftBoneForce: now derives from ScriptableObject
- EZSoftBone: support specifying a force space for EZSoftBoneForce

## [1.5.2] - 2020-01-06

### Changed

- Garbage Collection Optimization: replace `Mathf.Max(a, b, c)` with `Mathf.Max(a, Mathf.Max(b, c))`

## [1.5.1] - 2019-12-13

### Fixed

- Fixed bug in `LengthUnification` (incorrect length calculation)

### Added

- Added a custom inspector for `EZSoftBone`; not all changes will trigger reconstruction now

### Changed

- Renamed some function

## [1.5.0] - 2019-12-11

### Added

- End Bones: end bones can now be specified
- Length Unification: 3 length-calculation modes are available, similar to "Sibling Constraints"
- Added set accessor for some properties
- Added public function `Reconstructure` to re-initialize the system after modifying properties at runtime.

### Changed

- Renamed some variables
- Replaced enum `SiblingConstraintMode` with `UnificationMode`

## [1.4.0] - 2019-11-25

### Changed

- Renamed to EZSoftBone.

## [1.3.0] - 2019-11-08

### Added

- GravityAligner: a transform can be assigned to control gravity influence on the system (inversely correlated to the dot product of the aligner’s Y‑axis and world Y‑axis)
- SimulateSpace: assign a transform as the simulation space; useful when the system needs to update alongside a moving object (e.g. hair inside a car)

### Fixed

- Fixed incorrect calculations for Iterations

### Changed

- Call `RevertTransforms` in `Update` instead of `LateUpdate`, `InternalAnimationUpdate` will be invoked between them

## [1.2.1] - 2019-10-11

### Added

- SiblingRotationConstraints: rotations are affected by Sibling Constraints if enabled
- Delta_Min: constant value (`1e-6`), simulation pasue if `deltaTime` falls below this threshold

## [1.2.0] - 2019-08-23

### Changed

- Restriction lengths are now scaled together with their associated transforms

### Removed

- End Node: this responsibility is left to modelers (removing it greatly improves code readability)

## [1.1.0] - 2019-07-24

### Added

- Added nested editor for PBMaterials

### Changed

- Package path changed to `Assets/EZhex1991/EZPhysicsBone`
- Shortened names for material, collider, and force module
- Revised some comments

## [1.0.0] - 2019-06-10

- First Release
