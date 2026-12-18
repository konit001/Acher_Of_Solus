using System.Collections;
using UnityEngine;
using UnityEngine.UI;


[System.Serializable]
public class DebuffHealth
{
    public elementDebuffType debuffType;
    public Color colorImage;
    public int priority; 
}


[System.Serializable]
public class HitEffect
{
    public SpriteRenderer sprite;
    public Material OriginMat;

}
public class CharacterHealth : MonoBehaviour , IDamageable
{
    [Header("HealthBar Image")]
    public Image fillHp;
    public Image trailHp;
    public Color normalColor = Color.red;

    [Header("Animation Settings")]
    protected float trailDelay = 0.5f;
    protected float trailSpeed = 1f;
    protected float currentHp;
    protected float maxHealth;
    protected Coroutine trailCoroutine;

    public float MaxHealth => maxHealth;
    public float CurrentHp => currentHp;
    public bool IsAlive => currentHp > 0f;

    [Header("Debuff Settings")]
    public DebuffHealth[] debuffHealths;
    public bool isBurn;
    public bool isFreeze;
    public bool isPoison;
    public bool isParalyzed;

    [Header("Hit Settings")]
    public Material HitMaterial;
    public HitEffect[] hitEffects;
    public float HitDuration;
    public float KnockBack;
    public AudioClip hurtSfx;
    public Vector2? knockBackFrom;
    private Rigidbody2D hitBody;
    private Coroutine onFlashHit;

    [Header("IFrame Settings")]
    public Rigidbody2D rb;
    public float IFrameDuration;
    public LayerMask IgnoreLayer;
    private Coroutine iFrame;


    protected virtual void Start()
    {
        fillHp.color = normalColor;
        currentHp = maxHealth;

        hitBody = GetComponentInParent<Rigidbody2D>();
        foreach (HitEffect effect in hitEffects)
        {
            effect.OriginMat = effect.sprite.sharedMaterial;
        }
    }

    protected virtual void Update()
    {
        if (currentHp <= 0)
        {
            Die();
        }
    }

    public virtual void TakeDamage(float damage)
    {
        currentHp -= damage;
        updateHealthBar();

        if (knockBackFrom.HasValue)
        {
            Vector2 direction = ((Vector2)transform.position - knockBackFrom.Value).normalized;
            transform.position += (Vector3)(direction * KnockBack);
            knockBackFrom = null;
            audioManager.Instance?.PlayeSFX(hurtSfx);
        }

        if (onFlashHit != null) StopCoroutine(onFlashHit);
        onFlashHit = StartCoroutine(OnFlashHit());

        if (iFrame != null) StopCoroutine(iFrame);
        iFrame = StartCoroutine(OnIFrame());

        if (trailCoroutine != null)
        {
            StopCoroutine(trailCoroutine);
        }
        trailCoroutine = StartCoroutine(updateTrailHealthBar());
    }

    protected void updateHealthBar()
    {
        currentHp = Mathf.Clamp(currentHp, 0, maxHealth);
        if (fillHp != null) fillHp.fillAmount = currentHp / maxHealth;
    }

    protected IEnumerator updateTrailHealthBar()
    {
        yield return new WaitForSeconds(trailDelay);
        float targetRatio = currentHp / maxHealth;

        while (trailHp != null && trailHp.fillAmount > targetRatio)
        {
            trailHp.fillAmount = Mathf.MoveTowards(trailHp.fillAmount, targetRatio, trailSpeed * Time.deltaTime);
            yield return null;
        }

        if (trailHp != null) trailHp.fillAmount = targetRatio;
    }

    public virtual void ChangeHpBar(elementDebuffType debuffType, bool isActive)
    {
        switch (debuffType)
        {
            case elementDebuffType.poison: isPoison = isActive; break;
            case elementDebuffType.Freeze: isFreeze = isActive; break;
            case elementDebuffType.Burn: isBurn = isActive; break;
            case elementDebuffType.Paralyzed: isParalyzed = isActive; break;
            default: return;
        }

        ApplyHighestPriorityColor();
    }

    private void ApplyHighestPriorityColor()
    {
        DebuffHealth best = null;

        foreach (DebuffHealth dh in debuffHealths)
        {
            if (!IsDebuffActive(dh.debuffType)) continue;
            if (best == null || dh.priority > best.priority)
                best = dh;
        }

        SetFillColor(best != null ? best.colorImage : normalColor);
    }

    private bool IsDebuffActive(elementDebuffType type)
    {
        switch (type)
        {
            case elementDebuffType.poison: return isPoison;
            case elementDebuffType.Freeze: return isFreeze;
            case elementDebuffType.Burn: return isBurn;
            case elementDebuffType.Paralyzed: return isParalyzed;
            default: return false;
        }
    }
    private void SetFillColor(Color color)
    {
        color.a = 1f;
        fillHp.color = color;
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }

    public IEnumerator OnFlashHit()
    {

        if (HitMaterial != null)
        {
            foreach (HitEffect effect in hitEffects)
            {
                effect.sprite.sharedMaterial = HitMaterial;
            }
        }

        yield return new WaitForSeconds(HitDuration);

        foreach (HitEffect effect in hitEffects)
        {
            effect.sprite.sharedMaterial = effect.OriginMat;
        }
    }

    public IEnumerator OnIFrame()
    {
        rb.excludeLayers |= IgnoreLayer;
        yield return new WaitForSeconds(IFrameDuration);
        rb.excludeLayers &= ~IgnoreLayer;
    }
}
