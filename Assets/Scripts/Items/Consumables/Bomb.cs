using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class Bomb : Consumable
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private GameObject lightGO;
    [SerializeField] private Collider2D explosionCollider;
    [SerializeField] private Collider2D hitboxCollider;
    [SerializeField] private DamageFlash damageFlash;
    [SerializeField] private ParticleSystem explosionRadius;
    [SerializeField] private ParticleSystem explosionParticles;
    [SerializeField, Range(0, 10)] private float explodeTime = 1;
    [SerializeField] TemporaryEffect explosionEffect;
    [SerializeField] private AudioClip fuseSound;
    [SerializeField] private AudioSource fuseAudioSource;

    private CountdownTimer _particleLifetimeTimer;

    public float ExplodeTime { get; set; }

    private float timer = 0f;
    private bool _followRb = true;
    
    private void Start()
    {
        fuseAudioSource.clip = fuseSound;
        fuseAudioSource.loop = true;
        fuseAudioSource.pitch = Random.Range(0.9f, 0.95f);
        
        if (damageFlash) damageFlash.OnDamageFlashComplete += () => damageFlash.StartFlash();
        
        _particleLifetimeTimer = new CountdownTimer(explosionRadius.main.startLifetime.constantMax);
        _particleLifetimeTimer.OnTimerStop += () => { Destroy(gameObject); };
        
        hitboxCollider.enabled = false;
        explosionCollider.enabled = false;
        
        if (damageFlash) damageFlash.StartFlash();
        StartCoroutine(InitiateExplode());
    }

    private void Update()
    {
        _particleLifetimeTimer.Tick(Time.deltaTime);
    }
    
    private void FixedUpdate()
    {
        if (!_followRb) return;
        
        explosionCollider.transform.position = rb.position;
        hitboxCollider.transform.position = rb.position;
        explosionRadius.transform.position = rb.position;
        explosionParticles.transform.position = rb.position;
        lightGO.transform.position = rb.position;
    }

    private IEnumerator InitiateExplode()
    {
        fuseAudioSource.Play();
        
        timer = 0f;
        while (timer < explodeTime)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        fuseAudioSource.Stop();
        
        hitboxCollider.enabled = true;
        explosionCollider.enabled = true;
        
        if (sprite) sprite.enabled = false;
        lightGO.SetActive(true);
        _followRb = false;
        
        // start particle effects
        explosionRadius.Play();
        explosionParticles.Play();
        _particleLifetimeTimer.Start();
        
        Instantiate(explosionEffect, transform.position, quaternion.identity);
        
        yield return new WaitForSeconds(0.1f);
        
        hitboxCollider.enabled = false;
        explosionCollider.enabled = false;
        lightGO.SetActive(false);
        
        // Explode();
    }
}
