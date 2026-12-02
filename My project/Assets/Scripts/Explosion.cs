using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PointEffector2D), typeof(CircleCollider2D))]
public class Explosion : MonoBehaviour
{
    public float duration = 0.3f;
    public float force = 1000f;
    public float radius = 5f;
    public LayerMask affectedLayers;

    private PointEffector2D _effector;
    private CircleCollider2D _collider;

    private void Awake()
    {
        _effector = GetComponent<PointEffector2D>();
        _collider = GetComponent<CircleCollider2D>();

        _effector.forceMagnitude = force;
        _effector.useColliderMask = true;
        _effector.colliderMask = affectedLayers;

        _collider.isTrigger = true;
        _collider.usedByEffector = true;
        _collider.radius = radius;
    }

    private void Start()
    {
        StartCoroutine(DestroyAfterTime());
    }

    private IEnumerator DestroyAfterTime()
    {
        yield return new WaitForSeconds(duration);
        Destroy(gameObject);
    }
}
