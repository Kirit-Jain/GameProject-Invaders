using System.Collections;
using UnityEngine;

public class OrbitalStrikeManager : MonoBehaviour
{
    [Header("Orbital Strike Settings")]

    [SerializeField] GameObject orbitalStrikePrefrab;
    [SerializeField] KeyCode orbitalStrikeKey = KeyCode.G;
    [SerializeField] Transform orbitalStrikePoint;


    [Header("Timings")]
    [SerializeField] float initialDelay = 1f;
    [SerializeField] float chargeDuration = 10f;


    [Header("Instructions MAnager")]
    [SerializeField] InstructionManager instructionManager;


    [Header("Targetting")]
    Boss targetBoss;



    public enum WeaponState
    {
        Idle,
        Charging,
        Ready,
        Firing
    }
    WeaponState currentState;

    bool isActivated = false;

    public void BeginChargingSequence(Boss bossToTarget)
    {
        if (isActivated) return;

        this.targetBoss = bossToTarget;

        isActivated = true;
        StartCoroutine(WeaponSequenceCoroutine());
    }

    private IEnumerator WeaponSequenceCoroutine()
    {
        currentState = WeaponState.Idle;
        yield return new WaitForSeconds(initialDelay);

        //-- Charging Phase --
        currentState = WeaponState.Charging;
        instructionManager.ShowInstructions("Orbital cannon is charging... Just hold on!");
        yield return new WaitForSeconds(chargeDuration);

        //-- Ready Phase --
        currentState = WeaponState.Ready;
        instructionManager.ShowInstructions($"It's ready! Press the '{orbitalStrikeKey}' key when you have a clean shot! This is our only one.");
        //Waiting until the player Presses the orbital strike key
        yield return new WaitUntil(() => Input.GetKeyDown(orbitalStrikeKey));

        //-- Firing Phase --
        currentState = WeaponState.Firing;
        instructionManager.ShowInstructions("Firing orbital strike! Watch out below!");
        FireOrbitalStrike();

        yield return new WaitForSeconds(2f);
        instructionManager.ShowInstructions("Direct hit! Hope that was enough.");


    }

    void FireOrbitalStrike()
    {
        if (orbitalStrikePrefrab == null || targetBoss == null)
        {
            Debug.LogError("Orbital Strike prefab or target boss is not set!");
            return;
        }

        GameObject strikeInstance = Instantiate(orbitalStrikePrefrab, orbitalStrikePoint.position, orbitalStrikePoint.rotation);

        OrbitalStrikeDamage strikeDamage = strikeInstance.GetComponent<OrbitalStrikeDamage>();
        
        if(strikeDamage != null)
        {
            strikeDamage.Iniialize(targetBoss.GetComponent<Boss>());
        }
        else
        {
            Debug.LogError("Orbital Strike prefab does not have OrbitalStrikeDamage component!");
        }
    }

};
