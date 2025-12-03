    using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BPMTextUpdater : MonoBehaviour
{
    public TextMeshProUGUI bpmText; // BPM 텍스트 UI
    private BeatManager beatManager;

    private void Start()
    {
        beatManager = GameManager.Instance.beat; // GameManager를 통해 BeatManager 참조
        if (beatManager != null)
        {
            beatManager.OnBPMChanged += UpdateBPMText;
            UpdateBPMText(); // 초기 BPM 텍스트 설정
            Debug.Log("BPMTextUpdater: OnBPMChanged event registered in Start.");
        }
        else
        {
            Debug.LogWarning("BPMTextUpdater: BeatManager reference is null in Start.");
        }
    }

    private void OnEnable()
    { 
    }

    private void OnDisable()
    {
        if (beatManager != null)
        {
            beatManager.OnBPMChanged -= UpdateBPMText; // 이벤트 등록 해제
        }
    }

    private void UpdateBPMText()
    {
        Debug.Log("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA");
        if (bpmText != null)
        {
            bpmText.text = $"BPM: {beatManager.bpm}";
        }
    }
}
