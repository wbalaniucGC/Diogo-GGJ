using UnityEngine;
using UnityEngine.InputSystem;

public class ChangeView : MonoBehaviour
{
    private Camera cam;
    private InputAction next;
    private InputAction prev;
    void Awake()
    {
        cam = Camera.main;
        InputSystem.actions.Enable();
        next = InputSystem.actions.FindAction("Player/Next");
        prev = InputSystem.actions.FindAction("Player/Previous");
    }
    private void OnEnable()
    {
        next.performed += ChangeCamView;
        prev.performed += ChangeCamView;
    }
    private void OnDisable()
    {
        next.performed -= ChangeCamView;
        prev.performed -= ChangeCamView;
    }
    private void ChangeCamView(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Started:
            case InputActionPhase.Performed:
                if (context.action == next)
                    cam.cullingMask = LayerMask.GetMask("Water");
                if (context.action == prev)
                    cam.cullingMask = LayerMask.GetMask("UI");
                break;
            default:
                cam.cullingMask = LayerMask.GetMask("Default");
                break;
        }
    }
}
