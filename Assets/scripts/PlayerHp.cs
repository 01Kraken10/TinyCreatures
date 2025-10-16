using UnityEngine.UI;
using UnityEngine;

public class PlayerHp : MonoBehaviour
{
    public float CurrentHp;
    public float MaxHp;
    public AudioSource HitSound;
    public Image HpBar, EffectBar;
    public bool IsDefenced;
    public GameObject GameUI, DieUI;
    public void TakeDamagePlayer(float damage){
        HitSound.pitch = Random.Range(0.5f, 1f);
        HitSound.Play();
        if(!IsDefenced){
            CurrentHp -= damage;
        }else{
            CurrentHp -= damage / 2;
        }
    }
    void Update()
    {
        if (EffectBar.fillAmount > HpBar.fillAmount)
        {
            EffectBar.fillAmount -= 0.005f;
        }
        else
        {
            EffectBar.fillAmount = HpBar.fillAmount;
        }

        HpBar.fillAmount = CurrentHp / MaxHp;

        if(CurrentHp >MaxHp){
            CurrentHp = MaxHp;
        }
        if(CurrentHp <= 0){
            Die();
        }
    }
    public void Die(){
        Time.timeScale = 0;
        GameUI.SetActive(false);
        DieUI.SetActive(true);
    }
}