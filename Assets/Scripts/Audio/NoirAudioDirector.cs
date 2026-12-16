using UnityEngine;

namespace DetectiveLastClue
{
    [RequireComponent(typeof(AudioSource))]
    public class NoirAudioDirector : MonoBehaviour
    {
        public static NoirAudioDirector Instance { get; private set; }
        private AudioSource ambience;
        private AudioClip rainAmbience;
        private bool ownsRainClip;
        private AudioClip evidenceChime;
        private AudioClip footstepTap;
        private AudioClip pinClick;
        private AudioClip confrontSting;
        private AudioClip solvedChord;
        private AudioClip errorThud;
        private AudioClip typewriterTick;
        private float nextStep;

        public static NoirAudioDirector EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("NoirAudioDirector");
            return go.AddComponent<NoirAudioDirector>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            ambience = GetComponent<AudioSource>();
            ambience.loop = true;
            ambience.playOnAwake = false;

            rainAmbience = Resources.Load<AudioClip>("NoirV2/Audio/NoirInvestigationTheme");
            if (rainAmbience != null)
            {
                ownsRainClip = false;
                ambience.volume = 0.48f;
            }
            else
            {
                ownsRainClip = true;
                ambience.volume = 0.24f;
                rainAmbience = MakeRainAndPad(10f);
            }
            evidenceChime = MakeChime(new[] { 587.33f, 739.99f, 880f }, 0.45f, 0.22f);
            footstepTap = MakeTick(210f, 85f, 0.11f);
            pinClick = MakeTick(880f, 65f, 0.24f);
            confrontSting = MakeChime(new[] { 146.83f, 220f, 277.18f }, 0.65f, 0.26f);
            solvedChord = MakeChime(new[] { 293.66f, 369.99f, 440f, 587.33f }, 0.95f, 0.24f);
            errorThud = MakeTick(135f, 28f, 0.28f);
            typewriterTick = MakeTick(1120f, 120f, 0.14f);

            ambience.clip = rainAmbience;
            ambience.Play();
        }

        public void PlayEvidenceSound()
        {
            if (evidenceChime != null) ambience.PlayOneShot(evidenceChime, 0.65f);
        }

        public void PlayFootstep()
        {
            if (Time.time < nextStep) return;
            nextStep = Time.time + 0.34f;
            if (footstepTap != null) ambience.PlayOneShot(footstepTap, 0.16f);
        }

        public void PlayPinSound()
        {
            if (pinClick != null) ambience.PlayOneShot(pinClick, 0.50f);
        }

        public void PlayConfrontSound()
        {
            if (confrontSting != null) ambience.PlayOneShot(confrontSting, 0.60f);
        }

        public void PlayCaseSolvedSound()
        {
            if (solvedChord != null) ambience.PlayOneShot(solvedChord, 0.65f);
        }

        public void PlayErrorSound()
        {
            if (errorThud != null) ambience.PlayOneShot(errorThud, 0.55f);
        }

        public void PlayTypewriterTick()
        {
            if (typewriterTick != null) ambience.PlayOneShot(typewriterTick, 0.35f);
        }

        private static AudioClip MakeRainAndPad(float seconds)
        {
            const int rate = 22050;
            int count = Mathf.CeilToInt(rate * seconds);
            var samples = new float[count];
            float lp = 0f;
            uint rng = 0x19471947u;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)rate;
                rng = rng * 1664525u + 1013904223u;
                float white = ((rng >> 8) / 16777216f) * 2f - 1f;
                lp = lp * 0.88f + white * 0.12f;

                float rain = lp * 0.26f;
                float pad =
                    Mathf.Sin(t * 73.42f * Mathf.PI * 2f) * 0.16f +
                    Mathf.Sin(t * 110.00f * Mathf.PI * 2f) * 0.08f +
                    Mathf.Sin(t * 130.81f * Mathf.PI * 2f) * 0.05f;
                float swell = 0.72f + 0.28f * Mathf.Sin(t * (Mathf.PI * 2f / seconds));
                samples[i] = Mathf.Clamp(rain + pad * swell, -0.8f, 0.8f);
            }
            var clip = AudioClip.Create("Blackwood_Rain_Noir_Ambience", count, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip MakeChime(float[] freqs, float seconds, float gain)
        {
            const int rate = 22050;
            int count = Mathf.CeilToInt(rate * seconds);
            var samples = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)rate;
                float env = Mathf.Exp(-t * 4.5f) * Mathf.Min(1f, t * 45f);
                float sum = 0f;
                for (int f = 0; f < freqs.Length; f++)
                {
                    float delay = f * 0.045f;
                    if (t >= delay)
                        sum += Mathf.Sin((t - delay) * freqs[f] * Mathf.PI * 2f);
                }
                samples[i] = (sum / freqs.Length) * env * gain;
            }
            var clip = AudioClip.Create("Noir_Chime", count, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip MakeTick(float freq, float decay, float gain)
        {
            const int rate = 22050;
            const int count = 2400;
            var samples = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)rate;
                samples[i] = Mathf.Sin(t * freq * Mathf.PI * 2f) * Mathf.Exp(-t * decay) * gain;
            }
            var clip = AudioClip.Create("Noir_Tick", count, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (ownsRainClip && rainAmbience != null) Destroy(rainAmbience);
            if (evidenceChime != null) Destroy(evidenceChime);
            if (footstepTap != null) Destroy(footstepTap);
            if (pinClick != null) Destroy(pinClick);
            if (confrontSting != null) Destroy(confrontSting);
            if (solvedChord != null) Destroy(solvedChord);
            if (errorThud != null) Destroy(errorThud);
            if (typewriterTick != null) Destroy(typewriterTick);
            Time.timeScale = 1f;
        }
    }
}
