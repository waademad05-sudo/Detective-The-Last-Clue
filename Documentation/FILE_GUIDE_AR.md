# تقرير ملفات لعبة المحقق: الدليل الأخير

**المشروع:** `D:\لعبه\Detective-The-Last-Clue`  
**النسخة التنفيذية الحالية:** `Builds/Windows-Playable/Detective-The-Last-Clue-NoirV2.exe`  
**المحرك:** Unity 6 (`6000.0.0f1`)  
**النطاق:** هذا التقرير يشرح ملفات المشروع الأساسية التي يصنع منها Unity اللعبة. ملفات `Library` و`Logs` المؤقتة ونسخة المحرر المكررة داخل `My project` ليست جزءاً من ملفات اللعبة الأساسية؛ يوضح قسمها الأخير سبب ذلك.

## 1. صورة عامة عن بنية المشروع

- `Assets/`: مشاهد اللعبة، السكربتات، الصور، النماذج الجاهزة، والخامات.
- `Packages/`: قائمة إضافات Unity المطلوبة للمشروع.
- `ProjectSettings/`: إعدادات المنصة والعرض والصوت والإدخال والمشاهد.
- `Builds/Windows-Playable/`: نسخة ويندوز ومكتباتها وسجلات محاولات البناء.
- `Documentation/`: ملاحظات تصميم وتشغيل المشروع.
- `README.md` و`.gitignore`: تعريف المشروع وقواعد استثناء ملفات التحكم بالإصدارات.

## 2. سكربتات اللعبة (`Assets/Scripts`)

### الأساس والقصة

| الملف | وظيفته |
|---|---|
| `Assets/Scripts/Core/ArabicLocalization.cs` | قاموس النصوص العربية وأسماء القضايا والأماكن والأدلة والحوار والنهايات، مع تهيئة عرض العربية واتجاهها. |
| `Assets/Scripts/Core/CaseCatalog.cs` | بيانات القضايا الخمس، الأدلة والمشتبه بهم وأسئلتهم وإجاباتهم وبيانات الاستنتاج. |
| `Assets/Scripts/Core/GameFlow.cs` | الانتقال بين القوائم والمشاهد، بدء لعبة جديدة، متابعة التقدم، فتح القضية التالية. |
| `Assets/Scripts/Save/SaveManager.cs` | حفظ واسترجاع الأدلة والمقابلات والاتهامات ودرجات القضايا وفتحها محلياً. |

### الاستكشاف والتفاعل

| الملف | وظيفته |
|---|---|
| `Assets/Scripts/Investigation/CaseGameplayController.cs` | إنشاء مشهد التحقيق أثناء اللعب، وإدارة الأدلة والمشتبه بهم والحوار ولوحة الاستنتاج. |
| `Assets/Scripts/Investigation/ApartmentCaseUI.cs` | واجهة/تدفق قضية الشقة وإغلاقها والعودة من التحقيق. |
| `Assets/Scripts/Investigation/EvidenceCollector.cs` | يلتقط الدليل عند تفاعل اللاعب ويتأكد من تسجيله. |
| `Assets/Scripts/Investigation/EvidenceInteractable.cs` | بيانات الدليل وتفاعله، والتحقق إن كان قد جُمع بالفعل. |
| `Assets/Scripts/Investigation/SuspectInteractable.cs` | يربط شخصية المشتبه به بتفاعلات الاستجواب المناسبة. |

### اللاعب والكاميرا

| الملف | وظيفته |
|---|---|
| `Assets/Scripts/Player/PlayerController.cs` | حركة أليكس والقفز والتفاعل مع الأدلة والشخصيات. ويضبط حجم الشخصية والمصادم الخاص بها. |
| `Assets/Scripts/Player/CameraFollow2D.cs` | تتبع اللاعب داخل المشهد وضبط حدود الكاميرا على خلفية الموقع. |

### الواجهات والقوائم

| الملف | وظيفته |
|---|---|
| `Assets/Scripts/UI/SplashScreenController.cs` | شاشة البداية والانتقال منها إلى اللعبة. |
| `Assets/Scripts/UI/MainMenuController.cs` | أزرار القائمة الرئيسية: لعبة جديدة، متابعة، الإعدادات، المساعدة والخروج. |
| `Assets/Scripts/UI/CaseSelectionController.cs` | إنشاء بطاقات القضايا، إظهار الصعوبة وحالة الفتح والعودة للقائمة. |
| `Assets/Scripts/UI/CaseResultScreen.cs` | نتيجة القضية بعد الاستنتاج، بما فيها الدرجة والانتقال للقضية التالية. |
| `Assets/Scripts/UI/FinaleCreditsScreen.cs` | شاشة خاتمة القصة والاعتمادات. |
| `Assets/Scripts/UI/PauseMenuController.cs` | الإيقاف المؤقت، الاستئناف، إعادة القضية والعودة للقائمة. |
| `Assets/Scripts/UI/SettingsController.cs` | عناصر إعدادات مستوى الصوت ووضع ملء الشاشة. |
| `Assets/Scripts/UI/SceneButtonBinder.cs` | يربط أزرار Unity بأوامر تنقل اللعبة. |
| `Assets/Scripts/UI/SceneReturnController.cs` | وظائف العودة إلى القائمة أو اختيار القضايا. |
| `Assets/Scripts/UI/LaunchDisplayMode.cs` | يطبق وضع العرض عند تشغيل اللعبة. |
| `Assets/Scripts/UI/NoirRuntimeTheme.cs` | أدوات الرسم المشترك للواجهات: الإطارات الذهبية، الصناديق، أزرار المفاتيح، الخيوط والدبابيس والمؤثرات. |

### المؤثرات والصوت

| الملف | وظيفته |
|---|---|
| `Assets/Scripts/Visuals/NoirDisplayBootstrap.cs` | إعدادات العرض وقت التشغيل مثل الدقة وملء الشاشة ومكافحة التعرج. |
| `Assets/Scripts/Visuals/NoirEvidenceArt.cs` | تحميل صور الخلفيات والشخصيات والأدلة من مجلد `Resources` وإرجاعها للواجهات. |
| `Assets/Scripts/Visuals/NoirEvidencePulse.cs` | تأثير نبض/لفت الانتباه لعناصر الأدلة التفاعلية. |
| `Assets/Scripts/Audio/NoirAudioDirector.cs` | تشغيل المؤثرات الصوتية المرتبطة بالأدلة والخطوات والتثبيت والاستجواب والنجاح والخطأ. |

## 3. أدوات Unity للمحرر (`Assets/Editor`)

| الملف | وظيفته |
|---|---|
| `Assets/Editor/DetectiveProjectBuilder.cs` | أوامر قائمة Detective لإنشاء المشاهد والـPrefabs وتصدير نسخة Windows. |
| `Assets/Editor/DetectiveFreeArtIntegrator.cs` | أداة مساعدة لاستيراد/دمج الرسومات المجانية بالمشروع. |
| `Assets/Editor/DetectiveCinematicDesignUpgrade.cs` | أداة ترقية لتصميم واجهات ومظهر Noir السينمائي. |

## 4. مشاهد Unity (`Assets/Scenes`)

| الملف | ما يظهر فيه/دوره |
|---|---|
| `Assets/Scenes/Splash.unity` | شاشة الافتتاح. |
| `Assets/Scenes/MainMenu.unity` | القائمة الرئيسية. |
| `Assets/Scenes/CaseSelect.unity` | بطاقات اختيار القضايا الخمس. |
| `Assets/Scenes/Investigation.unity` | ساحة التحقيق التي تُحمّل بيانات القضية وخلفيتها وشخصياتها وأدلتها. |
| `Assets/Scenes/CaseResult.unity` | شاشة نتيجة القضية. |
| `Assets/Scenes/Finale.unity` | الخاتمة والاعتمادات. |

## 5. النماذج الجاهزة والخامات

### Prefabs (`Assets/Prefabs`)

| الملف | وظيفته |
|---|---|
| `Assets/Prefabs/Characters/AlexMorgan.prefab` | كائن اللاعب أليكس مع مكونات الشخصية. |
| `Assets/Prefabs/Characters/Suspect.prefab` | قالب شخصية المشتبه به ومكوناتها. |
| `Assets/Prefabs/Interactables/Evidence.prefab` | قالب عنصر الدليل القابل للفحص والجمع. |
| `Assets/Prefabs/UI/NoirButton.prefab` | قالب زر واجهة بنمط اللعبة. |

### الخامة

- `Assets/Materials/NoirRuntimeUI.mat`: خامة واجهات Noir التي تستخدمها عناصر الرسم عند الحاجة.

## 6. الصور والرسومات

### الخلفيات الأساسية المستخدمة كمشاهد القضايا

المجلد `Assets/Resources/NoirV2/Scenes/` يحتوي على خلفية لكل موقع:

- `Case01_SilentApartment.png`: الشقة الصامتة.
- `Case02_TrainStation.png`: محطة القطار.
- `Case03_HarborPier9.png`: الميناء والرصيف التاسع.
- `Case04_Glasshouse.png`: البيت الزجاجي.
- `Case05_BlackwoodHall.png`: قاعة بلاكوود.

### أليكس

في `Assets/Resources/NoirV2/Characters/`:

- `AlexMorganSideV2.png`: رسم أليكس الجانبي الثابت أثناء التحقيق.
- `AlexMorganSideWalkV2.png`: رسم المشي/الحركة الجانبية.
- `AlexMorganPortrait.png`: صورة أليكس الشخصية للواجهات.
- `AlexMorganPortraitCutout.png`: نسخة مقصوصة/شفافة للاستخدام كعنصر واجهة.

### المشتبه بهم

في `Assets/Resources/NoirV2/Suspects/` توجد تسع شخصيات، ولكل واحدة صورة جسم وصورة بورتريه:

- `man_cap`: رجل بقبعة.
- `man_coat`: رجل بمعطف.
- `man_guard`: حارس.
- `man_older`: رجل مسن.
- `man_suit`: رجل ببدلة.
- `man_worker`: عامل.
- `woman_glasses`: امرأة بنظارة.
- `woman_worker`: عاملة.
- `woman_young`: امرأة شابة.

الملفات المسماة `Body_...png` رسومات الجسم للمشهد، والملفات `Portrait_...png` صور الحوار/الاستجواب.

### أيقونات الأدلة

المجلد `Assets/Resources/NoirV2/Evidence/` به أيقونات الأدلة التي تستخدمها اللعبة. اسم كل ملف يحدد رسمته/مادته: `boot` حذاء، `cocktail` كوكتيل، `contract` عقد، `dispatch` برقية/إرسالية، `film` فيلم، `fingerprint` بصمة، `glass` زجاج، `hook` خطاف، `ink` حبر، `key_slip` إيصال مفتاح، `key` مفتاح، `keycard` بطاقة دخول، `knife` سكين، `lantern` فانوس، `ledger` دفتر حسابات، `letter` رسالة، `lighter` قداحة، `log` سجل، `manifest` بيان شحنة، `map` خريطة، `music` نوتة/موسيقى، `napkin` منديل، `pruner` مقص تقليم، `reel` بكرة فيلم، `seal` ختم، `syringe` حقنة، `telegraph` تلغراف، `ticket` تذكرة، `twin_entry` قيد دخول مزدوج، `vial` قارورة، `watch` ساعة.

### رسومات الواجهات

في `Assets/Resources/NoirV2/UI/`:

- `TitleScreenArt.png`: فن شاشة العنوان.
- `MenuBlackwoodCity.png`: خلفية مدينة بلاكوود للقائمة.
- `LoadingScreenArt.png`: صورة شاشة التحميل.
- `CorkboardArt.png`: خلفية لوحة التحقيق.
- `EndingSunsetArt.png`: خلفية النهاية.
- `HandcuffsPhoto.png`: صورة الأصفاد في ملخص القضية.

### الرسومات المولدة والقديمة/المصدرية

- `Assets/Sprites/Generated/AlexMorganSprite.png`: صورة أليكس المولدة/البديلة.
- `Assets/Sprites/Generated/NoirBlackwoodBackdrop.png` و`NoirBlackwoodBackdrop-v2.png`: نسختان من خلفية بلاكوود.
- `Assets/Sprites/Generated/NoirSilentApartment.png` و`NoirSilentApartment-v2.png`: نسختا خلفية الشقة.
- `Assets/Sprites/Generated/NoirCase02Station.png` و`NoirCase02Station-v2.png`: نسختا خلفية المحطة.
- `Assets/Sprites/Generated/NoirCase03Archive.png` و`NoirCase03Archive-v2.png`: نسختا خلفية القضية الثالثة/الأرشيف.
- `Assets/Sprites/Generated/NoirCase04Glasshouse.png` و`NoirCase04Glasshouse-v2.png`: نسختا البيت الزجاجي.
- `Assets/Sprites/Generated/NoirCase05Hall.png` و`NoirCase05Hall-v2.png`: نسختا القاعة.
- `Assets/Sprites/Generated/CinematicCase01Card-v1.png` إلى `CinematicCase05Card-v1.png`: صور بطاقات القضايا الخمس.
- `Assets/Sprites/Generated/CinematicBlackwoodCity-v1.png`: مدينة بلاكوود بأسلوب سينمائي.
- `Assets/Sprites/Generated/CinematicRimGlow-v1.png`: وهج/حافة زخرفية.
- `Assets/Sprites/Generated/NoirWhite.png`: صورة بيضاء عامة قد تستخدم كلون/خلفية مساعدة.
- `Assets/Sprites/UI/NoirGoldFrame-v1.png`: إطار ذهبي زخرفي.
- `Assets/Sprites/ArtFree/Imported/Case01Background.png` إلى `Case05Background.png`: خلفيات مستوردة للقضايا، نسخ مصدرية/بديلة.
- `Assets/Sprites/ArtFree/Imported/TheSilentApartment.png`: رسم الشقة المستورد.
- `Assets/Sprites/ArtFree/Imported/AlexMorganSide.png`: رسم جانبي مستورد لأليكس.
- `Assets/Sprites/ArtFree/Imported/Suspects/Suspect1.png` و`Suspect2.png` و`Suspect3.png`: رسومات مشتبه بهم من مجموعة الفن المستوردة.
- `Assets/Sprites/ArtFree/Source/*.psd`: ملفات Photoshop الأصلية للفن المصدر؛ الأسماء الموجودة هي `Street01`, `OfficeManagerRoom`, `OfficeKillingPlace`, `OfficeHall`, `Larin`, `InstituteNewspaperRoom`, `Helen`, `Durnov`, `Daniel`, `Bedroom`.
- `Assets/Sprites/ArtFree/SOURCES.md`: مراجع/مصادر رسومات ArtFree.
- `Assets/Sprites/UI/.gitkeep`: ملف فارغ لإبقاء المجلد في Git.

> الصور هنا ملفات رسومية نقطية. وجود دقة 4K في صورة معينة لا يجعل اللعبة أو نموذج الشخصية ثلاثي الأبعاد؛ الشخصيات والمشاهد المعروضة في النسخة الحالية رسومات 2D.

## 7. إعدادات Unity (`ProjectSettings`)

| الملف | الإعداد الذي يحفظه |
|---|---|
| `ProjectSettings/ProjectSettings.asset` | اسم/هوية المشروع وإعدادات المنصة والعرض والبناء العامة. |
| `ProjectSettings/ProjectVersion.txt` | نسخة Unity اللازمة لفتح المشروع. |
| `ProjectSettings/EditorBuildSettings.asset` | ترتيب المشاهد التي تدخل في بناء اللعبة. |
| `ProjectSettings/QualitySettings.asset` | مستويات جودة الصورة والأداء. |
| `ProjectSettings/GraphicsSettings.asset` | إعدادات الرسوم والخامات وخطوط التصيير. |
| `ProjectSettings/AudioManager.asset` | إعدادات الصوت العامة. |
| `ProjectSettings/InputManager.asset` | محاور وأزرار الإدخال القديمة مثل الحركة والقفز. |
| `ProjectSettings/TagManager.asset` | الطبقات والوسوم المستخدمة للأجسام والكاميرا. |
| `ProjectSettings/TimeManager.asset` | إعدادات الزمن وخطوة الفيزياء. |
| `ProjectSettings/DynamicsManager.asset` | إعدادات فيزياء 3D في Unity. |
| `ProjectSettings/Physics2DSettings.asset` | إعدادات فيزياء المشاهد ثنائية الأبعاد. |
| `ProjectSettings/MemorySettings.asset` | سياسات الذاكرة. |
| `ProjectSettings/EditorSettings.asset` | تفضيلات تحرير المشروع داخل Unity. |
| `ProjectSettings/PackageManagerSettings.asset` | تفضيلات إدارة حزم Unity. |
| `ProjectSettings/PresetManager.asset` | القوالب الجاهزة لإعداد خصائص الأصول. |
| `ProjectSettings/NavMeshAreas.asset` | أنواع مناطق الملاحة، إن استُخدمت. |
| `ProjectSettings/MultiplayerManager.asset` | تفضيلات/إعدادات خدمات اللعب الجماعي في المحرك. |
| `ProjectSettings/ClusterInputManager.asset` | إعدادات الإدخال لشاشات/أجهزة العرض العنقودية. |
| `ProjectSettings/VFXManager.asset` | إعدادات نظام المؤثرات المرئية. |
| `ProjectSettings/UnityConnectSettings.asset` | إعدادات ربط Unity بالخدمات. |
| `ProjectSettings/VersionControlSettings.asset` | إعدادات تكامل التحكم بالإصدارات داخل المحرر. |
| `ProjectSettings/SceneTemplateSettings.json` | إعدادات قوالب إنشاء المشاهد. |
| `ProjectSettings/CommonBurstAotSettings.json` | إعدادات مترجم Burst المشتركة. |
| `ProjectSettings/BurstAotSettings_StandaloneWindows.json` | إعدادات Burst الخاصة ببناء Windows. |

## 8. الحزم والوثائق وملفات الجذر

- `Packages/manifest.json`: الحزم المباشرة المطلوبة للمشروع.
- `Packages/packages-lock.json`: الإصدارات الدقيقة للحزم التي حلّها Unity.
- `README.md`: تعريف اللعبة، طريقة تشغيلها، أزرار التحكم، وملخص القضايا والميزات.
- `Documentation/SCENES_AND_SETUP.md`: ترتيب المشاهد وطريقة إعدادها وبناء نسخة Windows.
- `Documentation/IMPLEMENTATION_PLAN.md`: ملخص نطاق اللعبة ومراحلها ومزاياها.
- `.gitignore`: يمنع إضافة ملفات المحرر المؤقتة والمخرجات غير اللازمة إلى Git.

## 9. ملفات نسخة Windows

داخل `Builds/Windows-Playable/`:

- `Detective-The-Last-Clue-NoirV2.exe`: ملف تشغيل اللعبة.
- `UnityPlayer.dll`: مكتبة تشغيل محرك Unity، مطلوبة بجانب EXE.
- `UnityCrashHandler64.exe`: أداة Unity لجمع معلومات انهيار التطبيق.
- `final-larger-characters-4k.log`: سجل آخر بناء؛ ينتهي برسالة نجاح إنشاء Windows build.
- `final-sized-4k.log`, `final-clean-4k.log`, `final-attempt.log`, `clean-rebuild.log`, `build-3d-4k.log`, `3d-4k-verified.log`, `3d-4k-final.log`, `3d-4k-build.log`, `3d-4k-build-second.log`: سجلات محاولات سابقة. أسماؤها تصف محاولات العمل ولا تعني أن الناتج لعبة ثلاثية الأبعاد؛ الأصول الحالية ثنائية الأبعاد.

## 10. ملفات Unity المساعدة وغير الداخلة في الشرح الفني التفصيلي

- ملفات `*.meta` بجوار أصول Unity: ملفات تعريف مولّدة تحفظ GUID وإعدادات استيراد الأصل حتى تظل مراجع المشاهد والمواد متصلة. لا تحتوي على منطق لعب مستقل.
- `Library/`: قاعدة بيانات واستيراد مؤقت وكاشات المحرر؛ يعيد Unity إنشاءها ويمكن أن تكون كبيرة.
- `Logs/`: سجلات تشغيل المحرر والبناء والتجميع.
- `UserSettings/`: إعدادات المحرر المحلية للمستخدم مثل تخطيط النوافذ والبحث، وليست محتوى اللعبة.
- `Builds/.../*.log`: سجلات البناء وليست ضرورية لتشغيل اللعبة.
- `My project/`: يظهر في جذر المشروع كمجلد Unity إضافي يحتوي مشروعاً آخر ونسخة خاصة به من `Assets`, `Packages`, `ProjectSettings`, `Library`, `Logs` و`UserSettings`. لا تشير وثائق التشغيل الأساسية إلى أن هذا هو مشروع اللعبة الرئيسي؛ ملفات اللعبة الأساسية التي يصفها هذا التقرير موجودة في جذر `Detective-The-Last-Clue`، ويجب عدم حذف المجلد الإضافي قبل التأكد يدوياً من عدم وجود عمل منفصل يحتاجه المستخدم.

## 11. الخلاصة

المشروع الرئيسي لعبة تحقيق جانبية ثنائية الأبعاد تضم خمس قضايا متدرجة، وتستخدم رسومات وخلفيات وأيقونات، مع أنظمة للحركة والحوار وجمع الأدلة والحفظ. ملفات C# تنفذ السلوك، ومشاهد Unity تربط عناصر الواجهة، والصور توفر الفن، وملفات الإعداد تضبط Unity وطريقة البناء. النسخة التنفيذية مبنية على هذه الملفات، وملفات `Library` و`Logs` ليست مطلوبة ضمن تقرير المحتوى الأساسي.

## 12. توزيع ملفات المشروع على أعضاء الفريق

التقسيم التالي يوزع مسؤولية شرح ومراجعة ملفات المشروع على الأسماء التي ذكرتها. كل شخص يشرح الملفات المسندة إليه: ما وظيفتها، كيف ترتبط بباقي اللعبة، وما الذي يتأثر إذا تغيرت. الملفات المشتركة موضحة في النهاية.

### يوسف — القصة وتدفق اللعبة والحفظ

**مسؤوليته:** شرح منطق الحملة وكيف تنتقل اللعبة من قضية إلى التالية وكيف تحفظ تقدم اللاعب.

**الملفات التي يشرحها:**

- `Assets/Scripts/Core/CaseCatalog.cs`: تعريف القضايا الخمس، الأدلة، المشتبه بهم، الأسئلة والإجابات. يوضح يوسف أين توجد بيانات كل قضية وكيف ترتبط بمعرفات الأدلة والشخصيات.
- `Assets/Scripts/Core/GameFlow.cs`: انتقال اللعبة بين الشاشات والقضايا، بدء لعبة جديدة والمتابعة. يشرح تسلسل التنقل.
- `Assets/Scripts/Core/ArabicLocalization.cs`: النصوص العربية للأزرار والقضايا والأماكن والحوار. يشرح كيف يستدعي النظام النصوص حسب المفتاح.
- `Assets/Scripts/Save/SaveManager.cs`: حفظ الأدلة والمقابلات والنتائج والدرجات وفتح القضايا. يوضح ما الذي يستمر بعد إغلاق اللعبة.
- مشاهد تدفق القصة: `Assets/Scenes/Splash.unity`, `MainMenu.unity`, `CaseSelect.unity`, `CaseResult.unity`, `Finale.unity`؛ يشرح دور كل شاشة في تسلسل الحملة.

**ما يسلّمه للفريق:** خريطة مبسطة لتدفق اللعبة من شاشة البداية إلى النهاية، مع بيان مصدر بيانات كل قضية وما يحفظه اللاعب.

### وعد — حركة اللاعب والتحقيق والتفاعل

**مسؤوليتها:** شرح طريقة الحركة داخل ساحة القضية وكيف يتفاعل اللاعب مع الأدلة والمشتبه بهم.

**الملفات التي تشرحها:**

- `Assets/Scripts/Player/PlayerController.cs`: الحركة والقفز والتفاعل وحجم اللاعب ومصادم الحركة.
- `Assets/Scripts/Player/CameraFollow2D.cs`: تتبع اللاعب وحدود الكاميرا داخل موقع القضية.
- `Assets/Scripts/Investigation/CaseGameplayController.cs`: تجهيز مشهد التحقيق وربط الخلفية واللاعب والأدلة والمشتبه بهم وواجهة الاستجواب والاستنتاج.
- `Assets/Scripts/Investigation/EvidenceCollector.cs`: التقاط الدليل وتسجيله.
- `Assets/Scripts/Investigation/EvidenceInteractable.cs`: بيانات كل دليل وطريقة فحصه وجمعه.
- `Assets/Scripts/Investigation/SuspectInteractable.cs`: تفاعل اللاعب مع المشتبه به وفتح الاستجواب.
- `Assets/Scripts/Investigation/ApartmentCaseUI.cs`: واجهة/تدفق قضية الشقة وإغلاقها.
- `Assets/Prefabs/Interactables/Evidence.prefab`: القالب الذي تُنشأ منه عناصر الأدلة التفاعلية.
- `Assets/Prefabs/Characters/AlexMorgan.prefab` و`Suspect.prefab`: قوالب اللاعب والمشتبه بهم ومكوناتهما.
- `Assets/Scenes/Investigation.unity`: مشهد اللعب الذي يعمل فيه التحقيق.

**ما تسلّمه للفريق:** شرح دورة التحقيق: تحريك أليكس، الاقتراب من عنصر، فحصه، استجواب شخصية، ثم استخدام الأدلة للاستنتاج.

### حنان — واجهات اللعبة والقوائم

**مسؤوليتها:** شرح كل ما يراه اللاعب من أزرار وقوائم وشاشات الإعدادات والنتائج.

**الملفات التي تشرحها:**

- `Assets/Scripts/UI/SplashScreenController.cs`: شاشة الافتتاح.
- `Assets/Scripts/UI/MainMenuController.cs`: أزرار القائمة الرئيسية.
- `Assets/Scripts/UI/CaseSelectionController.cs`: بطاقات اختيار القضايا وحالة فتحها.
- `Assets/Scripts/UI/CaseResultScreen.cs`: نتيجة القضية والانتقال لما بعدها.
- `Assets/Scripts/UI/FinaleCreditsScreen.cs`: شاشة الخاتمة والاعتمادات.
- `Assets/Scripts/UI/PauseMenuController.cs`: الإيقاف والاستئناف وإعادة القضية.
- `Assets/Scripts/UI/SettingsController.cs`: إعداد الصوت وملء الشاشة.
- `Assets/Scripts/UI/SceneButtonBinder.cs` و`SceneReturnController.cs`: ربط أزرار التنقل وأوامر العودة.
- `Assets/Scripts/UI/NoirRuntimeTheme.cs`: أسلوب الرسم المشترك للعناصر والإطارات والزخارف.
- `Assets/Prefabs/UI/NoirButton.prefab`: القالب المرئي للأزرار.
- `Assets/Materials/NoirRuntimeUI.mat`: الخامة المرتبطة برسم الواجهة.
- `Assets/Resources/NoirV2/UI/`: صور العنوان والمدينة والتحميل ولوحة التحقيق والنهاية وصورة الأصفاد.
- `Assets/Sprites/UI/NoirGoldFrame-v1.png`: إطار الواجهة الذهبي.

**ما تسلّمه للفريق:** جولة على واجهات اللاعب، وشرح ما يفعله كل زر وكيف تنتقل الواجهة بين القوائم والتحقيق والنتائج.

### مريم — الرسومات والشخصيات والأدلة

**مسؤوليتها:** شرح ملفات الفن والصور وكيف تُحمّل في مشاهد اللعبة وواجهاتها.

**الملفات التي تشرحها:**

- `Assets/Scripts/Visuals/NoirEvidenceArt.cs`: طريقة تحميل الصور من `Resources` وربط مفاتيح الصور بالخلفيات والشخصيات والأدلة.
- `Assets/Scripts/Visuals/NoirEvidencePulse.cs`: تأثير إبراز الدليل.
- `Assets/Resources/NoirV2/Scenes/`: خلفيات مواقع القضايا الخمس؛ تشرح أي خلفية تخص كل قضية.
- `Assets/Resources/NoirV2/Characters/`: رسومات أليكس الجانبية وصورته الشخصية.
- `Assets/Resources/NoirV2/Suspects/`: رسومات أجسام المشتبه بهم وصورهم الشخصية.
- `Assets/Resources/NoirV2/Evidence/`: أيقونات الأدلة الـ30 وماذا تمثل أسماؤها.
- `Assets/Resources/NoirV2/UI/`: صور الواجهات الفنية، بالتنسيق مع حنان التي تشرح استخدامها داخل الواجهة.
- `Assets/Sprites/Generated/`: الرسومات المولدة والنسخ البديلة وبطاقات القضايا.
- `Assets/Sprites/ArtFree/Imported/` و`Assets/Sprites/ArtFree/Source/`: الفن المستورد وملفات Photoshop المصدرية ومراجعها.

**ما تسلّمه للفريق:** فهرس بصري يربط كل صورة بالمشهد أو الشخصية أو الدليل الذي تظهر فيه، مع تمييز الفن المستخدم عن النسخ المصدرية/البديلة.

### بطه — إعداد المشروع والبناء والصوت والتوثيق

**مسؤوليته:** شرح كيفية إعداد Unity وإنتاج نسخة Windows، ومكان الإعدادات والوثائق وسجلات البناء.

**الملفات التي يشرحها:**

- `Assets/Editor/DetectiveProjectBuilder.cs`: أدوات إنشاء المشاهد والقوالب وبناء نسخة Windows من داخل Unity.
- `Assets/Editor/DetectiveFreeArtIntegrator.cs`: أداة إدخال/دمج الفن المستورد.
- `Assets/Editor/DetectiveCinematicDesignUpgrade.cs`: أداة ترقية اللمسات السينمائية للتصميم.
- `Assets/Scripts/Visuals/NoirDisplayBootstrap.cs` و`Assets/Scripts/UI/LaunchDisplayMode.cs`: إعداد العرض وقت التشغيل ووضع الشاشة.
- `Assets/Scripts/Audio/NoirAudioDirector.cs`: أصوات الأدلة والخطوات والاستجواب والنجاح والخطأ.
- `ProjectSettings/`: يشرح ملفات إعداد Unity، خصوصاً دقة العرض والجودة والصوت والإدخال وقائمة المشاهد.
- `Packages/manifest.json` و`packages-lock.json`: الحزم المطلوبة وإصداراتها.
- `Builds/Windows-Playable/`: ملف EXE ومكتبات Unity المرافقة وسجلات البناء.
- `README.md`, `Documentation/SCENES_AND_SETUP.md`, `Documentation/IMPLEMENTATION_PLAN.md`, و`.gitignore`: إرشادات التشغيل والبناء وخطة التنفيذ واستثناء الملفات المؤقتة.
- ملفات `*.meta`, ومجلدات `Library`, `Logs`, `UserSettings` و`My project`: يشرح أنها ملفات مساعدة/محلية أو مشروع Unity إضافي، وليست كلها أصولاً تدخل في اللعبة المنشورة.

**ما يسلّمه للفريق:** خطوات فتح المشروع في نسخة Unity المناسبة، إنشاء المشاهد عند الحاجة، تصدير Windows، ومعرفة الملفات التي يجب أن تبقى بجانب EXE.

## 13. ملفات مشتركة بين أكثر من شخص

- **الخلفيات والصور الفنية:** مريم تشرح محتوى الصورة؛ حنان تشرح موضع ظهورها في الواجهة؛ ووعد تشرح الخلفية المستخدمة في ساحة التحقيق.
- **القضايا والأدلة:** يوسف يشرح بيانات القصة؛ وعد تشرح تفاعل اللاعب معها؛ ومريم تعرّف صورها.
- **مشاهد Unity:** يوسف يشرح ترتيب تدفق القصة، حنان تشرح عناصر القوائم، ووعد تشرح مشهد التحقيق. بطه يشرح كيف تدخل المشاهد في إصدار Windows.
- **الاختلاف بين التقرير والمشروع:** إذا عُدّل ملف أو أضيف أصل، يحدّث المسؤول عن هذا الجزء وصفه هنا حتى يظل التقرير موافقاً للمشروع.

## 14. ترتيب عرض مقترح للفريق

1. يوسف: فكرة القضايا وتدفق اللعب والحفظ.
2. وعد: الحركة ومشهد التحقيق وجمع الأدلة والاستجواب.
3. مريم: جولة على الخلفيات والشخصيات والأدلة.
4. حنان: القوائم والواجهات والإعدادات والنتائج.
5. بطه: إعداد Unity وطريقة البناء وتسليم نسخة Windows.
