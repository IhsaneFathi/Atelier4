using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectGrabber : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private float maxDistance = 20f;
    [SerializeField] private LayerMask grabbableMask;
    [SerializeField] private float followSpeed = 15f;

    private Rigidbody grabbed;
    private Plane dragPlane;
    private Vector3 grabOffset;

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        if (mouse.leftButton.wasPressedThisFrame)
            TryGrab(mouse.position.ReadValue());

        if (mouse.leftButton.wasReleasedThisFrame)
            Release();
    }

    private void FixedUpdate()
    {
        if (grabbed == null) return;

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (dragPlane.Raycast(ray, out float enter))
        {
            Vector3 target = ray.GetPoint(enter) + grabOffset;
            grabbed.linearVelocity = (target - grabbed.position) * followSpeed;
            grabbed.angularVelocity = Vector3.zero;
        }
    }

    private void TryGrab(Vector2 screenPos)
    {
        Ray ray = cam.ScreenPointToRay(screenPos);
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, grabbableMask))
        {
            if (hit.rigidbody != null && !hit.rigidbody.isKinematic)
            {
                grabbed = hit.rigidbody;
                dragPlane = new Plane(Vector3.up, hit.point);   // plan horizontal
                grabOffset = grabbed.position - hit.point;
                Debug.Log("Saisi : " + grabbed.name);
            }
        }
    }

    private void Release()
    {
        if (grabbed != null)
            Debug.Log("Relâché : " + grabbed.name);
        grabbed = null;
    }
}