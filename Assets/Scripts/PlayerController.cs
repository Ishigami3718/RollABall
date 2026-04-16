using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Rigidbody rb;
    float movementX;
    float movementY;
    public float speed = 10.0f;
    public float jumpForce = 5.0f;
    bool isGrounded = true;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false; 
        }
    }

    private void FixedUpdate()
    {
        Vector3 movementVector = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movementVector*speed);

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
    /*private void OnTriggerEnter(Collider other)
    {
        ParticleSystem ps = other.GetComponentInChildren<ParticleSystem>();
        AudioSource audioSource = other.GetComponent<AudioSource>();
        if (other.gameObject.CompareTag("PickUp"))
        {
            ParticleSystem newPs = Instantiate(ps, other.transform.position,Quaternion.identity);
            Destroy(newPs.gameObject);
            AudioSource.PlayClipAtPoint(audioSource.clip, other.transform.position);
            Destroy(other.gameObject);
        }
    }*/



}
