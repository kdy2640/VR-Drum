using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class DrumStickToggleGrab : MonoBehaviour
{
    public InputActionReference grabAction; // Input Action Reference 설정
    public Transform controllerTransform; // 오브젝트가 붙을 위치(손 위치)
    public GameObject targetObject; // Inspector에서 지정할 오브젝트
    private bool isHolding = false; // 오브젝트를 들고 있는지 여부
    private Rigidbody targetRigidbody; // 오브젝트의 Rigidbody 캐시
    private Transform handTransform;
    private Vector3 positionOffset; // 초기 위치 오프셋
    private Quaternion rotationOffset; // 초기 회전 오프셋

    public bool isLeft = false;
    GameManager manager;
    void Start()
    {
        grabAction.action.performed += ctx => ToggleGrabObject();
        targetRigidbody = targetObject.GetComponent<Rigidbody>(); // Rigidbody 가져오기
        handTransform = targetObject.transform.GetChild(1).transform;
        manager = GameManager.Instance;
    }

    void ToggleGrabObject()
    {
        if (isHolding)
        {
            // 오브젝트 해제 시 Rigidbody 활성화
            targetObject.transform.parent = null;
            targetRigidbody.isKinematic = false; // 물리 효과 다시 활성화
            isHolding = false;
            controllerTransform.GetComponent<XRRayInteractor>().enabled = true;
        }
        else
        {
            targetObject.transform.parent = controllerTransform;
            // 오브젝트를 손 위치로 이동시키고, Rigidbody 비활성화
            targetObject.transform.localPosition= new Vector3(0,0.18f,0.14f);
            targetObject.transform.localRotation = handTransform.localRotation;

            controllerTransform.GetComponent<XRRayInteractor>().enabled = false;
            targetRigidbody.isKinematic = true; // 물리 효과 비활성화
            isHolding = true;
        }
        if(isLeft)
        {
            manager.drum.isDrumStickGrabbed[0] = isHolding;
        }
        else
        {
            manager.drum.isDrumStickGrabbed[1] = isHolding;
        }
    }
}
