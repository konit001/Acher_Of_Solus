using UnityEngine;

public class AnimationRelay : MonoBehaviour
{
    [Header("References")]
    public SpearWeaponAttack spearAttack;   // ไว้ยิง Animation Event ตอนหอกถึงจังหวะลงดาเมจ
    // public SkillCaster skillCaster;      // ไว้ยิง Animation Event ตอนสกิลถึงจังหวะลงดาเมจ/กระสุน/บัฟ

    void Awake()
    {
        // ถ้าลืมลากใส่ มันจะหาคอมโพเนนต์จากตัวแม่ (Parent) ให้เองอัตโนมัติ
        if (spearAttack == null)
        {
            spearAttack = GetComponentInParent<SpearWeaponAttack>();
        }
        // if (skillCaster == null)
        // {
        //     skillCaster = GetComponentInParent<SkillCaster>();
        // }
    }

    // ฟังก์ชันนี้แหละที่ Animation Event จะมองเห็นและเรียกใช้
    public void CallSpearDamage()
    {
        if (spearAttack != null)
        {
            // สั่งให้ตัวจัดการหอกทำดาเมจ
            spearAttack.TriggerDamage();
        }
    }

    // // มิเรอร์ CallSpearDamage — Animation Event ของคลิป castAnim จะเรียกกลางคลิป
    // public void CallSkillImpact()
    // {
    //     if (skillCaster != null)
    //     {
    //         skillCaster.OnCastImpact();
    //     }
    // }
}
