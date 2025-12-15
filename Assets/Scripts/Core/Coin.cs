using UnityEngine;

public class Coin : MonoBehaviour//mm
{
    [SerializeField] private Animator animator;

    private int _index;
    public int Index =>_index;

    public void Init(int index)
    {
        _index = index;
    }

    public void TakeCoin()
    {
        animator.SetTrigger("TakeCoin");
    }
}