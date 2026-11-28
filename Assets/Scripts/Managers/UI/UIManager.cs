using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] private TextMeshProUGUI levelText;
    public GameObject pausePanel;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public IEnumerator ShowLevelText(string levelName)
    {
        levelText.text = $"Level {levelName}";
        levelText.gameObject.SetActive(true);
        yield return new WaitForSeconds(3f);
        levelText.gameObject.SetActive(false);
    }
}
