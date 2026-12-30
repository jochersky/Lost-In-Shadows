using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Stats/Effects")]
    [SerializeField] private BaseStats stats;
    [SerializeField] private PassiveSpellAffects passiveSpellAffects;
    [Header("References")]
    [SerializeField] private Transform lightTransform;
    [SerializeField] private PlayerTorch playerTorch;
    private Health _health;
    private SpellManager _spellManager;
    private PlayerStateMachine _psm;
    [Header("Player Stats")]
    [SerializeField] private int embersForWish;
    [SerializeField] private int emberCostIncrease = 50;
    [Header("SFX")] 
    [SerializeField] private AudioClip healSound;
    [SerializeField] private AudioClip manaSound;
    [SerializeField] private AudioClip moneySound;

    public HUDBar HealthBar { get; set; }
    public HUDBar ManaBar { get; set; }
    public Health Health => _health;
    public int Embers { get => _embers; set => _embers = value; }
    public int CostPerWish => embersForWish + emberCostIncrease * _wishesMade;
    public bool CanGetWish => _embers >= CostPerWish;
    public int HealthWishCount { get => _healthWishCount; set => _healthWishCount = value; }
    public int ManaWishCount { get => _manaWishCount; set => _manaWishCount = value; }
    public Stats Stats => _psm.Stats;
    
    public delegate void StartDone();
    public event StartDone OnStartDone;

    public delegate void EmbersUpdated(int amt);
    public event EmbersUpdated OnEmbersUpdated;
    public delegate void WishMade();
    public event WishMade OnWishMade;

    private int _embers;
    private int _wishesMade;
    private int _healthWishCount;
    private int _manaWishCount;
    
    private void Awake()
    {
        _health = GetComponent<Health>();
        _spellManager = GetComponent<SpellManager>();
        _psm = GetComponent<PlayerStateMachine>();
        
        GameManager.Instance.SpellManager = _spellManager;
    }

    private void Start()
    {
        UpdateHealthAndMana();

        float size = stats.lightRadiusSize + passiveSpellAffects.LightRadiusDiff;
        lightTransform.localScale = new Vector3(size, size, size);

        passiveSpellAffects.OnLightRadiusUpdated += (lightRadiusDiff) =>
        {
            float newSize = stats.lightRadiusSize + lightRadiusDiff;
            if (lightTransform) lightTransform.localScale = new Vector3(newSize, newSize, newSize);
        };

        playerTorch.OnExpGained += UpdateEmbers;
        
        OnStartDone?.Invoke();
    }

    public void UpdateEmbers(int amt)
    {
        _embers += amt;
        OnEmbersUpdated?.Invoke(_embers);
    }

    public bool LevelUp(Wish wish)
    {
        if (CanGetWish)
        {
            UpdateEmbers(-CostPerWish);
            BasicStatModifier wishModifier = 
                new BasicStatModifier(wish.statType, wish.duration, s => s + wish.increaseAmt, "Wish", true);
            _psm.Stats.Mediator.AddModifier(wishModifier);
            SyncStats();
            _wishesMade++;
            OnWishMade?.Invoke();
            return true;
        }
        
        return false;
    }

    private void SyncStats()
    {
        // Update the max stat values for when they're updated (i.e. when making wish)
        _health.UpdateMaxHealth((int)_psm.Stats.Health);
        _spellManager.UpdateMaxMana((int)_psm.Stats.Mana);
    }
    
    public void InitializeBars()
    {
        HealthBar.InitializeBar((int)Stats.Health, (int)Stats.Health);
        ManaBar.InitializeBar((int)Stats.Mana,(int)Stats.Mana);
        _health.OnHealthChanged += HealthBar.UpdateValue;
        _spellManager.OnManaChanged += ManaBar.UpdateValue;
    }

    public void UpdateHealthAndMana()
    {
        _health.CurrentHealth = stats.health;
        _health.UpdateMaxHealth(stats.health);
        _spellManager.Mana = stats.mana;
        _spellManager.UpdateMaxMana(stats.mana);

        // Connect events
        _health.OnMaxHealthChanged += max => HealthBar.UpdateMaxValue(max);
        _spellManager.OnMaxManaChanged += max => ManaBar.UpdateMaxValue(max);
        _health.OnHealed += () => AudioManager.instance.PlayClipAt(healSound, transform, 1, Random.Range(0.8f, 1f));
        _spellManager.OnManaRegened += () => AudioManager.instance.PlayClipAt(manaSound, transform, 1, Random.Range(0.8f, 1f));
        InventoryManager.Instance.OnMoneyUpdated += (amt) =>
        {
            if (amt > 0) AudioManager.instance.PlayClipAt(moneySound, transform, 1, Random.Range(0.8f, 1f));
        };
    }
    
    public void Save(ref PlayerSaveData saveData, ref SessionData sessionData)
    {
        saveData.healthAmt = _health.CurrentHealth;
        
        saveData.manaAmt = _spellManager.Mana;
        saveData.moneyAmt = InventoryManager.Instance.GetMoneyCount();
        saveData.emberAmt = _embers;
        sessionData.wishesMade = _wishesMade;

        if (_healthWishCount != -1)
        {
            BasicStatModifier[] wishes = _psm.Stats.Mediator.GetWishModifiers();
            int newHealthWishCount = 0;
            int newManaWishCount = 0;
            foreach (BasicStatModifier wish in wishes)
            {
                if (wish.Type == StatType.Health) newHealthWishCount++;
                if (wish.Type == StatType.Mana) newManaWishCount++;
            }
            saveData.healthWishCount = newHealthWishCount;
            saveData.manaWishCount = newManaWishCount;
        }
        else
        {
            saveData.healthWishCount = _healthWishCount;
            saveData.manaWishCount = _manaWishCount;
        }
    }

    public void Load(ref PlayerSaveData saveData, ref SessionData sessionData)
    {
        // Wishes loaded first in order to assign max health and max mana before updating current health and current mana
        for (int i = 0; i < saveData.healthWishCount; i++)
        {
            BasicStatModifier wishModifier = 
                new BasicStatModifier(StatType.Health, 0, s => s + 1, "Wish", true);
            _psm.Stats.Mediator.AddModifier(wishModifier);
        }
        for (int i = 0; i < saveData.manaWishCount; i++)
        {
            BasicStatModifier wishModifier = 
                new BasicStatModifier(StatType.Mana, 0, s => s + 20, "Wish", true);
            _psm.Stats.Mediator.AddModifier(wishModifier);
        }
        
        _health.CurrentHealth = saveData.healthAmt;
        _spellManager.Mana = saveData.manaAmt;
        SyncStats();
        
        InventoryManager.Instance.UpdateMoney(saveData.moneyAmt);
        _embers = saveData.emberAmt;
        OnEmbersUpdated?.Invoke(_embers);
        SaveSystem.OnLoadComplete += () => { OnEmbersUpdated?.Invoke(_embers); };
        _wishesMade = sessionData.wishesMade;
        _healthWishCount = saveData.healthWishCount;
        _manaWishCount = saveData.manaWishCount;
        
        if (HealthBar)
        {
            HealthBar.InitializeBar(_health.CurrentHealth, _health.MaxHealth);
            _health.OnHealthChanged += HealthBar.UpdateValue;
        }
        if (ManaBar)
        {
            ManaBar.InitializeBar(_spellManager.Mana, _spellManager.MaxMana);
            _spellManager.OnManaChanged += ManaBar.UpdateValue;
        }
    }
}

[System.Serializable]
public struct PlayerSaveData
{
    public int healthAmt;
    public int manaAmt;
    public int moneyAmt;
    public int emberAmt;
    public int healthWishCount;
    public int manaWishCount;
}