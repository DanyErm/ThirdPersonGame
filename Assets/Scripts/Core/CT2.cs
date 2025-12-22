using System;
using UnityEngine;

public class CT2 : MonoBehaviour
{
    public Action OnCoinTake;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            int index = other.GetComponent<Coin>().Index;
            PlayerPrefs.SetInt($"Coin{index}", 0);
            
            Destroy(other.gameObject);
            var curScore = PlayerPrefs.GetInt("Coins", 0);
            PlayerPrefs.SetInt("Coins", curScore + 1);
            OnCoinTake?.Invoke();
        }
    }
}
