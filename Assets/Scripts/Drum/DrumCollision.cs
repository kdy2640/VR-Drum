using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class DrumCollision : MonoBehaviour
{

    private AudioSource source;
    public bool playOnButtonPress = false;
    public string button;

    public Drum.Type nowType;
    public Action onCollision;
    public XRBaseController leftController;  // Left hand controller reference
    public XRBaseController rightController; // Right hand controller reference

    DrumStickController left;
    DrumStickController right;


    GameManager manager;

    void Start()
    {
        manager = GameManager.Instance;
        left = manager.input.LeftDrumStick.transform.GetChild(0).GetComponent<DrumStickController>();
        right = manager.input.RightDrumStick.transform.GetChild(0).GetComponent<DrumStickController>();

    }

    private void Update()
    {

    }

    Vector3 movingVector = Vector3.zero;

    private void OnTriggerEnter(Collider other)
    { 
        if (other.tag == "DrumStickHead")
        {
            onCollision?.Invoke();

            // Haptic feedback
            if (other.gameObject.name == "LHead")
            {
                SendHapticFeedback(leftController);
            }
            else if (other.gameObject.name == "RHead")
            {
                SendHapticFeedback(rightController);
            }
        }
    }

    private void SendHapticFeedback(XRBaseController controller)
    {
        if (controller != null)
        {
            float amplitude = 0.5f; // Vibration strength (0.0 ~ 1.0)
            float duration = 0.1f;  // Vibration duration (seconds)
            controller.SendHapticImpulse(amplitude, duration);

        }
    }
}
     