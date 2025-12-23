using UnityEngine;

public class RandomGhostCarPosition : MonoBehaviour
{
    public Vector3 range = new Vector3(2f, 0f, 2f);
    public float speed = 1f;

    public GameObject ownCar;
    public MonoBehaviour outline;
    public float activeDistance = 2f;

    private Vector3 origin;
    private Vector3 target;

    void Start()
    {
        origin = transform.position;
        randomTarget();

        if (outline != null)
            outline.enabled = false;
    }

    void Update()
    {
        // Movement
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target) < 0.1f)
        {
            randomTarget();
        }

        // Distance check
        UpdateOutlineState();
    }

    void randomTarget()
    {
        target = origin + new Vector3(
            Random.Range(-range.x, range.x),
            Random.Range(-range.y, range.y),
            Random.Range(-range.z, range.z)
        );
    }

    void UpdateOutlineState()
    {
        if (ownCar == null || outline == null)
            Debug.LogError("RandomGhostCarPosition: ownCar or outline is not assigned.");

        float distance = Vector3.Distance(
            transform.position,
            ownCar.transform.position
        );

        outline.enabled = distance <= activeDistance;
    }
}
