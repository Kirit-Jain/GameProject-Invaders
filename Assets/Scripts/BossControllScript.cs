using UnityEngine;
using System.Collections;

public class BossControllScript : MonoBehaviour
{
    // Tip: Ensure class names match filenames exactly (e.g., TimelineController)
    [Header("Timeline Dependencies")]
    [SerializeField] TimelineCOntroller timelineController;
    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] PlayerWeapon playerWeapon;
    [SerializeField] Transform playerTarget;

    [Header("Boss Setup")]
    [SerializeField] GameObject bossPrefab;
    [SerializeField] Transform spawnPoint;
    [SerializeField] Transform fightPosition;
    [SerializeField] Transform[] PatrolPoints;
    [SerializeField] float moveSpeed = 5f;

    [Header("Boss Fight Settings")]
    [SerializeField] GameObject projectileParticlePrefab;
    [SerializeField] string firePointName = "FirePoint";
    private Transform projectileFirePoint;
    [Header("Timings")]
    [SerializeField] float appearDelay = 2f;
    [SerializeField] float timeBetweenAttacks = 5f;
    [SerializeField] float bossAttackDuaration = 2f;


    [Header("Weapon Activation Settings")]
    [SerializeField] OrbitalStrikeManager orbitalStrikeManager;

    private GameObject currentBoss;
    private Boss bossEnemyScript;
    private int currentPatrolIndex = 0;

    

    public void StartBossFight()
    {
        StartCoroutine(BossSequenceCoroutine());
    }


    IEnumerator BossSequenceCoroutine()
    {
        DisablePlayerControls();
        yield return new WaitForSeconds(appearDelay);

        // Initialize the boss; if it fails, resume the timeline.
        if (!InitializeBoss())
        {
            timelineController.ResumeTimeLine();
            yield break;
        }

        // Move the boss to its initial fighting position.
        yield return MoveToPosition(fightPosition);

        EnablePlayerControls();

        // Start the orbital strike charging sequence.
        StartingOrbitalStrikeCharge();



        // Start the main attack and movement loop.
        yield return MainCombactLoop();
    }

    IEnumerator MainCombactLoop()
    {
        float attackCoolDown = timeBetweenAttacks;

        while (currentBoss != null)
        {
            HandleMovement();

            attackCoolDown -= Time.deltaTime;
            if (attackCoolDown <= 0f)
            {
                yield return AttackPhase();
                attackCoolDown = timeBetweenAttacks;
            }

            yield return null;
        }
    }

    bool InitializeBoss()
    {
        currentBoss = Instantiate(bossPrefab, spawnPoint.position, spawnPoint.rotation);
        projectileFirePoint = currentBoss.transform.Find(firePointName);

        if (projectileFirePoint == null)
        {
            Debug.LogError("Fire point not found on the boss prefab.");
            return false;
        }

        bossEnemyScript = currentBoss.GetComponent<Boss>();
        if (bossEnemyScript != null)
        {
            bossEnemyScript.OnBossDefeated += HandleBossDefeated;
            return true;
        }
        else
        {
            Debug.LogError("Boss script not found on the boss prefab.");
            return false;
        }
    }

    private IEnumerator AttackPhase()
    {
        if (projectileParticlePrefab != null && playerTarget != null)
        {
            Vector3 directionToPlayer = playerTarget.position - projectileFirePoint.position;
            Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);
            Instantiate(projectileParticlePrefab, projectileFirePoint.position, targetRotation);
            bossEnemyScript.CannonFireSound();
        }
        yield return new WaitForSeconds(bossAttackDuaration);
    }




    private IEnumerator MoveToPosition(Transform target)
    {
        while (Vector3.Distance(currentBoss.transform.position, target.position) > 0.01f)
        {
            if (currentBoss == null) yield break;
            currentBoss.transform.position = Vector3.MoveTowards(
                currentBoss.transform.position,
                target.position,
                moveSpeed * Time.deltaTime
            );
            yield return null;
        }
    }

    /// <summary>
    /// This method is called by the OnBossDefeated event.
    /// </summary>
    private void HandleBossDefeated()
    {
        EnablePlayerControls(); // Ensure controls are enabled when the fight ends.
        timelineController.ResumeTimeLine();

        if (bossEnemyScript != null)
        {
            bossEnemyScript.OnBossDefeated -= HandleBossDefeated;
        }
    }

    #region Player Control Helpers

    private void HandleMovement()
    {
        if (PatrolPoints == null || PatrolPoints.Length == 0) return;

        Transform targetPatrolPoint = PatrolPoints[currentPatrolIndex];
        currentBoss.transform.position = Vector3.MoveTowards(
            currentBoss.transform.position,
            targetPatrolPoint.position,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(currentBoss.transform.position, targetPatrolPoint.position) < 0.1f)
        {
            currentPatrolIndex = (currentPatrolIndex + 1) % PatrolPoints.Length;
        }
    }

    private void DisablePlayerControls()
    {
        if (playerMovement != null) playerMovement.enabled = false;
        if (playerWeapon != null) playerWeapon.DisableControls();
    }

    private void EnablePlayerControls()
    {
        if (playerMovement != null) playerMovement.enabled = true;
        if (playerWeapon != null) playerWeapon.EnableControls();
    }

    void StartingOrbitalStrikeCharge()
    {
        if(orbitalStrikeManager != null)
        {
            orbitalStrikeManager.BeginChargingSequence(bossEnemyScript);
        }
        else
        {
            Debug.LogError("Orbital Strike Manager is not assigned!");
        }
    }
    #endregion
}