# ARSpace – AR Furniture Placement App

ARSpace is an Android augmented-reality furniture placement application built with Unity. It allows users to preview virtual furniture on detected horizontal surfaces and interact with placed objects.

## Features

- Detects horizontal surfaces using AR Foundation.
- Provides a catalogue of three furniture models:
  - `SM_Chair_13`
  - `SM_Sofa_41`
  - `SM_Coffee_Table_2`
- Places the selected furniture model on a detected surface.
- Supports furniture selection and visual selection highlighting.
- Provides controls to move, rotate, increase size, decrease size, and delete the selected object.

## Technology

- **Game engine:** Unity 6.5 (6000.5.8f1)
- **Language:** C#
- **Platform:** Android
- **AR components:** AR Session, XR Origin, AR Plane Manager, AR Raycast Manager
- **Test device:** Google Pixel 8 Pro

## Project structure

The Unity project root should contain these folders:

```text
ARSpace/
├── Assets/
├── Packages/
├── ProjectSettings/
├── .gitignore
└── README.md
```

Unity-generated folders such as `Library`, `Temp`, `Logs`, and local build output are excluded from Git because Unity recreates them when the project is opened.

## Getting started

1. Install Unity Hub and Unity **6.5 (6000.5.8f1)**.
2. In Unity Hub, add/open this repository's project folder.
3. If prompted, allow Unity to resolve and import the packages.
4. Open the `ARScene` scene.
5. In **File → Build Profiles**, select Android and ensure `ARScene` is included in the scene list.
6. Connect a supported ARCore Android device and enable USB debugging.
7. Select the device as the Run Device and choose **Build And Run**.

> Android Build Support, Android SDK & NDK Tools, and OpenJDK may be required in the Unity installation.

## Using the app

1. Launch ARSpace and allow the camera permission.
2. Move the phone to scan the environment until a horizontal surface is detected.
3. Choose **Chair**, **Sofa**, or **Coffee Table**.
4. Tap a detected surface to place the furniture.
5. Tap a placed item to select it.
6. Use the on-screen controls to move, rotate, resize, or delete the selected item.

## Furniture asset attribution

Furniture models are from **Low Poly Furniture Pack Free by IGS** on the Unity Asset Store:

[Low Poly Furniture Pack Free – Unity Asset Store](https://assetstore.unity.com/packages/3d/props/furniture/low-poly-furniture-pack-free-by-igs-389770)

Please retain the asset's original licence and attribution requirements when redistributing the project or its assets.

## Team

**Team 15**

| Roll No. | Name |
|---|---|
| SE24UCSE171 | P. Dhrupith Reddy |
| SE24UCSE139 | A. Manvith Reddy |
| SE24UCSE261 | K. Rutish Reddy |
| SE24UCSE137 | K. Jashwitha |
| SE24UCSE158 | K. Brundha |
| SE24UCSE130 | B. Sakshith Goud |
| SE24UARI020 | Nainika |

## Notes

- Open the project using the Unity version listed above where possible.
- Do not commit Unity's generated `Library`, `Temp`, `Logs`, or local build folders.
- If the project does not open cleanly, check the Unity Console for package or script compilation errors.
