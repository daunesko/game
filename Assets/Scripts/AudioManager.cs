using UnityEngine;

// Генерируем звуки кодом (никаких .wav в проекте):
// взрыв при поражении, клик по кнопке и фоновая музыка.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    private AudioSource sfx;     // короткие эффекты
    private AudioSource music;   // фоновая музыка (зациклена)

    private AudioClip explosionClip;
    private AudioClip clickClip;
    private AudioClip musicClip;

    private const int SampleRate = 44100;

    private void Awake()
    {
        Instance = this;

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;

        music = gameObject.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.loop = true;
        music.volume = 0.18f;

        explosionClip = MakeExplosion(0.6f);
        clickClip = MakeBeep(880f, 0.08f);
        musicClip = MakeMusic();

        music.clip = musicClip;
        music.Play();
    }

    public void PlayExplosion() { sfx.PlayOneShot(explosionClip, 0.7f); }
    public void PlayClick() { sfx.PlayOneShot(clickClip, 0.5f); }

    // --- Взрыв: белый шум с быстрым затуханием ---
    private AudioClip MakeExplosion(float duration)
    {
        int count = (int)(SampleRate * duration);
        float[] data = new float[count];
        float prev = 0f;
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / count;
            float env = Mathf.Pow(1f - t, 2.5f);           // затухание
            float noise = Random.Range(-1f, 1f);
            prev = Mathf.Lerp(prev, noise, 0.35f);          // грубый low-pass -> глуше, как "бум"
            data[i] = prev * env;
        }
        AudioClip clip = AudioClip.Create("explosion", count, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    // --- Бип для кнопок ---
    private AudioClip MakeBeep(float freq, float duration)
    {
        int count = (int)(SampleRate * duration);
        float[] data = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / count;
            float env = Mathf.Sin(Mathf.PI * t);            // плавно вошёл-вышел
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * i / SampleRate) * env * 0.6f;
        }
        AudioClip clip = AudioClip.Create("beep", count, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    // --- Простая зацикленная мелодия (пара нот по кругу) ---
    private AudioClip MakeMusic()
    {
        // ноты (Гц): A3, C4, E4, G4 - спокойный арпеджио
        float[] notes = { 220f, 261.63f, 329.63f, 392f, 329.63f, 261.63f };
        float noteDur = 0.4f;
        int noteSamples = (int)(SampleRate * noteDur);
        int count = noteSamples * notes.Length;
        float[] data = new float[count];

        for (int n = 0; n < notes.Length; n++)
        {
            for (int i = 0; i < noteSamples; i++)
            {
                float t = (float)i / noteSamples;
                float env = Mathf.Sin(Mathf.PI * t) * 0.5f;     // мягкая атака/спад
                int idx = n * noteSamples + i;
                float f = notes[n];
                // основной тон + тихая октава сверху для объёма
                float s = Mathf.Sin(2f * Mathf.PI * f * idx / SampleRate)
                        + 0.3f * Mathf.Sin(2f * Mathf.PI * f * 2f * idx / SampleRate);
                data[idx] = s * env * 0.4f;
            }
        }

        AudioClip clip = AudioClip.Create("music", count, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
