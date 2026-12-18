using UnityEngine;

public class BulletSubmission : MonoBehaviour
{
    [SerializeField] Rigidbody2D _rb;

    [SerializeField] private float _speed = 10f;
    [SerializeField] private float _lifetime = 3f;
    [SerializeField] private float _damage = 10f;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        _rb.AddForce(Vector2.up * _speed, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Enemy")
        {
            
        }
    }

    private void DealDamage(float targetHealth)
    {
        targetHealth -= _damage;
    }


}
