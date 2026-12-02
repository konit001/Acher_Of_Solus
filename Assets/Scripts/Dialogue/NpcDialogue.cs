using UnityEngine;
public class NpcDialogue : MonoBehaviour, IInteractable
{
    public string[] dialogueIds;
    public bool repeatLastLine = true;
    private int currentIndex = 0;
    void AdvanceIndex()
    {
        if (currentIndex < dialogueIds.Length - 1) currentIndex++;
        else if (!repeatLastLine) currentIndex = 0;
    }

    public void OnInteract(GameObject interactor)
    {
        if (Dialogue.instance != null && Dialogue.instance.isActive) return;
        if (dialogueIds == null || dialogueIds.Length == 0) return;
        string id = dialogueIds[currentIndex];
        
        DialogueLine[] lines = DialogueLoader.instance.GetLines(id);

        if (lines.Length == 0) return;
        Dialogue.instance.ShowDialogueUI();
        Dialogue.instance.startDialogue(lines);
        AdvanceIndex();
    }
}
