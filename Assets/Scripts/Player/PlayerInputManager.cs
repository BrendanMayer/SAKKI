using UnityEngine;
public class PlayerInputManager : MonoBehaviour
{
    public static PlayerInputManager instance;
    PlayerInputActions inputActions;

    

    private void Awake()
    {
        if (instance == null) {
        instance = this;
        }
    }

    private void Start()
    {
        inputActions = new PlayerInputActions();
        inputActions.Locomotion.Enable();
        inputActions.Combat.Enable();
        inputActions.Camera.Enable();
    }

    private void Update()
    {
       
    }

    public Vector2 ReturnInputVectorNormalized()
    {
        Vector2 inputVector = inputActions.Locomotion.Move.ReadValue<Vector2>();
        return inputVector.normalized;
    }

    public Vector2 ReturnInputVector()
    {
        Vector2 inputVector = inputActions.Locomotion.Move.ReadValue<Vector2>();
        return inputVector;
    }

    public Vector2 ReturnMouseInputRaw() {
        Vector2 mouseInput = inputActions.Camera.MouseDelta.ReadValue<Vector2>();
        return mouseInput;
    }

    public bool IsParryTapped()
    {
        return inputActions.Combat.Block.WasPerformedThisFrame();
    }

    public bool IsBlockHeld()
    {
        return inputActions.Combat.Block.IsPressed();
    }

    public bool IsBlockJustPressed()
    {
        return inputActions.Combat.Block.WasPressedThisFrame();
    }

    public bool IsAttackPressed()
    {
        return inputActions.Combat.Attack.triggered;
    }

    public bool IsDashPressed()
    {
        return inputActions.Locomotion.Dash.triggered;
    }

    public bool IsParryTimerTapped() {
        return inputActions.Combat.ParryTimerReset.triggered;
    }
}
