using UnityEngine;
using UnityEngine.UI;

public class Points : MonoBehaviour
{
    public float PointsCounter;
    public Text PointText;
    void Update()
    {
        PointText.text = PointsCounter.ToString() + "$";
    }
}
