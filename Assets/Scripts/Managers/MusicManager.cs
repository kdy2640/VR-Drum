using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class MusicManager : MonoBehaviour
{
    public bool isPlaying = false; 
    public float noteSpawnTimeOffset = 4.37f; // 노트가 음악보다 미리 나오는 시간

    [SerializeField] public float _bpm = 360f;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private Intervals[] _intervals;

    private double musicStartTime;

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void TurnOff()
    {
        if (isPlaying)
        {
            isPlaying = false;
            _audioSource.Stop();
        }
    }

    public void TurnOn()
    {
        if (!isPlaying)
        {
            isPlaying = true;

            musicStartTime = AudioSettings.dspTime + noteSpawnTimeOffset; // 음악 시작 예약 시간
            _audioSource.PlayScheduled(musicStartTime); // 음악 재생 예약
        }
    }
     

    private void Update()
    {
        if (isPlaying)
        {
            double elapsedTime = AudioSettings.dspTime;

            foreach (Intervals interval in _intervals)
            {
                float sampledTime = (float)(elapsedTime / interval.GetIntervalLength(_bpm));
                interval.CheckForNewInterval(sampledTime);
            }
        }
    }

    [System.Serializable]
    public class Intervals
    {
        [SerializeField] private float _steps;      // 스텝 수 설정 (Inspector에서 조정)
        [SerializeField] private UnityEvent _trigger; // 타이밍 이벤트
        private int _lastInterval;                 // 마지막 호출된 간격 기록

        public float GetIntervalLength(float bpm)
        {
            return 60f / (bpm * _steps);           // BPM과 스텝을 기반으로 간격 길이 반환
        }

        public void CheckForNewInterval(float interval)
        {
            if (Mathf.FloorToInt(interval) != _lastInterval)
            {
                _lastInterval = Mathf.FloorToInt(interval);
                _trigger.Invoke();             
            }
        }

        public void ForceTrigger()
        {
            _trigger.Invoke(); // 강제 트리거 실행
        }
    }
}
