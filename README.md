# Detective: The Last Clue (المحقق: الدليل الأخير)

A Windows 2D side-view noir investigation game built with Unity 6, following Detective Alex Morgan across **five interconnected Blackwood cases graduated in difficulty** and **30 clues**.

## Run it
1. Launch `Builds/Windows-Playable/Detective-The-Last-Clue-NoirV2.exe` directly, **or** open this folder in Unity `6000.0.0f1` (or newer compatible LTS).
2. In Unity Editor, choose **Detective > Build Playable Demo** to import `Assets/Resources/NoirV2` sprites and generate all six scenes and prefabs.
3. Choose **Detective > Build Windows x64** to export the Windows executable.

Controls:
- **A / D** or **Arrow Keys**: Move left / right
- **Space**: Jump
- **E**: Examine nearby clue or interrogate nearby suspect
- **I**: Open Evidence Inventory (8-slot grid + forensic inspection)
- **J**: Open Corkboard Investigation Board & link leads with red yarn
- **Esc**: Pause menu or close active overlay

## Campaign (5 Graduated Cases • 30 Clues • 18 Suspect Profiles)
1. **الشقة الصامتة (The Silent Apartment)** — Marlow House (`سهلة` • 5 clues, 3 suspects)
2. **الشاهدة المفقودة (The Missing Witness)** — Blackwood Central Station (`متوسطة` • 6 clues, 3 suspects)
3. **السجل الأحمر (The Red Ledger)** — Pier 9 Harbor & Archive (`متوسطة` • 6 clues, 4 suspects)
4. **ذريعة البيت الزجاجي (The Glasshouse Alibi)** — Vane Glasshouse Estate (`صعبة` • 6 clues, 4 suspects)
5. **الدليل الأخير (The Last Clue)** — Blackwood Hall (`نهائية` • 7 clues, 4 suspects)

## Game Flow & Features
- Opening Splash -> Rainy Blackwood Loading Bar -> Vintage Car & Streetlamp Start Screen -> Main Menu with Alex Morgan Portrait & Blackwood Skyline
- Single-row 5-Card Case Selection Grid with difficulty badges (`سهلة` / `متوسطة` / `صعبة` / `نهائية`), unlock progression, and completion grades
- Full-screen 2D crime-scene investigation (auto-clamped to scene backdrop with zero side borders) with floating `!` / `؟` hotspot indicators, 8-slot painted evidence inventory with forensic analysis notes, two-sided suspect interrogation with case-specific questions & **evidence confrontation (`مواجهة بالدليل`)**, interactive **corkboard (`لوحة التحقيق`)** with red-yarn clue linking, suspect lineup accusation (`من هو الجاني؟`), graded Case Result + handcuff polaroid + Next Case preview, and Sunset Ending Finale.
