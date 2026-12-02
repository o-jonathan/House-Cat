using UnityEngine;

public class Coin : Collectable
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerData>().CollectCoin();
            Destroy(gameObject);
        }
    }
}
