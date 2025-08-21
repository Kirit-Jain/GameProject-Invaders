using UnityEngine;
using UnityEngine.Playables;

public class TimelineCOntroller : MonoBehaviour
{
    [SerializeField] PlayableDirector playableDirector;
    [SerializeField] BossControllScript bossController;
    [SerializeField] InstructionManager instructionManager;
    [SerializeField] Transform triggerCollider;

    GameSceneManager gameSceneManager;


    void Start()
    {
        instructionManager.ShowInstructions("Avoid the enemies and shoot them to gather points");
        gameSceneManager = FindFirstObjectByType<GameSceneManager>();
    }


    bool isPausedForWave = false;

    public void PauseForWave()
    {
        if (playableDirector != null)
        {
            playableDirector.Pause();
            isPausedForWave = true;
            instructionManager.ShowInstructions("Something Big is comming down.\nWe have something too. \nGet Ready to Fight!");


            //-- Start the boss fight
            if (bossController != null)
            {
                bossController.StartBossFight();
            }
            else
            {
                Debug.LogWarning("BossControllScript is not assigned.");
            }

            //Code to handle the start of the wave
        }


    }

    public void ResumeTimeLine()
    {
        if (playableDirector != null && isPausedForWave)
        {
            playableDirector.Resume();
            isPausedForWave = false;
            Debug.Log("Timeline resumed after wave.");
        }
    }

    public void DisableCollision()
    {
        if (triggerCollider != null)
        {
            Collider collider = triggerCollider.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;
                instructionManager.ShowInstructions("Invincible for few seconds");
            }
            else
            {
                Debug.LogWarning("No Collider found on the trigger collider object.");
            }
        }
        else
        {
            Debug.LogWarning("Trigger collider is not assigned.");
        }
    }

    public void EnableCollision()
    {
        if (triggerCollider != null)
        {
            Collider collider = triggerCollider.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = true;
                instructionManager.ShowInstructions("Be carefull, enemies are back!");
            }
            else
            {
                Debug.LogWarning("No Collider found on the trigger collider object.");
            }
        }
        else
        {
            Debug.LogWarning("Trigger collider is not assigned.");
        }
    }

    public void MainMenu()
    {
        gameSceneManager.MainMenu();
    }
};
