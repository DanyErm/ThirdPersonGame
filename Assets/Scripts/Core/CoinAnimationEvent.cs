using UnityEngine;

public class CoinAnimationEvent : MonoBehaviour
{
    public void OnCoinTake()
    {
        if (transform.parent != null)
        {
            Destroy(transform.parent.gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
