using UnityEngine;

public class Sounds_Manager : MonoBehaviour
{


    //[SerializeField] private AudioSource m_audioSource;



    public void PlayAudioAtTime(AudioSource audiosource, float time)
    {
        audiosource.time = time;
        audiosource.Play();
    }

    public float SetTime(float time)
    {
        return time;
    }
}
