using System;
using System.Collections;
using UnityEngine;

public class TriggerReactions : MonoBehaviour
{
    private const string coinTag = "Coin";
    private const string platformTag = "HiddenPlatform";
    private const string exitLevelTag = "ExitLevel";

    [Header ("Coin Settings")]
    public Action OnCoinTake;

    [Header("Hiding Platform Settings")]
    [SerializeField] private float hidingTime = 1f;
    private Coroutine _hidingCoroutine;

    [Header("Exit Level Settings")]
    //[SerializeField] private ParticleSystem exitParticles;
    [SerializeField] private ParticleSystem ForestBurn;
    ParticleSystem.EmissionModule emission;

    private void Start()
    {
        emission = ForestBurn.emission;
        emission.enabled = false;
    }


    private void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            case coinTag:
                TakeCoin(other);
                    break;
            case platformTag:
                _hidingCoroutine ??= StartCoroutine(Hide(other.gameObject));
                break;
            case exitLevelTag:
                ExitLevel();
                break;
        }
    }


    private void TakeCoin(Collider other)
    {
        var coin = other.GetComponent<Coin>();
        coin.TakeCoin();
        int index = coin.Index;
        PlayerPrefs.SetInt($"Coin{index}", 0);
        var curScore = PlayerPrefs.GetInt("Coins", 0);
        PlayerPrefs.SetInt("Coins", curScore + 1);
        OnCoinTake?.Invoke();

        other.enabled = false;
    }

    private IEnumerator Hide(GameObject hiddenPlatform)
    {
        yield return new WaitForSeconds(hidingTime);
        hiddenPlatform.SetActive(false);
        _hidingCoroutine = null;
    }


    private void ExitLevel()
    {
        emission.enabled = true;
    }
}