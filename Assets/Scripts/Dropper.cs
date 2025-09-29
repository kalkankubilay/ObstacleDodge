using UnityEngine;

public class Dropper : MonoBehaviour
{
    [SerializeField] float waitTime = 2f;

    MeshRenderer myMeshRenderer; //cache reference
    Rigidbody myRigidbody;

    private void Start()
    {
        myRigidbody = GetComponent<Rigidbody>();
        myMeshRenderer = GetComponent<MeshRenderer>();
        
        myRigidbody.useGravity = false;
        myMeshRenderer.enabled = false;

        
    }

    void Update()
    {
        if(Time.time > waitTime)
        {
            myMeshRenderer.enabled = true;
            myRigidbody.useGravity = true;
        }
    }
}
