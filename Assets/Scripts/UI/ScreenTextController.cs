using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScreenTextController : MonoBehaviour
{
    public static int combo = 0;

    public static void Clear()
    {
        combo = 0;
        textMeshPro.text = "0";
    }

    GameManager manager;
    private static TextMeshProUGUI textMeshPro;
    // Start is called before the first frame update
    void Start()
    {
        manager = GameManager.Instance;
        textMeshPro = GetComponent<TextMeshProUGUI>();

        manager.drum.OnDrumHit -= OnHit;
        manager.drum.OnDrumHit += OnHit;
        manager.drum.OnDrumMiss -= OnMiss;
        manager.drum.OnDrumMiss += OnMiss;
    }
    private void OnMiss()
    {
        combo = 0;
        textMeshPro.text = "Miss";
    }
    private void OnHit()
    {
        combo++;
        textMeshPro.text = $"{combo}";
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
