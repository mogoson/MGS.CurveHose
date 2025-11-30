[TOC]

# MGS.CurveHose

## Summary

- Render dynamic hose mesh base on mono curve.

## Ability

- Create smooth **Curve** in 3D space.
- Create dynamic mesh base on Curve.
- Create **Renderer** to display hose mesh in scene.

## Install

- Unity --> Window --> Package Manager --> "+" --> Add package from git URL...

  ```text
  https://github.com/mogoson/MGS.BaseEditor.git?path=/Assets
  https://github.com/mogoson/MGS.Curve.git?path=/Assets
  https://github.com/mogoson/MGS.CurveHose.git?path=/Assets
  ```

# Usage

- Attach a mono curve component to game object.

  ```tex
  MonoHermiteCurve MonoBezierCurve MonoHelixCurve MonoEllipseCurve MonoSinCurve
  ```

- Attach mono curve hose component to the game object.

  ```tex
  MonoCurveMeshHose
  ```

- Rebuild mono curve runtime, and mono curve hose component will auto Rebuild.

## Samples

- Unity --> Window --> Package Manager --> Packages-Mogoson --> Curve Hose --> Samples.

------

Copyright © 2025 Mogoson.	mogoson@outlook.com