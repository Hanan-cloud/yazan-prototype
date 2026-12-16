using UnityEngine;

public class InstructionCanvas : MonoBehaviour
{
    [SerializeField] private GameObject instructionCanvas;

    private const string FirstTimeShownKey = "InstructionCanvas_ShownBefore";

    void Start()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.InstructionEvent += ToggleInstruction;
            InputManager.Instance.PauseEvent += CloseInstruction;
        }

        ShowForFirstPlaySessionOnly();
    }

    private void OnDestroy()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.InstructionEvent -= ToggleInstruction;
            InputManager.Instance.PauseEvent -= CloseInstruction;
        }
    }

    private void ShowForFirstPlaySessionOnly()
    {
        if (instructionCanvas == null) return;

        bool hasShownBefore = PlayerPrefs.GetInt(FirstTimeShownKey, 0) == 1;

        if (!hasShownBefore)
        {
            instructionCanvas.SetActive(true);
            PlayerPrefs.SetInt(FirstTimeShownKey, 1);
            PlayerPrefs.Save();
        }
        else
        {
            instructionCanvas.SetActive(false);
        }
    }

    void ToggleInstruction()
    {
        if (instructionCanvas == null) return;

        instructionCanvas.SetActive(!instructionCanvas.activeSelf);
    }

    void CloseInstruction()
    {
        if (instructionCanvas == null) return;

        instructionCanvas.SetActive(false);
    }
}