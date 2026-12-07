using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    private InputAction pauseAction;
    private InputActionMap playerActionMap;
    private InputActionMap uiActionMap;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseAction = InputSystem.actions.FindAction("Pause");
        playerActionMap = InputSystem.actions.FindActionMap("Player");
        uiActionMap = InputSystem.actions.FindActionMap("UI");
        pauseAction.performed += OnPauseInput;
        GameManager.Instance.Pause += OnPause;

        // Default state
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        uiActionMap.Disable();
    }

    void OnDestroy()
    {
        pauseAction.performed -= OnPauseInput;
        GameManager.Instance.Pause -= OnPause;
    }

    private static void OnPauseInput(InputAction.CallbackContext context)
    {
        GameManager.Instance.TogglePause();
    }

    private void OnPause(bool paused)
    {
        if (paused)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            playerActionMap.Disable();
            uiActionMap.Enable();
        }
        else
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

            playerActionMap.Enable();
            uiActionMap.Disable();
        }
    }
}
