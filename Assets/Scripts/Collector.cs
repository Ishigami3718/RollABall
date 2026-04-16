using UnityEngine;

public class Collector : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        ParticleSystem ps = GetComponentInChildren<ParticleSystem>();
        AudioSource audioSource = GetComponent<AudioSource>();
        if (other.gameObject.CompareTag("Player"))
        {
            ParticleSystem newPs = Instantiate(ps, other.transform.position, Quaternion.identity);
            newPs.Play();
            Destroy(newPs.gameObject, ps.main.duration);
            AudioSource.PlayClipAtPoint(audioSource.clip, other.transform.position);
            Destroy(this.gameObject);
            GameManager.Instance.IncreaseScore();
            GameManager.Instance.SpawnAfterDestroy();
            GameManager.Instance.SetCountText();
        }
    }
}
