using UnityEngine;

public class Dropper : MonoBehaviour
{
    [SerializeField] float dropDelay = 3f;

    MeshRenderer meshRenderer;
    Rigidbody rigidBody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        rigidBody = GetComponent<Rigidbody>();

        meshRenderer.enabled = false;
        rigidBody.useGravity = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.time > dropDelay)
        {
            //Debug.Log("Time since game started: " +  Time.time);
            meshRenderer.enabled = true;
            rigidBody.useGravity = true;
        }
    }
}
