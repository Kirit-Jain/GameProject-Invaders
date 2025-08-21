using System.Collections;
using UnityEngine;

public class OrbitalStrikeDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] int damageAmount = 50;
    [SerializeField] float timeToImpact = 2f;


    public void Iniialize(Boss bossToTarget)
    {
        if (bossToTarget == null)
        {
            return;
        }

        StartCoroutine(DamageOnImpact(bossToTarget));

        // Debug.Log("Initizlizing the damage");
    }

    IEnumerator DamageOnImpact(Boss bossComponent)
    {
        yield return new WaitForSeconds(timeToImpact);

        if (bossComponent != null)
        {
            bossComponent.ProcessHit(damageAmount);
        }

        else
        {
            Debug.Log("Orbital Strike Missed");
        }
    }
}
