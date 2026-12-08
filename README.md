# BLVK FOOTBALL

An original Android football game built with Unity 6 and C#.

## Product direction
- Android-first; adaptive quality for a range of Android devices.
- Offline exhibition matches first, with online multiplayer designed as a later milestone.
- Club and national-team support through data-driven team definitions.
- Broadcast and player-follow camera modes.
- Original gameplay, UI, branding, and assets.

## Current prototype scope
This repository is being initialized for the first playable vertical slice:
1. A 3D pitch and match scene.
2. A controllable outfield player.
3. A football with basic movement and kick interaction.
4. A simple opponent/goal target and match HUD.
5. Android build configuration.

## Open in Unity
Install Unity 6 (6000.x) with Android Build Support, Android SDK & NDK tools, and OpenJDK. Open this repository as a Unity project. The initial project settings and scripts are being added progressively.

## Build note
A distributable APK/AAB requires a complete Unity Editor project and a configured Android signing setup. GitHub Actions can automate builds after a Unity license is configured in repository secrets.

## Development principles
Keep the first playable build lightweight and responsive. Use original assets or assets with clear redistribution rights; do not copy eFootball proprietary code, models, logos, or other protected content.
