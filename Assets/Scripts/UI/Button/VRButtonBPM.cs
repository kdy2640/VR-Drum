using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VRButtonBPM : VRButton
{
    public float bpmChangeAmount = 10f; // Amount to increase or decrease BPM by

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnGripPressed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        base.OnGripPressed(context);
        ChangeBPM();
    }

    private void ChangeBPM()
    {
        if (GameManager.Instance != null && GameManager.Instance.beat != null)
        {
            float newBPM = GameManager.Instance.beat.bpm + bpmChangeAmount;
            GameManager.Instance.beat.SetBPM(newBPM);
            GameManager.Instance.music._bpm = newBPM;
            Debug.Log($"BPM changed to: {newBPM}");
            GameManager.Instance.beat.ReloadAll();
        }
        else
        {
            Debug.LogWarning("BeatManager or GameManager instance is not set properly.");
        }
    }
}
