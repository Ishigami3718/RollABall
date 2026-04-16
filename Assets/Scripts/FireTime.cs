using UnityEngine;

public class FireTime : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject fireEffect; 
    public float interval = 4.0f; 

    private float timer = 0;
    private bool isActive = true;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer = 0;
            isActive = !isActive;

            if (fireEffect != null)
            {
                fireEffect.SetActive(isActive);
            }
        }
    }
}
