using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Note : MonoBehaviour
{
    public Drum.Type drumType;
    public float speed = 0.1f;
    public Vector3 targetPosition;

    private Vector3 direction;
    private Quaternion rotation = Quaternion.identity;

    public event Action<Note> OnNoteDestroyed;
    GameManager manager;

    float offset = 0.5f;

    private void Start()
    { 
    }
    public void Initialize(Drum.Type type, Vector3 target, float noteSpeed,Quaternion rot)
    {
        drumType = type;
        targetPosition = target;
        speed = noteSpeed;
        manager = GameManager.Instance;
        GetComponent<MeshRenderer>().material = manager.resource.GetTorusMaterial(drumType);
        offset = manager.drum.AllowDistance;
        direction = (targetPosition - transform.position).normalized;
        rotation = rot;

         
    }
    public void setImpactTime(float futureTime)
    {
        float remainingTime = futureTime - Time.time;

        if (remainingTime > 0)
        {
            // 거리 계산
            float distance = Vector3.Distance(transform.position, targetPosition);

            // 속도 설정
            speed = distance / remainingTime; 
        }
        else
        {
            DestroyNote();
        }
        
    }
    private void FixedUpdate()
    {
        transform.position += (direction * speed * Time.fixedDeltaTime);
        transform.rotation = rotation;
        if (Vector3.Dot(targetPosition - transform.position,direction) < -offset)
        {
            Debug.Log($"Call DestroyNote");
            manager.drum.CheckInput(drumType);
            DestroyNote();
        }
    }

    private void DestroyNote()
    {
        Debug.Log($"Destroying note");
        OnNoteDestroyed?.Invoke(this);
        Destroy(gameObject);
    }

    public void Hit()
    {
        Debug.Log($"{drumType} note hit!");
        DestroyNote();
    }

}
