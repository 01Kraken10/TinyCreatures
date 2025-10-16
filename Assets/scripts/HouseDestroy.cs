using UnityEngine;

public class HouseDestroy : MonoBehaviour
{
    public float CurrentHp;
    public float MaxHp;
    public Sprite[] DestoyStages;
    public ShakeCamera shake;
    public GameObject DestroyBoom;
    public Points points;
    public void TakeDamageHouse(float damage)
    {
        CurrentHp -= damage;
        if (CurrentHp <= MaxHp / 3f * 2f)
        {            
            GetComponent<SpriteRenderer>().sprite = DestoyStages[1];
        }
        if (CurrentHp <= MaxHp / 3f)
        {
            GetComponent<SpriteRenderer>().sprite = DestoyStages[2];
        }
        if (CurrentHp <= 0)
        {
            Instantiate(DestroyBoom, transform.position, Quaternion.identity);
            shake.Shaking(1, 0.3f);
            points.PointsCounter += MaxHp;
            Destroy(gameObject);
        }
    }
}
