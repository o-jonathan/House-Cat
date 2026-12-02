using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private bool isLocked = false;

    [Header("References")]
    [SerializeField] private GameObject doorModel;
    [SerializeField] private Animator animator;

    private static readonly int isOpenHash = Animator.StringToHash("isOpen");

    void OnTriggerEnter(Collider collision)
    {
        if (!isLocked && collision.CompareTag("Player"))
        {
            animator.SetBool(isOpenHash, true);
        }
    }

    void OnTriggerExit(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            animator.SetBool(isOpenHash, false);
        }
    }

    public void Unlock(){ isLocked = false; }
}
