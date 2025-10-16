using UnityEngine;
using Cinemachine;

public class ShakeCamera : MonoBehaviour
{
    private CinemachineVirtualCamera VirtualCamera;
    float timer;
    private CinemachineBasicMultiChannelPerlin CBMCP;
    public AudioSource BoomSound;
    void Awake()
    {
        VirtualCamera = GetComponent<CinemachineVirtualCamera>();
    }
    public void Shaking(float ShakeIntensity, float shakeTime)
    {
        BoomSound.pitch = Random.Range(0.3f, 1);
        BoomSound.Play();
        CBMCP = VirtualCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        CBMCP.m_AmplitudeGain = ShakeIntensity;

        timer = shakeTime;
    }
    public void StopShaking(){
        CBMCP = VirtualCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        CBMCP.m_AmplitudeGain = 0f;

        timer = 0f;
    }
    void Update()
    {
        if(timer > 0){
            timer-=Time.deltaTime;
            if(timer <= 0){
                StopShaking();
            }
        }
    }
}
