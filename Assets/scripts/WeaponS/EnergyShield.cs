using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnergyShield : MonoBehaviour
{
    public PlayerHp player;
    void OnEnable()
    {
        player.IsDefenced = true;
    }
    void OnDisable()
    {
        player.IsDefenced = false;
    }
}
