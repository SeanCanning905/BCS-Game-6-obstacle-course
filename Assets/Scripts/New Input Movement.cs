using UnityEngine;
using UnityEngine.InputSystem;

public class NewInputMovement : MonoBehaviour
{
    [Header("Movement Speed Control")]
    [SerializeField] float moveSpeed = 5f;
    //[SerializeField] float sprintSpeedMultiplier = 2f;

    //[Header("Mouse Control")]
    //[SerializeField] float xSensitvity = 1f;
    //[SerializeField] float ySensitvity = 1f;

    //Transform player;

    //float xRotation = 0f;
    //float yRotation = 0f;

    Vector2 input;
    Rigidbody rb;
    //bool isSprinting = false;
    //Camera mouseLookCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        //mouseLookCamera = GetComponentInChildren<Camera>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        //Look();
        //Sprint();
    }

    void Move()
    {
        Vector3 velocity = new Vector3(input.x * moveSpeed, rb.linearVelocity.y, input.y * moveSpeed);
        rb.linearVelocity = transform.TransformDirection(velocity);
    }

    void OnMove(InputValue value)
    {
        //Debug.Log(value.Get<Vector2>());
        input = value.Get<Vector2>();
    }

    void Sprint()
    {

    }

    //void OnSprint(InputValue value)
    //{
        //Debug.Log("Shift pressed");
        //if (sprint != null)
        //{
            //sprint.isSprinting = value.isPressed;
        //}
    //}

    //void Look()
    //{
        //float mouseX = Input.GetAxis("Mouse X") * xSensitvity * Time.deltaTime;
        //float mouseY = Input.GetAxis("Mouse Y") * ySensitvity * Time.deltaTime;

        //yRotation += mouseX;

        //xRotation -= mouseY;
        //xRotation = Mathf.Clamp(xRotation, -90f, 90);

        //transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
        //player.rotation = Quaternion.Euler(0, yRotation, 0);
    //}

    //void OnLook(InputValue value)
    //{
        //Debug.Log("look");
        //input = value.Get<Vector2>();
    //}
}
