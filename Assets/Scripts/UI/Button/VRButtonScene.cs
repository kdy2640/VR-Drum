using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VRButtonScene : VRButton
{
    public SceneController.SceneType type; // Amount to increase or decrease BPM by

    protected override void Awake()
    {
        base.Awake();
    }
    protected override void OnGripPressed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        base.OnGripPressed(context);


        

        // Unsubscribe from Input Action events
        if (leftTriggerAction) leftTriggerAction.action.performed -= OnTriggerPressed;
        if (rightTriggerAction) rightTriggerAction.action.performed -= OnTriggerPressed;
        if (leftGripAction) leftGripAction.action.performed -= OnGripPressed;
        if (rightGripAction) rightGripAction.action.performed -= OnGripPressed;

        SceneController.ChangeScene(type);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
