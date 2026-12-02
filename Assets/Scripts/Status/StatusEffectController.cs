using System.Collections.Generic;
using UnityEngine;

public class ActiveStatusEffect
{
    public StatusEffectSO effectSO;
    public float remainingTime;
    public float tickTimer;
    public int stackCount = 1;
    public GameObject spawnedVfx;
    public float lockTimer;
}

public class StatusEffectController : MonoBehaviour, IStatusEffectReceiver
{
    private readonly List<ActiveStatusEffect> activeEffects = new List<ActiveStatusEffect>();

    public IReadOnlyList<ActiveStatusEffect> ActiveEffects => activeEffects;

    private CharacterHealth characterHealth;

    void Awake()
    {
        characterHealth = GetComponent<CharacterHealth>();
    }

    public void ApplyEffect(StatusEffectSO effectSO)
    {
        if (effectSO == null) return;
        ActiveStatusEffect existing = activeEffects.Find(e => e.effectSO == effectSO);
        if (existing != null)
        {
            AddStack(existing, effectSO);
            return;
        }

        ActiveStatusEffect newEffect = CreateActiveEffect(effectSO);
        SetHpBarTint(effectSO, true);

        effectSO.OnApply(gameObject, newEffect);
        activeEffects.Add(newEffect);
    }

    void Update()
    {
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            if (AdvanceEffect(activeEffects[i]))
            {
                RemoveEffect(i);
            }
        }
    }

    private bool AdvanceEffect(ActiveStatusEffect effect)
    {
        effect.remainingTime -= Time.deltaTime;
        effect.tickTimer += Time.deltaTime;

        effect.effectSO.OnEffectUpdate(gameObject, effect, Time.deltaTime);

        if (effect.tickTimer >= effect.effectSO.tickInterval)
        {
            effect.tickTimer = 0f;
            effect.effectSO.OnTick(gameObject, effect);
        }

        return effect.remainingTime <= 0f;
    }

    private void AddStack(ActiveStatusEffect existing, StatusEffectSO effectSO)
    {
        existing.stackCount = Mathf.Min(existing.stackCount + 1, effectSO.maxStack);
        if (effectSO.refreshDurationOnStack)
            existing.remainingTime = effectSO.duration;
    }

    private ActiveStatusEffect CreateActiveEffect(StatusEffectSO effectSO)
    {
        ActiveStatusEffect newEffect = new ActiveStatusEffect
        {
            effectSO = effectSO,
            remainingTime = effectSO.duration,
            stackCount = 1
        };

        if (effectSO.vfxPrefab != null)
            newEffect.spawnedVfx = Instantiate(effectSO.vfxPrefab, transform);

        return newEffect;
    }

    private void SetHpBarTint(StatusEffectSO effectSO, bool isActive)
    {
        if (effectSO.elementDebuff == elementDebuffType.None) return;
        characterHealth?.ChangeHpBar(effectSO.elementDebuff, isActive);
    }

    private void RemoveEffect(int index)
    {
        ActiveStatusEffect effect = activeEffects[index];

        if (effect.spawnedVfx != null)
            Destroy(effect.spawnedVfx);

        SetHpBarTint(effect.effectSO, false);

        effect.effectSO.OnRemove(gameObject, effect);
        activeEffects.RemoveAt(index);
    }
}
