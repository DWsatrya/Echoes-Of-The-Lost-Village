using UnityEngine;
using UnityEngine.SceneManagement;  // penting untuk ganti scene

public class GantiSceneSaatSentuh : MonoBehaviour
{
    public string namaSceneTujuan;
    public AudioSource suaraFinish;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // cek apakah yang menyentuh adalah player
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(namaSceneTujuan);
            suaraFinish.Play();
        }
    }
}