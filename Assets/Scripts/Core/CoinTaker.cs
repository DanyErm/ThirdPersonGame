using System;
using Unity.VisualScripting;
using UnityEngine;

public class CoinTaker : MonoBehaviour
{
    public Action OnCoinTake;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            var coin = other.GetComponent<Coin>();
            int index = coin.Index;
            PlayerPrefs.SetInt($"Coin{index}", 0);

            //Destroy(other.gameObject);
            var curScore = PlayerPrefs.GetInt("Coins", 0);
            PlayerPrefs.SetInt("Coins", curScore + 1);
            OnCoinTake?.Invoke();

            //other.
        }
    }
}