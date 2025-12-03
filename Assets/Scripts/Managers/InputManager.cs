using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public GameObject LeftDrumStick;
    public GameObject RightDrumStick;


    public InputActionReference leftTriggerValueAction;
    public InputActionReference rightTriggerValueAction;

    public InputActionReference leftTriggerAction;
    public InputActionReference rightTriggerAction;
    public InputActionReference leftButtonAction;
    public InputActionReference rightButtonAction;
    public InputActionReference leftGripAction; 
    public InputActionReference rightGripAction;

    public delegate void TriggerValuePressed(float value);
    public event TriggerValuePressed OnLeftTriggerValuePressed;
    public event TriggerValuePressed OnRightTriggerValuePressed;

    public delegate void TriggerPressed();
    public event TriggerPressed OnLeftTriggerPressed;
    public event TriggerPressed OnRightTriggerPressed;

    public delegate void ButtonPressed();
    public event ButtonPressed OnLeftButtonPressed;
    public event ButtonPressed OnRightButtonPressed;

    public delegate void GripPressed(float value);
    public event GripPressed OnLeftGripPressed;
    public event GripPressed OnRightGripPressed;

    public void OnEnable()
    {    
        leftTriggerValueAction.action.performed += ctx => OnLeftTriggerValuePressed?.Invoke(ctx.ReadValue<float>());
        rightTriggerValueAction.action.performed += ctx => OnRightTriggerValuePressed?.Invoke(ctx.ReadValue<float>());
           
        leftTriggerAction.action.performed += ctx => OnLeftTriggerPressed?.Invoke();
        rightTriggerAction.action.performed += ctx => OnRightTriggerPressed?.Invoke();
             
        leftButtonAction.action.performed += ctx => OnLeftButtonPressed?.Invoke();
        rightButtonAction.action.performed += ctx => OnRightButtonPressed?.Invoke();
         
        leftGripAction.action.performed += ctx => OnLeftGripPressed?.Invoke(ctx.ReadValue<float>());
        rightGripAction.action.performed += ctx => OnRightGripPressed?.Invoke(ctx.ReadValue<float>());

    }

    public void OnDisable()
    {
        // Trigger 이벤트 해제
        leftTriggerAction.action.performed -= ctx => OnLeftTriggerPressed?.Invoke();
        rightTriggerAction.action.performed -= ctx => OnRightTriggerPressed?.Invoke();

        // Button 이벤트 해제
        leftButtonAction.action.performed -= ctx => OnLeftButtonPressed?.Invoke();
        rightButtonAction.action.performed -= ctx => OnRightButtonPressed?.Invoke();

        // Grip 이벤트 해제
        leftGripAction.action.performed -= ctx => OnLeftGripPressed?.Invoke(ctx.ReadValue<float>());
        rightGripAction.action.performed -= ctx => OnRightGripPressed?.Invoke(ctx.ReadValue<float>());
    }
     
}
