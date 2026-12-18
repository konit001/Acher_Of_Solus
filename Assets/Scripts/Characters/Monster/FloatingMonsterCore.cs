// คงไว้ชั่วคราวจนกว่า prefab จะเปลี่ยน component เป็น Monster ครบ (ลบก่อนจะกลายเป็น Missing script)
public class FloatingMonsterCore : Monster
{
    protected override void Awake()
    {
        base.Awake();
        rb.gravityScale = 0f;
    }
}
