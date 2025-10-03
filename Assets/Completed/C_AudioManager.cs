using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class C_AudioManager : MonoBehaviour
{

    public AudioClip CoinSFX;

    // Set the audio source to play the coin sound, then play it
    public void PlayCoinSound()
    {
        GetComponent<AudioSource>().PlayOneShot(CoinSFX);
    }

}
