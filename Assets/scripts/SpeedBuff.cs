using UnityEngine;
using UnityEngine.UI;

public class SpeedBuff : MonoBehaviour
{
    float timer;
    public PlayerMove player;
    public float buffTime;
    float MainSpeed;
    public Points pointManager;
    public Image BaffTimeIndicator;
    public float price;
    public float SpeedBuffForce;
    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                StopBuff();
            }
        }
        BaffTimeIndicator.fillAmount = timer / buffTime;
    }
    void StopBuff(){
        player.speed = MainSpeed;
        timer = 0f;
    }
    public void Buff(){
        if(pointManager.PointsCounter >= price)
        {
            pointManager.PointsCounter -= price;
            MainSpeed = player.speed;
            player.speed += SpeedBuffForce;
            timer = buffTime;
        }
    }
}
