using UnityEngine;
using UnityEngine.AI;

public class EnemyMove : MonoBehaviour
{
    public Transform PlayerPosition;
    public float MinDistance;
    public float speed;
    public float MainSpeed;
    NavMeshAgent agent;
    void Start()
    {
        PlayerPosition = GameObject.Find("Player").transform;
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = MinDistance;
        agent.speed = speed;
        agent.updateUpAxis = false;
    }
    void Update()
    {
        float angle = Mathf.Atan2(PlayerPosition.position.y - transform.position.y, PlayerPosition.transform.position.x - transform.position.x) * Mathf.Rad2Deg + 90f;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
        if (Vector2.Distance(PlayerPosition.position, transform.position) > MinDistance){
            //transform.Translate((PlayerPosition.position - transform.position).normalized * speed * Time.deltaTime);
            agent.SetDestination(PlayerPosition.position);
        }
        if (Vector2.Distance(PlayerPosition.position, transform.position) > 20)
        {
            agent.speed = 10;
        }else{
            agent.speed = MainSpeed;
        }
    }
}
