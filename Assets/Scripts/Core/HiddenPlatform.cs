using System.Collections;
using UnityEngine;//,,,

public class HiddenPlatform : MonoBehaviour
{
    [SerializeField] private float hidingTime = 15f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Hide());
        }
    }
    
    private IEnumerator Hide()
    {
        yield return new WaitForSeconds(hidingTime);
        gameObject.SetActive(false);
    }
}