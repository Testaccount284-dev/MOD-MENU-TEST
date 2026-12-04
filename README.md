# MOD MENU TEST

A Unity starter project for a **left-hand-mounted in-world VR debug menu**.

This repository starts with the menu interaction layer only. It does not include a game, multiplayer server, anti-cheat bypass, or gameplay cheats. Integrate it into a Unity project you own or are authorized to modify.

## Planned interaction

- Press the configured button on the **left controller** to show or hide the panel.
- The panel is a World Space Canvas parented to the left controller, so it appears inside the game beside your hand.
- Point at UI controls with a tracked controller ray and press its trigger to activate them.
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
4. Assign the left controller transform to `Left Hand`.
5. Create an Input Action for the desired left-controller button (for example, the left controller's primary button) and assign it to `Toggle Menu Action`.
6. Add a `Tracked Device Graphic Raycaster` to the Canvas and configure the XR UI Input Module / EventSystem for tracked-device UI.
7. Wire the sample button's OnClick event to `HandMenuController.ShowTestNotification`.

The script intentionally leaves the button binding configurable because different VR games and controller layouts use different input maps.

## Notes

This is a source-code starter, not a ready-to-install APK. A compatible Unity game project is needed to build and test it on a Quest headset.
