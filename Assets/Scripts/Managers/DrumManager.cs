using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrumManager : MonoBehaviour
{
    public static DrumManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        
    }

    // BeatVisualizer

    public List<Drum> drums; // List of drum objects to be assigned in the inspector
    public Dictionary<Drum.Type, Drum> DrumDict = new Dictionary<Drum.Type, Drum>();

    public delegate void DrumEvent();
    public DrumEvent OnDrumHit;
    public DrumEvent OnDrumMiss;
   
    public BeatManager beatManager;

    public bool isHiHatClosed = false;
    public float AllowDistance = 1f;

    public bool[] isDrumStickGrabbed = new bool[2];

    /// <summary>
    /// 
    /// </summary>
    /// <param name="type">드럼 타입</param>
    public void CheckInput(Drum.Type type)
    {
        // Get active notes for the given drum type
        List<Note> activeNotes = beatManager.GetActiveNotes(type);
        if (activeNotes == null) return;
        if (activeNotes.Count == 0) return;

        Note closestNote = activeNotes[0];
        // Check if the note is within a hittable distance (e.g., within 0.5 units)
        if (closestNote != null && Mathf.Abs((closestNote.transform.position - DrumDict[type].transform.position).magnitude) < AllowDistance)
        {
            closestNote.Hit();
            OnDrumHit?.Invoke(); // Trigger hit event
        }
        else
        {
            OnDrumMiss?.Invoke(); // Trigger miss event
        }
    }
    GameManager manager;
    private void Start()
    {
        InitializeDrumDict();

        manager = GameManager.Instance; 
        if (beatManager != null)
        {
            beatManager.OnBeat += HandleOnBeat;
        }
        manager.input.OnLeftTriggerPressed += SetHiHat;
        manager.input.OnRightTriggerPressed += HitBase;
    }

    private void InitializeDrumDict()
    {
        foreach (Drum drum in drums)
        {
            DrumDict.Add(drum.nowType, drum); 
        } 
        DrumDict.Add(Drum.Type.HiHat_Open, DrumDict[Drum.Type.HiHat_Closed]);
    }

    public Vector3 GetDrumPosition(Drum.Type drumType)
    {
        if (DrumDict.TryGetValue(drumType, out Drum drum))
        {
            return drum.GetMeshWorldPosition();
        }
        return Vector3.zero;
    }

    private void HandleOnBeat()
    {
        Debug.Log("OnBeat called - Beat from DrumManager");
    }

    //private void SetHiHat(float value)
    private void SetHiHat()
    {
        if (isDrumStickGrabbed[0])
        {
            isHiHatClosed = !isHiHatClosed;
            Debug.Log($"isHihatClosed {isHiHatClosed}");
            //Debug.Log($"isHihatClosed {value}");
        }
    }




    private float lastHitTime = 0f;
    private float hitCooldown = 0.2f; 
    bool isBaseHit = false;
    float baseOffset = 0.2f;
    private void HitBase()
    { 
        //if (value == 1 && isDrumStickGrabbed[1])
        if (isDrumStickGrabbed[1])
        {
            DrumDict[Drum.Type.Base].Hit();
        } 
    }
}
