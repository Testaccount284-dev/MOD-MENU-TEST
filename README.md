# MOD MENU TEST

A Unity starter project for a **left-hand-mounted in-world VR menu**.

This is a menu/UI component for a Unity project you own or are authorized to modify. It is not a game, multiplayer server, anti-cheat bypass, or gameplay cheat.

## Planned interaction

- Press **X on the left Quest controller** to show or hide the menu.
- The menu is attached directly to the assigned left-hand/controller anchor, at its local origin by default — **on the hand, not floating off to the side**.
- Point at UI controls with a tracked controller ray and press the trigger to activate them.
- Initial sample action: show a local test notification.

## Requirements

- Unity project (use the Unity version required by your chosen game/template)
- Unity Input System package
- XR Interaction Toolkit
- An XR rig with left and right controller transforms

## Add it to a Unity project

1. Copy `Assets/MOD_MENU_TEST` into the Unity project's `Assets` folder.
2. Add `HandMenuController.cs` to an object in the scene.
3. Create a **World Space Canvas** with a panel and UI buttons. Assign its root to `Menu Root`.
4. Assign the left controller/hand anchor to `Left Hand`.
5. Create an Input Action bound to `<XRController>{LeftHand}/primaryButton` (X on the Quest left controller) and assign it to `Toggle Menu Action`.
6. Add a `Tracked Device Graphic Raycaster` to the Canvas and configure the XR UI Input Module / EventSystem for tracked-device UI.
7. Wire the sample button's OnClick event to `HandMenuController.ShowTestNotification`.

The exact controller anchor and canvas rotation may need adjustment for the hand model and XR rig used by the project. The default local position is zero so the panel is anchored directly on the assigned hand transform.

## Notes

This is a source-code starter, not a ready-to-install APK. A compatible Unity game project is needed to build and test it on a Quest headset.
