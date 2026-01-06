using UnityEngine;

public class Bird : MonoBehaviour
{
    private Rigidbody2D rb;
    private static readonly Vector2 birdBaseVelocity = new Vector2(2f, 0f);
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // make bird face the direction of its velocity
        Vector2 velocity = rb.velocity + birdBaseVelocity;
        float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            rb.velocity = new Vector2(0, 5f);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        GameOverUIManager.Instance.ShowFailUI();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameOverUIManager.Score += 1;
    }
}
