using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    public Transform City;
    Image Bar;
    void Start()
    {
        Bar = GetComponent<Image>();
    }
    void Update()
    {
        Bar.fillAmount = 1 - (Mathf.Round(City.childCount) / 70f);
    }
}
