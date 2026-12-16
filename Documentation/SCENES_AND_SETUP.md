# Scene and Unity setup

## Generate assets
Open the project in Unity 6.0 or a compatible newer Unity LTS editor. Choose **Detective > Build Playable Demo**. The command creates these scenes and configures their build order:

1. Splash
2. MainMenu
3. CaseSelect
4. Investigation
5. CaseResult
6. Finale

It also generates Alex Morgan, suspect, evidence, and noir button prefabs. The builder refuses to overwrite any scene or prefab already present at its output paths.

## Campaign flow
Splash advances to the main menu after a short pause or any key press. New Case clears local campaign progress; Continue opens case selection. Completed cases unlock the next file. Each case opens a story briefing, then the side-view investigation. Collect all three clues, ask all three suspects every interview question, and submit the culprit plus decisive clue on the deduction board. A correct deduction opens a case resolution screen. Finishing the fifth file leads to the ending and credits.

The evidence file, interview panels, and deduction board are in-game overlays on the investigation scene. They share the current case's data and saved evidence.

## Controls
- A/D or Left/Right: move.
- Space: jump.
- E: inspect the closest clue or talk to the closest suspect.
- Escape: pause or close the current investigation overlay.

The project uses Unity's legacy Input Manager axes. If your editor template defaults to the new Input System only, set Active Input Handling to Both or Input Manager (Old).

## Build Windows
After scene generation, choose **Detective > Build Windows x64**. The configured destination is Builds/Windows/Detective-The-Last-Clue.exe. A successful build must still be verified in Unity on the target machine.
