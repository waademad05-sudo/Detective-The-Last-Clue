using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace DetectiveLastClue
{
    /// <summary>Full Arabic campaign copy with ligature-aware RTL shaping and line-order-safe wrapping.</summary>
    public static class ArabicLocalization
    {
        private static readonly Dictionary<string, string> Text = new Dictionary<string, string>
        {
            // Case Titles (5 Graduated Cases: Easy -> Medium -> Medium -> Hard -> Final)
            ["case_01"] = "الشقة الصامتة",
            ["case_02"] = "الشاهدة المفقودة",
            ["case_03"] = "السجل الأحمر",
            ["case_04"] = "ذريعة البيت الزجاجي",
            ["case_05"] = "الدليل الأخير",

            // Case Locations
            ["loc_case_01"] = "منزل مارلو، بلاكوود",
            ["loc_case_02"] = "محطة بلاكوود المركزية",
            ["loc_case_03"] = "الرصيف التاسع وأرشيف الميناء، بلاكوود",
            ["loc_case_04"] = "قصر عائلة فين الزجاجي",
            ["loc_case_05"] = "القاعة الكبرى، قصر بلاكوود",

            // Case Briefings
            ["brief_case_01"] = "عُثر على المحاسب المتقاعد فيكتور هيل مقتولاً داخل شقته المغلقة من الداخل. لا يوجد أثر للدخول القسري، والنافذة مكسورة من الداخل. اكشف كيف تسلل القاتل ومن يملك المفتاح السري.",
            ["brief_case_02"] = "اختفت موظفة الوردية الليلية نورا كوين من المحطة المركزية المهجورة بعد أن وعدت بكشف من زوّر سجل القطار المرتبط بالحساب ٤٤. تتبع خطاها الأخيرة على الرصيف.",
            ["brief_case_03"] = "قادت برقية المحطة إلى الرصيف التاسع حيث وصلت صناديق الحساب ٤٤ وسط الضباب، لكن السجل الأحمر اختفى وسط الجمارك والأرشيف. اكشف من أخفى الدفتر الحقيقي وزوّر الأرقام.",
            ["brief_case_04"] = "نجت المدققة كلارا فين من اعتداء داخل البيت الزجاجي، بينما يزعم رئيس الأمن لوسيان فروست أن شريط المراقبة متصل وأن إلياس فين لم يغادر القصر. حطّم هذه الذريعة.",
            ["brief_case_05"] = "كل القضايا الأربع تتقاطع تحت سقف قصر بلاكوود: الشقة والمحطة والرصيف التاسع والبيت الزجاجي. أحضر البرهان الحاسم الذي يُسقط الرأس المدبر لشبكة ٤٤.",

            // Case Resolutions
            ["res_case_01"] = "استخدم مدير المبنى أدريان فيل مفتاحاً مكرراً غير مسجل، وقتل فيكتور لإسكاته عن الحساب ٤٤، ثم كسر زجاج النافذة من الداخل لإيهام الشرطة بوجود سطو.",
            ["res_case_02"] = "استدرج مدير المحطة برام هولت نورا إلى نفق الخدمة الشرقي وزوّر سجل المغادرة لإخفاء رحلة شحن سرية نقلت دفاتر المدينة نحو الرصيف التاسع.",
            ["res_case_03"] = "مرّرت أمينة الأرشيف مينا شو الصندوق ٤٤ عبر الرصيف التاسع، وسرقت السجل الأحمر لإخفاء التزوير، وتثبت نسختها الكربونية المزدوجة تحويل الأموال لمؤسسة فين.",
            ["res_case_04"] = "قصّ رئيس الأمن لوسيان فروست شريط المراقبة ولحمه بمذيب غرفة التحميض، وأعاد الساعة ١٥ دقيقة ليخفي خروج إلياس فين لتمويل غطاء المصحة.",
            ["res_case_05"] = "قاد إلياس فين شبكة تستر ونهب امتدت عشرين عاماً تحت الحساب ٤٤. تطابق طبعة خاتمه ذي الحجر الأسود جميع الأختام المزيفة في القضايا السابقة. وهكذا تُغلق ملفات بلاكوود.",

            // Next Case Hooks
            ["hook_case_01"] = "اختفت شاهدة من المحطة تُدعى نورا كوين بعدما سألت عن الرقم ٤٤.",
            ["hook_case_02"] = "تكشف برقية ١٢:١٧ أن الشحنة المهرّبة اتجهت إلى الرصيف التاسع وسجل الميناء.",
            ["hook_case_03"] = "السجل الأحمر يفضح تمويل مؤسسة فين، والمدققة كلارا تتجه الآن إلى البيت الزجاجي.",
            ["hook_case_04"] = "الدقائق الخمس عشرة المحذوفة تكشف طريق إلياس فين المباشر نحو قاعة بلاكوود.",
            ["hook_case_05"] = "تم كشف الحقيقة كاملة... وانتهت سلسلة الجرائم في بلاكوود.",

            // CASE 1 CLUES (5)
            ["clue_case_01_knife"] = "سكين ملوث",
            ["desc_case_01_knife"] = "سكين فتح رسائل حاد ملطخ بدماء جافة ملقى قرب الأريكة بعيداً عن الجثة.",
            ["note_case_01_knife"] = "المقبض ممسوح بقفاز جلدي، ما ينفي شبهة الانتحار تماماً.",
            ["clue_case_01_print"] = "بصمة عند الشرفة",
            ["desc_case_01_print"] = "أثر حذاء مبتل داخل عتبة باب الشرفة المغلق يتجه إلى داخل الغرفة.",
            ["note_case_01_print"] = "بدأ المطر عند العاشرة والنصف، ما يثبت حركة القاتل أثناء العاصفة.",
            ["clue_case_01_letter"] = "رسالة تهديد ممزقة",
            ["desc_case_01_letter"] = "ورقة محترقة جزئياً في المدفأة: «سأسلم إيصال الرقم ٤٤ للشرطة الليلة».",
            ["note_case_01_letter"] = "كُتبت بخط فيكتور قبل الحادث بدقائق؛ كان ينوي فضح الحساب ٤٤.",
            ["clue_case_01_glass"] = "زجاج نافذة مكسور",
            ["desc_case_01_glass"] = "شظايا الزجاج متناثرة خارج الشرفة وليس على السجادة الداخلية.",
            ["note_case_01_glass"] = "كُسرت النافذة عمداً من الداخل لتبدو الجريمة وكأنها سطو خارجي.",
            ["clue_case_01_key_slip"] = "إيصال مفتاح مكرر",
            ["desc_case_01_key_slip"] = "نسخة كربونية من صانع أقفال لاستئجار مفتاح باسم «أ. فيل» وعليها ختم شمعي ٤٤.",
            ["note_case_01_key_slip"] = "يثبت امتلاك مدير المبنى نسخة سرية لم يبلغ بها الشرطة.",

            // CASE 2 CLUES (6)
            ["clue_case_02_ticket"] = "تذكرة رصيف ممزقة",
            ["desc_case_02_ticket"] = "تذكرة نورا مثقوبة عند رصيف الإشارات المغلق بعد آخر قطار ركاب.",
            ["note_case_02_ticket"] = "تؤكد أنها لم تغادر المحطة في قطار الحادية عشرة.",
            ["clue_case_02_lantern"] = "مصباح الإشارات",
            ["desc_case_02_lantern"] = "مصباح كيروسين زيته ما زال دافئاً قرب مدخل نفق الخدمة الشرقي.",
            ["note_case_02_lantern"] = "حُمل من مكتب مدير المحطة نحو المسار الشرقي المظلم.",
            ["clue_case_02_telegraph"] = "شريط تلغراف مقطوع",
            ["desc_case_02_telegraph"] = "برقية أُرسلت عند ١٢:١٧ إلى الرصيف ٩: «مرروا الصندوق ٤٤ وأسكتوا الموظفة».",
            ["note_case_02_telegraph"] = "يربط اختفاء نورا مباشرة بشحنة الميناء السرية.",
            ["clue_case_02_tunnel_key"] = "مفتاح نفق الخدمة",
            ["desc_case_02_tunnel_key"] = "مفتاح نحاسي سقط قرب بوابة النفق وعليه بقع طلاء أحمر من مكتب المدير.",
            ["note_case_02_tunnel_key"] = "طلاء العلامات الأحمر لا يُستخدم إلا في لوحة مفاتيح برام هولت.",
            ["clue_case_02_station_log"] = "سجل مغادرة مشطوب",
            ["desc_case_02_station_log"] = "دفتر البوابة يظهر شطب سطر الشحن عند ١٢:١٥ وتعديل التوقيت بالحبر نفسه.",
            ["note_case_02_station_log"] = "محاولة متعمدة لمحو تحرك القطار السري نحو الرصيف التاسع.",
            ["clue_case_02_dispatch_copy"] = "نسخة كربونية للإرسال",
            ["desc_case_02_dispatch_copy"] = "توثق رحلة شحن ثانية مُحيت من السجل الرسمي وتنتهي بتوقيع «ب. هولت».",
            ["note_case_02_dispatch_copy"] = "برهان قاطع على أن مدير المحطة أدار الشحنة السرية بنفسه.",

            // CASE 3 CLUES (6) — السجل الأحمر عند الرصيف التاسع
            ["clue_case_03_hook"] = "خطاف شحن ملطخ",
            ["desc_case_03_hook"] = "خطاف تحميل حديدي قرب الرصيف عليه بقايا شمع أحمر وألياف معطف الميناء.",
            ["note_case_03_hook"] = "استُخدم لفتح الصندوق ٤٤ فور وصوله قبل تفتيش الجمارك.",
            ["clue_case_03_manifest"] = "بيان شحن الرصيف التاسع",
            ["desc_case_03_manifest"] = "يسجل وصول صناديق «دفاتر فارغة» عند ١٢:٤٥ رغم ثقل وزنها غير المعتاد.",
            ["note_case_03_manifest"] = "يصل قطار المحطة السري بأرشيف الميناء والرصيف التاسع.",
            ["clue_case_03_mud_boot"] = "طبعة حذاء بطباشير الأرشيف",
            ["desc_case_03_mud_boot"] = "أثر حذاء ممزوج بوحل الرصيف وغبار طباشير أبيض يؤدي لباب السجلات.",
            ["note_case_03_mud_boot"] = "طباشير الأرشيف الأبيض لا يُستخدم إلا على مكتب أمينة السجلات.",
            ["clue_case_03_seal"] = "ختم الرصيف المكسور",
            ["desc_case_03_seal"] = "ختم شمعي محطم برقم ٤٤ عليه غبار نحاس السفن وبصمة ممسوحة.",
            ["note_case_03_seal"] = "فُك الختم داخل الأرشيف قبل وصول المدققة كلارا بدقائق.",
            ["clue_case_03_red_ink"] = "زجاجة حبر أحمر مخفية",
            ["desc_case_03_red_ink"] = "محبرة قرمزية مخبأة في درج مينا تطابق لون الأرقام المزورة في الدفتر.",
            ["note_case_03_red_ink"] = "تكذب ادعاء مينا بأنها لا تكتب إلا بالحبر الأزرق.",
            ["clue_case_03_twin_entry"] = "ورقة القيود المزدوجة",
            ["desc_case_03_twin_entry"] = "صفحة كربونية مخفية تطابق السجل الأحمر وتظهر أحرف «م. ش» بجانب دفعة ٤٤.",
            ["note_case_03_twin_entry"] = "دليل حاسم على تزوير مينا شو لمدفوعات مؤسسة فين.",

            // CASE 4 CLUES (6) — ذريعة البيت الزجاجي
            ["clue_case_04_pruner"] = "مقص تقليم الحديقة",
            ["desc_case_04_pruner"] = "نصل عليه تربة رطبة وغبار زجاجي حديث مطابق لباب الخدمة المكسور.",
            ["note_case_04_pruner"] = "استخدم لكسر لوح الزجاج من ممر الحديقة الخارجي.",
            ["clue_case_04_keycard"] = "بطاقة دخول باب الخدمة",
            ["desc_case_04_keycard"] = "سجل الباب فتحاً عند ١٢:١٧ رغم تأكيد الأمن بقاءه مغلقاً طوال الليل.",
            ["note_case_04_keycard"] = "يناقض تقرير لوسيان فروست حول إغلاق المداخل.",
            ["clue_case_04_soil_glass"] = "شظايا زجاج بتراب الحديقة",
            ["desc_case_04_soil_glass"] = "تناثرت الشظايا الممزوجة بالوحل داخل الممر لا في الحديقة.",
            ["note_case_04_soil_glass"] = "يثبت كسر الباب من الخارج أو لتمويه طريق التسلل.",
            ["clue_case_04_guard_watch"] = "ساعة مراقبة متوقفة",
            ["desc_case_04_guard_watch"] = "ساعة مكتب الحراسة أُعيدت عقاربها ١٥ دقيقة للخلف يدوياً.",
            ["note_case_04_guard_watch"] = "تغطية زمنية مفتعلة للفترة المحذوفة من شريط الكاميرات.",
            ["clue_case_04_solvent"] = "زجاجة مذيب أفلام",
            ["desc_case_04_solvent"] = "مادة لحام الأشرطة من غرفة التحميض وعليها أثر قفاز لوسيان.",
            ["note_case_04_solvent"] = "المادة الكيميائية مطابقة لوصلة الشريط المقطوع.",
            ["clue_case_04_film_splice"] = "وصلة شريط المراقبة",
            ["desc_case_04_film_splice"] = "شريط كاميرا مقطوع ومُلصق بالمذيب ليخفي خروج فين لمدة ١٥ دقيقة.",
            ["note_case_04_film_splice"] = "البرهان القاطع على تزوير لوسيان فروست لذريعة الغياب.",

            // CASE 5 CLUES (7) — الدليل الأخير
            ["clue_case_05_archive_map"] = "خريطة الأرشيف المحددة",
            ["desc_case_05_archive_map"] = "تربط مسارات منزل مارلو والمحطة والرصيف التاسع والبيت الزجاجي بهذه القاعة.",
            ["note_case_05_archive_map"] = "تثبت أن قصر بلاكوود هو مركز إدارة الشبكة كلها.",
            ["clue_case_05_voice_reel"] = "شريط تسجيل الاعتراف",
            ["desc_case_05_voice_reel"] = "التسجيل الصوتي الذي يأمر فيه فين بإسكات الشهود وتزوير الدفاتر.",
            ["note_case_05_voice_reel"] = "صوت إلياس فين نفسه يوثق إدارته المباشرة للتستر.",
            ["clue_case_05_trust_deed"] = "عقد تأسيس صندوق فين",
            ["desc_case_05_trust_deed"] = "الوثيقة الأصلية التي تثبت تحويل أموال الحساب ٤٤ لحساب فين الشخصي.",
            ["note_case_05_trust_deed"] = "الدافع المالي الرئيسي وراء جرائم عشرين عاماً.",
            ["clue_case_05_bribe_list"] = "قائمة الرشاوى المرقمة",
            ["desc_case_05_bribe_list"] = "دفتر جيب يضم أدريان وبرام ومينا ولوسيان بتمويل منتظم من ٤٤.",
            ["note_case_05_bribe_list"] = "يجمع كل جناة القضايا الأربع السابقة في كشف رواتب واحد.",
            ["clue_case_05_victor_letter"] = "رسالة فيكتور هيل الأخيرة",
            ["desc_case_05_victor_letter"] = "وصية غير مرسلة: «إن قُتلت فالخاتم الأسود يخص إلياس فين».",
            ["note_case_05_victor_letter"] = "تُغلق الدائرة بربط القضية الأولى مباشرة برأس المؤامرة.",
            ["clue_case_05_clinic_file"] = "وثيقة تمويل التستر السرية",
            ["desc_case_05_clinic_file"] = "أمر صرف مهدئات وأسماء بديلة لإسكات الشهود القدامى بتوقيع فين.",
            ["note_case_05_clinic_file"] = "يكشف كيف دفن فين الشهود منذ عشرين عاماً.",
            ["clue_case_05_master_impression"] = "طبعة الختم الأصلي",
            ["desc_case_05_master_impression"] = "طبعة الخاتم ذي الحجر الأسود المطابقة لعلامة ٤٤ على كل الأدلة السابقة.",
            ["note_case_05_master_impression"] = "الدليل الأخير القاطع الذي يدين إلياس فين.",

            // SUSPECT NAMES & ROLES
            ["mara"] = "مارا هيل", ["role_mara"] = "ابنة فيكتور",
            ["ellis"] = "إيليس ريد", ["role_ellis"] = "جار الطابق العلوي",
            ["adrian"] = "أدريان فيل", ["role_adrian"] = "مدير المبنى",
            ["bram"] = "برام هولت", ["role_bram"] = "مدير المحطة",
            ["june"] = "جون بيل", ["role_june"] = "حمّالة الرصيف",
            ["theo"] = "ثيو مارش", ["role_theo"] = "صحفي ليلي",
            ["mina"] = "مينا شو", ["role_mina"] = "أمينة أرشيف الميناء",
            ["owen"] = "أوين بايك", ["role_owen"] = "مشرف مستودع الرصيف",
            ["vance"] = "القبطان فانس", ["role_vance"] = "قبطان سفينة الشحن",
            ["clara"] = "كلارا فين", ["role_clara"] = "مدققة المدينة",
            ["lucian"] = "لوسيان فروست", ["role_lucian"] = "رئيس أمن القصر",
            ["ada"] = "آدا رين", ["role_ada"] = "كبيرة البستانيين",
            ["elias"] = "إلياس فين", ["role_elias"] = "مدير مؤسسة فين المدنية",
            ["arthur"] = "آرثر بيل", ["role_arthur"] = "حارس البوابة",
            ["hayes"] = "المفتش هايز", ["role_hayes"] = "رئيس الشرطة السابق",

            // SUSPECT BIOS (Case-scoped)
            ["bio_case_01_mara"] = "غادرت قبل العاشرة بعد خلاف حول بيع الشقة، وتؤكد أن والدها كان يجهز أوراقاً خطيرة.",
            ["bio_case_01_ellis"] = "جار في الطابق العلوي سمع ارتطاماً قوياً ثم تحطم الزجاج بعد بدء المطر.",
            ["bio_case_01_adrian"] = "مدير المبنى يؤكد أنه أغلق المدخل عند العاشرة ولم يملك أي مفتاح احتياطي.",
            ["bio_case_02_bram"] = "مدير المحطة يصر على أن المحطة أُغلقت في الحادية عشرة ولم تتحرك أي رحلة شحن.",
            ["bio_case_02_june"] = "حمّالة الرصيف رأت نورا متجهة بخوف نحو النفق الشرقي وخلفها برام بمصباح.",
            ["bio_case_02_theo"] = "صحفي ليلي انتظر نورا عند منتصف الليل وسمع جهاز التلغراف ينقر عند ١٢:١٧.",
            ["bio_case_03_mina"] = "أمينة السجلات تزعم أن الدفتر الأحمر كان ناقصاً قبل وصولها وأنها تكتب بالأزرق فقط.",
            ["bio_case_03_owen"] = "مشرف مستودع الرصيف الذي نقل الصندوق ٤٤ من السفينة بناءً على طلب مينا.",
            ["bio_case_03_vance"] = "قبطان سفينة الشحن التي أنزلت الصناديق المختومة في الرصيف التاسع وسط الضباب.",
            ["bio_case_03_clara"] = "مدققة مالية كشفت تحويلات الحساب ٤٤ وهددها إلياس فين للتوقف.",
            ["bio_case_04_lucian"] = "رئيس الأمن يقسم أن تسجيل الكاميرات متصل وأن أبواب الحديقة لم تُفتح.",
            ["bio_case_04_ada"] = "كبيرة البستانيين كنست الزجاج داخل الممر ولاحظت اختفاء مقص التقليم.",
            ["bio_case_04_elias"] = "مدير المؤسسة يتذرع بوجوده في البيت الزجاجي طوال الليل أمام الضيوف.",
            ["bio_case_04_arthur"] = "حارس البوابة لاحظ تأخر ساعة مكتب الأمن خمس عشرة دقيقة عن ساعته.",
            ["bio_case_05_elias"] = "مدير مؤسسة فين يزعم أن الأدلة مجرد مصادفات وأن معاونيه تصرفوا بمفردهم.",
            ["bio_case_05_clara"] = "المدققة الناجية التي تتبعت الحساب ٤٤ منذ البداية وتكشف تاريخ المؤامرة.",
            ["bio_case_05_mara"] = "ابنة الضحية الأولى أحضرت وصية والدها الأخيرة التي تربط الخاتم بفين.",
            ["bio_case_05_hayes"] = "رئيس الشرطة المتقاعد يكشف كيف ضغط فين على القيادة لإغلاق ملفات الحساب ٤٤.",

            // CASE-SPECIFIC QUESTIONS
            ["q_case_01_mara_0"] = "متى غادرتِ شقة والدكِ؟", ["q_case_01_mara_1"] = "ماذا كان يقول عن أوراقه؟", ["q_case_01_mara_2"] = "من كان يملك مفاتيح احتياطية؟",
            ["q_case_01_ellis_0"] = "ماذا سمعت قرابة العاشرة والنصف؟", ["q_case_01_ellis_1"] = "هل استخدم أحد سلم الحريق؟", ["q_case_01_ellis_2"] = "أين كان أدريان وقتها؟",
            ["q_case_01_adrian_0"] = "أين كنت بعد الساعة العاشرة؟", ["q_case_01_adrian_1"] = "كيف دخل القاتل شقة مغلقة؟", ["q_case_01_adrian_2"] = "هل نسخت مفاتيح السكان من قبل؟",

            ["q_case_02_bram_0"] = "متى أنهت نورا نوبتها؟", ["q_case_02_bram_1"] = "هل انطلق أي قطار شحن؟", ["q_case_02_bram_2"] = "من يدخل نفق الخدمة الشرقي؟",
            ["q_case_02_june_0"] = "هل رأيتِ نورا بعد الحادية عشرة؟", ["q_case_02_june_1"] = "من لحق بها على الرصيف؟", ["q_case_02_june_2"] = "أين وجدتِ تذكرتها الممزقة؟",
            ["q_case_02_theo_0"] = "لماذا كنت في المحطة ليلاً؟", ["q_case_02_theo_1"] = "ماذا سمعت عند ١٢:١٧؟", ["q_case_02_theo_2"] = "إلى أين اتجه القطار السري؟",

            ["q_case_03_mina_0"] = "متى وصلتِ إلى أرشيف الرصيف؟", ["q_case_03_mina_1"] = "هل تحتفظين بنسخ كربونية؟", ["q_case_03_mina_2"] = "أي لون حبر تستخدمين؟",
            ["q_case_03_owen_0"] = "ماذا كان داخل صندوق السفينة؟", ["q_case_03_owen_1"] = "من أمرك بإخفاء الصندوق ٤٤؟", ["q_case_03_owen_2"] = "لمن يعود الطباشير الأبيض؟",
            ["q_case_03_vance_0"] = "لماذا رسوت في الرصيف التاسع ليلاً؟", ["q_case_03_vance_1"] = "من استلم الصندوق المختوم؟", ["q_case_03_vance_2"] = "ما رقم الحساب على الشحنة؟",
            ["q_case_03_clara_0"] = "ما التجاوزات التي اكتشفتِها؟", ["q_case_03_clara_1"] = "من فتح الصندوق في الأرشيف؟", ["q_case_03_clara_2"] = "ما أهمية الحساب ٤٤؟",

            ["q_case_04_lucian_0"] = "هل شريط الكاميرات متصل تماماً؟", ["q_case_04_lucian_1"] = "من يملك بطاقة باب الحديقة؟", ["q_case_04_lucian_2"] = "ما استخدام المذيب في التحميض؟",
            ["q_case_04_ada_0"] = "أين سقط زجاج الباب المكسور؟", ["q_case_04_ada_1"] = "هل استعار أحد مقص التقليم؟", ["q_case_04_ada_2"] = "هل تم العبث بقارئ البطاقات؟",
            ["q_case_04_elias_0"] = "لماذا حضرت كلارا إلى القصر؟", ["q_case_04_elias_1"] = "هل غادرت البيت الزجاجي ليلاً؟", ["q_case_04_elias_2"] = "هل تملك خاتماً بحجر أسود؟",
            ["q_case_04_arthur_0"] = "هل تأخرت ساعة غرفة الحراسة؟", ["q_case_04_arthur_1"] = "هل دخل أحد غرفة التحميض؟", ["q_case_04_arthur_2"] = "هل تحرك أحد قرب البوابة الخلفية؟",

            ["q_case_05_elias_0"] = "لماذا تقود كل الملفات إليك؟", ["q_case_05_elias_1"] = "هل أمرت بإسكات الشهود؟", ["q_case_05_elias_2"] = "لمن يعود الختم برقم ٤٤؟",
            ["q_case_05_clara_0"] = "متى بدأ التلاعب بالحساب ٤٤؟", ["q_case_05_clara_1"] = "كيف أخفى فين التحويلات؟", ["q_case_05_clara_2"] = "ما الدليل على أوامره المباشرة؟",
            ["q_case_05_mara_0"] = "لماذا احتفظ والدكِ بالإيصال؟", ["q_case_05_mara_1"] = "هل ذكر اسم إلياس فين لكِ؟", ["q_case_05_mara_2"] = "ما الرابط بين القضية الأولى والليلة؟",
            ["q_case_05_hayes_0"] = "لماذا دُفنت تحقيقات الحساب ٤٤ سابقاً؟", ["q_case_05_hayes_1"] = "من ضغط على قيادة الشرطة؟", ["q_case_05_hayes_2"] = "كيف نحسم الإدانة أمام المحكمة؟",

            // ANSWERS
            ["ans_case_01_mara_0"] = "غادرت قبل العاشرة بينما كان أبي يفرز بعض الإيصالات القديمة.",
            ["ans_case_01_mara_1"] = "ظل يكرر أن فضح الحساب ٤٤ سيهز أكبر رؤوس المدينة.",
            ["ans_case_01_mara_2"] = "أدريان فيل يحتفظ بكل المفاتيح الاحتياطية في خزنة الطابق السفلي.",
            ["ans_case_01_ellis_0"] = "سمعت ارتطاماً مكتوماً عند العاشرة والربع، وبعدها بعشر دقائق تحطم الزجاج.",
            ["ans_case_01_ellis_1"] = "لا، سلم الحريق الصدئ يصدر صريراً عالياً يوقظ الشارع كله.",
            ["ans_case_01_ellis_2"] = "كان أدريان واقفاً في البهو بالأسفل يتظاهر بمحاولة فتح الباب.",
            ["ans_case_01_adrian_0"] = "أقفلت البوابة في العاشرة ونزلت مباشرة إلى غرفة الغلايات.",
            ["ans_case_01_adrian_1"] = "لا بد أن لصاً تسلق إلى الشرفة وكسر الزجاج من الخارج.",
            ["ans_case_01_adrian_2"] = "أبداً! لا بد أن صانع الأقفال أخطأ في كتابة اسمي في دفتره.",

            ["ans_case_02_bram_0"] = "سجلت نورا خروجها في الحادية عشرة من البوابة الغربية وعادت لمنزلها.",
            ["ans_case_02_bram_1"] = "مستحيل، ساحة الشحن توقفت تماماً منذ التاسعة مساءً.",
            ["ans_case_02_bram_2"] = "بوابة النفق الشرقي صدئة ومغلقة منذ شهور طويلة.",
            ["ans_case_02_june_0"] = "نعم، سألتني بخوف إلى أين يؤدي النفق الشرقي قبل اختفائها.",
            ["ans_case_02_june_1"] = "حمل برام مصباحاً مشتعلاً وتبعها مسرعاً خلف غرفة الإشارات.",
            ["ans_case_02_june_2"] = "التقطت تذكرتها الممزقة جوار بوابة الإشارات خشية أن تضيع.",
            ["ans_case_02_theo_0"] = "وعدتني نورا بوثائق تفضح تهريب أموال المدينة عبر السكة الحديد.",
            ["ans_case_02_theo_1"] = "سمعت جهاز التلغراف في المكتب يرسل برقية مستعجلة عند ١٢:١٧.",
            ["ans_case_02_theo_2"] = "انطلقت عربة شحن مظلمة نحو الرصيف التاسع تحمل صناديق مختومة برقم ٤٤.",

            ["ans_case_03_mina_0"] = "كانت عدة صفحات منزوعة من السجل الأحمر قبل أن أفتح غرفة الميناء.",
            ["ans_case_03_mina_1"] = "لا أحتفظ مطلقاً بأي نسخ كربونية خاصة لسجلات المدينة.",
            ["ans_case_03_mina_2"] = "أكتب دائماً بحبر أزرق فقط، ولم أستخدم الحبر الأحمر يوماً.",
            ["ans_case_03_owen_0"] = "زعم البيان أنها دفاتر فارغة، لكن الصندوق كان ثقيلاً كالحديد.",
            ["ans_case_03_owen_1"] = "طلبت مينا إخفاء صندوق ٤٤ خلف مكتبها قبل وصول المدققين.",
            ["ans_case_03_owen_2"] = "هذا الطباشير الأبيض يُستعمل في مكتب أرشيف مينا لا على السفينة.",
            ["ans_case_03_vance_0"] = "دفعوا لي أضعاف الأجر لتفريغ صندوق خشبي مختوم ليلاً وسط الضباب.",
            ["ans_case_03_vance_1"] = "أشارت أمينة الأرشيف بمنديل أبيض ونقلت الصندوق بخطاف شحن إلى المخزن.",
            ["ans_case_03_vance_2"] = "كان الصندوق مختوماً برقم ٤٤ بالضبط وبشمع أسود سميك.",
            ["ans_case_03_clara_0"] = "ملايين من اعتمادات المدينة حُوّلت سراً إلى مؤسسة فين المدنية.",
            ["ans_case_03_clara_1"] = "حملت مينا ختم الأرشيف المكسور وفكت الصندوق لحظة وصول السفينة.",
            ["ans_case_03_clara_2"] = "الحساب ٤٤ هو القناة الرئيسية التي تربط فين بكل الرشاوى.",

            ["ans_case_04_lucian_0"] = "راجعت كل دقيقة من التسجيل بنفسي ولا توجد أي فجوة زمنية.",
            ["ans_case_04_lucian_1"] = "لا يملك بطاقة تجاوز باب الحديقة سوى السيد فين وأنا.",
            ["ans_case_04_lucian_2"] = "مجرد محاليل تحميض صور عادية لا علاقة لها بقطع الأشرطة.",
            ["ans_case_04_ada_0"] = "كنست الزجاج من داخل الممر؛ كُسر الباب من جهة الحديقة.",
            ["ans_case_04_ada_1"] = "أخذ لوسيان مقصي وطلب ألا أسجل كسر اللوح في دفتر الصيانة.",
            ["ans_case_04_ada_2"] = "أعاد لوسيان ضبط قارئ البطاقة فور اشتداد العاصفة.",
            ["ans_case_04_elias_0"] = "جاءت كلارا تردد اتهامات واهية عن تدقيق الصندوق ثم غادرت سالمة.",
            ["ans_case_04_elias_1"] = "شريط رئيس الأمن يثبت أنني لم أخطُ خطوة خارج البيت الزجاجي.",
            ["ans_case_04_elias_2"] = "لم أقتنِ في حياتي خاتماً يحمل حجراً أسود.",
            ["ans_case_04_arthur_0"] = "رجعت ساعة مكتب الحراسة خمس عشرة دقيقة يدوياً مقارنة بساعتي.",
            ["ans_case_04_arthur_1"] = "حبس لوسيان نفسه في غرفة التحميض المظلمة نصف ساعة.",
            ["ans_case_04_arthur_2"] = "رأيت سيارة سوداء تغادر البوابة الخلفية نحو قصر بلاكوود عند ١٢:٢٠.",

            ["ans_case_05_elias_0"] = "أسست المؤسسة لإعمار بلاكوود، لا أتحمل أخطاء موظفين متهورين.",
            ["ans_case_05_elias_1"] = "أدريان وبرام ومينا ولوسيان تصرفوا وحدهم تماماً.",
            ["ans_case_05_elias_2"] = "أي شخص يستطيع نقش رقم على الشمع؛ هذا لا يدين أحداً في القضاء.",
            ["ans_case_05_clara_0"] = "بدأ التلاعب قبل عشرين عاماً بالضبط، ومُوّلت به كل صفقات التستر.",
            ["ans_case_05_clara_1"] = "حملت كل التحويلات السرية طبعة الشمع الأسود نفسها تحت الحساب ٤٤.",
            ["ans_case_05_clara_2"] = "التسجيل الصوتي ودفتر الرشاوى يثبتان دفعه لكل فرد في الشبكة.",
            ["ans_case_05_mara_0"] = "شكّ أبي في تزوير الصندوق وخبأ إيصال المفتاح ليسلمه للشرطة.",
            ["ans_case_05_mara_1"] = "حذرني من صاحب الخاتم ذي الحجر الأسود الذي يشتري كل السجلات.",
            ["ans_case_05_mara_2"] = "وصيته الأخيرة تسمي إلياس فين صراحةً بوصفه الرجل خلف الرقم ٤٤.",
            ["ans_case_05_hayes_0"] = "كلما اقتربنا من الحساب ٤٤ اختفى شاهد أو احترق ملف رسمي.",
            ["ans_case_05_hayes_1"] = "موّل إلياس فين مسؤولي البلدية وضغط على القيادة لإغلاق التحقيقات.",
            ["ans_case_05_hayes_2"] = "طابق طبعة خاتمه الأسود مع أختام القضايا السابقة ولن ينجو من العدالة.",

            // EVIDENCE CONFRONTATIONS
            ["confront_case_01_mara"] = "نعم، توسلت لأبي أن يحرق رسالة التهديد ويهرب من بلاكوود، لم أؤذه أبداً!",
            ["confront_case_01_ellis"] = "إن سقط الزجاج للخارج، فالقاتل كسره من داخل الشقة بعد الارتطام ليخدعنا!",
            ["confront_case_01_adrian"] = "هذا الإيصال... كان يجب أن يحترق! هددني فيكتور بتسليمه ولم تترك لي أوامر ٤٤ خياراً!",

            ["confront_case_02_bram"] = "كيف عثرت على النسخة الكربونية؟! تلك الشحنة تخص أناساً لا يتركون شهوداً أحياء!",
            ["confront_case_02_june"] = "انظر إلى الطلاء الأحمر على هذا المفتاح—سقط مباشرة من جيب معطف برام هولت!",
            ["confront_case_02_theo"] = "١٢:١٧ إلى الرصيف التاسع! هذا يطابق تماماً الدقيقة التي نقر فيها التلغراف!",

            ["confront_case_03_mina"] = "نسخت الأرقام فقط لأحمي نفسي إن انقلب فين علينا! تلك الورقة الكربونية كانت ستبقى في الخزنة!",
            ["confront_case_03_owen"] = "هذا الختم المكسور سقط من الصندوق نفسه الذي أمرتني مينا بإخفائه خلف مكتبها!",
            ["confront_case_03_vance"] = "فتحوا الصندوق بهذا الخطاف الحديدي بمجرد وصولنا إلى الرصيف التاسع!",
            ["confront_case_03_clara"] = "الحبر القرمزي! الأرقام المزورة في ملف مؤسسة فين كُتبت بهذا اللون بعينه!",

            ["confront_case_04_lucian"] = "كان يجب أن يصمد اللحام! أمرني فين بتغطية الدقائق الخمس عشرة التي غادر فيها القصر!",
            ["confront_case_04_ada"] = "هذا مقصي! أعاده لوسيان إليّ وعليه تراب رطب وغبار الزجاج!",
            ["confront_case_04_elias"] = "فتح بالبطاقة عند ١٢:١٧؟ لعل فروست خرج لتفقد السور—اسأله هو لا تسألني!",
            ["confront_case_04_arthur"] = "نعم! توقف الترس يثبت أن لوسيان أعاد ساعة الحراسة للخلف لتطابق شريطه المقطوع!",

            ["confront_case_05_elias"] = "الختم... طابقت كسر الحجر الأسود! حسناً يا محقق—لم يتحرك أحدهم دون أمري، والحساب ٤٤ بنى هذه المدينة!",
            ["confront_case_05_clara"] = "عقد التأسيس الأصلي! الحساب ٤٤ يصب مباشرة في خزنة إلياس فين الشخصية!",
            ["confront_case_05_mara"] = "ترك أبي هذه الرسالة وهو واثق أنك ستصل إلى كل خيط—لأجله ولأجل كل ضحية!",
            ["confront_case_05_hayes"] = "كل اسم من الشقة إلى البيت الزجاجي—هذا الدفتر ينهي إمبراطورية فين إلى الأبد!",

            // UI STRINGS
            ["menu_title"] = "المحقق: الدليل الأخير",
            ["splash"] = "ملف قضية من بلاكوود",
            ["loading_text"] = "جاري التحميل...",
            ["press_to_start"] = "اضغط أي مفتاح أو انقر للمتابعة",
            ["new"] = "ابدأ اللعب",
            ["continue"] = "متابعة",
            ["settings"] = "الإعدادات",
            ["how"] = "طريقة اللعب",
            ["quit"] = "خروج",
            ["back"] = "رجوع",
            ["volume"] = "مستوى الصوت",
            ["fullscreen"] = "ملء الشاشة",
            ["case_files"] = "اختيار القضية — القضايا",
            ["select_case"] = "اختر قضية لبدء التحقيق",
            ["locked"] = "مغلقة",
            ["easy"] = "سهلة",
            ["medium"] = "متوسطة",
            ["hard"] = "صعبة",
            ["final"] = "نهائية",
            ["case_intro"] = "مقدمة القضية",
            ["inspect"] = "فحص",
            ["talk_suspect"] = "استجواب المشتبه به",
            ["inventory"] = "الأدلة (المخزون)",
            ["board"] = "لوحة التحقيق",
            ["accuse_screen"] = "تحديد الجاني",
            ["who_is_culprit"] = "من هو الجاني؟",
            ["confirm_choice"] = "تأكيد الاختيار",
            ["pause"] = "إيقاف مؤقت",
            ["move"] = "الحركة يمين / يسار",
            ["interact"] = "التفاعل / فحص",
            ["all_clues"] = "ابحث وافحص جميع الأدلة في المشهد",
            ["all_people"] = "استجوب جميع المشتبه بهم",
            ["deduce"] = "افتح لوحة التحقيق لربط الأدلة وتحديد الجاني",
            ["interrogation"] = "استجواب المشتبه بهم",
            ["confront_btn"] = "مواجهة بالدليل",
            ["confronted_done"] = "تمت المواجهة بالدليل",
            ["proof"] = "الدليل القاطع",
            ["culprit"] = "المشتبه به",
            ["submit"] = "تأكيد الاختيار",
            ["begin"] = "ابدأ التحقيق",
            ["close_interview"] = "إنهاء الاستجواب",
            ["save_interview"] = "حفظ الشهادة",
            ["return_scene"] = "العودة للتحقيق",
            ["resume"] = "استئناف",
            ["restart"] = "إعادة المرحلة",
            ["main_menu"] = "القائمة الرئيسية",
            ["solved"] = "تم حل القضية",
            ["case_closed"] = "تم حل القضية",
            ["next_case_label"] = "القضية التالية",
            ["continue_btn"] = "المتابعة",
            ["ending"] = "النهاية",
            ["story_end_title"] = "نهاية القصة",
            ["story_end_body"] = "تم كشف الحقيقة كاملة...\nوانتهت سلسلة الجرائم في مدينة بلاكوود.\n\nكُشفت شبكة الحساب ٤٤ بالكامل وأُحيل إلياس فين وشركاؤه إلى العدالة. لن ينسى المحقق أليكس مورغان ثمن الحقيقة أو كل شاهد نطق بها.",
            ["credits"] = "المحقق: الدليل الأخير  —  القصة والتصميم والبرمجة",
            ["thanks"] = "شكراً على اللعب",
            ["return_menu"] = "العودة للقائمة الرئيسية",
            ["find_all"] = "اعثر على جميع الأدلة في المشهد أولاً.",
            ["interview_all"] = "استجوب جميع المشتبه بهم أولاً.",
            ["choose_pair"] = "اختر الجاني والدليل القاطع لإثبات الإدانة.",
            ["submit_ready"] = "تحقق من ربط الأدلة ثم انتقل لتحديد الجاني.",
            ["bad_pair"] = "هذا الاختيار لا يفسر كافة الأدلة والتوقيتات. راجع لوحة التحقيق والشهادات.",
            ["clues"] = "الأدلة",
            ["interviews"] = "الاستجوابات",
            ["time_label"] = "الوقت",
            ["grade_label"] = "التقييم",
            ["found_clues_label"] = "الأدلة المكتشفة",
            ["link_help"] = "اختر عنصرين على اللوحة (دليلاً + مشتبهاً أو دليلين) لرسم خيط ربط أحمر وكشف الملاحظات، ثم اضغط «تحديد الجاني»."
        };

        private struct Forms
        {
            public char isolated, final, initial, medial;
            public bool dual;
            public Forms(char i, char f, char n, char m, bool d = true)
            {
                isolated = i; final = f; initial = n; medial = m; dual = d;
            }
        }

        private static readonly Dictionary<char, Forms> FormsByLetter = new Dictionary<char, Forms>
        {
            ['ء'] = new Forms('\uFE80', '\uFE80', '\uFE80', '\uFE80', false),
            ['آ'] = new Forms('\uFE81', '\uFE82', '\uFE81', '\uFE82', false),
            ['أ'] = new Forms('\uFE83', '\uFE84', '\uFE83', '\uFE84', false),
            ['ؤ'] = new Forms('\uFE85', '\uFE86', '\uFE85', '\uFE86', false),
            ['إ'] = new Forms('\uFE87', '\uFE88', '\uFE87', '\uFE88', false),
            ['ئ'] = new Forms('\uFE89', '\uFE8A', '\uFE8B', '\uFE8C'),
            ['ا'] = new Forms('\uFE8D', '\uFE8E', '\uFE8D', '\uFE8E', false),
            ['ب'] = new Forms('\uFE8F', '\uFE90', '\uFE91', '\uFE92'),
            ['ة'] = new Forms('\uFE93', '\uFE94', '\uFE93', '\uFE94', false),
            ['ت'] = new Forms('\uFE95', '\uFE96', '\uFE97', '\uFE98'),
            ['ث'] = new Forms('\uFE99', '\uFE9A', '\uFE9B', '\uFE9C'),
            ['ج'] = new Forms('\uFE9D', '\uFE9E', '\uFE9F', '\uFEA0'),
            ['ح'] = new Forms('\uFEA1', '\uFEA2', '\uFEA3', '\uFEA4'),
            ['خ'] = new Forms('\uFEA5', '\uFEA6', '\uFEA7', '\uFEA8'),
            ['د'] = new Forms('\uFEA9', '\uFEAA', '\uFEA9', '\uFEAA', false),
            ['ذ'] = new Forms('\uFEAB', '\uFEAC', '\uFEAB', '\uFEAC', false),
            ['ر'] = new Forms('\uFEAD', '\uFEAE', '\uFEAD', '\uFEAE', false),
            ['ز'] = new Forms('\uFEAF', '\uFEB0', '\uFEAF', '\uFEB0', false),
            ['س'] = new Forms('\uFEB1', '\uFEB2', '\uFEB3', '\uFEB4'),
            ['ش'] = new Forms('\uFEB5', '\uFEB6', '\uFEB7', '\uFEB8'),
            ['ص'] = new Forms('\uFEB9', '\uFEBA', '\uFEBB', '\uFEBC'),
            ['ض'] = new Forms('\uFEBD', '\uFEBE', '\uFEBF', '\uFEC0'),
            ['ط'] = new Forms('\uFEC1', '\uFEC2', '\uFEC3', '\uFEC4'),
            ['ظ'] = new Forms('\uFEC5', '\uFEC6', '\uFEC7', '\uFEC8'),
            ['ع'] = new Forms('\uFEC9', '\uFECA', '\uFECB', '\uFECC'),
            ['غ'] = new Forms('\uFECD', '\uFECE', '\uFECF', '\uFED0'),
            ['ف'] = new Forms('\uFED1', '\uFED2', '\uFED3', '\uFED4'),
            ['ق'] = new Forms('\uFED5', '\uFED6', '\uFED7', '\uFED8'),
            ['ك'] = new Forms('\uFED9', '\uFEDA', '\uFEDB', '\uFEDC'),
            ['ل'] = new Forms('\uFEDD', '\uFEDE', '\uFEDF', '\uFEE0'),
            ['م'] = new Forms('\uFEE1', '\uFEE2', '\uFEE3', '\uFEE4'),
            ['ن'] = new Forms('\uFEE5', '\uFEE6', '\uFEE7', '\uFEE8'),
            ['ه'] = new Forms('\uFEE9', '\uFEEA', '\uFEEB', '\uFEEC'),
            ['و'] = new Forms('\uFEED', '\uFEEE', '\uFEED', '\uFEEE', false),
            ['ى'] = new Forms('\uFEEF', '\uFEF0', '\uFEEF', '\uFEF0', false),
            ['ي'] = new Forms('\uFEF1', '\uFEF2', '\uFEF3', '\uFEF4'),
            ['پ'] = new Forms('\uFB56', '\uFB57', '\uFB58', '\uFB59'),
            ['چ'] = new Forms('\uFB7A', '\uFB7B', '\uFB7C', '\uFB7D'),
            ['ژ'] = new Forms('\uFB8A', '\uFB8B', '\uFB8A', '\uFB8B', false),
            ['گ'] = new Forms('\uFB92', '\uFB93', '\uFB94', '\uFB95')
        };

        public static string Get(string key) => Text.TryGetValue(key, out string value) ? value : key;
        public static string CaseTitle(CaseDefinition c) => Get(c.id);
        public static string Location(CaseDefinition c) => Get("loc_" + c.id);
        public static string Briefing(CaseDefinition c) => Get("brief_" + c.id);
        public static string Resolution(CaseDefinition c) => Get("res_" + c.id);
        public static string Hook(CaseDefinition c) => Get("hook_" + c.id);
        public static string ClueTitle(EvidenceDefinition e) => Get("clue_" + e.id);
        public static string ClueDescription(EvidenceDefinition e) => Get("desc_" + e.id);
        public static string ClueForensicNote(EvidenceDefinition e) => Get("note_" + e.id);
        public static string SuspectName(SuspectDefinition s) => Get(s.id);
        public static string SuspectRole(SuspectDefinition s) => Get("role_" + s.id);

        public static string SuspectProfile(SuspectDefinition s) => SuspectProfile(GameFlow.SelectedCaseIndex, s);
        public static string SuspectProfile(int caseIndex, SuspectDefinition s)
        {
            string caseKey = "bio_" + CaseCatalog.Get(caseIndex).id + "_" + s.id;
            if (Text.TryGetValue(caseKey, out string scoped)) return scoped;
            return Get("bio_" + s.id);
        }

        public static string SuspectQuestion(int caseIndex, SuspectDefinition s, int index)
        {
            string caseKey = "q_" + CaseCatalog.Get(caseIndex).id + "_" + s.id + "_" + index;
            if (Text.TryGetValue(caseKey, out string scoped)) return scoped;
            return s.questions != null && index >= 0 && index < s.questions.Length ? s.questions[index] : "ماذا تعرف عن الحادث؟";
        }

        public static string SuspectAnswer(SuspectDefinition s, int index) => SuspectAnswer(GameFlow.SelectedCaseIndex, s, index);
        public static string SuspectAnswer(int caseIndex, SuspectDefinition s, int index)
        {
            string caseKey = "ans_" + CaseCatalog.Get(caseIndex).id + "_" + s.id + "_" + index;
            if (Text.TryGetValue(caseKey, out string scoped)) return scoped;
            return Get("ans_" + s.id + "_" + index);
        }

        public static string SuspectConfrontReply(int caseIndex, SuspectDefinition s)
        {
            string key = "confront_" + CaseCatalog.Get(caseIndex).id + "_" + s.id;
            if (Text.TryGetValue(key, out string reply)) return reply;
            return s.confrontReply;
        }

        public static string FixWrappedForWidth(string value, float pixelWidth, int fontSize)
        {
            int maxChars = Mathf.Max(16, Mathf.FloorToInt(pixelWidth / Mathf.Max(7f, fontSize * 0.60f)));
            return FixWrapped(value, maxChars);
        }

        public static string FixWrapped(string value, int maxCharsPerLine)
        {
            if (string.IsNullOrEmpty(value) || maxCharsPerLine <= 0) return Fix(value);
            string[] paragraphs = value.Replace("\r", "").Split('\n');
            var wrapped = new StringBuilder();
            for (int p = 0; p < paragraphs.Length; p++)
            {
                if (p > 0) wrapped.Append('\n');
                string para = paragraphs[p];
                if (para.Length <= maxCharsPerLine)
                {
                    wrapped.Append(FixLine(para));
                    continue;
                }
                string[] words = para.Split(' ');
                var current = new StringBuilder();
                bool firstLineInPara = true;
                for (int w = 0; w < words.Length; w++)
                {
                    string word = words[w];
                    if (current.Length == 0)
                    {
                        current.Append(word);
                    }
                    else if (current.Length + 1 + word.Length <= maxCharsPerLine)
                    {
                        current.Append(' ').Append(word);
                    }
                    else
                    {
                        if (!firstLineInPara) wrapped.Append('\n');
                        wrapped.Append(FixLine(current.ToString()));
                        firstLineInPara = false;
                        current.Length = 0;
                        current.Append(word);
                    }
                }
                if (current.Length > 0)
                {
                    if (!firstLineInPara) wrapped.Append('\n');
                    wrapped.Append(FixLine(current.ToString()));
                }
            }
            return wrapped.ToString();
        }

        public static string Fix(string value)
        {
            if (string.IsNullOrEmpty(value)) return value;
            string[] lines = value.Replace("\r", "").Split('\n');
            var result = new StringBuilder();
            for (int line = 0; line < lines.Length; line++)
            {
                if (line > 0) result.Append('\n');
                result.Append(FixLine(lines[line]));
            }
            return result.ToString();
        }

        private static bool IsCombiningMark(char c) =>
            (c >= '\u064B' && c <= '\u065F') || c == '\u0670';

        private static bool TryGetLamAlif(char alif, bool joinPrev, out char ligature)
        {
            switch (alif)
            {
                case 'ا': ligature = joinPrev ? '\uFEFC' : '\uFEFB'; return true;
                case 'أ': ligature = joinPrev ? '\uFEF8' : '\uFEF7'; return true;
                case 'إ': ligature = joinPrev ? '\uFEFA' : '\uFEF9'; return true;
                case 'آ': ligature = joinPrev ? '\uFEF6' : '\uFEF5'; return true;
                default: ligature = '\0'; return false;
            }
        }

        private static char MirrorBracket(char c)
        {
            switch (c)
            {
                case '(': return ')';
                case ')': return '(';
                case '[': return ']';
                case ']': return '[';
                case '{': return '}';
                case '}': return '{';
                case '«': return '»';
                case '»': return '«';
                default: return c;
            }
        }

        private static string FixLine(string value)
        {
            var tokens = new List<string>();
            var token = new StringBuilder();
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsWhiteSpace(c))
                {
                    if (token.Length > 0) { tokens.Add(token.ToString()); token.Length = 0; }
                    tokens.Add(c.ToString());
                }
                else token.Append(c);
            }
            if (token.Length > 0) tokens.Add(token.ToString());

            bool lineHasArabic = false;
            for (int i = 0; i < value.Length; i++)
                if (FormsByLetter.ContainsKey(value[i])) { lineHasArabic = true; break; }
            if (!lineHasArabic) return value;

            var output = new StringBuilder();
            for (int t = tokens.Count - 1; t >= 0; t--)
            {
                string part = tokens[t];
                if (string.IsNullOrWhiteSpace(part)) { output.Append(part); continue; }

                bool hasArabic = false;
                foreach (char c in part) if (FormsByLetter.ContainsKey(c)) { hasArabic = true; break; }
                if (!hasArabic)
                {
                    output.Append(part);
                    continue;
                }

                // Strip combining diacritic marks cleanly so Tahoma renders solid joined Presentation Forms-B glyphs without floating boxes/gaps.
                var bases = new List<char>();
                for (int i = 0; i < part.Length; i++)
                {
                    char c = part[i];
                    if (IsCombiningMark(c) || c == '\u0640') continue;
                    bases.Add(c);
                }

                var visualClusters = new List<string>();
                for (int i = 0; i < bases.Count; i++)
                {
                    char c = bases[i];
                    if (!FormsByLetter.TryGetValue(c, out Forms f))
                    {
                        visualClusters.Add(MirrorBracket(c).ToString());
                        continue;
                    }

                    bool joinPrev = i > 0 && FormsByLetter.TryGetValue(bases[i - 1], out Forms p) && p.dual;

                    // Handle Lam-Alif ligature cleanly
                    if (c == 'ل' && i + 1 < bases.Count && TryGetLamAlif(bases[i + 1], joinPrev, out char lamAlif))
                    {
                        visualClusters.Add(lamAlif.ToString());
                        i++;
                        continue;
                    }

                    bool joinNext = i + 1 < bases.Count && f.dual && FormsByLetter.ContainsKey(bases[i + 1]);
                    char shaped = joinPrev
                        ? (joinNext ? f.medial : f.final)
                        : (joinNext ? f.initial : f.isolated);
                    visualClusters.Add(shaped.ToString());
                }

                for (int i = visualClusters.Count - 1; i >= 0; i--)
                    output.Append(visualClusters[i]);
            }
            return output.ToString();
        }
    }
}
