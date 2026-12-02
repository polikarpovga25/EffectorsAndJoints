using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    public Vector2 moveDistance = new Vector2(4f, 0f);
    public float speed = 2f;

    private Rigidbody2D _rb;
    private Vector2 _startPos;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.bodyType = RigidbodyType2D.Kinematic;
        _startPos = _rb.position;
    }

    private void FixedUpdate()
    {
        float offset = Mathf.Sin(Time.time * speed);
        Vector2 targetPos = _startPos + moveDistance * offset;
        _rb.MovePosition(targetPos);
    }
}