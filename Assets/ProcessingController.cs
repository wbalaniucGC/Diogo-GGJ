using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ProcessingController : MonoBehaviour
{
    [SerializeField] private VolumeProfile globalVolume;
    [SerializeField] private Bloom globalBloomOverride;
    private InputAction next;
    private InputAction prev;

    void Awake()
    {
        if (!globalVolume.TryGet<Bloom>(out globalBloomOverride)) return;
        next = InputSystem.actions.FindAction("Player/Next");
        prev = InputSystem.actions.FindAction("Player/Previous");
    }
    private void OnEnable()
    {
        next.performed += ChangeBloomSettings;
        prev.performed += ChangeBloomSettings;
    }
    private void OnDisable()
    {

        next.performed -= ChangeBloomSettings;
        prev.performed -= ChangeBloomSettings;
    }
    private void ChangeBloomSettings(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Started:
            case InputActionPhase.Performed:
                if (context.action == next)
                    globalBloomOverride.tint = new ColorParameter(Color.red);
                if (context.action == prev)
                    globalBloomOverride.tint = new ColorParameter(Color.blue);
                break; 
            default:
                break;
        }
        globalBloomOverride.tint.overrideState = true;
        globalBloomOverride.intensity = new MinFloatParameter(3.0f, 2.5f);
        globalBloomOverride.intensity.overrideState = true;
        
        
    }
}
