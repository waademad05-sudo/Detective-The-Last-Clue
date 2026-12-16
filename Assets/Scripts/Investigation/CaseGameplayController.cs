using System.Collections.Generic;
using UnityEngine;

namespace DetectiveLastClue
{
    public class CaseGameplayController : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private Sprite shapeSprite;
        [SerializeField] private Sprite[] caseBackgrounds;
        [SerializeField] private Sprite[] suspectPortraits;
        [SerializeField] private GameObject evidencePrefab;
        [SerializeField] private GameObject suspectPrefab;
        [SerializeField] private float interactionRadius = 1.65f;

        private CaseDefinition data;
        private PlayerController movement;
        private Transform world;
        private string mode = "briefing";
        private string clueTarget;
        private string suspectTarget;
        private string interviewId;
        private string chosenSuspect;
        private string chosenProof;
        private string message = "";
        private string selectedInventoryId;
        private string selectedBoardNodeId;
        private string boardNote = "";
        private bool choosingConfrontProof;
        private string pendingClickClueId;
        private string pendingClickSuspectId;
        private readonly HashSet<int> asked = new HashSet<int>();
        private readonly List<EvidenceInteractable> worldClues = new List<EvidenceInteractable>();
        private readonly List<SuspectInteractable> worldSuspects = new List<SuspectInteractable>();
        private readonly List<(string a, string b)> localLinks = new List<(string a, string b)>();
        private bool solved;
        private float caseElapsedSeconds;
        private int wrongAttempts;
        private Texture2D corkboardTex;
        private Texture2D alexCutoutTex;
        private Sprite questionIcon;

        public void Configure(Transform actor, Sprite sprite, GameObject evidence, GameObject suspect)
        {
            player = actor;
            shapeSprite = sprite;
            evidencePrefab = evidence;
            suspectPrefab = suspect;
        }

        private void Start()
        {
            data = CaseCatalog.Get(GameFlow.SelectedCaseIndex);
            if (player == null)
            {
                var go = GameObject.FindGameObjectWithTag("Player");
                if (go != null) player = go.transform;
            }
            if (player == null || shapeSprite == null)
            {
                Debug.LogError("Investigation scene needs Alex Morgan and the shared sprite.");
                enabled = false;
                return;
            }

            movement = player.GetComponent<PlayerController>();
            corkboardTex = NoirEvidenceArt.LoadUITexture("CorkboardArt");
            Sprite alexSprite = NoirEvidenceArt.LoadCharacterSprite("AlexMorganPortraitCutout");
            if (alexSprite != null) alexCutoutTex = alexSprite.texture;
            BuildWorld(GameFlow.SelectedCaseIndex);
            if (movement != null) movement.enabled = false;
            Time.timeScale = 0f;
            if (NoirAudioDirector.Instance == null) gameObject.AddComponent<NoirAudioDirector>();
        }

        private void Update()
        {
            if (mode == "play" && !solved)
            {
                caseElapsedSeconds += Time.unscaledDeltaTime;
                FindTarget();
                AnimateSuspectsIdle();
                HandleWorldClick();

                if (!string.IsNullOrEmpty(pendingClickClueId) && clueTarget == pendingClickClueId)
                {
                    string id = pendingClickClueId;
                    pendingClickClueId = null;
                    movement?.ClearMoveTarget();
                    Collect(id);
                }
                else if (!string.IsNullOrEmpty(pendingClickSuspectId) && suspectTarget == pendingClickSuspectId)
                {
                    string id = pendingClickSuspectId;
                    pendingClickSuspectId = null;
                    movement?.ClearMoveTarget();
                    BeginInterview(GameFlow.SelectedCaseIndex, id);
                }

                if (Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.05f)
                {
                    pendingClickClueId = null;
                    pendingClickSuspectId = null;
                }

                if (Input.GetKeyDown(KeyCode.I)) OpenInventory();
                if (Input.GetKeyDown(KeyCode.J)) OpenBoard();
                if (Input.GetKeyDown(KeyCode.E))
                {
                    if (!string.IsNullOrEmpty(clueTarget)) Collect(clueTarget);
                    else if (!string.IsNullOrEmpty(suspectTarget)) BeginInterview(GameFlow.SelectedCaseIndex, suspectTarget);
                }
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (mode == "play") Pause();
                else if (mode == "accuse") mode = "board";
                else if (mode == "pause" || mode == "inventory" || mode == "board" || mode == "interview") Resume();
            }
        }

        private void AnimateSuspectsIdle()
        {
            float t = Time.time;
            for (int i = 0; i < worldSuspects.Count; i++)
            {
                SuspectInteractable s = worldSuspects[i];
                if (s == null) continue;
                Transform art = s.transform.Find("Illustrated Witness");
                if (art == null) continue;
                float breath = Mathf.Sin(t * 1.9f + i * 1.3f) * 0.012f;
                Vector3 sc = art.localScale;
                float absX = Mathf.Abs(sc.x);
                art.localScale = new Vector3(sc.x, absX * (1f + breath), 1f);
            }
        }

        private void HandleWorldClick()
        {
            if (!Input.GetMouseButtonDown(0)) return;
            float ui = NoirRuntimeTheme.Scale;
            float mouseYFromTop = Screen.height - Input.mousePosition.y;
            if (mouseYFromTop < 96f * ui || mouseYFromTop > Screen.height - 64f * ui) return;

            Camera cam = Camera.main;
            if (cam == null) return;
            Vector3 worldPt = cam.ScreenToWorldPoint(Input.mousePosition);
            Vector2 p2 = new Vector2(worldPt.x, worldPt.y);

            foreach (EvidenceInteractable clue in worldClues)
            {
                if (clue == null || !clue.gameObject.activeInHierarchy || clue.IsCollected) continue;
                if (Vector2.Distance(p2, clue.transform.position) <= 1.25f)
                {
                    if (clueTarget == clue.EvidenceId) Collect(clue.EvidenceId);
                    else
                    {
                        pendingClickClueId = clue.EvidenceId;
                        pendingClickSuspectId = null;
                        movement?.SetMoveTarget(clue.transform.position.x);
                    }
                    return;
                }
            }

            foreach (SuspectInteractable susp in worldSuspects)
            {
                if (susp == null || !susp.gameObject.activeInHierarchy) continue;
                Vector2 center = (Vector2)susp.transform.position + Vector2.up * 1.2f;
                if (Mathf.Abs(p2.x - center.x) <= 1.15f && Mathf.Abs(p2.y - center.y) <= 2.35f)
                {
                    if (suspectTarget == susp.SuspectId) BeginInterview(GameFlow.SelectedCaseIndex, susp.SuspectId);
                    else
                    {
                        pendingClickSuspectId = susp.SuspectId;
                        pendingClickClueId = null;
                        movement?.SetMoveTarget(susp.transform.position.x);
                    }
                    return;
                }
            }

            pendingClickClueId = null;
            pendingClickSuspectId = null;
            movement?.SetMoveTarget(p2.x);
        }

        private void OpenInventory()
        {
            mode = "inventory";
            selectedInventoryId = null;
            foreach (EvidenceDefinition e in data.evidence)
            {
                if (SaveManager.Instance != null && SaveManager.Instance.HasEvidence(e.id))
                {
                    selectedInventoryId = e.id;
                    break;
                }
            }
            if (movement != null) movement.enabled = false;
            Time.timeScale = 0f;
        }

        private void OpenBoard()
        {
            mode = "board";
            selectedBoardNodeId = null;
            boardNote = ArabicLocalization.Get("link_help");
            message = Readiness();
            if (movement != null) movement.enabled = false;
            Time.timeScale = 0f;
            NoirAudioDirector.Instance?.PlayPinSound();
        }

        private void BuildWorld(int index)
        {
            world = new GameObject("Case Environment").transform;
            worldClues.Clear();
            worldSuspects.Clear();

            float stageHalfW = 10.8f;
            float stageHalfH = 6.075f;
            Camera mainCam = Camera.main;
            float camHalfH = mainCam != null && mainCam.orthographic ? mainCam.orthographicSize : 4.8f;
            float camHalfW = camHalfH * (mainCam != null ? mainCam.aspect : (16f / 9f));

            Sprite backdropSprite = NoirEvidenceArt.GetCaseSceneSprite(index);
            if (backdropSprite == null && caseBackgrounds != null && index < caseBackgrounds.Length)
                backdropSprite = caseBackgrounds[index];

            if (backdropSprite != null)
            {
                var backdrop = new GameObject("Case Artwork");
                backdrop.transform.SetParent(world, false);
                var art = backdrop.AddComponent<SpriteRenderer>();
                art.sprite = backdropSprite;
                art.sortingOrder = -20;

                float spriteW = backdropSprite.bounds.size.x;
                float spriteH = backdropSprite.bounds.size.y;
                float targetW = Mathf.Max(21.6f, camHalfW * 2.38f);
                float targetH = Mathf.Max(12.15f, camHalfH * 2.15f);
                float scale = Mathf.Max(targetW / Mathf.Max(0.01f, spriteW), targetH / Mathf.Max(0.01f, spriteH));
                backdrop.transform.localScale = new Vector3(scale, scale, 1f);
                stageHalfW = spriteW * scale * 0.5f;
                stageHalfH = spriteH * scale * 0.5f;
            }
            else
            {
                Rect("Night", new Vector3(0, 0, 0), new Vector2(24, 13), new Color(.025f, .04f, .055f), -20);
                Rect("Wall", new Vector3(0, .2f, 0), new Vector2(22, 8.2f), data.wallColor, -10);
                Rect("Floor", new Vector3(0, -3.85f, 0), new Vector2(22, .3f), new Color(.25f, .22f, .18f), 0);
            }

            float floorOffsetY = GetCaseFloorOffsetY(index);

            var floor = new GameObject("Walkable Floor");
            floor.transform.SetParent(world, false);
            floor.transform.position = new Vector3(0, -4.02f + floorOffsetY, 0);
            floor.AddComponent<BoxCollider2D>().size = new Vector2(24f, .36f);

            if (player != null && !Mathf.Approximately(floorOffsetY, 0f))
            {
                Vector3 p = player.position;
                Vector3 shifted = new Vector3(p.x, p.y + floorOffsetY, p.z);
                player.position = shifted;
                var rb = player.GetComponent<Rigidbody2D>();
                if (rb != null) rb.position = shifted;
            }

            foreach (EvidenceDefinition e in data.evidence)
            {
                var g = evidencePrefab != null ? Instantiate(evidencePrefab, world) : new GameObject(e.title);
                g.name = e.title;
                g.transform.position = new Vector3(e.position.x, -3.30f + floorOffsetY, 0);
                g.transform.localScale = new Vector3(.64f, .64f, 1);

                var sr = g.GetComponent<SpriteRenderer>();
                if (sr == null) sr = g.AddComponent<SpriteRenderer>();
                sr.sprite = NoirEvidenceArt.GetSprite(string.IsNullOrEmpty(e.iconKey) ? e.id : e.iconKey);
                sr.color = Color.white;
                sr.sortingOrder = 6;
                if (g.GetComponent<NoirEvidencePulse>() == null) g.AddComponent<NoirEvidencePulse>();

                var col = g.GetComponent<BoxCollider2D>();
                if (col == null) col = g.AddComponent<BoxCollider2D>();
                col.isTrigger = true;
                col.size = new Vector2(.95f, .95f);

                var evidence = g.GetComponent<EvidenceInteractable>();
                if (evidence == null) evidence = g.AddComponent<EvidenceInteractable>();
                evidence.Configure(e.id, e.title, e.description);
                if (SaveManager.Instance != null && SaveManager.Instance.HasEvidence(e.id)) g.SetActive(false);
                worldClues.Add(evidence);
            }

            for (int i = 0; i < data.suspects.Length; i++)
            {
                SuspectDefinition s = data.suspects[i];
                var g = suspectPrefab != null ? Instantiate(suspectPrefab, world) : new GameObject(s.name);
                g.name = s.name;
                g.transform.position = new Vector3(s.position.x, -3.15f + floorOffsetY, 0);

                var col = g.GetComponent<BoxCollider2D>();
                if (col == null) col = g.AddComponent<BoxCollider2D>();
                col.isTrigger = true;
                col.size = new Vector2(1.25f, 4.0f);
                col.offset = new Vector2(0f, 1.32f);

                var talk = g.GetComponent<SuspectInteractable>();
                if (talk == null) talk = g.AddComponent<SuspectInteractable>();
                talk.Configure(index, s.id);

                Sprite bodySprite = NoirEvidenceArt.GetSuspectBody(s.portraitKey);
                if (bodySprite == null && suspectPortraits != null && i < suspectPortraits.Length)
                    bodySprite = suspectPortraits[i];

                if (bodySprite != null)
                {
                    Transform portrait = g.transform.Find("Suspect Silhouette");
                    if (portrait == null)
                    {
                        portrait = new GameObject("Illustrated Witness").transform;
                        portrait.SetParent(g.transform, false);
                    }
                    foreach (SpriteRenderer oldArt in portrait.GetComponentsInChildren<SpriteRenderer>(true))
                        oldArt.enabled = false;

                    var portraitRenderer = portrait.gameObject.AddComponent<SpriteRenderer>();
                    portraitRenderer.sprite = bodySprite;
                    portraitRenderer.color = Color.white;
                    portraitRenderer.sortingOrder = 4;

                    float desiredHeight = 4.8f;
                    float scaleFactor = desiredHeight / Mathf.Max(0.1f, bodySprite.bounds.size.y);
                    portrait.localPosition = new Vector3(0, -0.68f - bodySprite.bounds.min.y * scaleFactor, 0);
                    float flip = s.position.x < -3f ? -1f : 1f;
                    portrait.localScale = new Vector3(scaleFactor * flip, scaleFactor, 1f);
                }

                worldSuspects.Add(talk);
            }

            if (Camera.main != null)
            {
                var follow = Camera.main.GetComponent<CameraFollow2D>();
                if (follow == null) follow = Camera.main.gameObject.AddComponent<CameraFollow2D>();
                follow.SetTarget(player);
                follow.SetStageBounds(stageHalfW, stageHalfH);
                follow.SetVerticalOffset(floorOffsetY * 0.85f);
            }
        }

        private static float GetCaseFloorOffsetY(int index)
        {
            // Cases 2, 4, and 5 use lower-horizon background art, so shift the walkable plane down to meet the floor.
            switch (index)
            {
                case 1: return -0.60f; // Case 2: Train station platform
                case 3: return -0.85f; // Case 4: Glasshouse perspective
                case 4: return -0.85f; // Case 5: Blackwood Hall perspective
                default: return 0f;
            }
        }

        private void FindTarget()
        {
            clueTarget = suspectTarget = null;
            float nearest = interactionRadius * interactionRadius;
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(player.position, interactionRadius))
            {
                var clue = hit.GetComponentInParent<EvidenceInteractable>();
                if (clue != null && !clue.IsCollected)
                {
                    float d = (clue.transform.position - player.position).sqrMagnitude;
                    if (d < nearest) { nearest = d; clueTarget = clue.EvidenceId; suspectTarget = null; }
                }
                var suspect = hit.GetComponentInParent<SuspectInteractable>();
                if (suspect != null)
                {
                    float d = (suspect.transform.position - player.position).sqrMagnitude;
                    if (d < nearest) { nearest = d; suspectTarget = suspect.SuspectId; clueTarget = null; }
                }
            }
        }

        private void Collect(string id)
        {
            foreach (EvidenceInteractable e in world.GetComponentsInChildren<EvidenceInteractable>(true))
            {
                if (e.EvidenceId == id && e.CollectByPlayer())
                {
                    e.gameObject.SetActive(false);
                    EvidenceDefinition clue = FindEvidence(id);
                    message = $"تم تسجيل الدليل: {ArabicLocalization.ClueTitle(clue)}\n{ArabicLocalization.ClueDescription(clue)}";
                    NoirAudioDirector.Instance?.PlayEvidenceSound();
                    return;
                }
            }
        }

        public void BeginInterview(int caseIndex, string id)
        {
            if (caseIndex != GameFlow.SelectedCaseIndex) return;
            SuspectDefinition suspect = FindSuspect(id);
            if (suspect == null) return;
            asked.Clear();
            interviewId = id;
            choosingConfrontProof = false;
            bool alreadyFiled = SaveManager.Instance != null && SaveManager.Instance.HasInterview(caseIndex, id);
            if (alreadyFiled)
                for (int i = 0; i < 3; i++) asked.Add(i);
            mode = "interview";
            if (movement != null) movement.enabled = false;
            Time.timeScale = 0f;
            message = alreadyFiled
                ? "تم تسجيل شهادة هذا المشتبه به مسبقاً — اضغط على أي سؤال لمراجعة إجابته.\n\n" + ArabicLocalization.SuspectProfile(caseIndex, suspect)
                : ArabicLocalization.SuspectProfile(caseIndex, suspect);
        }

        private void Ask(int i)
        {
            var s = FindSuspect(interviewId);
            if (s == null) return;
            bool isNew = asked.Add(i);
            NoirAudioDirector.Instance?.PlayTypewriterTick();
            message = ArabicLocalization.SuspectName(s) + ":\n" + ArabicLocalization.SuspectAnswer(GameFlow.SelectedCaseIndex, s, i);
            if (isNew && asked.Count == 3)
                SaveManager.Instance?.MarkInterview(GameFlow.SelectedCaseIndex, interviewId);
        }

        private void ConfrontWithEvidence(string evidenceId)
        {
            var s = FindSuspect(interviewId);
            if (s == null || string.IsNullOrEmpty(evidenceId)) return;
            if (!string.IsNullOrEmpty(s.confrontEvidenceId) && evidenceId == s.confrontEvidenceId)
            {
                choosingConfrontProof = false;
                SaveManager.Instance?.MarkConfronted(GameFlow.SelectedCaseIndex, s.id);
                NoirAudioDirector.Instance?.PlayConfrontSound();
                message = "«مواجهة ناجحة بالدليل» — " + ArabicLocalization.SuspectName(s) + ":\n" +
                          ArabicLocalization.SuspectConfrontReply(GameFlow.SelectedCaseIndex, s);
            }
            else
            {
                wrongAttempts++;
                NoirAudioDirector.Instance?.PlayErrorSound();
                EvidenceDefinition ev = FindEvidence(evidenceId);
                message = $"«محاولة مواجهة غير مقنعة» — {ArabicLocalization.SuspectName(s)}:\n" +
                          $"«{ArabicLocalization.ClueTitle(ev)}» لا يثبت أي شيء ضدي يا محقق! راجع أدلتك أولاً.";
            }
        }

        private int CountCollectedEvidence()
        {
            if (SaveManager.Instance == null || data?.evidence == null) return 0;
            int n = 0;
            foreach (EvidenceDefinition e in data.evidence)
                if (SaveManager.Instance.HasEvidence(e.id)) n++;
            return n;
        }

        private int CountCompletedInterviews()
        {
            if (SaveManager.Instance == null || data?.suspects == null) return 0;
            int n = 0;
            foreach (SuspectDefinition s in data.suspects)
                if (SaveManager.Instance.HasInterview(GameFlow.SelectedCaseIndex, s.id)) n++;
            return n;
        }

        private int CountDiscoveredKeyLinks()
        {
            if (SaveManager.Instance == null || data?.keyLinks == null) return 0;
            int n = 0;
            foreach (BoardLinkDefinition kl in data.keyLinks)
                if (SaveManager.Instance.HasBoardLink(GameFlow.SelectedCaseIndex, kl.fromId, kl.toId)) n++;
            return n;
        }

        private bool CanAttemptAccusation() => CountCollectedEvidence() >= 1 || CountCompletedInterviews() >= 1;

        private void Solve()
        {
            if (!CanAttemptAccusation())
            {
                message = "اجمع دليلاً واحداً على الأقل أو استجوب مشتبهاً قبل توجيه الاتهام.";
                return;
            }
            if (string.IsNullOrEmpty(chosenSuspect) || string.IsNullOrEmpty(chosenProof))
            {
                message = ArabicLocalization.Get("choose_pair");
                return;
            }
            if (chosenSuspect != data.culpritId || chosenProof != data.proofEvidenceId)
            {
                wrongAttempts++;
                NoirAudioDirector.Instance?.PlayErrorSound();
                message = ArabicLocalization.Get("bad_pair");
                return;
            }

            solved = true;
            mode = "solved";
            Time.timeScale = 0f;
            string grade = ComputeGrade();
            SaveManager.Instance?.SaveCaseStats(GameFlow.SelectedCaseIndex, grade, Mathf.Max(15f, caseElapsedSeconds));
            NoirAudioDirector.Instance?.PlayCaseSolvedSound();
            message = ArabicLocalization.Resolution(data) + "\n\n" + ArabicLocalization.Hook(data);
        }

        private string ComputeGrade()
        {
            int confrontations = SaveManager.Instance != null ? SaveManager.Instance.CountConfrontations(GameFlow.SelectedCaseIndex) : 0;
            int keyLinks = CountDiscoveredKeyLinks();
            if (wrongAttempts == 0 && confrontations >= 1 && keyLinks >= 1 && caseElapsedSeconds <= 420f) return "S";
            if (wrongAttempts <= 1) return "A";
            if (wrongAttempts == 2) return "B";
            return "C";
        }

        private string Objective()
        {
            if (!AllEvidence()) return ArabicLocalization.Get("all_clues");
            if (!AllInterviews()) return ArabicLocalization.Get("all_people");
            return ArabicLocalization.Get("deduce");
        }

        private string Counts()
        {
            int c = 0, t = 0;
            if (SaveManager.Instance != null)
            {
                foreach (EvidenceDefinition e in data.evidence) if (SaveManager.Instance.HasEvidence(e.id)) c++;
                foreach (SuspectDefinition s in data.suspects) if (SaveManager.Instance.HasInterview(GameFlow.SelectedCaseIndex, s.id)) t++;
            }
            int secs = Mathf.FloorToInt(caseElapsedSeconds);
            string timeText = $"{secs / 60:00}:{secs % 60:00}";
            return $"{ArabicLocalization.Get("clues")} {c}/{data.evidence.Length}   •   {ArabicLocalization.Get("interviews")} {t}/{data.suspects.Length}   •   {ArabicLocalization.Get("time_label")}: {timeText}";
        }

        private bool AllEvidence()
        {
            if (SaveManager.Instance == null) return false;
            foreach (EvidenceDefinition e in data.evidence) if (!SaveManager.Instance.HasEvidence(e.id)) return false;
            return true;
        }

        private bool AllInterviews()
        {
            if (SaveManager.Instance == null) return false;
            foreach (SuspectDefinition s in data.suspects) if (!SaveManager.Instance.HasInterview(GameFlow.SelectedCaseIndex, s.id)) return false;
            return true;
        }

        private SuspectDefinition FindSuspect(string id)
        {
            foreach (SuspectDefinition s in data.suspects) if (s.id == id) return s;
            return null;
        }

        private EvidenceDefinition FindEvidence(string id)
        {
            foreach (EvidenceDefinition e in data.evidence) if (e.id == id) return e;
            return data.evidence[0];
        }

        private string Readiness()
        {
            if (!AllEvidence()) return ArabicLocalization.Get("find_all");
            if (!AllInterviews()) return ArabicLocalization.Get("interview_all");
            if (string.IsNullOrEmpty(chosenSuspect) || string.IsNullOrEmpty(chosenProof)) return ArabicLocalization.Get("choose_pair");
            return ArabicLocalization.Get("submit_ready");
        }

        private void Rect(string n, Vector3 p, Vector2 s, Color c, int order)
        {
            var g = new GameObject(n);
            g.transform.SetParent(world, false);
            g.transform.position = p;
            g.transform.localScale = new Vector3(s.x, s.y, 1);
            var r = g.AddComponent<SpriteRenderer>();
            r.sprite = shapeSprite;
            r.color = c;
            r.sortingOrder = order;
        }

        private void OnGUI()
        {
            if (data == null || !enabled) return;
            float ui = NoirRuntimeTheme.Scale;

            if (mode == "play")
            {
                NoirRuntimeTheme.DrawCinematicOverlay(true);
                DrawWorldHotspotMarkers(ui);
            }

            // Top HUD Header
            NoirRuntimeTheme.DrawBoxFilled(new Rect(0, 0, Screen.width, 94 * ui), new Color(.03f, .042f, .06f, .92f), new Color(.66f, .48f, .28f, .9f), 2);
            GUI.Label(new Rect(Screen.width * .45f, 8 * ui, Screen.width * .52f, 40 * ui),
                ArabicLocalization.Fix($"القضية {GameFlow.SelectedCaseIndex + 1}  /  {ArabicLocalization.CaseTitle(data)}"),
                NoirRuntimeTheme.Label(25, TextAnchor.MiddleRight, new Color(.95f, .88f, .74f)));
            GUI.Label(new Rect(Screen.width * .45f, 50 * ui, Screen.width * .52f, 32 * ui),
                ArabicLocalization.Fix(Objective()),
                NoirRuntimeTheme.Label(17, TextAnchor.MiddleRight, new Color(.84f, .64f, .38f)));
            GUI.Label(new Rect(28 * ui, 10 * ui, Screen.width * .42f, 34 * ui),
                ArabicLocalization.Fix(Counts()),
                NoirRuntimeTheme.Label(18, TextAnchor.MiddleLeft, new Color(.90f, .84f, .68f)));

            if (mode == "play")
            {
                if (GUI.Button(new Rect(24 * ui, 48 * ui, 152 * ui, 40 * ui), ArabicLocalization.Fix("الأدلة (I)"), NoirRuntimeTheme.HudButton)) OpenInventory();
                if (GUI.Button(new Rect(186 * ui, 48 * ui, 224 * ui, 40 * ui), ArabicLocalization.Fix("لوحة التحقيق (J)"), NoirRuntimeTheme.HudCrimsonButton)) OpenBoard();
                if (GUI.Button(new Rect(420 * ui, 48 * ui, 148 * ui, 40 * ui), ArabicLocalization.Fix("إيقاف (Esc)"), NoirRuntimeTheme.HudButton)) Pause();

                // Toast message when discovering clue
                if (!string.IsNullOrEmpty(message))
                {
                    float tw = Mathf.Min(980f * ui, Screen.width - 80f * ui);
                    Rect toast = new Rect((Screen.width - tw) * .5f, Screen.height - 165 * ui, tw, 86 * ui);
                    GUI.Box(toast, "", NoirRuntimeTheme.Panel);
                    GUI.Label(new Rect(toast.x + 18 * ui, toast.y + 8 * ui, toast.width - 36 * ui, toast.height - 16 * ui),
                        ArabicLocalization.FixWrappedForWidth(message, toast.width - 36 * ui, Mathf.RoundToInt(17 * ui)),
                        NoirRuntimeTheme.Label(17, TextAnchor.MiddleCenter, new Color(.95f, .90f, .76f)));
                }

                // Bottom Control Strip / Interaction Prompt
                NoirRuntimeTheme.DrawBoxFilled(new Rect(0, Screen.height - 62 * ui, Screen.width, 62 * ui), new Color(.02f, .03f, .045f, .92f), new Color(.44f, .34f, .22f, .8f), 1);
                if (!string.IsNullOrEmpty(clueTarget))
                {
                    EvidenceDefinition cl = FindEvidence(clueTarget);
                    GUI.Label(new Rect(0, Screen.height - 56 * ui, Screen.width, 48 * ui),
                        ArabicLocalization.Fix($"[E]  {ArabicLocalization.Get("inspect")}:  {ArabicLocalization.ClueTitle(cl)}"),
                        NoirRuntimeTheme.Label(23, TextAnchor.MiddleCenter, new Color(.98f, .80f, .44f), FontStyle.Bold, false));
                }
                else if (!string.IsNullOrEmpty(suspectTarget))
                {
                    SuspectDefinition sp = FindSuspect(suspectTarget);
                    GUI.Label(new Rect(0, Screen.height - 56 * ui, Screen.width, 48 * ui),
                        ArabicLocalization.Fix($"[E]  {ArabicLocalization.Get("talk_suspect")}:  {ArabicLocalization.SuspectName(sp)}"),
                        NoirRuntimeTheme.Label(23, TextAnchor.MiddleCenter, new Color(.98f, .80f, .44f), FontStyle.Bold, false));
                }
                else
                {
                    float kx = Screen.width * .5f - 515 * ui;
                    float ky = Screen.height - 47 * ui;
                    NoirRuntimeTheme.DrawKeycap(new Rect(kx, ky, 185 * ui, 34 * ui), "A/D", "الحركة");
                    NoirRuntimeTheme.DrawKeycap(new Rect(kx + 195 * ui, ky, 225 * ui, 34 * ui), "E", "فحص / حوار");
                    NoirRuntimeTheme.DrawKeycap(new Rect(kx + 430 * ui, ky, 170 * ui, 34 * ui), "I", "الأدلة");
                    NoirRuntimeTheme.DrawKeycap(new Rect(kx + 610 * ui, ky, 225 * ui, 34 * ui), "J", "لوحة التحقيق");
                    NoirRuntimeTheme.DrawKeycap(new Rect(kx + 845 * ui, ky, 175 * ui, 34 * ui), "Esc", "إيقاف");
                }
                return;
            }

            // Modals
            float w = Mathf.Min(1220f * ui, Screen.width - 56f * ui);
            float h = Mathf.Min(760f * ui, Screen.height - 110f * ui);
            Rect box = new Rect((Screen.width - w) * .5f, 102f * ui + (Screen.height - 102f * ui - h) * .5f, w, h);

            if (mode == "board")
            {
                DrawInvestigationBoard(box, ui);
                return;
            }

            GUI.Box(box, "", NoirRuntimeTheme.Panel);
            string modalTitle = mode == "briefing" ? $"{ArabicLocalization.Get("case_intro")}  —  {ArabicLocalization.CaseTitle(data)}"
                : mode == "inventory" ? ArabicLocalization.Get("inventory")
                : mode == "interview" ? ArabicLocalization.Get("interrogation")
                : mode == "accuse" ? ArabicLocalization.Get("who_is_culprit")
                : mode == "pause" ? ArabicLocalization.Get("pause")
                : ArabicLocalization.Get("solved");

            GUI.Label(new Rect(box.x + 28 * ui, box.y + 18 * ui, box.width - 56 * ui, 48 * ui),
                ArabicLocalization.Fix(modalTitle), NoirRuntimeTheme.Label(28, TextAnchor.MiddleCenter, new Color(.96f, .88f, .70f)));
            NoirRuntimeTheme.GoldRule(new Rect(box.x + 56 * ui, box.y + 74 * ui, box.width - 112 * ui, 2));

            Rect body = new Rect(box.x + 36 * ui, box.y + 90 * ui, box.width - 72 * ui, box.height - 172 * ui);

            if (mode == "briefing") DrawBriefing(body, ui);
            else if (mode == "inventory") DrawInventoryGrid(body, ui);
            else if (mode == "interview") DrawInterview(body, ui);
            else if (mode == "accuse") DrawAccusationScreen(body, ui);
            else if (mode == "pause") DrawPause(body, ui);
            else if (mode == "solved")
            {
                string solvedWrapped = ArabicLocalization.FixWrappedForWidth(message, body.width - 40 * ui, Mathf.RoundToInt(21 * ui));
                GUI.Label(body, solvedWrapped, NoirRuntimeTheme.Label(21, TextAnchor.MiddleCenter, new Color(.92f, .89f, .82f)));
            }

            float btnY = box.yMax - 68 * ui;
            if (mode == "briefing")
            {
                if (GUI.Button(new Rect(box.center.x - 165 * ui, btnY, 330 * ui, 50 * ui), ArabicLocalization.Fix(ArabicLocalization.Get("begin")), NoirRuntimeTheme.CrimsonButton)) Begin();
            }
            else if (mode == "interview")
            {
                string lbl = asked.Count == 3 ? ArabicLocalization.Get("save_interview") : ArabicLocalization.Get("close_interview");
                if (GUI.Button(new Rect(box.center.x - 145 * ui, btnY, 290 * ui, 46 * ui), ArabicLocalization.Fix(lbl), NoirRuntimeTheme.Button)) Resume();
            }
            else if (mode == "inventory")
            {
                if (GUI.Button(new Rect(box.center.x - 145 * ui, btnY, 290 * ui, 46 * ui), ArabicLocalization.Fix(ArabicLocalization.Get("return_scene")), NoirRuntimeTheme.Button)) Resume();
            }
            else if (mode == "accuse")
            {
                if (GUI.Button(new Rect(box.x + 40 * ui, btnY, 230 * ui, 46 * ui), ArabicLocalization.Fix(ArabicLocalization.Get("board")), NoirRuntimeTheme.Button)) mode = "board";
                if (GUI.Button(new Rect(box.center.x - 155 * ui, btnY, 310 * ui, 48 * ui), ArabicLocalization.Fix(ArabicLocalization.Get("confirm_choice")), NoirRuntimeTheme.CrimsonButton)) Solve();
                if (GUI.Button(new Rect(box.xMax - 270 * ui, btnY, 230 * ui, 46 * ui), ArabicLocalization.Fix(ArabicLocalization.Get("return_scene")), NoirRuntimeTheme.Button)) Resume();
            }
            else if (mode == "pause")
            {
                if (GUI.Button(new Rect(box.x + 40 * ui, btnY, 220 * ui, 46 * ui), ArabicLocalization.Fix(ArabicLocalization.Get("resume")), NoirRuntimeTheme.CrimsonButton)) Resume();
                if (GUI.Button(new Rect(box.center.x - 110 * ui, btnY, 220 * ui, 46 * ui), ArabicLocalization.Fix(ArabicLocalization.Get("restart")), NoirRuntimeTheme.Button)) Restart();
                if (GUI.Button(new Rect(box.xMax - 260 * ui, btnY, 220 * ui, 46 * ui), ArabicLocalization.Fix(ArabicLocalization.Get("main_menu")), NoirRuntimeTheme.Button)) ReturnMenu();
            }
            else if (mode == "solved")
            {
                string closeLbl = GameFlow.SelectedCaseIndex == CaseCatalog.All.Length - 1 ? "إنهاء الملف الأخير" : "عرض نتيجة القضية";
                if (GUI.Button(new Rect(box.center.x - 170 * ui, btnY, 340 * ui, 50 * ui), ArabicLocalization.Fix(closeLbl), NoirRuntimeTheme.CrimsonButton)) Complete();
            }
        }

        private void DrawWorldHotspotMarkers(float ui)
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            foreach (EvidenceInteractable clue in worldClues)
            {
                if (clue == null || !clue.gameObject.activeInHierarchy || clue.IsCollected) continue;
                Vector3 screen = cam.WorldToScreenPoint(clue.transform.position + Vector3.up * 0.72f);
                if (screen.z <= 0) continue;
                float bob = Mathf.Sin(Time.unscaledTime * 3.8f + clue.transform.position.x) * 4f * ui;
                float sx = screen.x;
                float sy = Screen.height - screen.y + bob;
                float s = 30f * ui;
                bool active = clueTarget == clue.EvidenceId;
                Rect r = new Rect(sx - s * .5f, sy - s * .5f, s, s);
                NoirRuntimeTheme.DrawBoxFilled(r,
                    active ? new Color(.65f, .16f, .14f, .96f) : new Color(.05f, .07f, .10f, .90f),
                    active ? new Color(1f, .82f, .44f, 1f) : new Color(.84f, .62f, .32f, .95f), 2);
                GUI.Label(r, "!", NoirRuntimeTheme.Label(18, TextAnchor.MiddleCenter, Color.white));
            }

            foreach (SuspectInteractable susp in worldSuspects)
            {
                if (susp == null || !susp.gameObject.activeInHierarchy) continue;
                bool done = SaveManager.Instance != null && SaveManager.Instance.HasInterview(GameFlow.SelectedCaseIndex, susp.SuspectId);
                Vector3 screen = cam.WorldToScreenPoint(susp.transform.position + Vector3.up * 1.48f);
                if (screen.z <= 0) continue;
                float sx = screen.x;
                float sy = Screen.height - screen.y;
                float s = 32f * ui;
                bool active = suspectTarget == susp.SuspectId;
                Rect r = new Rect(sx - s * .5f, sy - s * .5f, s, s);
                NoirRuntimeTheme.DrawBoxFilled(r,
                    done ? new Color(.10f, .28f, .16f, .90f) : (active ? new Color(.65f, .16f, .14f, .96f) : new Color(.06f, .09f, .13f, .92f)),
                    done ? new Color(.48f, .86f, .54f, .95f) : new Color(.94f, .76f, .44f, .95f), 2);
                GUI.Label(r, done ? "✓" : "؟", NoirRuntimeTheme.Label(17, TextAnchor.MiddleCenter, Color.white));
            }
        }

        private void DrawBriefing(Rect body, float ui)
        {
            Texture2D preview = NoirEvidenceArt.GetCaseSceneTexture(GameFlow.SelectedCaseIndex);
            float imgW = Mathf.Min(480f * ui, body.width * .45f);
            float imgH = imgW * 0.5625f;
            Rect photo = new Rect(body.x + 12 * ui, body.y + 18 * ui, imgW, imgH);
            if (preview != null) GUI.DrawTexture(photo, preview, ScaleMode.ScaleAndCrop);
            NoirRuntimeTheme.DrawBoxFilled(photo, Color.clear, new Color(.84f, .76f, .58f), 4);
            NoirRuntimeTheme.DrawPushPin(new Vector2(photo.center.x, photo.y + 8 * ui));

            float rx = photo.xMax + 34 * ui;
            float rw = body.xMax - rx - 10 * ui;
            string diff = ArabicLocalization.Get(string.IsNullOrEmpty(data.difficulty) ? "medium" : data.difficulty);
            GUI.Label(new Rect(rx, body.y + 18 * ui, rw, 36 * ui),
                ArabicLocalization.Fix($"{ArabicLocalization.Location(data)}   •   {diff}"),
                NoirRuntimeTheme.Label(20, TextAnchor.MiddleRight, new Color(.88f, .66f, .38f)));

            Rect briefTextRect = new Rect(rx, body.y + 68 * ui, rw, 220 * ui);
            string wrappedBrief = ArabicLocalization.FixWrappedForWidth(ArabicLocalization.Briefing(data), rw, Mathf.RoundToInt(20 * ui));
            GUI.Label(briefTextRect, wrappedBrief, NoirRuntimeTheme.Label(20, TextAnchor.UpperRight, new Color(.90f, .88f, .82f), FontStyle.Normal));

            Rect infoCard = new Rect(rx, body.y + 300 * ui, rw, 95 * ui);
            GUI.Box(infoCard, "", NoirRuntimeTheme.Card);
            GUI.Label(infoCard,
                ArabicLocalization.Fix($"الأدلة المطلوبة: {data.evidence.Length}    •    المشتبه بهم: {data.suspects.Length}\nالحركة: A / D   •   فحص: E   •   المخزون: I   •   لوحة التحقيق: J"),
                NoirRuntimeTheme.Label(17, TextAnchor.MiddleCenter, new Color(.84f, .80f, .72f)));
        }

        private void DrawInventoryGrid(Rect body, float ui)
        {
            const int cols = 4;
            const int totalSlots = 8;
            float gap = 16f * ui;
            float slotW = (body.width - gap * (cols - 1)) / cols;
            float slotH = 148f * ui;

            for (int i = 0; i < totalSlots; i++)
            {
                int row = i / cols;
                int col = i % cols;
                Rect slot = new Rect(body.x + col * (slotW + gap), body.y + row * (slotH + gap), slotW, slotH);

                if (i >= data.evidence.Length)
                {
                    NoirRuntimeTheme.DrawBoxFilled(slot, new Color(.04f, .05f, .07f, .55f), new Color(.22f, .26f, .30f, .6f), 1);
                    GUI.Label(slot, "—", NoirRuntimeTheme.Label(22, TextAnchor.MiddleCenter, new Color(.35f, .38f, .42f)));
                    continue;
                }

                EvidenceDefinition clue = data.evidence[i];
                bool found = SaveManager.Instance != null && SaveManager.Instance.HasEvidence(clue.id);
                bool selected = selectedInventoryId == clue.id;

                NoirRuntimeTheme.DrawBoxFilled(slot,
                    selected ? new Color(.14f, .18f, .24f, .96f) : new Color(.07f, .095f, .125f, .92f),
                    selected ? new Color(.95f, .72f, .38f, 1f) : (found ? new Color(.58f, .46f, .28f, .9f) : new Color(.25f, .28f, .32f, .8f)),
                    selected ? 3 : 2);

                float iconSize = 86f * ui;
                Rect iconRect = new Rect(slot.center.x - iconSize * .5f, slot.y + 12 * ui, iconSize, iconSize);
                if (found)
                {
                    GUI.DrawTexture(iconRect, NoirEvidenceArt.GetTexture(string.IsNullOrEmpty(clue.iconKey) ? clue.id : clue.iconKey), ScaleMode.ScaleToFit, true);
                }
                else
                {
                    NoirRuntimeTheme.DrawBoxFilled(iconRect, new Color(.04f, .05f, .07f, .95f), new Color(.22f, .25f, .30f), 1);
                    GUI.Label(iconRect, "؟", NoirRuntimeTheme.Label(34, TextAnchor.MiddleCenter, new Color(.45f, .48f, .52f)));
                }

                GUI.Label(new Rect(slot.x + 8 * ui, slot.yMax - 42 * ui, slot.width - 16 * ui, 36 * ui),
                    ArabicLocalization.Fix(found ? ArabicLocalization.ClueTitle(clue) : "دليل غير مكتشف"),
                    NoirRuntimeTheme.Label(15, TextAnchor.MiddleCenter, found ? new Color(.94f, .86f, .68f) : new Color(.48f, .50f, .54f)));

                if (found && GUI.Button(slot, GUIContent.none, GUIStyle.none))
                {
                    selectedInventoryId = clue.id;
                    NoirAudioDirector.Instance?.PlayPinSound();
                }
            }

            // Bottom Forensic Detail Strip for Selected Evidence
            Rect detail = new Rect(body.x, body.y + 2 * (slotH + gap) + 8 * ui, body.width, body.yMax - (body.y + 2 * (slotH + gap) + 8 * ui));
            GUI.Box(detail, "", NoirRuntimeTheme.Card);

            if (!string.IsNullOrEmpty(selectedInventoryId))
            {
                EvidenceDefinition sel = FindEvidence(selectedInventoryId);
                float sz = Mathf.Min(110f * ui, detail.height - 20f * ui);
                GUI.DrawTexture(new Rect(detail.x + 18 * ui, detail.center.y - sz * .5f, sz, sz),
                    NoirEvidenceArt.GetTexture(string.IsNullOrEmpty(sel.iconKey) ? sel.id : sel.iconKey), ScaleMode.ScaleToFit, true);
                float tx = detail.x + sz + 36 * ui;
                float tw = detail.width - sz - 56 * ui;
                GUI.Label(new Rect(tx, detail.y + 10 * ui, tw, 32 * ui),
                    ArabicLocalization.Fix(ArabicLocalization.ClueTitle(sel)),
                    NoirRuntimeTheme.Label(21, TextAnchor.MiddleRight, new Color(.96f, .82f, .52f)));
                string desc = ArabicLocalization.ClueDescription(sel) + "\n" + "التحليل الجنائي: " + ArabicLocalization.ClueForensicNote(sel);
                GUI.Label(new Rect(tx, detail.y + 44 * ui, tw, detail.height - 52 * ui),
                    ArabicLocalization.FixWrappedForWidth(desc, tw, Mathf.RoundToInt(17 * ui)),
                    NoirRuntimeTheme.Label(17, TextAnchor.UpperRight, new Color(.86f, .84f, .78f), FontStyle.Normal));
            }
            else
            {
                GUI.Label(detail, ArabicLocalization.Fix("اختر أي دليل مكتشف لعرض تفاصيله وملاحظاته الجنائية."),
                    NoirRuntimeTheme.Label(18, TextAnchor.MiddleCenter, new Color(.70f, .70f, .66f)));
            }
        }

        private void DrawInterview(Rect body, float ui)
        {
            SuspectDefinition s = FindSuspect(interviewId);
            if (s == null) return;

            // Right Side: Suspect Portrait & Bio
            float pSize = Mathf.Min(210f * ui, body.width * .24f);
            Rect portraitCard = new Rect(body.xMax - pSize - 8 * ui, body.y + 10 * ui, pSize, pSize + 96 * ui);
            GUI.Box(portraitCard, "", NoirRuntimeTheme.Card);
            Texture2D portraitTex = NoirEvidenceArt.GetSuspectPortraitTexture(s.portraitKey);
            Rect pImgRect = new Rect(portraitCard.x + 12 * ui, portraitCard.y + 12 * ui, pSize - 24 * ui, pSize - 24 * ui);
            if (portraitTex != null) GUI.DrawTexture(pImgRect, portraitTex, ScaleMode.ScaleToFit);
            GUI.Label(new Rect(portraitCard.x + 10 * ui, pImgRect.yMax + 8 * ui, portraitCard.width - 20 * ui, 32 * ui),
                ArabicLocalization.Fix(ArabicLocalization.SuspectName(s)),
                NoirRuntimeTheme.Label(20, TextAnchor.MiddleCenter, new Color(.96f, .88f, .70f)));
            GUI.Label(new Rect(portraitCard.x + 10 * ui, pImgRect.yMax + 42 * ui, portraitCard.width - 20 * ui, 34 * ui),
                ArabicLocalization.Fix(ArabicLocalization.SuspectRole(s)),
                NoirRuntimeTheme.Label(15, TextAnchor.MiddleCenter, new Color(.80f, .62f, .38f)));

            // Left Side: Detective Alex Badge + Dialogue Statement + Case-Specific Questions
            float alexCardW = alexCutoutTex != null ? Mathf.Min(156f * ui, body.width * .17f) : 0f;
            if (alexCutoutTex != null)
            {
                Rect alexCard = new Rect(body.x + 6 * ui, body.y + 10 * ui, alexCardW, pSize + 96 * ui);
                GUI.Box(alexCard, "", NoirRuntimeTheme.Card);
                GUI.DrawTexture(new Rect(alexCard.x + 8 * ui, alexCard.y + 10 * ui, alexCard.width - 16 * ui, alexCard.width + 20 * ui), alexCutoutTex, ScaleMode.ScaleToFit);
                GUI.Label(new Rect(alexCard.x + 6 * ui, alexCard.yMax - 58 * ui, alexCard.width - 12 * ui, 26 * ui),
                    ArabicLocalization.Fix("أليكس مورغان"), NoirRuntimeTheme.Label(16, TextAnchor.MiddleCenter, new Color(.96f, .88f, .70f)));
                GUI.Label(new Rect(alexCard.x + 6 * ui, alexCard.yMax - 30 * ui, alexCard.width - 12 * ui, 22 * ui),
                    ArabicLocalization.Fix("المحقق"), NoirRuntimeTheme.Label(14, TextAnchor.MiddleCenter, new Color(.78f, .60f, .38f)));
            }

            float lx = body.x + (alexCutoutTex != null ? alexCardW + 22 * ui : 0f);
            float lw = portraitCard.x - lx - 22 * ui;
            Rect speechBox = new Rect(lx, body.y + 10 * ui, lw, 165 * ui);
            GUI.Box(speechBox, "", NoirRuntimeTheme.Card);
            string wrappedMsg = ArabicLocalization.FixWrappedForWidth(message, lw - 36 * ui, Mathf.RoundToInt(19 * ui));
            GUI.Label(new Rect(speechBox.x + 18 * ui, speechBox.y + 12 * ui, speechBox.width - 36 * ui, speechBox.height - 24 * ui),
                wrappedMsg, NoirRuntimeTheme.Label(19, TextAnchor.MiddleRight, new Color(.92f, .90f, .84f), FontStyle.Normal));

            float qY = speechBox.yMax + 18 * ui;
            if (!choosingConfrontProof)
            {
                for (int i = 0; i < 3; i++)
                {
                    int q = i;
                    bool alreadyAsked = asked.Contains(i);
                    string qText = (alreadyAsked ? "✓  " : "•  ") + ArabicLocalization.SuspectQuestion(GameFlow.SelectedCaseIndex, s, i);
                    if (GUI.Button(new Rect(lx, qY + i * 56 * ui, lw, 48 * ui), ArabicLocalization.Fix(qText), NoirRuntimeTheme.Button))
                        Ask(q);
                }

                // Evidence Confrontation Button (no spoilers: player picks which evidence to present)
                bool confronted = SaveManager.Instance != null && SaveManager.Instance.HasConfronted(GameFlow.SelectedCaseIndex, s.id);
                int collectedCount = CountCollectedEvidence();
                GUI.enabled = collectedCount > 0 && !confronted;
                string cLabel = confronted
                    ? $"✓  {ArabicLocalization.Get("confronted_done")}"
                    : collectedCount == 0
                        ? "مواجهة بالدليل (اجمع دليلاً واحداً على الأقل أولاً)"
                        : $"[!]  {ArabicLocalization.Get("confront_btn")}  —  اختر دليلاً من مخزونك";

                if (GUI.Button(new Rect(lx, qY + 3 * 56 * ui + 6 * ui, lw, 52 * ui), ArabicLocalization.Fix(cLabel), NoirRuntimeTheme.CrimsonButton))
                    choosingConfrontProof = true;
                GUI.enabled = true;
            }
            else
            {
                GUI.Label(new Rect(lx, qY, lw, 28 * ui),
                    ArabicLocalization.Fix("اختر الدليل الذي تريد مواجهة المشتبه به به:"),
                    NoirRuntimeTheme.Label(17, TextAnchor.MiddleRight, new Color(.96f, .80f, .44f)));

                var collected = new List<EvidenceDefinition>();
                if (SaveManager.Instance != null)
                {
                    foreach (EvidenceDefinition ev in data.evidence)
                        if (SaveManager.Instance.HasEvidence(ev.id)) collected.Add(ev);
                }

                int cols = Mathf.Min(3, Mathf.Max(1, collected.Count));
                float pGap = 10f * ui;
                float pW = (lw - pGap * (cols - 1)) / cols;
                float pH = 54f * ui;
                float startY = qY + 34 * ui;
                for (int i = 0; i < collected.Count; i++)
                {
                    EvidenceDefinition ev = collected[i];
                    int row = i / cols;
                    int col = i % cols;
                    Rect btnR = new Rect(lx + col * (pW + pGap), startY + row * (pH + 8 * ui), pW, pH);
                    if (GUI.Button(btnR, ArabicLocalization.Fix(ArabicLocalization.ClueTitle(ev)), NoirRuntimeTheme.Button))
                        ConfrontWithEvidence(ev.id);
                }

                if (GUI.Button(new Rect(lx, qY + 3 * 56 * ui + 6 * ui, lw, 46 * ui),
                    ArabicLocalization.Fix("رجوع للأسئلة"), NoirRuntimeTheme.CrimsonButton))
                    choosingConfrontProof = false;
            }
        }

        private void DrawInvestigationBoard(Rect box, float ui)
        {
            if (corkboardTex != null)
            {
                NoirRuntimeTheme.DrawBoxFilled(box, new Color(.06f, .04f, .03f), new Color(.74f, .55f, .32f), 4);
                GUI.DrawTexture(new Rect(box.x + 4, box.y + 4, box.width - 8, box.height - 8), corkboardTex, ScaleMode.StretchToFill);
            }
            else
            {
                GUI.Box(box, "", NoirRuntimeTheme.Panel);
            }

            GUI.Label(new Rect(box.x + 28 * ui, box.y + 18 * ui, box.width - 56 * ui, 44 * ui),
                ArabicLocalization.Fix(ArabicLocalization.Get("board") + "  —  " + ArabicLocalization.CaseTitle(data)),
                NoirRuntimeTheme.Label(28, TextAnchor.MiddleCenter, new Color(.98f, .92f, .78f)));

            // Compute node positions on corkboard
            var nodeCenters = new Dictionary<string, Vector2>();
            var clueRects = new List<(EvidenceDefinition clue, Rect rect)>();
            var suspRects = new List<(SuspectDefinition susp, Rect rect)>();

            float topY = box.y + 84 * ui;
            float cardW = Mathf.Min(164f * ui, (box.width - 120 * ui) / Mathf.Max(4, data.evidence.Length));
            float cardH = 128f * ui;
            float totalClueW = data.evidence.Length * cardW + (data.evidence.Length - 1) * 14f * ui;
            float startClueX = box.center.x - totalClueW * .5f;
            for (int i = 0; i < data.evidence.Length; i++)
            {
                Rect r = new Rect(startClueX + i * (cardW + 14f * ui), topY + (i % 2 == 1 ? 14f * ui : 0f), cardW, cardH);
                clueRects.Add((data.evidence[i], r));
                nodeCenters[data.evidence[i].id] = new Vector2(r.center.x, r.yMax - 8 * ui);
            }

            // Center Mystery Silhouette Node
            Rect centerNode = new Rect(box.center.x - 62 * ui, box.y + 252 * ui, 124 * ui, 118 * ui);

            // Bottom Row: Suspect Cards
            float sW = 165f * ui;
            float sH = 148f * ui;
            float totalSuspW = data.suspects.Length * sW + (data.suspects.Length - 1) * 28f * ui;
            float startSuspX = box.center.x - totalSuspW * .5f;
            float suspY = box.y + 402 * ui;
            for (int i = 0; i < data.suspects.Length; i++)
            {
                Rect r = new Rect(startSuspX + i * (sW + 28f * ui), suspY, sW, sH);
                suspRects.Add((data.suspects[i], r));
                nodeCenters[data.suspects[i].id] = new Vector2(r.center.x, r.y + 10 * ui);
            }

            // Draw subtle guide strings to center mystery node & active player red yarn strings
            foreach (var c in clueRects)
            {
                bool found = SaveManager.Instance != null && SaveManager.Instance.HasEvidence(c.clue.id);
                if (found) NoirRuntimeTheme.DrawRedYarn(nodeCenters[c.clue.id], new Vector2(centerNode.center.x, centerNode.y + 16 * ui), 2.2f);
            }
            foreach (var link in localLinks)
            {
                if (nodeCenters.TryGetValue(link.a, out Vector2 pa) && nodeCenters.TryGetValue(link.b, out Vector2 pb))
                    NoirRuntimeTheme.DrawRedYarn(pa, pb, 4f);
            }
            if (data.keyLinks != null)
            {
                foreach (BoardLinkDefinition kl in data.keyLinks)
                {
                    if (SaveManager.Instance != null && SaveManager.Instance.HasBoardLink(GameFlow.SelectedCaseIndex, kl.fromId, kl.toId))
                    {
                        if (nodeCenters.TryGetValue(kl.fromId, out Vector2 pa) && nodeCenters.TryGetValue(kl.toId, out Vector2 pb))
                            NoirRuntimeTheme.DrawRedYarn(pa, pb, 4.5f);
                    }
                }
            }

            // Draw Center Mystery Card (?)
            NoirRuntimeTheme.DrawBoxFilled(centerNode, new Color(.08f, .06f, .05f, .96f), new Color(.84f, .64f, .34f), 3);
            GUI.Label(centerNode, "؟", NoirRuntimeTheme.Label(52, TextAnchor.MiddleCenter, new Color(.88f, .24f, .22f)));
            NoirRuntimeTheme.DrawPushPin(new Vector2(centerNode.center.x, centerNode.y + 6 * ui));

            // Draw Clue Polaroid Cards
            foreach (var item in clueRects)
            {
                bool found = SaveManager.Instance != null && SaveManager.Instance.HasEvidence(item.clue.id);
                bool sel = selectedBoardNodeId == item.clue.id;
                Rect r = item.rect;
                NoirRuntimeTheme.DrawBoxFilled(r,
                    sel ? new Color(.22f, .14f, .10f, .98f) : new Color(.90f, .86f, .76f, found ? .96f : .35f),
                    sel ? new Color(.98f, .78f, .32f) : new Color(.26f, .20f, .14f), sel ? 4 : 2);
                Rect imgR = new Rect(r.x + 12 * ui, r.y + 14 * ui, r.width - 24 * ui, r.height - 54 * ui);
                if (found)
                {
                    GUI.DrawTexture(imgR, NoirEvidenceArt.GetTexture(string.IsNullOrEmpty(item.clue.iconKey) ? item.clue.id : item.clue.iconKey), ScaleMode.ScaleToFit, true);
                }
                else
                {
                    NoirRuntimeTheme.DrawBoxFilled(imgR, new Color(.14f, .16f, .18f, .85f), new Color(.3f, .3f, .3f), 1);
                    GUI.Label(imgR, "؟", NoirRuntimeTheme.Label(28, TextAnchor.MiddleCenter, Color.gray));
                }
                GUI.Label(new Rect(r.x + 6 * ui, r.yMax - 36 * ui, r.width - 12 * ui, 32 * ui),
                    ArabicLocalization.Fix(found ? ArabicLocalization.ClueTitle(item.clue) : "مجهول"),
                    NoirRuntimeTheme.Label(13, TextAnchor.MiddleCenter, sel ? Color.white : new Color(.14f, .11f, .09f)));
                NoirRuntimeTheme.DrawPushPin(new Vector2(r.center.x, r.y + 6 * ui));

                if (found && GUI.Button(r, GUIContent.none, GUIStyle.none))
                    HandleBoardNodeClick(item.clue.id);
            }

            // Draw Suspect Polaroid Cards
            foreach (var item in suspRects)
            {
                bool sel = selectedBoardNodeId == item.susp.id;
                Rect r = item.rect;
                NoirRuntimeTheme.DrawBoxFilled(r,
                    sel ? new Color(.26f, .10f, .10f, .98f) : new Color(.10f, .13f, .16f, .96f),
                    sel ? new Color(.98f, .78f, .32f) : new Color(.72f, .54f, .32f), sel ? 4 : 2);
                Texture2D pTex = NoirEvidenceArt.GetSuspectPortraitTexture(item.susp.portraitKey);
                Rect imgR = new Rect(r.x + 18 * ui, r.y + 14 * ui, r.width - 36 * ui, r.height - 54 * ui);
                if (pTex != null) GUI.DrawTexture(imgR, pTex, ScaleMode.ScaleToFit);
                GUI.Label(new Rect(r.x + 6 * ui, r.yMax - 38 * ui, r.width - 12 * ui, 34 * ui),
                    ArabicLocalization.Fix(ArabicLocalization.SuspectName(item.susp)),
                    NoirRuntimeTheme.Label(15, TextAnchor.MiddleCenter, new Color(.96f, .90f, .76f)));
                NoirRuntimeTheme.DrawPushPin(new Vector2(r.center.x, r.y + 6 * ui));

                if (GUI.Button(r, GUIContent.none, GUIStyle.none))
                    HandleBoardNodeClick(item.susp.id);
            }

            // Bottom Deduction Note & Action Buttons
            int keyTotal = data.keyLinks != null ? data.keyLinks.Length : 0;
            int keyFound = CountDiscoveredKeyLinks();
            string statusNote = keyTotal > 0
                ? $"[الاستنتاجات المهمة: {keyFound}/{keyTotal}]   {boardNote}"
                : boardNote;

            Rect noteBox = new Rect(box.x + 36 * ui, box.yMax - 142 * ui, box.width - 72 * ui, 58 * ui);
            GUI.Box(noteBox, "", NoirRuntimeTheme.Panel);
            GUI.Label(noteBox, ArabicLocalization.FixWrappedForWidth(statusNote, noteBox.width - 28 * ui, Mathf.RoundToInt(16 * ui)),
                NoirRuntimeTheme.Label(16, TextAnchor.MiddleCenter, new Color(.96f, .88f, .68f)));

            float btnY = box.yMax - 70 * ui;
            if (GUI.Button(new Rect(box.x + 42 * ui, btnY, 260 * ui, 48 * ui),
                ArabicLocalization.Fix(ArabicLocalization.Get("return_scene")), NoirRuntimeTheme.Button))
                Resume();

            bool canAccuse = CanAttemptAccusation();
            GUI.enabled = canAccuse;
            string accuseLbl = canAccuse
                ? ArabicLocalization.Get("accuse_screen") + "  ←"
                : "اجمع دليلاً أو استجوب مشتبهاً أولاً";
            if (GUI.Button(new Rect(box.xMax - 362 * ui, btnY, 320 * ui, 48 * ui),
                ArabicLocalization.Fix(accuseLbl), NoirRuntimeTheme.CrimsonButton))
            {
                mode = "accuse";
                message = (!AllEvidence() || !AllInterviews())
                    ? "تنبيه: لم تجمع كل الأدلة والشهادات بعد — تأكد من استنتاجك قبل الاتهام!"
                    : Readiness();
            }
            GUI.enabled = true;
        }

        private void HandleBoardNodeClick(string nodeId)
        {
            NoirAudioDirector.Instance?.PlayPinSound();
            if (string.IsNullOrEmpty(selectedBoardNodeId))
            {
                selectedBoardNodeId = nodeId;
                boardNote = "اختر عنصراً آخر لربطه بخيط أحمر على اللوحة.";
                return;
            }
            if (selectedBoardNodeId == nodeId)
            {
                selectedBoardNodeId = null;
                boardNote = ArabicLocalization.Get("link_help");
                return;
            }

            string first = selectedBoardNodeId;
            selectedBoardNodeId = null;
            SaveManager.Instance?.AddBoardLink(GameFlow.SelectedCaseIndex, first, nodeId);
            if (!localLinks.Contains((first, nodeId)) && !localLinks.Contains((nodeId, first)))
                localLinks.Add((first, nodeId));

            boardNote = "تم ربط الخيطين بنجاح. واصل التحليل أو انتقل لتحديد الجاني.";
            if (data.keyLinks != null)
            {
                foreach (BoardLinkDefinition kl in data.keyLinks)
                {
                    if ((kl.fromId == first && kl.toId == nodeId) || (kl.fromId == nodeId && kl.toId == first))
                    {
                        boardNote = "استنتاج مهم: " + kl.description;
                        NoirAudioDirector.Instance?.PlayEvidenceSound();
                        break;
                    }
                }
            }
        }

        private void DrawAccusationScreen(Rect body, float ui)
        {
            int count = data.suspects.Length;
            float gap = 22f * ui;
            float cardW = Mathf.Min(250f * ui, (body.width - gap * (count - 1)) / count);
            float cardH = 265f * ui;
            float startX = body.center.x - (cardW * count + gap * (count - 1)) * .5f;

            for (int i = 0; i < count; i++)
            {
                SuspectDefinition s = data.suspects[i];
                bool selected = chosenSuspect == s.id;
                Rect r = new Rect(startX + i * (cardW + gap), body.y + 10 * ui, cardW, cardH);

                NoirRuntimeTheme.DrawBoxFilled(r,
                    selected ? new Color(.22f, .09f, .10f, .98f) : new Color(.08f, .105f, .135f, .95f),
                    selected ? new Color(.94f, .34f, .28f) : new Color(.48f, .39f, .26f), selected ? 3 : 2);

                float pSz = Mathf.Min(145f * ui, cardW - 36 * ui);
                Rect pR = new Rect(r.center.x - pSz * .5f, r.y + 14 * ui, pSz, pSz);
                Texture2D pTex = NoirEvidenceArt.GetSuspectPortraitTexture(s.portraitKey);
                if (pTex != null) GUI.DrawTexture(pR, pTex, ScaleMode.ScaleToFit);

                GUI.Label(new Rect(r.x + 8 * ui, pR.yMax + 8 * ui, r.width - 16 * ui, 28 * ui),
                    ArabicLocalization.Fix(ArabicLocalization.SuspectName(s)),
                    NoirRuntimeTheme.Label(18, TextAnchor.MiddleCenter, new Color(.96f, .90f, .76f)));
                GUI.Label(new Rect(r.x + 8 * ui, pR.yMax + 34 * ui, r.width - 16 * ui, 24 * ui),
                    ArabicLocalization.Fix(ArabicLocalization.SuspectRole(s)),
                    NoirRuntimeTheme.Label(13, TextAnchor.MiddleCenter, new Color(.78f, .62f, .38f)));

                // Radio button indicator matching Panel 11
                GUI.Label(new Rect(r.center.x - 18 * ui, r.yMax - 36 * ui, 36 * ui, 32 * ui),
                    selected ? "●" : "○",
                    NoirRuntimeTheme.Label(24, TextAnchor.MiddleCenter, selected ? new Color(.92f, .26f, .24f) : new Color(.65f, .65f, .65f)));

                if (GUI.Button(r, GUIContent.none, GUIStyle.none))
                {
                    chosenSuspect = s.id;
                    NoirAudioDirector.Instance?.PlayPinSound();
                }
            }

            // Decisive Proof Evidence Selection Row
            GUI.Label(new Rect(body.x, body.y + 286 * ui, body.width, 32 * ui),
                ArabicLocalization.Fix("اختر الدليل القاطع الذي يدين الجاني:"),
                NoirRuntimeTheme.Label(18, TextAnchor.MiddleCenter, new Color(.90f, .74f, .44f)));

            int evCount = data.evidence.Length;
            float eGap = 12f * ui;
            float eW = (body.width - eGap * (evCount - 1)) / evCount;
            float eY = body.y + 324 * ui;
            for (int i = 0; i < evCount; i++)
            {
                EvidenceDefinition ev = data.evidence[i];
                bool found = SaveManager.Instance != null && SaveManager.Instance.HasEvidence(ev.id);
                bool sel = chosenProof == ev.id;
                Rect er = new Rect(body.x + i * (eW + eGap), eY, eW, 108 * ui);
                NoirRuntimeTheme.DrawBoxFilled(er,
                    sel ? new Color(.22f, .10f, .10f, .98f) : new Color(.07f, .09f, .12f, found ? .95f : .45f),
                    sel ? new Color(.95f, .74f, .36f) : new Color(.36f, .40f, .45f, found ? 1f : .4f), sel ? 3 : 2);
                if (found)
                {
                    GUI.DrawTexture(new Rect(er.center.x - 26 * ui, er.y + 8 * ui, 52 * ui, 52 * ui),
                        NoirEvidenceArt.GetTexture(string.IsNullOrEmpty(ev.iconKey) ? ev.id : ev.iconKey), ScaleMode.ScaleToFit);
                    GUI.Label(new Rect(er.x + 4 * ui, er.y + 64 * ui, er.width - 8 * ui, 40 * ui),
                        ArabicLocalization.Fix(ArabicLocalization.ClueTitle(ev)),
                        NoirRuntimeTheme.Label(13, TextAnchor.MiddleCenter, sel ? Color.white : new Color(.84f, .80f, .72f)));

                    if (GUI.Button(er, GUIContent.none, GUIStyle.none))
                    {
                        chosenProof = ev.id;
                        NoirAudioDirector.Instance?.PlayPinSound();
                    }
                }
                else
                {
                    GUI.Label(new Rect(er.center.x - 26 * ui, er.y + 8 * ui, 52 * ui, 52 * ui),
                        "؟", NoirRuntimeTheme.Label(28, TextAnchor.MiddleCenter, new Color(.45f, .47f, .52f)));
                    GUI.Label(new Rect(er.x + 4 * ui, er.y + 64 * ui, er.width - 8 * ui, 40 * ui),
                        ArabicLocalization.Fix("دليل غير مكتشف"),
                        NoirRuntimeTheme.Label(12, TextAnchor.MiddleCenter, new Color(.48f, .50f, .54f)));
                }
            }

            GUI.Label(new Rect(body.x, body.y + 444 * ui, body.width, 54 * ui),
                ArabicLocalization.FixWrappedForWidth(message, body.width, Mathf.RoundToInt(17 * ui)),
                NoirRuntimeTheme.Label(17, TextAnchor.MiddleCenter, new Color(.95f, .62f, .52f)));
        }

        private void DrawPause(Rect body, float ui)
        {
            GUI.Label(body,
                ArabicLocalization.Fix("يُحفظ تقدمك تلقائياً أثناء التحقيق.\nيمكنك استئناف التحقيق، إعادة المرحلة من البداية، أو العودة للقائمة الرئيسية."),
                NoirRuntimeTheme.Label(21, TextAnchor.MiddleCenter, new Color(.88f, .86f, .80f)));
        }

        private void Begin()
        {
            mode = "play";
            if (movement != null) movement.enabled = true;
            player.position = new Vector3(-7.2f, -2.75f, 0);
            Time.timeScale = 1f;
        }

        private void Pause()
        {
            mode = "pause";
            if (movement != null) movement.enabled = false;
            Time.timeScale = 0f;
        }

        private void Resume()
        {
            mode = "play";
            if (movement != null) movement.enabled = true;
            Time.timeScale = 1f;
        }

        private void Restart()
        {
            Time.timeScale = 1f;
            SaveManager.Instance?.ResetCaseProgress(GameFlow.SelectedCaseIndex);
            GameFlow.Instance?.OpenInvestigation();
        }
        private void ReturnMenu() { Time.timeScale = 1f; GameFlow.Instance?.OpenMainMenu(); }
        private void Complete() { Time.timeScale = 1f; GameFlow.Instance?.CompleteCurrentCase(); }
    }
}
