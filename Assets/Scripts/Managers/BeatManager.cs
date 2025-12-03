using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BeatManager : MonoBehaviour
{
    public float bpm = 480f;
    public float noteSpeed = 0.1f;
    public Action OnBeat;
    public Action OnBPMChanged;
    public GameObject notePrefab; // Note Prefab
    public GameObject HiHatnotePrefab; // Note Prefab
    public Transform defaultSpawnPoint; // Default note spawn position
    public Transform[] spawnPointTransforms; // Assign in the Unity inspector
    public Dictionary<Drum.Type, Transform> spawnPoints = new Dictionary<Drum.Type, Transform>(); // Note spawn positions per drum type

    private Coroutine beatCoroutine;
    private float beatInterval;
    private int beatCount = 1; // Current Beat
    private Dictionary<Drum.Type, List<int>> drumBeats = new Dictionary<Drum.Type, List<int>>();
    private Dictionary<Drum.Type, List<float>> expectTimes = new Dictionary<Drum.Type, List<float>>();
    private List<Note> activeNotes = new List<Note>(); // List of currently active notes

    bool isPlaying = false;
    private void Start()
    {
        InitializeSpawnPoints(); // Initialize spawn points
        //LoadBeatPattern("Assets/BeatPattern_HiHatTest.csv");
        //StartCoroutine(BeatRoutine());
    }

    private void InitializeSpawnPoints()
    {
        for (int i = 0; i < spawnPointTransforms.Length; i++)
        {
            Drum.Type drumType = (Drum.Type)i; // Match enum order
            if (!spawnPoints.ContainsKey(drumType))
            {
                spawnPoints.Add(drumType, spawnPointTransforms[i]);
            }
        }
    }

    public void ReloadAll()
    {
        GameManager.Instance.music.TurnOff();
        ScreenTextController.Clear();
        if (SceneManager.GetActiveScene().name == "Track_Scene")
        {
            ClearAllNotes(); // Clear all notes before starting a new pattern
            isPlaying = false;
            return;
        }
        if (isPlaying)
        {
            CancelInvoke("BeatRoutine");
            ClearAllNotes(); // Clear all notes before starting a new pattern
            isPlaying = false;
            return;
        }
    }

    public void SetBPM(float newBPM)
    {
        bpm = newBPM;
        beatInterval = 60f / bpm;
        beatCount = 1; // Reset beat count when BPM changes
        OnBPMChanged?.Invoke();
    }

    public void BeatRoutine()
    {
        foreach (var drum in drumBeats.Keys)
        {
            if (drumBeats[drum].Contains(beatCount))
            {
                GenerateNote(drum);
            }
        }

        OnBeat?.Invoke();
        beatCount++;
    }

    public void StartBeatRoutine()
    {
        if (SceneManager.GetActiveScene().name == "Track_Scene")
        { 
            ClearAllNotes(); // Clear all notes before starting a new pattern 
            isPlaying = true; 
            return;
        }
        if (isPlaying)
        {
            CancelInvoke("BeatRoutine");
            isPlaying = false;
        }
        ClearAllNotes(); // Clear all notes before starting a new pattern
        InvokeRepeating("BeatRoutine",0f,beatInterval);
        isPlaying = true;
    }

    private void GenerateNote(Drum.Type drumType)
    {
        Vector3 spawnPosition;
        if (spawnPoints.ContainsKey(drumType) && spawnPoints[drumType] != null)
        {
            spawnPosition = spawnPoints[drumType].position;
        }
        else
        {
            spawnPosition = defaultSpawnPoint.position;
        }
        GameObject noteObject;
        if (drumType == Drum.Type.HiHat_Open)
        {
            noteObject = Instantiate(HiHatnotePrefab, spawnPosition, Quaternion.identity);
        }
        else
        {
            noteObject = Instantiate(notePrefab, spawnPosition, Quaternion.identity);
        }
        Note note = noteObject.GetComponent<Note>();
        if (note != null)
        {
            Vector3 targetPosition = DrumManager.Instance.GetDrumPosition(drumType);
            note.Initialize(drumType, targetPosition, noteSpeed, spawnPoints[drumType].rotation); // Initialize drum types from CSV header note
            note.OnNoteDestroyed += HandleNoteDestroyed; // Register event handler
            activeNotes.Add(note); // Add generated note to active notes list
        }
    }

    private void HandleNoteDestroyed(Note note)
    {
        RemoveNote(note);
    }

    public List<Note> GetActiveNotes(Drum.Type drumType)
    {
        // Return active notes for a specific drum type
        return activeNotes.FindAll(note => note.drumType == drumType);
    }

    public void RemoveNote(Note note)
    {
        // Remove note from list when destroyed
        if (activeNotes.Contains(note))
        {
            activeNotes.Remove(note);
        }
    }

    private void ClearAllNotes()
    {
        // Clear all active notes
        foreach (var note in activeNotes)
        {
            Destroy(note.gameObject);
        }
        activeNotes.Clear();
    }

    public void LoadBeatPattern(string filePath, bool isBPMSet = false)
    {
        using (var reader = new StreamReader(filePath))
        {
            string bpmLine = reader.ReadLine();
            if (float.TryParse(bpmLine, out float parsedBPM) && !isBPMSet)
            {
                SetBPM(parsedBPM);
            }

            string header = reader.ReadLine();
            var headers = header.Split(',');

            // Initialize drum types from CSV header
            foreach (string drumName in headers[1..])
            {
                if (Enum.TryParse(drumName.Trim(), true, out Drum.Type drumType) && drumType != Drum.Type.None)
                {
                    drumBeats[drumType] = new List<int>();
                }
            }

            // Save CSV data to dictionary
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = line.Split(',');

                int beatNumber = int.Parse(values[0]);

                for (int i = 1; i < values.Length; i++)
                {
                    if (values[i] == "1")
                    {
                        if (Enum.TryParse(headers[i].Trim(), true, out Drum.Type drumType) && drumType != Drum.Type.None)
                        {
                            drumBeats[drumType].Add(beatNumber);
                        }
                    }
                }
            }
        }
    }
}
