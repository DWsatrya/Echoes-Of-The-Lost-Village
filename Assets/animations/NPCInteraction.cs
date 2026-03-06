using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    public DialogManager dialogManager;

    void OnMouseDown()
    {
        dialogManager.StartDialog();
    }
}
