using UnityEngine;
using UnityEngine.InputSystem;

public class PhysicsDragAndAttract : MonoBehaviour
{
    public LayerMask draggableLayers;
    public float springFrequency = 5f;
    public float dampingRatio = 0.7f;
    public float attractRadius = 6f;
    public float attractForce = 50f;

    private Camera _cam;
    private TargetJoint2D _targetJoint;

    private void Awake()
    {
        _cam = Camera.main;
    }

    private void Update()
    {
        if (Mouse.current == null) return;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 mouseWorldPos = _cam.ScreenToWorldPoint(mouseScreenPos);

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Collider2D hit = Physics2D.OverlapPoint(mouseWorldPos, draggableLayers);
            if (hit != null && hit.attachedRigidbody != null)
            {
                Rigidbody2D rb = hit.attachedRigidbody;
                _targetJoint = rb.gameObject.AddComponent<TargetJoint2D>();
                _targetJoint.anchor = rb.transform.InverseTransformPoint(mouseWorldPos);
                _targetJoint.frequency = springFrequency;
                _targetJoint.dampingRatio = dampingRatio;
                _targetJoint.target = mouseWorldPos;
            }
        }

        if (Mouse.current.leftButton.isPressed && _targetJoint != null)
        {
            _targetJoint.target = mouseWorldPos;
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && _targetJoint != null)
        {
            Destroy(_targetJoint);
            _targetJoint = null;
        }

        if (Mouse.current.rightButton.isPressed)
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(mouseWorldPos, attractRadius, draggableLayers);
            foreach (var col in colliders)
            {
                Rigidbody2D rb = col.attachedRigidbody;
                if (rb != null)
                {
                    Vector2 direction = mouseWorldPos - rb.position;
                    rb.AddForce(direction.normalized * attractForce);
                }
            }
        }
    }
}
