using System.Runtime.ExceptionServices;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    //Serialized Variables
    [SerializeField] GameObject explosionVFX;
    [SerializeField] AudioClip deathExplosion;
    [SerializeField] int hitPoints = 6;
    [SerializeField] int scoreValue = 10;


    AudioSource audioSource;


    //Class References
    Scoreboard scoreboard;

    private void Start()
    {
        scoreboard = FindFirstObjectByType<Scoreboard>();
        audioSource = GetComponent<AudioSource>();
    }

    void OnParticleCollision(GameObject other)
    {
        ProcessHit();

    }

    private void ProcessHit()
    {
        hitPoints -= 1;

        if (hitPoints <= 0)
        {
            if(scoreboard != null)
                scoreboard.IncreaseScore(scoreValue);
            else
                Debug.LogWarning("Scoreboard not found, score will not be updated.");

            if (explosionVFX != null)
                Instantiate(explosionVFX, this.transform.position, Quaternion.identity);
            else
                Debug.LogWarning("Explosion VFX not assigned, explosion will not be instantiated.");

            AudioSource.PlayClipAtPoint(deathExplosion, Camera.main.transform.position, 1f);

            Destroy(this.gameObject);
        }
    }
}
