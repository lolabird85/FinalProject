using UnityEngine;

public class MouseLook : MonoBehaviour
{
    enum RotationAxes
    {
        MouseXAndY,
        MouseX,
        MouseY
    }

    [Header("Degrees of Freedom")]
    [SerializeField] RotationAxes _axes = RotationAxes.MouseXAndY;
    
    [Space(5)] [Header("Sensitivity")]
    [SerializeField] float _sensitivityHor = 10.0f;
    [SerializeField] float _sensitivityVer = 10.0f;

    [Space(5)] [Header("Constraints")] 
    [SerializeField] private float _minVer = -45.0f;
    [SerializeField] private float _maxVer = 45.0f;

    private float _verRot = 0.0f;

    private void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb)
        {
            rb.freezeRotation = true;
        }
    }

    private void Update()
    {
        if (GameManager.Instance.State == Utilities.GameState.Play)
        {
            switch (_axes)
            {
                case RotationAxes.MouseX:
                    transform.Rotate(
                        0.0f,
                        Input.GetAxis("Mouse X") * _sensitivityHor,
                        0.0f);
                    break;

                case RotationAxes.MouseY:
                    _verRot -= Input.GetAxis("Mouse Y") * _sensitivityVer;
                    _verRot = Mathf.Clamp(_verRot, _minVer, _maxVer);
                    float horizontalRot = transform.localEulerAngles.y;
                    transform.localEulerAngles = new Vector3(
                        _verRot, horizontalRot, 0.0f);
                    break;

                case RotationAxes.MouseXAndY:
                    _verRot -= Input.GetAxis("Mouse Y") * _sensitivityVer;
                    _verRot = Mathf.Clamp(_verRot, _minVer, _maxVer);
                    float deltaX = Input.GetAxis("Mouse X") * _sensitivityHor;
                    horizontalRot = transform.localEulerAngles.y + deltaX;
                    transform.localEulerAngles = new Vector3(
                        _verRot, horizontalRot, 0.0f);
                    break;

                default:
                    break;
            }
        }
    }
}