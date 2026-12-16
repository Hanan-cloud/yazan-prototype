using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class InputDeviceSwitcher : MonoBehaviour
{
    [SerializeField] private float mouseMoveThreshold = 2f;

    private GameObject lastSelectedObject;
    private Vector3 lastMousePosition;
    private bool isUsingMouse = true;

    private void Start()
    {
        lastMousePosition = GetMousePosition();
    }

    private void Update()
    {
        if (EventSystem.current == null) return;

        if (!isUsingMouse && EventSystem.current.currentSelectedGameObject != null)
        {
            lastSelectedObject = EventSystem.current.currentSelectedGameObject;
        }

        if (DetectGamepadOrKeyboardInput())
        {
            if (isUsingMouse)
            {
                SwitchToController();
            }
        }
        else if (DetectMouseInput())
        {
            if (!isUsingMouse)
            {
                SwitchToMouse();
            }
        }
    }

    private void SwitchToController()
    {
        isUsingMouse = false;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        if (EventSystem.current.currentSelectedGameObject == null &&
            lastSelectedObject != null &&
            lastSelectedObject.activeInHierarchy)
        {
            EventSystem.current.SetSelectedGameObject(lastSelectedObject);
        }
    }

    private void SwitchToMouse()
    {
        isUsingMouse = true;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        EventSystem.current.SetSelectedGameObject(null);
    }

    private bool DetectGamepadOrKeyboardInput()
    {
#if ENABLE_INPUT_SYSTEM
        if (Gamepad.current != null)
        {
            if (Gamepad.current.leftStick.ReadValue().sqrMagnitude > 0.04f ||
                Gamepad.current.dpad.ReadValue().sqrMagnitude > 0.04f ||
                Gamepad.current.buttonSouth.wasPressedThisFrame ||
                Gamepad.current.buttonEast.wasPressedThisFrame ||
                Gamepad.current.buttonWest.wasPressedThisFrame ||
                Gamepad.current.buttonNorth.wasPressedThisFrame)
            {
                return true;
            }
        }

        if (Keyboard.current != null)
        {
            if (Keyboard.current.upArrowKey.wasPressedThisFrame ||
                Keyboard.current.downArrowKey.wasPressedThisFrame ||
                Keyboard.current.leftArrowKey.wasPressedThisFrame ||
                Keyboard.current.rightArrowKey.wasPressedThisFrame ||
                Keyboard.current.wKey.wasPressedThisFrame ||
                Keyboard.current.sKey.wasPressedThisFrame ||
                Keyboard.current.aKey.wasPressedThisFrame ||
                Keyboard.current.dKey.wasPressedThisFrame ||
                Keyboard.current.enterKey.wasPressedThisFrame ||
                Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                return true;
            }
        }
        return false;
#else
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        if (Mathf.Abs(h) > 0.2f || Mathf.Abs(v) > 0.2f || Input.GetButtonDown("Submit") || Input.GetButtonDown("Cancel"))
        {
            return true;
        }
        return false;
#endif
    }

    private bool DetectMouseInput()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null) return false;
        Vector2 delta = Mouse.current.delta.ReadValue();
        bool clicked = Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame;
        return delta.sqrMagnitude > (mouseMoveThreshold * mouseMoveThreshold) || clicked;
#else
        Vector3 currentMousePos = Input.mousePosition;
        float distance = Vector3.Distance(currentMousePos, lastMousePosition);
        lastMousePosition = currentMousePos;

        bool clicked = Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1);
        return distance > mouseMoveThreshold || clicked;
#endif
    }

    private Vector3 GetMousePosition()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? (Vector3)Mouse.current.position.ReadValue() : Vector3.zero;
#else
        return Input.mousePosition;
#endif
    }
}