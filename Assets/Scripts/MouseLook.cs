using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [SerializeField] float xSensitvity = 1f;
    [SerializeField] float ySensitvity = 1f;

    [SerializeField] Transform player;

    float xRotation = 0f;
    float yRotation = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Look();
    }

    void Look()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * xSensitvity * Time.deltaTime;
        float mouseY = Input.GetAxisRaw("Mouse Y") * ySensitvity * Time.deltaTime;

        yRotation += mouseX;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
        player.rotation = Quaternion.Euler(0, yRotation, 0);
    }
}
