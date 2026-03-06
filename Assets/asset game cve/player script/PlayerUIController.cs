using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerUIController : MonoBehaviour
{
    [Header("Health UI")]
    public TextMeshProUGUI healthText;

    [Header("Game Over")]
    public GameObject gameOverPanel;
    public Button menuButton;
    public Button respawnButton;

    [Header("Control Buttons")]
    public GameObject controlPanel; // PANEL berisi left/right/jump/attack

    void Start()
    {
        gameOverPanel?.SetActive(false);
        controlPanel?.SetActive(true);

        menuButton?.onClick.AddListener(GoToMenu);
        respawnButton?.onClick.AddListener(Respawn);
    }

    public void UpdateHealth(int current)
    {
        if (healthText != null)
            healthText.text = current.ToString();
    }

    public void ShowGameOver()
    {
        gameOverPanel?.SetActive(true);
    }

    public void HideControlButtons()
    {
        controlPanel?.SetActive(false);
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("menu utama");
    }

    public void Respawn()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
