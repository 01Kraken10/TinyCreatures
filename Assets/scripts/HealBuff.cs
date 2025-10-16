using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealBuff : MonoBehaviour
{
    public PlayerHp player;
    public Points pointManager;
    public float price;
    public float HealForce;
    public void Heal(){
        if(pointManager.PointsCounter >= price)
        {
            pointManager.PointsCounter-=price;
            player.CurrentHp += HealForce;
        }
    }
}
