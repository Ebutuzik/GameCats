public class BossData : ScriptableObject
{
    public string bossId;
    public string displayName;
    public float maxHealth;
    public float moveSpeed;
    public float contactDamage;
    public float phaseTwoHealthPercent;
    public List<BossAttackData> attacks;
}