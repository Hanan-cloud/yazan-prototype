using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class TutorialManager : MonoBehaviour
{
    // Each instruction is sped up only by its own action.
    // The order here must match the "instructions" list in the Inspector.
    private enum StepAction { Movement, Sprint, Doll, Instruction }

    private static readonly StepAction[] stepActions =
    {
        StepAction.Movement,    // 0
        StepAction.Sprint,      // 1
        StepAction.Doll,        // 2
        StepAction.Instruction  // 3
    };

    [Header("Tutorial Instructions")]
    [Tooltip("Order: 0 Movement, 1 Sprint, 2 Doll, 3 Instruction")]
    [SerializeField] private List<GameObject> instructions = new List<GameObject>();

    [Header("Progress Bar")]
    [SerializeField] private Image progressBar;

    [Header("Speed Settings")]
    [SerializeField] private float normalSpeed = 1f;
    [SerializeField] private float fastSpeed = 3f;

    private const string TutorialPlayedKey = "TutorialPlayed";

    private int currentIndex = 0;
    private float timer = 0f;
    private float currentSpeed;
    private bool isTutorialActive = false;

    private void Start()
    {
        HideAllInstructions();
        SetBar(0f);

        currentSpeed = normalSpeed;

        // Subscribe to InputManager
        if (InputManager.Instance != null)
        {
            InputManager.Instance.InstructionEvent += OnInstructionPressed;
            InputManager.Instance.DollEvent += OnDollPressed;
        }

        // Check if this is the player's first time
        if (!PlayerPrefs.HasKey(TutorialPlayedKey))
        {
            PlayerPrefs.SetInt(TutorialPlayedKey, 1);
            PlayerPrefs.Save();

            StartTutorial();
        }
    }

    private void Update()
    {
        if (!isTutorialActive)
            return;

        CheckHeldActions();

        timer += Time.deltaTime * currentSpeed;

        SetBar(1f - timer);

        // Move to next instruction
        if (timer >= 1f)
            NextInstruction();
    }

    // Movement and Sprint are held actions, so they are read every frame
    private void CheckHeldActions()
    {
        InputManager input = InputManager.Instance;
        if (input == null)
            return;

        if (IsCurrentStep(StepAction.Movement) && input.Dir.sqrMagnitude > 0.01f)
            SpeedUp();
        else if (IsCurrentStep(StepAction.Sprint) && input.IsRunning)
            SpeedUp();
    }

    // Doll is a one-shot press
    private void OnDollPressed()
    {
        if (isTutorialActive && IsCurrentStep(StepAction.Doll))
            SpeedUp();
    }

    // Instructions button: speeds up only its own step, or restarts the tutorial if it's not showing
    private void OnInstructionPressed()
    {
        if (!isTutorialActive)
        {
            StartTutorial();
            return;
        }

        if (IsCurrentStep(StepAction.Instruction))
            SpeedUp();
    }

    private bool IsCurrentStep(StepAction action)
    {
        return currentIndex < stepActions.Length && stepActions[currentIndex] == action;
    }

    // Stays fast until the current instruction ends (NextInstruction resets it)
    private void SpeedUp()
    {
        currentSpeed = fastSpeed;
    }

    public void StartTutorial()
    {
        if (instructions.Count == 0)
            return;

        HideAllInstructions();

        currentIndex = 0;
        timer = 0f;
        currentSpeed = normalSpeed;

        isTutorialActive = true;

        ShowCurrentInstruction();
    }

    private void NextInstruction()
    {
        if (instructions[currentIndex] != null)
            instructions[currentIndex].SetActive(false);

        currentIndex++;

        if (currentIndex >= instructions.Count)
        {
            EndTutorial();
            return;
        }

        // Reset timer and speed for the new instruction
        timer = 0f;
        currentSpeed = normalSpeed;

        ShowCurrentInstruction();
    }

    private void ShowCurrentInstruction()
    {
        SetBar(1f);

        if (instructions[currentIndex] != null)
            instructions[currentIndex].SetActive(true);
    }

    private void EndTutorial()
    {
        isTutorialActive = false;
        currentSpeed = normalSpeed;

        HideAllInstructions();
        SetBar(0f);
    }

    private void HideAllInstructions()
    {
        foreach (GameObject instruction in instructions)
        {
            if (instruction != null)
                instruction.SetActive(false);
        }
    }

    private void SetBar(float value)
    {
        if (progressBar != null)
            progressBar.fillAmount = Mathf.Clamp01(value);
    }

    private void OnDestroy()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.InstructionEvent -= OnInstructionPressed;
            InputManager.Instance.DollEvent -= OnDollPressed;
        }
    }

    // Use this function if you want to show the tutorial automatically again
    public void ResetTutorialFirstTime()
    {
        PlayerPrefs.DeleteKey(TutorialPlayedKey);
        PlayerPrefs.Save();
    }
}