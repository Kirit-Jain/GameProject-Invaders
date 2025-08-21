using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    //Serialized Variables
    [SerializeField] GameObject explosionVFX;
    [SerializeField] int hitPoints = 100;
    [SerializeField] HealthBar healthBar;
    [SerializeField] AudioClip destroySound;

    AudioSource audioSource;
    GameSceneManager gameSceneManager;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        gameSceneManager = FindFirstObjectByType<GameSceneManager>();
        healthBar.SetmaxHealth(hitPoints);
    }

    public void DamageTakenByEnemy(int damage)
    {
        // Instantiate(explosionVFX, this.transform.position, Quaternion.identity);
        ProcessHit(damage);
    }

    void OnParticleCollision(GameObject other)
    {
        ProcessHit(10);
    }
    
    private void ProcessHit(int hit)
    {
        hitPoints -= hit;
        healthBar.SetHealth(hitPoints);

        if (hitPoints <= 0)
        {
            gameSceneManager.ReloadScene();
            Instantiate(explosionVFX, this.transform.position, Quaternion.identity);
            audioSource.PlayOneShot(destroySound);
            
            Destroy(this.gameObject);
        }
    }
}
