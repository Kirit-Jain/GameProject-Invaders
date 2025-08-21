using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    [SerializeField] InstructionManager instructionManager;

    public void ReloadScene()
    {
        StartCoroutine(ReloadSceneRoutine());
    }

    public void MainMenu()
    {
        StartCoroutine(MainMenuRoutine());
    }

    IEnumerator ReloadSceneRoutine()
    {
        instructionManager.ShowInstructions("YOU DIED!");
        yield return new WaitForSeconds(2f);
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);

    }

    IEnumerator MainMenuRoutine()
    {
        instructionManager.ShowInstructions("You have Escaped the Planet! \nCongratulations!");
        yield return new WaitForSeconds(2f);
        Cursor.visible = true;
        SceneManager.LoadScene(0);
    }
}
