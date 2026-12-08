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

## Current prototype systems

- Runtime-generated pitch, player, ball, opponent and goals.
- Touch joystick and kick control for Android.
- Player-follow and broadcast-style camera toggle.
- Basic opponent movement and shooting.
- Goal trigger volumes at both ends, score updates and ball reset.
- Match HUD with score and elapsed time.

## Create the first Unity scene

1. Open this repository in Unity Hub using a Unity 6 editor installation.
2. Allow Unity to import packages and compile scripts.
3. From the Unity menu, select BLVK → Setup Android Prototype Scene.
4. Open File → Build Profiles, select Android, and add the generated Assets/Scenes/BLVKMatch.unity scene if it is not already listed.
5. Build an APK for direct phone testing or an AAB for Google Play.

The scene setup utility also sets landscape orientation. The prototype has not yet been compiled or device-tested in this repository, so verify the Unity Console before creating a release build. An Android build also requires the Unity Android Build Support module (SDK, NDK and OpenJDK).

### Latest gameplay update

The mobile control overlay now includes SHOOT, PASS and TACKLE actions. Passing applies a lower, flatter impulse than shooting. Tackling at close range briefly interrupts the opponent and can knock the ball loose. These are prototype mechanics and still need playtesting and tuning in Unity on a real Android device.

### Goalkeeping and pitch update

- Added two basic goalkeeper actors that track the ball laterally and attempt a clearance when it enters their immediate area.
- Added touchlines, goal lines, a halfway line and rectangular penalty-area markings to the generated pitch.
- Goalkeeper movement and ball clearances are early prototype AI and require tuning after Unity playtesting.


### Team support and passing update

- Added five supporting players for each side (ten supporting players total) with lightweight formation-aware movement.
- The PASS action now selects a forward home-team teammate and directs the ball toward that player when a suitable target is available.
- Away-team support players shift with the ball while maintaining their own formation lanes.
- Replaced the placeholder centre-circle lines with a segmented circular pitch marking.
- Repaired the match bootstrap source formatting so the scene-generation script has valid line breaks.

This remains an early gameplay prototype: teammate movement and pass selection need Unity playtesting and tuning. The current scene still uses placeholder capsule players and does not yet contain a full 22-player match, licensed teams, animations, or online multiplayer.


### Team selection and adaptive graphics update

- Added a pre-match selector for original fictional club teams and national-team choices.
- The selected teams' names appear on the match scoreboard, and their kit colours are applied to the generated players.
- Added automatic low, balanced and high graphics profiles using device RAM, graphics memory and shadow support as simple heuristics.
- The match scene is generated only after the player presses KICK OFF.

Team names and colours are prototype placeholders; no official crests, licensed kits or player likenesses are included. Adaptive settings are initial heuristics and need profiling on a range of Android devices before release. The menu and gameplay changes still require a Unity Editor compile and Android device test.


### Player switching and opponent AI milestone

- Added a SWITCH control to cycle through the home team's controllable outfield players.
- Selected player movement and camera-follow target change together; unselected teammates return to formation AI.
- Improved the basic away striker's approach position, turning and shot timing.
- Fixed a stray escaped newline in the touch-control source that would have caused a C# syntax error.

This is still a small-sided prototype roster using capsule placeholders. The new controls and AI require Unity 6 compilation and on-device testing; no APK is claimed by this source update.


### Full-team formation milestone

- Expanded the home side to ten outfield players: one directly controlled player and nine formation teammates, plus a goalkeeper.
- Expanded the away side to ten outfield players: one AI striker and nine formation teammates, plus a goalkeeper.
- Spread both sides into defensive, midfield and forward lines across the generated pitch.
- Moved the away striker into the attacking half of the away side.
- Improved passing target selection so a controlled teammate can pass to another home player, including the original user-controlled player, without selecting itself.

The roster now creates 22 player actors including both goalkeepers, but the outfield actors remain simple capsules and most AI players still use basic formation movement. This is a roster-count milestone, not a finished professional 11v11 simulation. Unity compilation, collision tuning, match balancing and Android device testing are still required.


### BLVK Football branding and welcome screen

- Added an original shield-and-football app icon generator. In Unity, run **BLVK → Generate App Icon** to create and assign the Android icon.
- The welcome/team-selection screen now includes a dedicated founder-photo area above team selection.
- To show the founder's real photo, add the supplied image as `Assets/Resources/BLVKFounderPhoto.png` (or JPG) in the Unity project. The game loads it automatically; until then it displays an upload placeholder.
- The founder photo must be provided by the user. No substitute face or generated likeness is used.


### Add the BLVK founder welcome artwork

The welcome screen already loads a texture named `BLVKFounderPhoto` from Unity's Resources system. To install the supplied BLVK FOOTBALL welcome artwork:

1. Download `blvk_welcome_splash_optimized.jpg` from this conversation.
2. In the Unity project, create `Assets/Resources` if it does not exist.
3. Copy the image there and rename it exactly `BLVKFounderPhoto.jpg`.
4. Reopen Unity or wait for the asset import to finish, then run the match scene and check the welcome/team-selection screen.

The artwork is portrait 480 × 720 and is designed for the welcome photo panel. The actual image file is supplied separately because the connected GitHub file editor can commit text/source files but cannot upload binary image assets. The image has not been committed to the repository yet.
