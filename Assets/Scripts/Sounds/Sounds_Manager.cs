using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class Sounds_Manager : MonoBehaviour
{
    //[SerializeField] private AudioSource m_audioSource;


    public void EnableRadioEffect_MainMenu(bool enable, AudioSource audiosource)
    {
        if (enable)
        {
            PlayAudioFromRandomTime(audiosource);
            StartCoroutine(SetVolume(audiosource, true));
        }
        else
        {
            StartCoroutine(SetVolume(audiosource, false));
            StopAudio(audiosource);

        }
    }
    public void PlayAudioFromRandomTime(AudioSource audiosource)
    {
        float duration = audiosource.clip.length;
        audiosource.time = Random.Range(0, duration-(duration/3));

        audiosource.Play();
    }

    public void StopAudio(AudioSource audiosource)
    {
        audiosource.Stop();
    }

    public IEnumerator SetVolume(AudioSource audioSource, bool enableRadio)
    {
        float startVolume = enableRadio ? 0f : audioSource.volume;
        float targetVolume = enableRadio ? 1f : 0f;

        if (enableRadio)
        {
            audioSource.volume = 0f;
            audioSource.Play();
        }

        float timer = 0f;

        while (timer < 1)
        {
            timer += Time.deltaTime;

            audioSource.volume = Mathf.Lerp(startVolume, targetVolume, timer / 1);

            yield return null;
        }

        audioSource.volume = targetVolume;

        if (!enableRadio)
        {
            audioSource.Stop();
        }
    }
}
