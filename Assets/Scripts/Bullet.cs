using UnityEngine;

public class Bullet : MonoBehaviour
{
    Rigidbody2D rb2d;

    [Header("Bullet Settings")]
    public float speed = 10f;
    public float lifeTime = 5f;

    void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }


    public void Launch(Vector2 direction)
    {
        rb2d.linearVelocity = direction.normalized * speed;
        Destroy(gameObject, lifeTime);
    }

   /* private void OnCollisionEnter2D(Collision2D collision)
    {
        EnemyController ec = collision.collider.GetComponent<EnemyController>();

        if (ec != null)
        {
            ec.Fix();
        }

        Destroy(gameObject);
    }*/
}