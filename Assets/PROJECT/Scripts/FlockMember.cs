using System.Collections;
using UnityEngine;

public class FlockMember : MonoBehaviour
{
    public FlockManager managerRef;
    
    public float Speed { get; private set; }
    public Vector3 Direction { get; private set; }

    public bool isLeader = false;

    public bool ExternalControl { get; private set; } = false;

    Vector3 lastPos;

    public void SetExternalControl(bool value)
    {
        if (value == ExternalControl) return;

        Debug.Log(value);
        ExternalControl = value;
        lastPos = transform.position;
        if (!value)
        {
            Direction = transform.forward * Speed;
        }
    }

    void Start()
    {
        Speed = Random.Range(managerRef.minSpeed, managerRef.maxSpeed);
        Direction = transform.forward * Speed;
        StartCoroutine(FlockingLoop());
    }

    void Update()
    {
        if (ExternalControl)    //BT moving leader
        {
            Vector3 vel = (transform.position - lastPos) / Mathf.Max(Time.deltaTime, 0.0001f);
            lastPos = transform.position;
            if (vel.sqrMagnitude > 0.01f)
            {
                Direction = vel;
                Speed = Mathf.Clamp(vel.magnitude, managerRef.minSpeed, managerRef.maxSpeed);
                Speed *= 0.7f;
            }
            return;
        }

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(Direction),
            managerRef.rotationSpeed * Time.deltaTime
        );
        transform.Translate(0.0f, 0.0f, Time.deltaTime * Speed);
    }

    IEnumerator FlockingLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(0.25f, 0.75f);
            yield return new WaitForSeconds(waitTime);
            FlockingBehaviour();
        }
    }

    void FlockingBehaviour()
    {
        if (ExternalControl) return;

        Vector3 cohesion = Vector3.zero;
        Vector3 separation = Vector3.zero;
        Vector3 align = Vector3.zero;
        float totalWeight = 0f;

        foreach (GameObject go in managerRef.allFlockMembers)
        {
            if (go == this.gameObject) continue;

            FlockMember other = go.GetComponent<FlockMember>();
            float distance = Vector3.Distance(go.transform.position, transform.position);

            float maxDist = other.isLeader ? managerRef.leaderInfluenceDistance
                                           : managerRef.neighbourDistance;
            
            if (distance > maxDist) continue;

            float memberWeight = other.isLeader ? managerRef.leaderWeight : 1f;

            cohesion += go.transform.position * memberWeight;
            align += other.Direction * memberWeight;
            totalWeight += memberWeight;

            separation -= (transform.position - go.transform.position) / distance;
        }

        if (totalWeight > 0f)
        {
            align /= totalWeight;
            Speed = Mathf.Clamp(align.magnitude, managerRef.minSpeed, managerRef.maxSpeed);
            cohesion = (cohesion / totalWeight - transform.position).normalized * Speed;

            Vector3 rawDir = cohesion + align + separation;
            Direction = rawDir.normalized * Speed;
        }
    }


    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * Speed);
    }
}
