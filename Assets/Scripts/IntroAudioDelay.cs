using UnityEngine;
using System.Collections;

public class IntroAudioDelay : MonoBehaviour
{
    public AudioSource audioSource;
    public float delayIntro = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    IEnumerator Start()
    {
        yield return new WaitForSeconds(delayIntro);
        if(audioSource != null)
            audioSource.Play();
    }
}
