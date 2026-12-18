using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class StatusEffectEntry
{
    public StatusEffectSO effectSO;
    public StatusEffectType effectType;
    public int Priority;
}

public class StatusEffectManager : MonoBehaviour
{
    public static StatusEffectManager Instance;

    public List<StatusEffectEntry> Effect = new List<StatusEffectEntry>();

    public StatusEffectController Player;
    [UnityEngine.Serialization.FormerlySerializedAs("Enemy")]
    public List<StatusEffectController> Monsters = new List<StatusEffectController>();

    [Header("Debug")]
    public bool debugApplyOnHit = true;   // ปิด log ได้จาก Inspector เมื่อไล่เสร็จแล้ว

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            Player = playerObject.GetComponent<StatusEffectController>();
        }

        GameObject[] monsterObjects = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject monsterObject in monsterObjects)
        {
            StatusEffectController controller = monsterObject.GetComponent<StatusEffectController>();
            if (controller != null)
                Monsters.Add(controller);
        }
    }

    public void TryApplyOnHit(GameObject target, ElementType element, float luck)
    {
        if (target == null) return;
        if (!RollLuck(luck)) return;

        StatusEffectSO effectSO = GetEffectByElement(element);
        if (effectSO == null) return;

        IStatusEffectReceiver receiver = target.GetComponent<IStatusEffectReceiver>();
        if (receiver == null) return;

        receiver.ApplyEffect(effectSO);
    }

    private bool RollLuck(float luck)
    {
        if (luck <= 0f) return false;
        
        float roll = Random.Range(0f, 100f);
        bool pass = roll <= luck;
        return pass;
    }

    public StatusEffectSO GetEffectByElement(ElementType element)
    {
        if (element == ElementType.None) return null;

        StatusEffectEntry best = null;

        foreach (StatusEffectEntry entry in Effect)
        {
            if (entry.effectSO == null) continue;
            if (entry.effectSO.element != element) continue;

            if (best == null || entry.Priority > best.Priority)
                best = entry;
        }

        return best?.effectSO;
    }

#if UNITY_EDITOR
    // ───── ปุ่มทดสอบ (Editor เท่านั้น ไม่ติดไปกับ build) ─────

    void Update()
    {
        if (Keyboard.current == null) return;   // กันเครื่องที่ไม่มีคีย์บอร์ด

        if (Keyboard.current.digit1Key.wasPressedThisFrame) ApplyTest(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) ApplyTest(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) ApplyTest(2);
        if (Keyboard.current.digit4Key.wasPressedThisFrame) ApplyTest(3);
    }

    // ยิงสถานะ Effect[index] ใส่ผู้เล่นและศัตรูตัวแรกแบบ 100% — ข้ามการสุ่มโชค ใช้ดูผลเร็วๆ
    private void ApplyTest(int index)
    {
        if (index < 0 || index >= Effect.Count) return;

        StatusEffectSO effectSO = Effect[index].effectSO;
        if (effectSO == null) return;

        Player?.ApplyEffect(effectSO);
        if (Monsters.Count > 0) Monsters[0]?.ApplyEffect(effectSO);
    }
#endif
}
