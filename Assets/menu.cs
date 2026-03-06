using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Mulai(string namescene)
    {
        SceneManager.LoadScene(namescene);
    }

    public void lanjut(string namescene)
    {
        SceneManager.LoadScene(namescene);
    }
    public void Keluar()
    {
        Application.Quit();
        Debug.Log("Selesai");
    }


}