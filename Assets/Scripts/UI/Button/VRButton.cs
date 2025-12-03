using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

/*
TODO in child inspector:
- Assign an Interaction Manager
- Add a Collider to the Colliders list
- Assign actions for left/right hand trigger and grip
- If necessary, ensure Interaction Layer Mask matches the controller layer
*/
public class VRButton : XRBaseInteractable
{
    // Unity Events to attach desired functionality from the Unity Inspector
    public UnityEvent onButtonPress;
    public UnityEvent onButtonRelease;

    // Alternatively, use Action for programmatic usage
    public event Action OnButtonPressed;
    public event Action OnButtonReleased;

    // Common properties for all buttons
    [Header("Button Configuration")]
    public float buttonPressThreshold = 0.1f; // Threshold to trigger button press
    public Color originalColor = Color.white;
    public Color highlightColor = Color.yellow; // Color to highlight when hovered

    // Input Actions for various button interactions
    public InputActionReference leftTriggerAction;
    public InputActionReference rightTriggerAction;
    public InputActionReference leftGripAction;
    public InputActionReference rightGripAction;

    public TextMeshPro textMesh;
    public string buttonText;

    private Renderer buttonRenderer;

    protected virtual void Awake()
    {
        buttonRenderer = GetComponent<Renderer>();
        if (buttonRenderer)
        {
            buttonRenderer.material.color = originalColor;
        }

        if (textMesh)
        {
            textMesh.text = buttonText;
        }
    }

    // Called when trigger button is pressed
    protected virtual void OnTriggerPressed(InputAction.CallbackContext context)
    {
        Debug.Log("Trigger Pressed");
        // Custom logic for Trigger button press
    }

    // Called when grip button is pressed
    protected virtual void OnGripPressed(InputAction.CallbackContext context)
    {
        Debug.Log("Grip Pressed");
        // Custom logic for Grip button press
    }

    // Called when the controller interacts with the button
    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        //Debug.Log("Button Selected");
    }

    // Called when the controller stops interacting with the button
    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        //Debug.Log("Button Released");
    }

    // Called when the controller hovers over the button
    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);
        //Debug.Log("Button Hovered");

        // Subscribe to Input Action events
        if (leftTriggerAction)  leftTriggerAction.action.performed += OnTriggerPressed;
        if (rightTriggerAction) rightTriggerAction.action.performed += OnTriggerPressed;
        if (leftGripAction)     leftGripAction.action.performed += OnGripPressed;
        if (rightGripAction)    rightGripAction.action.performed += OnGripPressed;

        HighlightButton(true);
    }

    // Called when the controller stops hovering over the button
    protected override void OnHoverExited(HoverExitEventArgs args)
    {
        base.OnHoverExited(args);
        //Debug.Log("Button Unhovered");

        // Unsubscribe from Input Action events
        if (leftTriggerAction)  leftTriggerAction.action.performed -= OnTriggerPressed;
        if (rightTriggerAction) rightTriggerAction.action.performed -= OnTriggerPressed;
        if (leftGripAction)     leftGripAction.action.performed -= OnGripPressed;
        if (rightGripAction)    rightGripAction.action.performed -= OnGripPressed;

        HighlightButton(false);
    }

    // Highlight the button when hovered
    private void HighlightButton(bool highlight)
    {
        if (buttonRenderer)
        {
            buttonRenderer.material.color = highlight ? highlightColor : originalColor;
        }
    }
}
