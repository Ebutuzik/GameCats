// PlayerAbilityController.cs
using UnityEngine;

public class PlayerAbilityController : MonoBehaviour
{
    [SerializeField] private float abilityCooldown;
    private float lastAbilityTime;

    public void UseAbility()
    {
        if (Time.time >= lastAbilityTime + abilityCooldown)
        {
            // Implement ability logic here
            lastAbilityTime = Time.time;
        }
    }

    public bool CheckAbilityCooldown()
    {
        return Time.time < lastAbilityTime + abilityCooldown;
    }
}