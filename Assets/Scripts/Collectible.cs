
using UnityEngine;

public class Collectible : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (Stage2Game.Instance != null && Stage2Game.Instance.TryCollect())
                Destroy(gameObject);
        }
    }
}
