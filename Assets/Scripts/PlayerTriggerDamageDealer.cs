using UnityEngine;

public class PlayerTriggerDamageDealer : MonoBehaviour
{
    [SerializeField] CollisionHandler collisionHandler;


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
            collisionHandler.DamageTakenByEnemy(7);
        else if (other.CompareTag("terrain"))
            collisionHandler.DamageTakenByEnemy(4);
    }
}
