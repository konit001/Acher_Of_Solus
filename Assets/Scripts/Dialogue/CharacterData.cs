using UnityEngine;

[CreateAssetMenu(fileName = "Character", menuName = "Data/Character")]
public class CharacterData : ScriptableObject
{
    public string id;
    public string displayName;
    public Sprite portrait;
}
