using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public InputManager input;
    public DrumManager drum;
    public BeatManager beat;
    public ResourceManager resource;
    public MusicManager music;
    private void Awake()
    {  
        Instance = this;
    }
    
    void Start()
    { 
    }
     
    void Update()
    { 
    }
}
