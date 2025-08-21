using System.Collections;
using TMPro;
using UnityEngine;

public class InstructionManager : MonoBehaviour
{
    [SerializeField] TMP_Text instructionText;
    [SerializeField] float displayDuration = 5f;

    void Start()
    {
        instructionText.text = string.Empty;
    }

    public void ShowInstructions(string instructions)
    {
        StartCoroutine(InstructionDisplayCoroutine(instructions, displayDuration));
    }

    public IEnumerator InstructionDisplayCoroutine(string instructions, float displayTime)
    {
        instructionText.text = instructions;
        yield return new WaitForSeconds(displayTime);
        instructionText.text = string.Empty;
    }
}
