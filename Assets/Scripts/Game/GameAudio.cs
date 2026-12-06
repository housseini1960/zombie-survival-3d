using UnityEngine;

namespace ZombieSurvival
{
    public class GameAudio : MonoBehaviour
    {
        public static GameAudio Instance { get; private set; }

        private AudioClip gunshot;
        private AudioClip reload;
        private AudioClip emptyClick;
        private AudioClip zombieGroan;
        private AudioClip zombieHit;
        private AudioClip zombieDeath;
        private AudioClip zombieAttack;
        private AudioClip playerHurt;
        private AudioClip ambience;
        private AudioSource ambientSource;
        private float lastGunshotTime;

        public void Initialize()
        {
            Instance = this;
            gunshot = LoadOrCreate("Audio/SFX/Gunshot", CreateGunshot());
            reload = LoadOrCreate("Audio/SFX/Reload", CreateReload());
            emptyClick = LoadOrCreate("Audio/SFX/EmptyClick", CreateClick());
            zombieGroan = LoadOrCreate("Audio/SFX/ZombieGroan", CreateGroan());
            zombieHit = LoadOrCreate("Audio/SFX/ZombieHit", CreateBloodHit());
            zombieDeath = LoadOrCreate("Audio/SFX/ZombieDeath", CreateDeath());
            zombieAttack = LoadOrCreate("Audio/SFX/ZombieAttack", CreateAttack());
            playerHurt = LoadOrCreate("Audio/SFX/PlayerHurt", CreatePlayerHurt());
            ambience = LoadOrCreate("Audio/Music/Ambience", CreateAmbience());

            ambientSource = gameObject.AddComponent<AudioSource>();
            ambientSource.clip = ambience;
            ambientSource.volume = 0.28f;
            ambientSource.loop = true;
            ambientSource.spatialBlend = 0f;
            ambientSource.Play();
        }

        public void PlayGunshot(Vector3 position)
        {
            if (Time.time - lastGunshotTime < 0.035f) return;
            lastGunshotTime = Time.time;
            PlayAt(gunshot, position, 0.95f, Random.Range(0.94f, 1.06f));
        }

        public void PlayReload(Vector3 position) => PlayAt(reload, position, 0.75f, Random.Range(0.97f, 1.03f));
        public void PlayEmpty(Vector3 position) => PlayAt(emptyClick, position, 0.7f, 1f);
        public void PlayZombieGroan(Vector3 position) => PlayAt(zombieGroan, position, 0.55f, Random.Range(0.78f, 1.08f));
        public void PlayZombieHit(Vector3 position) => PlayAt(zombieHit, position, 0.55f, Random.Range(0.9f, 1.1f));
        public void PlayZombieDeath(Vector3 position) => PlayAt(zombieDeath, position, 0.78f, Random.Range(0.78f, 0.98f));
        public void PlayZombieAttack(Vector3 position) => PlayAt(zombieAttack, position, 0.58f, Random.Range(0.9f, 1.1f));
        public void PlayPlayerHurt(Vector3 position) => PlayAt(playerHurt, position, 0.72f, Random.Range(0.94f, 1.04f));

        private void PlayAt(AudioClip clip, Vector3 position, float volume, float pitch)
        {
            if (clip == null) return;
            GameObject obj = new GameObject("One Shot Audio");
            obj.transform.position = position;
            AudioSource source = obj.AddComponent<AudioSource>();
            source.clip = clip;
            source.volume = volume;
            source.pitch = pitch;
            source.spatialBlend = 1f;
            source.minDistance = 2f;
            source.maxDistance = 45f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.Play();
            Destroy(obj, clip.length / Mathf.Max(0.1f, pitch) + 0.2f);
        }

        private AudioClip LoadOrCreate(string resourcePath, AudioClip fallback)
        {
            AudioClip custom = Resources.Load<AudioClip>(resourcePath);
            return custom != null ? custom : fallback;
        }

        private AudioClip CreateGunshot()
        {
            return CreateClip("Procedural Gunshot", 0.22f, (t, sr, rnd) =>
            {
                float env = Mathf.Exp(-t * 21f);
                float crack = Noise(rnd) * env;
                float thump = Mathf.Sin(2f * Mathf.PI * 88f * t) * Mathf.Exp(-t * 8f);
                return Mathf.Clamp((crack * 0.8f + thump * 0.55f), -1f, 1f);
            });
        }

        private AudioClip CreateReload()
        {
            return CreateClip("Procedural Reload", 1.05f, (t, sr, rnd) =>
            {
                float a = Pulse(t, 0.08f, 0.05f) + Pulse(t, 0.43f, 0.06f) + Pulse(t, 0.76f, 0.06f);
                return (Noise(rnd) * 0.25f + Mathf.Sin(2f * Mathf.PI * 620f * t) * 0.18f) * a;
            });
        }

        private AudioClip CreateClick()
        {
            return CreateClip("Procedural Empty Click", 0.12f, (t, sr, rnd) => Mathf.Sin(2f * Mathf.PI * 1200f * t) * Mathf.Exp(-t * 55f) * 0.55f);
        }

        private AudioClip CreateGroan()
        {
            return CreateClip("Procedural Zombie Groan", 1.45f, (t, sr, rnd) =>
            {
                float pitch = 58f + Mathf.Sin(t * 5f) * 14f;
                float voice = Mathf.Sin(2f * Mathf.PI * pitch * t) + Mathf.Sin(2f * Mathf.PI * pitch * 0.48f * t) * 0.7f;
                float rasp = Noise(rnd) * 0.18f;
                float env = Mathf.Sin(Mathf.Clamp01(t / 1.45f) * Mathf.PI);
                return (voice * 0.33f + rasp) * env;
            });
        }

        private AudioClip CreateBloodHit()
        {
            return CreateClip("Procedural Flesh Hit", 0.3f, (t, sr, rnd) => (Noise(rnd) * 0.42f + Mathf.Sin(2f * Mathf.PI * 120f * t) * 0.22f) * Mathf.Exp(-t * 18f));
        }

        private AudioClip CreateDeath()
        {
            return CreateClip("Procedural Zombie Death", 0.9f, (t, sr, rnd) =>
            {
                float voice = Mathf.Sin(2f * Mathf.PI * (72f - t * 36f) * t) * 0.48f;
                return (voice + Noise(rnd) * 0.14f) * Mathf.Exp(-t * 2.4f);
            });
        }

        private AudioClip CreateAttack()
        {
            return CreateClip("Procedural Zombie Attack", 0.38f, (t, sr, rnd) => (Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.5f + Noise(rnd) * 0.22f) * Mathf.Exp(-t * 7f));
        }

        private AudioClip CreatePlayerHurt()
        {
            return CreateClip("Procedural Player Hurt", 0.45f, (t, sr, rnd) => (Mathf.Sin(2f * Mathf.PI * 160f * t) * 0.32f + Noise(rnd) * 0.18f) * Mathf.Exp(-t * 5f));
        }

        private AudioClip CreateAmbience()
        {
            return CreateClip("Procedural Dark Ambience", 6f, (t, sr, rnd) =>
            {
                float drone = Mathf.Sin(2f * Mathf.PI * 36f * t) * 0.12f + Mathf.Sin(2f * Mathf.PI * 51f * t) * 0.08f;
                float wind = Mathf.Sin(t * 1.7f) * Noise(rnd) * 0.035f;
                return drone + wind;
            });
        }

        private delegate float SampleGenerator(float time, int sampleRate, System.Random rnd);

        private AudioClip CreateClip(string name, float duration, SampleGenerator generator)
        {
            int sampleRate = 44100;
            int count = Mathf.CeilToInt(sampleRate * duration);
            float[] data = new float[count];
            System.Random rnd = new System.Random(name.GetHashCode());
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)sampleRate;
                data[i] = Mathf.Clamp(generator(t, sampleRate, rnd), -1f, 1f);
            }
            AudioClip clip = AudioClip.Create(name, count, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private float Noise(System.Random rnd) => (float)(rnd.NextDouble() * 2.0 - 1.0);

        private float Pulse(float t, float center, float width)
        {
            return Mathf.Clamp01(1f - Mathf.Abs(t - center) / width);
        }
    }
}
