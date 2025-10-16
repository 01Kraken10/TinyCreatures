using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    public float speed;
    public Vector3 m_transform;
    private Transform cannonTransform;
    public Camera sceneCamera;
    void Start()
    {
        cannonTransform = GetComponent<Transform>();
    }
    void FixedUpdate()
    {
        m_transform = sceneCamera.ScreenToWorldPoint(Input.mousePosition);
        float angle = Mathf.Atan2(m_transform.y - cannonTransform.position.y, m_transform.x - cannonTransform.position.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle));
        cannonTransform.rotation = Quaternion.RotateTowards(cannonTransform.rotation, targetRotation, speed);
    }
}
