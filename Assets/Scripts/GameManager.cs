using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    const uint collectiblesCount = 5;
    public static GameManager Instance;
    public int score = 0;
    public GameObject collectiblePrefab; 
    public GameObject ground;      
    public TextMeshProUGUI countText;
    public TextMeshProUGUI bestScore;
    public TextMeshProUGUI currentScore;
    public Image gameOverPanel;
    float volume;
    bool isMusicOn;
    public AudioSource music;

    private void Awake()
    {
        Instance = this; 
    }

    public void IncreaseScore() => score++;

    void Start()
    {
        SpawnObjects((int)collectiblesCount);
        SetCountText();
        isMusicOn = SettingsManager.Instance.isMusicOn;
        volume = SettingsManager.Instance.musicVolume;
        music.volume = volume;
        music.enabled = isMusicOn;
    }

    public void SetCountText()
    {
        countText.text = "Count: " + score.ToString();
    }
    void SpawnObjects(int count)

    {

        Renderer rend = ground.GetComponent<Renderer>();

        Vector3 center = rend.bounds.center;

        float width = rend.bounds.size.x;

        float length = rend.bounds.size.z;



        for (int i = 0; i < count; i++)

        {

            float randomX = Random.Range(center.x - width / 2 + 2f, center.x + width / 2 - 2f);

            float randomZ = Random.Range(center.z - length / 2 + 2f, center.z + length / 2 - 2f);



            float spawnY = 0.5f;



            Vector3 spawnPos = new Vector3(randomX, spawnY, randomZ);

            Instantiate(collectiblePrefab, spawnPos, Quaternion.identity);

        }

    }

    public void SpawnAfterDestroy() => SpawnObjects(1);
    void SaveBestScore()
    {
        if(score > PlayerPrefs.GetInt("BestScore")) PlayerPrefs.SetInt("BestScore", score);
        PlayerPrefs.Save();
    }

    void FinalScore()
    {
        SaveBestScore();
        countText.gameObject.SetActive(false);
        gameOverPanel.gameObject.SetActive(true);
        bestScore.text = "Best Score: " + PlayerPrefs.GetInt("BestScore").ToString();
        currentScore.text = "Current Score: " + score.ToString();
    }

    public void GameOver(GameObject player)
    {
        FinalScore();
        Destroy(player);
    }
}
