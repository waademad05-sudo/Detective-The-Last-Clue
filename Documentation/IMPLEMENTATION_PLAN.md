# Implementation status

## Campaign content
- **5 linked Blackwood cases graduated in difficulty** (`case_01` through `case_05`: `سهلة` -> `متوسطة` -> `متوسطة` -> `صعبة` -> `نهائية`).
- **30 clues** (`5 + 6 + 6 + 6 + 7`) with distinct painted 256×256 icons, descriptions, and forensic notes.
- **18 suspect profiles** across all 5 cases, each with 3 case-specific questions, tailored replies, framed portraits, world sprites, and an **evidence confrontation (`مواجهة بالدليل`)** reaction.

## Gameplay & Noir UI
- **14-stage flow**: Splash -> Loading Screen -> Start Screen -> Main Menu -> Case Selection (5-card single row) -> Case Briefing Dossier -> Full-Screen 2D Crime Scene Investigation -> 8-slot Inventory Grid -> Suspect Interrogation -> Interactive Corkboard with Red Yarn -> Suspect Lineup Accusation -> Case Result (Grade `S/A/B/C`, Timer, Clues, Handcuff Polaroid) -> Next Case Preview -> Sunset Story Finale.
- **Arabic localization**: `ArabicLocalization.cs` + `Tahoma` primary dynamic font render connected Presentation Forms-B glyphs cleanly without diacritic boxes/gaps, handling Lam-Alif ligatures, bracket mirroring, non-wrapping HUD controls, and width-aware top-to-bottom RTL wrapping (`FixWrappedForWidth`).
- **Save persistence**: `SaveManager.cs` persists clues, interviews, confrontations, corkboard links, case completions, grades, times, and unlock progression.
