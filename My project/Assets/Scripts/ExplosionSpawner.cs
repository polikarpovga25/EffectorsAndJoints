using UnityEngine;

public class ExplosionSpawner : MonoBehaviour
{
    public GameObject explosionPrefab;

    private void Update()
    {
        if (Input.GetMouseButtonDown(2))
        {
            Vector2 spawnPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Instantiate(explosionPrefab, spawnPos, Quaternion.identity);
        }
    }
}