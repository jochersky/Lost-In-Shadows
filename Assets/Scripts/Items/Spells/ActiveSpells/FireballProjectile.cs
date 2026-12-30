using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FireballProjectile : Entity
{
    Rigidbody2D rb;
    [SerializeField] float speed = 50f;
    [SerializeField] TemporaryEffect impactVFX;
    // [SerializeField] AudioClip castSFX;
    [SerializeField] AudioClip impactSFX;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(transform.up * speed, ForceMode2D.Impulse);
        // if (AudioManager.instance != null)
        //         AudioManager.instance.PlayClipAt(castSFX, transform, 1f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Environment"))
        {
            Instantiate(impactVFX, transform.position, Quaternion.identity);
            if (AudioManager.instance != null)
                AudioManager.instance.PlayClipAt(impactSFX, transform, 0.5f);
            Destroy(gameObject);
        } 
        else if (collision.CompareTag("Enemy"))
        {
            // collision.GetComponent<Enemy>().Die();
        }
    }
}
