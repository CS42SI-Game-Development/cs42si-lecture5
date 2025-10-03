using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class C_CoinHandler : MonoBehaviour
{

    private void OnMouseEnter()
    {
        CollectCoin();   
    }

    void CollectCoin()
    {
        GameObject audioManager = GameObject.Find("Audio Manager");
        audioManager.GetComponent<C_AudioManager>().PlayCoinSound();
        Destroy(gameObject);
    }

}
