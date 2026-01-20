using UnityEngine;

public class Objecthit : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Obstacle"))
        {
            //Debug.Log("Hit A Wall");
            other.gameObject.GetComponent<MeshRenderer>().material.color = Color.plum;
            other.gameObject.tag = "AlreadyBumpedInto";
        }
        
    }
}
