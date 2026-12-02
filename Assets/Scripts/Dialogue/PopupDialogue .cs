using System.Collections;
using TMPro;
using UnityEngine;

public class PopupDialogue : MonoBehaviour, IInteractable
{
    public string[] dialogueIds;
    public bool repeatLastLine = true;

    [Header("Popup")]
    public GameObject popupUi;
    public TMP_Text popupText;
    public float typingSpeed = 0.05f;
    public float showTime = 2f;

    private int currentIndex = 0;
    private bool isShowing = false;

    void Start()
    {
        popupUi.SetActive(false);
    }

    public void OnInteract(GameObject interactor)
    {
        if (isShowing) return;
        if (dialogueIds == null || dialogueIds.Length == 0) return;

        DialogueLine[] lines = DialogueLoader.instance.GetLines(dialogueIds[currentIndex]);

        if (lines.Length == 0) return;

        StartCoroutine(ShowLines(lines));

        if (currentIndex < dialogueIds.Length - 1) currentIndex++;
        else if (!repeatLastLine) currentIndex = 0;
    }

    IEnumerator ShowLines(DialogueLine[] lines)
    {
        isShowing = true;
        popupUi.SetActive(true);

        foreach (DialogueLine line in lines)
        {
            popupText.text = "";

            foreach (char c in line.text)
            {
                popupText.text += c;
                yield return new WaitForSeconds(typingSpeed);
            }

            yield return new WaitForSeconds(showTime);
        }

        popupUi.SetActive(false);
        isShowing = false;
    }
}