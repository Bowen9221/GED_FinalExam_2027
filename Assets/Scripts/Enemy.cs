using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Rigidbody2D _rb;

    [SerializeField] float moveSpeed, health, fireRate, PatrolDistance;
    private Transform _startLocation;

    private void Start()
    {
        _startLocation.position = gameObject.transform.position;
    }

    void HandleMovement()
    {
        _rb.AddForce(Vector2.right * moveSpeed, ForceMode2D.Force);
    }
}
