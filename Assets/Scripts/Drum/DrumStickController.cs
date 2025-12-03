using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrumStickController : MonoBehaviour
{
    public float offset = 0.1f;


    private Vector3 nowPosition = Vector3.zero;
    private Vector3 beforePosition = Vector3.zero;
    private Vector3 movingVector = Vector3.zero;
    public Vector3 MovingVector { get { return movingVector;}  }
    void Start()
    {
        
    }

    Vector3 offsetVec = new Vector3(0f, 0f, 0.2149f);
    // Update is called once per frame
    void Update()
    {
        transform.localPosition = offsetVec;
    }

}
