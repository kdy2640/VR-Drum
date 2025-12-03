using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;

public class VRButtonSample : VRButton
{
    public string csvFilePath; // Path to the CSV file containing the pattern

    protected override void Awake()
    {
        base.Awake();
    }

    // Override OnTriggerPressed to load and execute the pattern from the CSV file
    protected override void OnGripPressed(InputAction.CallbackContext context)
    {
        base.OnGripPressed(context);
        LoadAndExecutePattern();
    }

    private void LoadAndExecutePattern()
    {
        if (!string.IsNullOrEmpty(csvFilePath))
        {
            if (GameManager.Instance != null && GameManager.Instance.beat != null)
            {
                GameManager.Instance.beat.LoadBeatPattern(csvFilePath);
                GameManager.Instance.beat.ReloadAll();
                //GameManager.Instance.beat.StartBeatRoutine(); // Start the beat routine after loading the pattern
                Debug.Log($"Pattern loaded from {csvFilePath}");
            }
            else
            {
                Debug.LogError("GameManager or BeatManager instance is missing.");
            }
        }
        else
        {
            Debug.LogWarning("CSV file path is not set.");
        }
    }
}
