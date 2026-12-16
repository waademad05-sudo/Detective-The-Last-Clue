using System;
using UnityEngine;

namespace DetectiveLastClue
{
    [Serializable]
    public class EvidenceDefinition
    {
        public string id;
        public string title;
        [TextArea] public string description;
        [TextArea] public string forensicNote;
        public Vector2 position;
        public Color color;
        public string iconKey;
    }

    [Serializable]
    public class SuspectDefinition
    {
        public string id;
        public string name;
        public string role;
        [TextArea] public string profile;
        public string[] questions;
        public string[] dialogue;
        public string confrontEvidenceId;
        [TextArea] public string confrontReply;
        public string portraitKey;
        public Vector2 position;
    }

    [Serializable]
    public class BoardLinkDefinition
    {
        public string fromId;
        public string toId;
        public string description;
    }

    [Serializable]
    public class CaseDefinition
    {
        public string id;
        public string title;
        [TextArea] public string summary;
        public string location;
        public string difficulty;
        [TextArea] public string briefing;
        [TextArea] public string resolution;
        public string culpritId;
        public string proofEvidenceId;
        public string nextHook;
        public Color wallColor;
        public Color windowColor;
        public EvidenceDefinition[] evidence;
        public SuspectDefinition[] suspects;
        public BoardLinkDefinition[] keyLinks;
    }

    public static class CaseCatalog
    {
        public static readonly CaseDefinition[] All =
        {
            // CASE 1 (Easy): The Silent Apartment (5 clues, 3 suspects)
            new CaseDefinition
            {
                id = "case_01",
                title = "The Silent Apartment",
                summary = "A locked-room death inside an apartment sealed from within.",
                location = "Marlow House, Blackwood",
                difficulty = "easy",
                culpritId = "adrian",
                proofEvidenceId = "case_01_key_slip",
                briefing = "Retired bookkeeper Victor Hale was found dead inside his locked apartment. No forced entry appears on the door, yet broken glass lies outside. Expose how the killer entered.",
                resolution = "Building manager Adrian Vale used an unlogged duplicate key, silenced Victor over Account 44, and broke the window from inside to fake a break-in.",
                nextHook = "A railway clerk named Nora Quinn vanished after asking about Account 44.",
                wallColor = new Color(.13f, .14f, .16f),
                windowColor = new Color(.08f, .19f, .26f),
                evidence = new[]
                {
                    Clue("case_01_knife", "Stained Paper Knife", "A sharp letter opener stained with dried blood near the sofa.", "The handle was wiped clean with leather gloves, ruling out suicide.", -5.6f, new Color(.68f, .18f, .16f), "knife"),
                    Clue("case_01_print", "Balcony Boot Print", "A muddy wet print inside the locked balcony threshold.", "Rain started at 10:30, proving movement during the storm.", -2.6f, new Color(.35f, .52f, .58f), "fingerprint"),
                    Clue("case_01_letter", "Torn Warning Letter", "A half-burned note in the hearth: 'I will hand receipt 44 to police tonight.'", "Written in Victor's ledger hand shortly before the attack.", 0.4f, new Color(.72f, .58f, .36f), "letter"),
                    Clue("case_01_glass", "Shattered Window Glass", "Glass shards lie outside on the balcony rather than on the carpet.", "The window was smashed from inside to stage a burglary.", 3.6f, new Color(.48f, .64f, .72f), "glass"),
                    Clue("case_01_key_slip", "Duplicate-Key Slip", "Carbon receipt for a duplicate key rented by A. Vale, stamped with black wax 44.", "Proves Adrian secretly held an unauthorized key to Victor's flat.", 7.0f, new Color(.64f, .18f, .15f), "key_slip")
                },
                suspects = new[]
                {
                    Suspect("mara", "Mara Hale", "Victor's daughter", "Left before ten after arguing over selling the apartment.",
                        new[] { "When did you last see your father?", "What did he say about his papers?", "Who else owned spare keys?" },
                        new[] { "I left before ten while he was sorting old receipts.", "He kept saying Account 44 would ruin powerful people.", "Adrian kept every spare key in his basement lockbox." },
                        "case_01_letter", "Yes, I begged him to burn that warning letter and flee Blackwood, not face them alone!", "woman_young", -3.8f),
                    Suspect("ellis", "Ellis Reed", "Upstairs neighbor", "Heard a heavy thud and shattering glass after the storm began.",
                        new[] { "What sounds did you hear around 10:30?", "Did anyone use the fire escape?", "Where was Adrian when you looked?" },
                        new[] { "A dull thud at 10:25, followed ten minutes later by breaking glass.", "Nobody climbed the iron fire escape—it creaks loudly.", "Adrian was already downstairs pretending to unlock the lobby." },
                        "case_01_glass", "If the glass fell outside, then the killer broke it from inside to fool us all!", "man_older", 2.0f),
                    Suspect("adrian", "Adrian Vale", "Building manager", "Claims he locked the front entrance at ten and owned no duplicate key.",
                        new[] { "Where were you after ten o'clock?", "How did someone enter a locked flat?", "Have you ever copied tenant keys?" },
                        new[] { "I locked the lobby at ten and went straight to the boiler room.", "Must have been a burglar climbing up to the balcony window.", "Never! The locksmith must have confused my name in his book." },
                        "case_01_key_slip", "That carbon receipt should have been destroyed! Victor threatened to hand it over—44 gave me no choice!", "man_suit", 5.8f)
                },
                keyLinks = new[]
                {
                    Link("case_01_knife", "case_01_glass", "السكين الممسوحة والزجاج المتناثر للخارج يثبتان أنها جريمة مدبرة وليست سطواً."),
                    Link("case_01_letter", "case_01_key_slip", "تهديد فيكتور بفضح الحساب ٤٤ يرتبط مباشرة بختم ٤٤ على إيصال المفتاح."),
                    Link("case_01_key_slip", "adrian", "أدريان فيل هو الوحيد الذي استأجر نسخة مفتاح سرية تمكنه من دخول الشقة المغلقة.")
                }
            },

            // CASE 2 (Medium): The Missing Witness (6 clues, 3 suspects)
            new CaseDefinition
            {
                id = "case_02",
                title = "The Missing Witness",
                summary = "A night railway clerk vanished after uncovering a hidden freight dispatch.",
                location = "Blackwood Central Station",
                difficulty = "medium",
                culpritId = "bram",
                proofEvidenceId = "case_02_dispatch_copy",
                briefing = "Night clerk Nora Quinn disappeared from the rainy central station after promising to deliver proof of an altered train manifest. Trace her last steps across the platform.",
                resolution = "Stationmaster Bram Holt lured Nora into the east service tunnel and erased a covert freight shipment headed to Pier 9.",
                nextHook = "The cut telegraph points directly to Pier 9 and the harbor archive.",
                wallColor = new Color(.12f, .15f, .17f),
                windowColor = new Color(.08f, .2f, .25f),
                evidence = new[]
                {
                    Clue("case_02_ticket", "Torn Platform Ticket", "Nora's staff ticket punched at the closed signal platform after midnight.", "Proves she did not leave on the 11:00 passenger train.", -7.2f, new Color(.65f, .52f, .33f), "ticket"),
                    Clue("case_02_lantern", "Warm Signal Lantern", "Kerosene oil is still warm beside the east tunnel entrance.", "Carried recently from the stationmaster's desk toward the freight track.", -4.3f, new Color(.78f, .45f, .16f), "lantern"),
                    Clue("case_02_telegraph", "Cut Telegraph Strip", "Morse tape sent at 12:17 to Pier 9: 'Clear Crate 44. Silence clerk.'", "Links the station disappearance directly to the harbor smuggling ring.", -1.4f, new Color(.62f, .62f, .56f), "telegraph"),
                    Clue("case_02_tunnel_key", "Service Tunnel Key", "Brass tunnel key dropped near the grate with red office paint smears.", "Only the stationmaster's desk keyrack uses red enamel tags.", 1.5f, new Color(.74f, .58f, .28f), "key"),
                    Clue("case_02_station_log", "Crossed Gate Ledger", "Gate log shows the 12:15 freight departure crossed out in the same ink.", "Intentional attempt to erase a midnight shipment bound for Pier 9.", 4.4f, new Color(.68f, .54f, .34f), "ledger"),
                    Clue("case_02_dispatch_copy", "Carbon Dispatch Copy", "Erased second freight train entry signed with B. Holt's receiving stamp.", "Proves Bram Holt personally authorized the off-book midnight cargo.", 7.2f, new Color(.57f, .18f, .15f), "dispatch")
                },
                suspects = new[]
                {
                    Suspect("bram", "Bram Holt", "Stationmaster", "Insists the station closed at eleven and no freight train moved.",
                        new[] { "When did Nora finish her shift?", "Was any freight train dispatched?", "Who uses the east service tunnel?" },
                        new[] { "Nora clocked out at eleven at the west gate and walked home.", "Impossible—the freight yard shut down at nine.", "That tunnel has been rusted shut for months." },
                        "case_02_dispatch_copy", "You found the carbon copy?! That cargo belonged to people who don't leave witnesses behind!", "man_cap", -5.2f),
                    Suspect("june", "June Bell", "Platform porter", "Saw Nora carrying papers toward the east tunnel in fear.",
                        new[] { "Did you see Nora after eleven?", "Who else was on the platform?", "Where did you find her ticket?" },
                        new[] { "She asked where the east tunnel exits—she looked terrified.", "Bram took a lit lantern and followed her past the signal box.", "I picked up her torn ticket by the signal gate so it wouldn't blow away." },
                        "case_02_tunnel_key", "Look at the red enamel on that key—it fell right out of Bram's coat pocket!", "woman_worker", 1.6f),
                    Suspect("theo", "Theo Marsh", "Night journalist", "Waited for Nora at midnight and heard the office telegraph click.",
                        new[] { "Why were you at the station?", "What did you hear at 12:17?", "Did you see where the train went?" },
                        new[] { "Nora promised me documents proving city funds were leaving by rail.", "The office telegraph tapped out an urgent dispatch at 12:17.", "A dark freight car rolled toward Pier 9 with crates stamped 44." },
                        "case_02_telegraph", "12:17 to Pier 9—that matches the exact minute I heard the telegraph key!", "man_coat", 5.6f)
                },
                keyLinks = new[]
                {
                    Link("case_02_lantern", "case_02_tunnel_key", "المصباح الدافئ ومفتاح النفق يؤكدان أن المطاردة جرت داخل نفق الخدمة الشرقي."),
                    Link("case_02_telegraph", "case_02_dispatch_copy", "برقية ١٢:١٧ وسجل البوابة المشطوب يطابقان توقيت رحلة الشحن السرية."),
                    Link("case_02_dispatch_copy", "bram", "النسخة الكربونية تحمل ختم استلام برام هولت رغم إنكاره لوجود أي قطار شحن.")
                }
            },

            // CASE 3 (Medium): The Red Ledger at Pier 9 (6 clues, 4 suspects)
            new CaseDefinition
            {
                id = "case_03",
                title = "The Red Ledger",
                summary = "A smuggled Pier 9 crate and missing harbor ledger tie Blackwood's civic trust to Account 44.",
                location = "Pier 9 Harbor & Archive, Blackwood",
                difficulty = "medium",
                culpritId = "mina",
                proofEvidenceId = "case_03_twin_entry",
                briefing = "The station telegraph led to Pier 9, where Crate 44 arrived through the fog and the Red Ledger vanished from harbor customs. Expose who forged the records.",
                resolution = "Archivist Mina Shaw cleared Crate 44 through Pier 9, hid the real ledger, and falsified Account 44 payouts to the Vane Civic Trust.",
                nextHook = "Auditor Clara Venn took the Red Ledger numbers straight to Vane Estate.",
                wallColor = new Color(.09f, .12f, .15f),
                windowColor = new Color(.14f, .20f, .24f),
                evidence = new[]
                {
                    Clue("case_03_hook", "Stained Cargo Hook", "Iron stevedore hook beside Crate 44 with red wax smears.", "Used to pry open Crate 44 before customs inspection.", -7.2f, new Color(.65f, .18f, .16f), "hook"),
                    Clue("case_03_manifest", "Pier 9 Cargo Manifest", "Logs heavy crates labeled 'blank ledgers' unloaded at 12:45.", "Connects the hidden night freight train to Pier 9 harbor storage.", -4.3f, new Color(.62f, .24f, .18f), "manifest"),
                    Clue("case_03_mud_boot", "Chalk & Pier Mud Print", "Boot print mixing harbor mud with white archivist chalk leading inside.", "White chalk is used exclusively on the city archivist's desk.", -1.4f, new Color(.35f, .52f, .44f), "boot"),
                    Clue("case_03_seal", "Broken Pier 44 Seal", "Crushed black wax seal stamped 44 dusted with harbor brass and chalk.", "Broken hastily right before auditor Clara arrived.", 1.5f, new Color(.70f, .52f, .30f), "seal"),
                    Clue("case_03_red_ink", "Hidden Crimson Inkwell", "Specialty red inkwell hidden in Mina's drawer matching altered figures.", "Contradicts her claim that she only writes with blue fountain ink.", 4.4f, new Color(.68f, .15f, .15f), "ink"),
                    Clue("case_03_twin_entry", "Twin-Entry Carbon Sheet", "Hidden carbon sheet bearing Mina's initials beside the Account 44 payout.", "Decisive proof Mina personally forged the Vane Trust transfers.", 7.2f, new Color(.72f, .20f, .16f), "twin_entry")
                },
                suspects = new[]
                {
                    Suspect("mina", "Mina Shaw", "Harbor & city archivist", "Claims pages were already torn from the Red Ledger before she unlocked the archive.",
                        new[] { "When did you reach the pier archive?", "Do you keep duplicate carbon sheets?", "Which ink color do you use?" },
                        new[] { "Several ledger pages were missing before I unlocked the harbor room.", "I never keep private carbon copies of city records.", "I write exclusively in blue ink and have never touched red ink." },
                        "case_03_twin_entry", "I only copied the figures to protect myself if Vane turned on us! That carbon sheet was meant to stay locked inside the safe!", "woman_glasses", -6.2f),
                    Suspect("owen", "Owen Pike", "Pier warehouse foreman", "Unloaded Crate 44 from the barge on Mina's direct orders.",
                        new[] { "What was inside the ship's crate?", "Who told you to hide Crate 44?", "Where did the white chalk come from?" },
                        new[] { "Manifest claimed blank paper, yet it weighed like iron.", "Mina told me to hide Crate 44 behind her desk before auditors arrived.", "White archive chalk comes from Mina's desk, not the ship." },
                        "case_03_seal", "That crushed seal fell off the exact chest Mina made me hide behind her desk!", "man_worker", -2.0f),
                    Suspect("vance", "Captain Vance", "Cargo vessel captain", "Admits docking briefly in the Pier 9 fog under double payment.",
                        new[] { "Why dock at Pier 9 in dense fog?", "Who received the sealed crate?", "What number marked the cargo?" },
                        new[] { "I was paid triple to unload one sealed wooden crate off the books.", "The archivist signaled with a white kerchief and moved it with a cargo hook.", "The crate bore the number 44 stamped in thick black wax." },
                        "case_03_hook", "They pried Crate 44 open with that iron cargo hook the minute we reached Pier 9!", "man_older", 2.2f),
                    Suspect("clara", "Clara Venn", "City auditor", "Exposed forged payments to Vane Civic Trust before being threatened.",
                        new[] { "What irregularities did you uncover?", "Who opened the crate in archive?", "Why does Account 44 matter?" },
                        new[] { "Millions in civic funds were secretly diverted to Vane Civic Trust.", "Mina carried the broken seal and opened the box as soon as the ship docked.", "Account 44 is the master pipeline tying Vane to every city bribe." },
                        "case_03_red_ink", "Crimson ink! Those altered totals in Vane's file were written in that exact shade!", "woman_young", 6.2f)
                },
                keyLinks = new[]
                {
                    Link("case_03_manifest", "case_03_seal", "بيان شحن الرصيف التاسع وختم ٤٤ المكسور يربطان الصندوق المهرب بغرفة الأرشيف."),
                    Link("case_03_red_ink", "case_03_twin_entry", "الحبر الأحمر السري يطابق التعديلات المزورة على ورقة القيود المزدوجة."),
                    Link("case_03_twin_entry", "mina", "الورقة الكربونية تحمل الأحرف الأولى لمينا بجانب دفعة الحساب ٤٤.")
                }
            },

            // CASE 4 (Hard): The Glasshouse Alibi (6 clues, 4 suspects)
            new CaseDefinition
            {
                id = "case_04",
                title = "The Glasshouse Alibi",
                summary = "A spliced security film protects Elias Vane's alibi on the night Clara Venn was attacked.",
                location = "Vane Glasshouse Estate",
                difficulty = "hard",
                culpritId = "lucian",
                proofEvidenceId = "case_04_film_splice",
                briefing = "Auditor Clara Venn survived an assault inside the glasshouse estate. Security chief Lucian Frost insists the surveillance reel is unbroken and Vane never left. Shatter that alibi.",
                resolution = "Lucian Frost spliced the surveillance film with darkroom solvent, wound the guard clock back 15 minutes, and hid Vane's exit toward Blackwood Hall.",
                nextHook = "The deleted 15 minutes point to Elias Vane's secret summit inside Blackwood Hall.",
                wallColor = new Color(.11f, .16f, .15f),
                windowColor = new Color(.17f, .28f, .22f),
                evidence = new[]
                {
                    Clue("case_04_pruner", "Garden Pruner", "Blade smeared with damp garden soil and glass dust matching the service pane.", "Used to pry open the glass pane from the garden corridor.", -7.2f, new Color(.33f, .48f, .32f), "pruner"),
                    Clue("case_04_keycard", "Service Keycard Log", "Records garden door access at 12:17 even though security claims it stayed locked.", "Contradicts Lucian's patrol report.", -4.3f, new Color(.57f, .49f, .32f), "keycard"),
                    Clue("case_04_soil_glass", "Soil & Glass Shards", "Shattered pane fragments mixed with garden mud inside the hallway.", "Shows entry came from the dark exterior garden path.", -1.4f, new Color(.45f, .62f, .54f), "glass"),
                    Clue("case_04_guard_watch", "Tampered Security Clock", "Guard-desk clock wound back fifteen minutes manually.", "Altered to mask the missing interval on the surveillance reel.", 1.5f, new Color(.72f, .58f, .32f), "watch"),
                    Clue("case_04_solvent", "Darkroom Film Solvent", "Bottle of film-splicing cement carrying Lucian's glove smudge.", "Chemical matches the freshly sealed seam on the security tape.", 4.4f, new Color(.52f, .42f, .64f), "vial"),
                    Clue("case_04_film_splice", "Spliced Security Film", "Camera reel cleanly cut and resealed over a 15-minute gap when Vane slipped out.", "Smoking gun proving Lucian falsified the continuous surveillance alibi.", 7.2f, new Color(.62f, .18f, .15f), "film")
                },
                suspects = new[]
                {
                    Suspect("lucian", "Lucian Frost", "Estate security chief", "Swears the surveillance tape is continuous and no door opened after dusk.",
                        new[] { "Is the security recording unbroken?", "Who holds service keycard overrides?", "What chemicals are in the darkroom?" },
                        new[] { "I watched every frame—zero missing minutes.", "Only Vane and I have override badges for the garden door.", "Just normal photo developer; nothing for cutting film." },
                        "case_04_film_splice", "That splice should have held! Vane ordered me to cover the fifteen minutes he left the estate!", "man_guard", -6.2f),
                    Suspect("ada", "Ada Wren", "Head gardener", "Swept glass inside the service door and noticed Lucian hiding tools.",
                        new[] { "Where did the broken glass fall?", "Did anyone borrow your pruners?", "Was the card reader tampered with?" },
                        new[] { "Inside the stone corridor—someone broke in from outside.", "Lucian took my shears and told me not to log the broken glass.", "Lucian reset the card terminal right as the storm hit." },
                        "case_04_pruner", "Those are my garden shears! Lucian returned them smeared with wet glass dust!", "woman_worker", -2.0f),
                    Suspect("elias", "Elias Vane", "Civic trust director", "Claims he remained inside the glasshouse entertaining guests all evening.",
                        new[] { "Why did Clara visit the estate?", "Did you leave the conservatory?", "Do you recognize a black-stone seal?" },
                        new[] { "Clara came making wild accusations about civic trust audits.", "My security chief's film proves I never stepped outside.", "I have never owned a black-stone signet ring." },
                        "case_04_keycard", "A 12:17 badge scan? Perhaps Frost stepped out for inspection—ask him, not me!", "man_suit", 2.2f),
                    Suspect("arthur", "Arthur Bell", "Gatehouse guard", "Noticed the guardhouse clock lagged fifteen minutes behind his pocket watch.",
                        new[] { "Did the gate clock lose time?", "Anyone enter the darkroom tonight?", "Did anyone leave the rear gate?" },
                        new[] { "Someone manually turned the desk clock back fifteen minutes.", "Lucian locked himself inside the photo darkroom for half an hour.", "I saw a black car leave through the rear gate toward Blackwood Hall at 12:20." },
                        "case_04_guard_watch", "Yes! That stopped mechanism proves Lucian reset the desk clock to match his cut tape!", "man_older", 6.2f)
                },
                keyLinks = new[]
                {
                    Link("case_04_pruner", "case_04_keycard", "مقص التقليم وسجل البطاقة عند ١٢:١٧ يثبتان اختراق باب الخدمة سراً."),
                    Link("case_04_solvent", "case_04_film_splice", "المذيب الكيميائي يطابق تماماً وصلة اللحام على شريط المراقبة المقطوع."),
                    Link("case_04_film_splice", "lucian", "قص الشريط وإرجاع الساعة يثبتان تلاعب لوسيان فروست لإخفاء خروج فين.")
                }
            },

            // CASE 5 (Final): The Last Clue (7 clues, 4 suspects)
            new CaseDefinition
            {
                id = "case_05",
                title = "The Last Clue",
                summary = "All four previous Blackwood cases converge in Blackwood Hall to unmask Account 44's mastermind.",
                location = "Blackwood Hall",
                difficulty = "final",
                culpritId = "elias",
                proofEvidenceId = "case_05_master_impression",
                briefing = "Every murder, erased train dispatch, Pier 9 smuggling ledger, and glasshouse cover-up leads to Blackwood Hall. Present the final proof tying the entire Account 44 conspiracy together.",
                resolution = "Elias Vane orchestrated twenty years of theft and cover-ups under Account 44. His black-stone signet impression matches the mark on the duplicate-key slip, freight dispatch, Red Ledger, and hush files. Alex Morgan closes the Blackwood files.",
                nextHook = "The truth is uncovered. The Blackwood crime wave is over.",
                wallColor = new Color(.13f, .13f, .17f),
                windowColor = new Color(.18f, .2f, .29f),
                evidence = new[]
                {
                    Clue("case_05_archive_map", "Master Conspiracy Map", "Maps every route from Marlow House, Central Station, Pier 9, and the Glasshouse to this hall.", "Proves Blackwood Hall is the command hub of the network.", -7.6f, new Color(.35f, .44f, .56f), "map"),
                    Clue("case_05_voice_reel", "Confession Voice Reel", "Audio tape recording Vane ordering cover-ups and ledger forgeries.", "Captures Elias Vane's own voice directing the witness silencing.", -5.0f, new Color(.63f, .48f, .3f), "reel"),
                    Clue("case_05_trust_deed", "Vane Trust Deed", "Founding charter proving Account 44 diverted civic funds into Vane's private vault.", "Establishes the twenty-year financial motive behind every crime.", -2.5f, new Color(.72f, .58f, .36f), "contract"),
                    Clue("case_05_bribe_list", "Numbered Bribe Ledger", "Pocket ledger listing Adrian, Bram, Mina, and Lucian funded under 44.", "Ties every single culprit from the previous four cases to one payroll.", 0.0f, new Color(.68f, .22f, .20f), "ledger"),
                    Clue("case_05_victor_letter", "Victor Hale's Last Letter", "Unmailed testament: 'If I die, the black-stone ring belongs to Elias Vane.'", "Completes the circle back to the very first victim in Case 1.", 2.5f, new Color(.76f, .64f, .44f), "letter"),
                    Clue("case_05_clinic_file", "Cover-Up Hush Order", "Secret order approving sedatives and false identities to silence old witnesses, signed by Vane.", "Reveals how Elias buried earlier witnesses for twenty years.", 5.0f, new Color(.65f, .22f, .22f), "syringe"),
                    Clue("case_05_master_impression", "Master Seal Impression", "Black-stone signet impression matching every 44 wax stamp across all files.", "The undeniable last clue locking Elias Vane to the entire conspiracy.", 7.6f, new Color(.64f, .17f, .14f), "seal")
                },
                suspects = new[]
                {
                    Suspect("elias", "Elias Vane", "Director of the Vane Civic Trust", "Claims his subordinates acted alone and no single clue ties him to the murders.",
                        new[] { "Why does every file point to you?", "Did you order the cover-ups?", "Whose seal bears the number 44?" },
                        new[] { "I built the trust to modernize Blackwood, not manage reckless clerks.", "Adrian, Bram, Mina, and Lucian all acted on their own.", "Anyone can stamp a number on wax—it proves nothing in court." },
                        "case_05_master_impression", "That seal... you matched the stone fracture! Very well, detective—none of them moved without my word, and Account 44 built this entire city!", "man_suit", -6.2f),
                    Suspect("clara", "Clara Venn", "City auditor & survivor", "Followed Account 44 through every audit and survived Vane's glasshouse trap.",
                        new[] { "When did Account 44 begin?", "How did Vane hide the transfers?", "What proves his personal order?" },
                        new[] { "Exactly twenty years ago, funding every cover-up.", "Every forged payout carried the same black-stone wax impression.", "The voice reel and pocket ledger list every conspirator he paid." },
                        "case_05_trust_deed", "The original founding charter! Account 44 leads straight into Vane's personal vault!", "woman_young", -2.0f),
                    Suspect("mara", "Mara Hale", "Witness from Case 1", "Brought her father's hidden warning pointing straight to Blackwood Hall.",
                        new[] { "Why did Victor keep the slip?", "Did he ever name Elias Vane?", "What ties Case 1 to tonight?" },
                        new[] { "Father suspected the city trust was using duplicate keys and falsified books.", "He warned me never to trust the man behind the black-stone ring.", "His last letter confirms the man behind Account 44 was Elias Vane." },
                        "case_05_victor_letter", "My father left that letter knowing you would uncover every link—for him and every victim!", "woman_glasses", 2.2f),
                    Suspect("hayes", "Inspector Hayes", "Retired police chief", "Twenty years ago Vane pressured him to bury earlier Account 44 complaints.",
                        new[] { "Why was Account 44 buried earlier?", "Who pressured the precinct?", "How can we seal the indictment?" },
                        new[] { "Every time my detectives got close, key witnesses vanished or files burned.", "Elias Vane funded city commissioners and threatened anyone digging deeper.", "Match his black-stone signet impression to the earlier wax stamps—no jury can ignore it." },
                        "case_05_bribe_list", "Every name from the apartment to the glasshouse—this pocket ledger finishes his empire for good!", "man_older", 6.2f)
                },
                keyLinks = new[]
                {
                    Link("case_05_bribe_list", "case_05_voice_reel", "قائمة الرشاوى وشريط الاعتراف يربطان الجناة الأربعة بأمر إلياس فين."),
                    Link("case_05_victor_letter", "case_05_master_impression", "وصية فيكتور هيل الأخيرة تطابق تماماً طبعة الختم الأسود الأصلية."),
                    Link("case_05_master_impression", "elias", "طبعة الخاتم الأسود هي الدليل الأخير الذي يدين إلياس فين بكل القضايا.")
                }
            }
        };

        private static EvidenceDefinition Clue(string id, string title, string details, string forensic, float x, Color color, string iconKey) =>
            new EvidenceDefinition
            {
                id = id,
                title = title,
                description = details,
                forensicNote = forensic,
                position = new Vector2(x, -3.12f),
                color = color,
                iconKey = iconKey
            };

        private static SuspectDefinition Suspect(
            string id, string name, string role, string profile,
            string[] questions, string[] lines,
            string confrontEvidenceId, string confrontReply,
            string portraitKey, float x) =>
            new SuspectDefinition
            {
                id = id,
                name = name,
                role = role,
                profile = profile,
                questions = questions,
                dialogue = lines,
                confrontEvidenceId = confrontEvidenceId,
                confrontReply = confrontReply,
                portraitKey = portraitKey,
                position = new Vector2(x, -3.08f)
            };

        private static BoardLinkDefinition Link(string fromId, string toId, string description) =>
            new BoardLinkDefinition { fromId = fromId, toId = toId, description = description };

        public static CaseDefinition Get(int index) => All[Mathf.Clamp(index, 0, All.Length - 1)];

        public static int IndexOf(string id)
        {
            for (int i = 0; i < All.Length; i++) if (All[i].id == id) return i;
            return -1;
        }
    }
}
