using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScreenController : MonoBehaviour
{
    GameManager manager;
    Image image;
    public List<Sprite> sprites = new List<Sprite>();
    // Start is called before the first frame update
    void Start()
    {
        manager = GameManager.Instance;
        image = GetComponent<Image>();
        manager.drum.OnDrumHit += OnDisplayGreen;
        manager.drum.OnDrumMiss += OnDisplayRed; 
    }
    private void OnDisplayGreen()
    {
        image.sprite = sprites[0];
    }
    private void OnDisplayRed()
    {
        image.sprite = sprites[1];
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
