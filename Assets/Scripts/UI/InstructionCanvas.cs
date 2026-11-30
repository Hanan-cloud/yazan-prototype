using UnityEngine;

public class InstructionCanvas : MonoBehaviour
{

    [SerializeField] GameObject instructionCanvas;
    
    void Start()
    {
        InputManager.Instance.InstructionEvent += ToggleInstruction;
        InputManager.Instance.PauseEvent += CloseInstruction;
    }

    private void OnDestroy()
    {
        InputManager.Instance.InstructionEvent -= ToggleInstruction;
        InputManager.Instance.PauseEvent -= CloseInstruction;
    }


    void ToggleInstruction()
    {
        instructionCanvas.SetActive(!instructionCanvas.activeSelf);
    }

     void CloseInstruction()
    {
        instructionCanvas.SetActive(false);
    }

}
