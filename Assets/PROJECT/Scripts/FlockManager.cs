using UnityEngine;

public class FlockManager : MonoBehaviour 
{
    public GameObject flockPrefab;
    public int numFlockMembers = 10;
    public float distOffset = 4f;
    public GameObject[] allFlockMembers;


    [Header("Flocking Settings")]
    [Range(0.0f, 5.0f)]
    public float minSpeed;
    [Range(0.0f, 5.0f)]
    public float maxSpeed;
    [Range(0.5f, 8.0f)]
    public float neighbourDistance;
    [Range(0.0f, 20.0f)]
    public float rotationSpeed;

    void Start() 
    {
        allFlockMembers = new GameObject[numFlockMembers];
        for (int i = 0; i < numFlockMembers; ++i) 
        {
            Vector3 pos = 
                this.transform.position + 
                new Vector3(
                    Random.Range(-distOffset, distOffset),
                    Random.Range(-distOffset, distOffset),
                    Random.Range(-distOffset, distOffset)
                );
            
            Vector3 randRot = new Vector3 (Random.Range(-1f,2f), Random.Range(-1f, 2f), Random.Range(-1f, 2f));
            allFlockMembers[i] = Instantiate(flockPrefab, pos, Quaternion.LookRotation(randRot));
            allFlockMembers[i].GetComponent<FlockMember>().managerRef = this;
        }
    }
}
