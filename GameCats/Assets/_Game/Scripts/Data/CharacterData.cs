public class CharacterData : ScriptableObject
{
    public string characterId;
    public string displayName;
    public Sprite portrait;
    public GameObject playerPrefab;
    public float maxHealth;
    public float moveSpeed;
    public float jumpForce;
    public float attackDamage;
    public float attackCooldown;
    public float specialCooldown;
    public CharacterClass characterClass;
}

public enum CharacterClass
{
    Mage,
    Warrior,
    Assassin
}