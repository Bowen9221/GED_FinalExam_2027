using UnityEngine;

public class BaseClass : MonoBehaviour
{
    private Rigidbody2D _rb;
    [SerializeField] private float _health = 10f;
    [SerializeField] private float _moveSpeed = 2f;

    [SerializeField] private float fireRate = 1f;
    [SerializeField] private GameObject _bulletPrefab;




    
}
