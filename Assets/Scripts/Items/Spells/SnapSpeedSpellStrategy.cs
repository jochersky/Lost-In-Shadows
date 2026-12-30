using System;
using UnityEngine;

[CreateAssetMenu(fileName = "SnapSpeedSpellStrategy", menuName = "Spell Strategies/SnapSpeedSpellStrategy")]
public class SnapSpeedSpellStrategy : SpellStrategy
{
    public OperatorTypes operatorType;
    public float buffAmount = 1f;
    public float debuffAmount = 0.25f;
    public float duration = 1f;
    
    private PlayerStateMachine _psm;
    private CountdownTimer _debuffTimer;
    
    public override void Equip(SpellManager spellManager, PlayerStateMachine playerStateMachine)
    {
        SpellManager = spellManager;
        _psm = playerStateMachine;
    }

    public override void Tick(float deltaTime)
    {
        if (_debuffTimer is { IsRunning: true }) _debuffTimer.Tick(deltaTime);
    }
    
    public override GameObject CastSpell(Transform spawnTransform, Vector3 spawnPosition)
    {
        // buff
        BasicStatModifier speedBuff = operatorType switch
        {
            OperatorTypes.Add => new BasicStatModifier(StatType.Speed, duration, s => s + buffAmount, name),
            OperatorTypes.Multiply => new BasicStatModifier(StatType.Speed, duration, s => s * buffAmount, name),
            _ => throw new ArgumentOutOfRangeException()
        };
        _psm.Stats.Mediator.AddModifier(speedBuff);

        if (AudioManager.instance != null)
                AudioManager.instance.PlayAudio(spellCastSFX, 0.2f);

        return null;
    }
}
