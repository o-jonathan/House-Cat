using UnityEngine;
using UnityEngine.Events;

public class Key : Collectable
{
    public UnityEvent OnCollect;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerData>().CollectKey();
            OnCollect?.Invoke();
            Destroy(gameObject);
        }
    }
}
