using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class DialogLine
{
    public string characterName;
    [TextArea(3, 5)]
    public string dialogText;
    public Sprite characterSprite;
}

public class DialogManager : MonoBehaviour
{
    public GameObject dialogPanel;
    public GameObject controlPanel; // PANEL TOMBOL GERAK
    public Image characterImage;
    public TMP_Text nameText;
    public TMP_Text dialogText;

    public DialogLine[] dialogLines;
    private int index;

    void Start()
    {
        dialogPanel.SetActive(false);
    }

    public void StartDialog()
    {
        index = 0;
        dialogPanel.SetActive(true);

        // MATIKAN TOMBOL GERAK
        if (controlPanel != null)
            controlPanel.SetActive(false);

        ShowDialog();
    }

    public void NextDialog()
    {
        index++;

        if (index < dialogLines.Length)
        {
            ShowDialog();
        }
        else
        {
            EndDialog();
        }
    }

    void EndDialog()
    {
        dialogPanel.SetActive(false);

        // NYALAKAN LAGI TOMBOL GERAK
        if (controlPanel != null)
            controlPanel.SetActive(true);
    }

    void ShowDialog()
    {
        nameText.text = dialogLines[index].characterName;
        dialogText.text = dialogLines[index].dialogText;
        characterImage.sprite = dialogLines[index].characterSprite;
    }
}
