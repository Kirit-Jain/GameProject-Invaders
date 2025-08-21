using UnityEngine;
using System;
using System.Collections;

public class Boss : MonoBehaviour
{
    public event Action OnBossDefeated;

    //Serialized Variables
    [SerializeField] GameObject explosionVFX;
    [SerializeField] AudioClip deathExplosion;
    [SerializeField] AudioClip cannonFireSound;
    [SerializeField] int hitPoints = 6;
    [SerializeField] int scoreValue = 10;
    [SerializeField] int noOfExplsoiton = 4;
    [SerializeField] float delayBetweenExplosions = 0.5f;


    //Private Variables
    int currentHitPoints;
    bool isDying = false;
    Collider bossCollider;


    //Class References
    Scoreboard scoreboard;
    HealthBar healthBar;
    AudioSource audioSource;

    private void Awake()
    {
        currentHitPoints = hitPoints;
        bossCollider = GetComponent<Collider>();
        audioSource = GetComponent<AudioSource>();

        SetupHealthBar();
        scoreboard = FindFirstObjectByType<Scoreboard>();
    }

    void SetupHealthBar()
    {
        GameObject healthBarObject = GameObject.FindGameObjectWithTag("bossHealthBar");

        if (healthBarObject != null)
        {
            healthBar = healthBarObject.GetComponent<HealthBar>();

            CanvasGroup canvasGroup = healthBarObject.GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
            }
            else
            {
                Debug.LogWarning("CanvasGroup component not found on HealthBar object.");
            }
        }
        else
        {
            Debug.LogWarning("HealthBar not found in the scene. Ensure it is tagged correctly.");
        }

        if (healthBar != null)
        {
            healthBar.gameObject.SetActive(true);
            healthBar.SetmaxHealth(hitPoints);
        }
    }

    void OnParticleCollision(GameObject other)
    {
        ProcessHit(1);

    }

    public void ProcessHit(int damageAmount)
    {
        if (isDying) return;

        currentHitPoints -= damageAmount;
        if (healthBar != null)
            healthBar.SetHealth(currentHitPoints);

        if (currentHitPoints <= 0)
            StartDeathSequence();
    }

    public void CannonFireSound()
    {
        audioSource.PlayOneShot(cannonFireSound);
    }


    void StartDeathSequence()
    {
        isDying = true;

        if (healthBar != null)
            healthBar.gameObject.SetActive(false);

        if (scoreboard != null)
            scoreboard.IncreaseScore(scoreValue);


        StartCoroutine(ExplodeBoss());
    }


    IEnumerator ExplodeBoss()
    {
        var renderor = GetComponent<Renderer>();
        if (renderor != null)
            renderor.enabled = false;

        for (int i = 0; i < noOfExplsoiton; i++)
        {

            // Generate a random point within the boss's bounds for explosion
            Vector3 explosionPoint = GetRandomPointInBounds();

            if (explosionVFX != null)
            {
                Instantiate(explosionVFX, explosionPoint, Quaternion.identity);
            }

            if (deathExplosion != null)
            {
                AudioSource.PlayClipAtPoint(deathExplosion, Camera.main.transform.position, 1f);
            }

            yield return new WaitForSeconds(delayBetweenExplosions);
        }
        
        OnBossDefeated?.Invoke();
        Destroy(this.gameObject);
    }

    Vector3 GetRandomPointInBounds()
    {
        if (bossCollider == null)
        {
            Debug.LogWarning("Boss collider is not assigned or found.");
            return transform.position; // Fallback to the boss's position
        }

        Bounds bounds = bossCollider.bounds;
        return new Vector3(
            UnityEngine.Random.Range(bounds.min.x, bounds.max.x),
            UnityEngine.Random.Range(bounds.min.y, bounds.max.y),
            UnityEngine.Random.Range(bounds.min.z, bounds.max.z)
        );
    }
}