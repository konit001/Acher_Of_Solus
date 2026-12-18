using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class ItemSave
{
    public string name;
    public int amount;
    public int level;
}


[System.Serializable]
public class SaveData
{
    public Vector3 P_Position = new Vector3(0, 0, 0);
    public int P_Coin = 0;
    public int P_Exp = 0;
    public int P_Level = 0;
    public int P_SkillPoints = 0;
    public int P_KillCount = 0;
    public string P_Scene;
    public float P_PlayTime = 0;


    public List<ItemSave> P_Materials = new List<ItemSave>();
    public List<ItemSave> P_Equipment = new List<ItemSave>();
    public List<string> P_KeyItems = new List<string>();
    public List<string> P_Weapons = new List<string>();
    public List<string> P_Artifacts = new List<string>();
    public List<string> P_Tasks = new List<string>();
    public List<string> P_Nodes = new List<string>();
    public string P_ActiveNode;

}
public class GameSaver : MonoBehaviour
{
    [SerializeField] private CoinManager CoinManager;
    [SerializeField] private LevelSystem LevelSystem;
    [SerializeField] private Inventory Inventory;
    [SerializeField] private Equipment Equipment;
    [SerializeField] private Upgrade Upgrade;
    [SerializeField] private PassiveManager PassiveManager;
    [SerializeField] private Tasks Tasks;

    [Space(20)]
    [SerializeField] private BaseItemData[] AllItems;
    [SerializeField] private TasksData[] AllTasks;

    public static int CurrentSlot = 1;
    public static bool LoadRequested;

    private float playTimeOffset;

    public static string PathOf(int slot) => Path.Combine(Application.persistentDataPath, $"GameSave{slot}.json");
    public string path => PathOf(CurrentSlot);
    IEnumerator Start()
    {
        yield return null;

        if (LoadRequested) Load();
        else if (!File.Exists(path)) save();

        LoadRequested = false;
    }

    [Button("Save")]
    public void save()
    {
        SaveData saveData = new SaveData
        {
            P_Position = playerControl.instance.transform.position,
            P_Scene = SceneManager.GetActiveScene().name,
            P_PlayTime = playTimeOffset + Time.timeSinceLevelLoad,
            P_Coin = CoinManager.CoinCount,
            P_Exp = LevelSystem.currentExp,
            P_Level = LevelSystem.currentLevel,
            P_SkillPoints = LevelSystem.skillPoints,
        };

        // Material
        foreach (BaseItemData item in Inventory._Item)
        {
            saveData.P_Materials.Add(new ItemSave { name = item.name, amount = Inventory.GetAmount(item) });
        }

        // Key Item
        foreach (BaseItemData item in Inventory._KeyItem)
        {
            saveData.P_KeyItems.Add(item.name);
        }

        // Weapon / Artifact
        foreach (BaseItemData item in AllItems)
        {
            if (item.itemType != ItemType.Weapon && item.itemType != ItemType.Artifact) continue;

            saveData.P_Equipment.Add(new ItemSave
            {
                name = item.name,
                amount = Equipment.GetAmount(item),
                level = Upgrade.GetLevel(item)
            });
        }

        foreach (WeaponSocket socket in Equipment._WeaponSlot)
        {
            saveData.P_Weapons.Add(socket.item != null ? socket.item.name : "");
        }

        foreach (ArtifactSocket socket in Equipment._ArtifactSlot)
        {
            if (socket.item != null) saveData.P_Artifacts.Add(socket.item.name);
        }

        // Tasks
        foreach (TasksData task in Tasks.ActiveTasks)
        {
            saveData.P_Tasks.Add(task.name);
        }

        // Passive Node ที่ปลดแล้ว
        foreach (PassiveNode node in PassiveManager.UnlockNode)
        {
            if (node.nodePassive != null) saveData.P_Nodes.Add(node.nodePassive.name);
        }

        // Main Node ที่ใช้อยู่
        foreach (PassiveNodeData main in PassiveManager.mainNodes)
        {
            if (PassiveManager.IsNodeActive(main)) saveData.P_ActiveNode = main.name;
        }

        File.WriteAllText(path, JsonUtility.ToJson(saveData, true));
    }

    [Button("Load")]
    public void Load()
    {
        if (!File.Exists(path)) return;

        SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
        playTimeOffset = saveData.P_PlayTime - Time.timeSinceLevelLoad;

        playerControl.instance.transform.position = saveData.P_Position;
        CoinManager.SpendCoin(CoinManager.CoinCount);
        CoinManager.AddCoin(saveData.P_Coin);

        LevelSystem.currentLevel = saveData.P_Level;
        LevelSystem.currentExp = saveData.P_Exp;
        LevelSystem.skillPoints = saveData.P_SkillPoints;
        LevelSystem.updateExpToNextLevel();

        playerStatus status = LevelSystem.playerStatus;
        status.level = saveData.P_Level;
        status.exp = saveData.P_Exp;
        status.PassiveSkillPoints = saveData.P_SkillPoints;
        status.NotifyStatusChanged();

        foreach (WeaponSocket socket in Equipment._WeaponSlot) Equipment.Unequip(socket.item);
        foreach (ArtifactSocket socket in Equipment._ArtifactSlot) Equipment.Unequip(socket.item);
        foreach (BaseItemData item in AllItems) Equipment.RemoveItem(item, Equipment.GetAmount(item));
        foreach (BaseItemData item in Inventory._Item) Inventory.RemoveItem(item, Inventory.GetAmount(item));
        Upgrade.Level.Clear();

        // Material
        foreach (ItemSave saved in saveData.P_Materials)
        {
            BaseItemData item = System.Array.Find(AllItems, i => i.name == saved.name);
            if (item != null) Inventory.AddItem(item, saved.amount);
        }

        // Key Item
        foreach (string itemName in saveData.P_KeyItems)
        {
            BaseItemData item = System.Array.Find(AllItems, i => i.name == itemName);
            if (item != null) Inventory.AddKeyItem(item);
        }

        foreach (ItemSave saved in saveData.P_Equipment)
        {
            BaseItemData item = System.Array.Find(AllItems, i => i.name == saved.name);
            if (item == null) continue;

            Upgrade.Level[item] = saved.level;
            if (saved.amount > 0) Equipment.AddEquipmentItem(item, saved.amount);
        }

        for (int i = 0; i < saveData.P_Weapons.Count && i < Equipment._WeaponSlot.Length; i++)
        {
            BaseItemData item = System.Array.Find(AllItems, x => x.name == saveData.P_Weapons[i]);
            if (item == null) continue;

            Equipment.AddEquipmentItem(item);
            Equipment.Equip(item, Equipment._WeaponSlot[i].hand);
        }

        foreach (string itemName in saveData.P_Artifacts)
        {
            BaseItemData item = System.Array.Find(AllItems, i => i.name == itemName);
            if (item == null) continue;

            Equipment.AddEquipmentItem(item);
            Equipment.Equip(item);
        }

        // Tasks
        // วนบนลิสต์ที่ก๊อปมา เพราะ RemoveTask จะลบของออกจาก ActiveTasks
        foreach (TasksData task in new List<TasksData>(Tasks.ActiveTasks))
        {
            Tasks.RemoveTask(task);
        }

        foreach (string taskName in saveData.P_Tasks)
        {
            TasksData task = System.Array.Find(AllTasks, t => t.name == taskName);
            if (task != null) Tasks.addTask(task);
        }

        // Passive Node (เซฟเก่าที่ไม่มีข้อมูล node จะข้ามไป)
        if (saveData.P_Nodes.Count > 0)
        {
            // ก๊อปเป็นลิสต์ใหม่ เพราะ UpdateNodeLists จะย้าย node ระหว่าง LockNode กับ UnlockNode
            List<PassiveNode> allNodes = new List<PassiveNode>(PassiveManager.LockNode);
            allNodes.AddRange(PassiveManager.UnlockNode);

            foreach (PassiveNode node in allNodes)
            {
                if (node.nodePassive == null) continue;

                PassiveNodeStatus savedState = saveData.P_Nodes.Contains(node.nodePassive.name)
                    ? PassiveNodeStatus.Unlocked
                    : PassiveNodeStatus.Locked;

                if (node.NodeState == savedState) continue;

                node.NodeState = savedState;
                PassiveManager.UpdateNodeLists(node);
            }

            // Main Node ที่ใช้อยู่ผูกกับหน้าที่เปิด จึงเปลี่ยนหน้าจนถึงตัวที่เซฟไว้
            PassiveNodeData savedMain = PassiveManager.mainNodes.Find(m => m.name == saveData.P_ActiveNode);

            for (int i = 0; i < PassiveManager.mainNodes.Count; i++)
            {
                if (savedMain == null || PassiveManager.IsNodeActive(savedMain)) break;
                PassiveManager.ChangePage(1);
            }
        }
    }
}
