using UnityEngine;

public class FireCollision : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")) GameManager.Instance.GameOver(collision.gameObject);
    }
}
