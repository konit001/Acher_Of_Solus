using UnityEngine;

public class StarterPack : MonoBehaviour
{
    [Header("StarterPack")]
    [SerializeField] private Equipment _equipment;
    [SerializeField] private BaseItemData[] _Weapon;

    void Awake()
    {
        _equipment = FindFirstObjectByType<Equipment>();
    }

    void Start()
    {
        foreach (BaseItemData weapon in _Weapon)
        {
            if (weapon == null) continue;

            ItemHub.instance.Add(weapon);
            _equipment.Equip(weapon);
        }
    }
}