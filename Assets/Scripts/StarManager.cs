
using UnityEngine;
using TMPro;

public class StarManager : MonoBehaviour
{
    public static StarManager instance;

    public int starCount = 0;

    public TMP_Text starText;

    public GameObject starPrefab;

    public Transform spawnPoint;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        UpdateUI();

        Instantiate(starPrefab, spawnPoint.position,
                    spawnPoint.rotation);
    }

    public void AddStar()
    {
        starCount++;

        UpdateUI();

        Debug.Log("Stars: " + starCount + "/5");
    }

    private void UpdateUI()
    {
        starText.text = "Stars: " + starCount + "/5";
    }
}
