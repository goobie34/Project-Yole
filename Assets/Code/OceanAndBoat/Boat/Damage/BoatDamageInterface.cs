using UnityEngine;
using UnityEngine.Events;

public class BoatDamageInterface : MonoBehaviour
{
    public void AttackBoat(int damage, BoatDamageType damageType)
    {
        Debug.Log("boat attacked");
    }

}


public enum BoatDamageType
{
    Default,
    MonsterAttack,
    Collision,
}
