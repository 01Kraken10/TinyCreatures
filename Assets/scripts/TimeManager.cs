using UnityEngine;

public class TimeManager : MonoBehaviour
{

    void Start()
    {
        Time.timeScale = 0f;
    }
    public void Unfreeze(){
        Time.timeScale = 1f;
    }
    public void Freeze()
    {
        Time.timeScale = 0f;
    }
}
