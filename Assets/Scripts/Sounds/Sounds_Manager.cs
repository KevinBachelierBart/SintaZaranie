using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class Sounds_Manager : MonoBehaviour
{
    //[SerializeField] private AudioSource m_audioSource;
    private Coroutine m_volumeCoroutine;

    public void EnableRadioEffect_MainMenu(bool enable, AudioSource audioSource)
    {
        if (m_volumeCoroutine != null)
        {
            StopCoroutine(m_volumeCoroutine);
        }

        if (enable)
        {
            if (!audioSource.isPlaying)
            {
                PlayAudioFromRandomTime(audioSource);
            }
        }

        m_volumeCoroutine = StartCoroutine(SetVolume(audioSource, enable));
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
        float startVolume = audioSource.volume;
        float targetVolume = enableRadio ? 1f : 0f;

        float timer = 0f;
        float duration = 1f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            audioSource.volume = Mathf.Lerp(
                startVolume,
                targetVolume,
                timer / duration
            );

            yield return null;
        }

        audioSource.volume = targetVolume;

        if (!enableRadio)
        {
            audioSource.Stop();
        }

        m_volumeCoroutine = null;
    }
}
