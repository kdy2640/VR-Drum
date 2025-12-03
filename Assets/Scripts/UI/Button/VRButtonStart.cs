using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VRButtonStart : VRButton
{
    public float delay = 4f;
    protected override void OnGripPressed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        base.OnGripPressed(context);

        // 채보 파일 경로와 BPM 설정 여부 확인
        if (GameManager.Instance != null && GameManager.Instance.beat != null)
        {
            BeatManager beatManager = GameManager.Instance.beat;

            // 설정된 BPM이 유효한지 확인
            if (beatManager.bpm <= 0)
            {
                Debug.LogWarning("Invalid BPM. Please set a valid BPM before starting.");
                return;
            }

            // 모든 설정이 완료되면 비트 재생 시작
            GameManager.Instance.beat.StartBeatRoutine();
            Debug.Log("Pattern started with BPM: " + beatManager.bpm);
            if(SceneManager.GetActiveScene().name == "Track_Scene")
            {
                GameManager.Instance.music.TurnOn();
            }
        }
        else
        {
            Debug.LogWarning("BeatManager or GameManager instance is not set properly.");
        }
    }
     

    void startMusic()
    {

    }
}