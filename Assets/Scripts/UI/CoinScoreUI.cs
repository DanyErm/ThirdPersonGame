using TMPro;
using UnityEngine;

public class CoinScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text coinText;
    private TriggerReactions _coinsTaker;

    void Start()
    {
        _coinsTaker = FindAnyObjectByType<TriggerReactions>();
        _coinsTaker.OnCoinTake += OnCoinTake;
        OnCoinTake();
    }
    private void OnDestroy()
    {
        _coinsTaker.OnCoinTake -= OnCoinTake;
    }

    private void OnCoinTake()
    {
        var curScore = PlayerPrefs.GetInt("Coins", 0);
        coinText.text = "Score " + curScore;
    }
}