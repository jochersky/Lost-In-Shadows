using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DamageFlash damageFlash;
    [SerializeField] private Hurtbox[] hurtboxes;
    [SerializeField] private AudioSource sfxPlayer;
    
    [Header("Properties")]
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private float invulnerabilityTime = 1.5f;
    [SerializeField] private bool capHealth = true;
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private AudioClip deathSound;
    
    private int _currentHealth;
    public bool spawnInvulnerable = false;
    private bool _isInvulnerable;

    public bool ignore;
    
    public int MaxHealth { get { return maxHealth; } set => maxHealth = value; }
    public int CurrentHealth
    {
        get { return _currentHealth; }
        set
        { 
            _currentHealth = value;
            OnHealthChanged?.Invoke(value);
        } 
    }
    public float InvulnerabilityTime { get => invulnerabilityTime; set => invulnerabilityTime = value; }
    
    public delegate void MaxHealthChanged(int newMax);
    public event MaxHealthChanged OnMaxHealthChanged;
    public delegate void HealthChange(int newHealth);
    public event HealthChange OnHealthChanged;
    public delegate void damageTaken(DamageProperties damageProperties);
    public event damageTaken OnDamageTaken;
    public delegate void Death();
    public event Death OnDeath;
    public delegate void Destroyed();
    public event Destroyed OnDestroyed;
    public delegate void Healed();
    public event Healed OnHealed;
    
    private void Awake()
    {
        _currentHealth = maxHealth;
    }
    
    private void Start()
    {
        if (spawnInvulnerable)
        {
            ActivateInvulnerability();
        }
        foreach (Hurtbox hurtbox in hurtboxes)
        {
            hurtbox.OnDamageTaken += TakeDamage;
            hurtbox.OnHeal += Heal;
        }
    }

    public void UpdateMaxHealth(int amount)
    {
        maxHealth = amount;
        if (_currentHealth > maxHealth)
        {
            CurrentHealth = maxHealth;
        }
        
        OnMaxHealthChanged?.Invoke(maxHealth);
    }

    private void TakeDamage(DamageProperties damageProperties)
    {
        if (_isInvulnerable || _currentHealth <= 0) return;
        
        _currentHealth -= damageProperties.amount;
        StartCoroutine(Invulnerable());
        
        OnHealthChanged?.Invoke(_currentHealth);
        OnDamageTaken?.Invoke(damageProperties);
        
        UpdateHitSoundAndPlay(damageProperties);
        
        if (damageFlash) damageFlash.StartFlash();
        if (_currentHealth < 0f) OnDestroyed?.Invoke();
        if (_currentHealth <= 0f)
        {
            // A Hitbox's damageProperties.source must be labeled with "Player"
            // in order to be counted as slain by the player.
            if (damageProperties.source == "Player") GameManager.Instance.EnemiesSlain++;
            OnDeath?.Invoke();
            AudioManager.instance.PlayClipAt(deathSound, transform, 1f, Random.Range(0.95f, 1.05f));
        }
        else
        {
            AudioManager.instance.PlayClipAt(hurtSound, transform, 1f, Random.Range(0.95f, 1.05f));
        }
    }

    public void Heal(int healAmt)
    {
        if (!capHealth)
        {
            _currentHealth += healAmt;
            return;
        }
        
        _currentHealth = Mathf.Clamp(_currentHealth + healAmt, 0, maxHealth);
        
        OnHealthChanged?.Invoke(_currentHealth);
        OnHealed?.Invoke();
    }

    public void ActivateInvulnerability()
    {
        StartCoroutine(Invulnerable());
    }

    private void UpdateHitSoundAndPlay(DamageProperties damageProperties)
    {
        if (!sfxPlayer || !damageProperties.hitSound) return;
        
        sfxPlayer.pitch = Random.Range(0.95f, 1.05f);
        sfxPlayer.clip = damageProperties.hitSound;
        sfxPlayer.Play();
    }

    private IEnumerator Invulnerable()
    {
        _isInvulnerable = true;
        float timer = 0;
        while (timer < invulnerabilityTime)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        _isInvulnerable = false;
    }
}
