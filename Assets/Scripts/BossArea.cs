using UnityEngine;

public class BossArea : MonoBehaviour
{
    public MonsterHealth MonsterHealth;
    public Collider2D TriggerArea;
    public GameObject BlockCollider;
    public LayerMask player;
    public Vector2 Size;
    public float Angle;
    public bool PlayerHere;

    private void Start()
    {
        BlockCollider.SetActive(false);
    }
    public bool IsPlayerHere()
    {
        return TriggerArea = Physics2D.OverlapBox(this.transform.position , Size, Angle, player);
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.greenYellow;
        Gizmos.DrawWireCube(this.transform.position, Size);
    }

    private void Update()
    {
        if (MonsterHealth.CurrentHp <= 0)
        {
            Bounding bossBounding = GetComponentInChildren<Bounding>();
            CamBounding camBounding = FindAnyObjectByType<CamBounding>();

            bossBounding.IsActive = false;
            camBounding.UpdateBounding();
            camBounding.BoundingList.Remove(bossBounding);

            BlockCollider.SetActive(false);
            enabled = false;
            return;
        }

        if (IsPlayerHere())
        {
            BlockCollider.SetActive(true);
            MonsterHealth.HpBarPrefab.SetActive(true);
        }
    }


}
