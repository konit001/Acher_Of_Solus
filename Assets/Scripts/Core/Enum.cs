//  Element / Entity 
public enum ElementType { None, Fire, Wind, Water, Lightning, Nature, Earth, ElementalLess }
public enum EntityType { Friendly, Neutral, Aggressive }

//  Items / Equipment 
public enum ItemType { Coin, Material, Artifact, Weapon, KeyItem }
public enum WeaponsType { none, Spear, Gun, Sword, Bow, Staff, Dagger }
public enum ArtifactType { Brooch, Ear, Ring, Scepter }
public enum EquipmentCategory { Character, Weapon, Artifact }

//  Stats / Input 
public enum StatusType { None, Health, Attack, ElementalBonus, Defend, CritRate, CritDamage, Luck, ResistanceDamage }
public enum MouseChange { Normal, Attack }

//  Status Effects 
public enum StatusEffectType { None, Buff, Debuff }

// Skill
public enum SkillType { Wave, Area, Explosion } 
public enum ThrowType { Straight, Arc }

// Debuff
public enum elementDebuffType { None, poison, Burn, Blisters, Freeze, Faint, Crack, Paralyzed, Shock, Voltex }
public enum GeneralDebuffType { None, Stun, Slow, Weak }

// Buff
public enum elementBuffType { None }
public enum GeneralBuffType { None, Strength, Agility }
