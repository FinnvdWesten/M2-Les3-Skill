using UnityEngine;

public class movement : MonoBehaviour
{
    public float jumpforce = 20f;
    public float speed = 20f;
    public int stamina = 20000;
    public int health = 100;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        if (Input.GetKeyDown(KeyCode.Space) && stamina > 0)
        {
            Jump();
        }

        Vector3 direction = new Vector3(horizontal, 0f, vertical);


        rb.linearVelocity = new Vector3(
            direction.x * speed,
            rb.linearVelocity.y,
            direction.z * speed
        );
        Debug.Log("health: " + health);
    }
    void Jump()
    {
        rb.AddForce(Vector3.up * jumpforce);
    }
}
