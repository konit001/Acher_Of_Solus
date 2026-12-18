using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueTrigger : EventTrigger
{
    public string dialogueId;

    [Header("Dialogue Bar")]
    public GameObject dialogueBar;
    public TextMeshProUGUI dialogueText;
    public CharacterData[] characters;
    public bool showSpeakerName = true;
    public bool stopTimeGame;
    public float typingSpeed = 0.05f;
    public float lineDelay = 2f;

    [Header("Task")]
    public TasksData task; // Given when this dialogue ends

    private Coroutine typeCoroutine;
    private Coroutine showCoroutine;

    private void Awake()
    {
        group.alpha = 0;
    }

    public override void playEvent(GameObject other)
    {
        if (typeCoroutine != null) return;

        DialogueLine[] lines = DialogueLoader.instance.GetLines(dialogueId);
        if (lines.Length == 0) return;

        dialogueBar.SetActive(true);
        showCoroutine = StartCoroutine(Show());
        typeCoroutine = StartCoroutine(TypeLines(lines));
    }

    IEnumerator TypeLines(DialogueLine[] lines)
    {
        foreach (DialogueLine line in lines)
        {
            dialogueText.text = "";

            if (showSpeakerName)
            {
                CharacterData speaker = System.Array.Find(characters, data => data.id == line.speaker);
                string speakerName = speaker != null ? speaker.displayName : line.speaker;

                dialogueText.text = $"<b>{speakerName}:</b> ";
            }

            foreach (char c in line.text)
            {
                dialogueText.text += c;
                yield return new WaitForSeconds(typingSpeed);
            }

            yield return new WaitForSeconds(lineDelay);
        }

        if (showCoroutine != null) StopCoroutine(showCoroutine);

        yield return Hide();

        if (task != null) FindFirstObjectByType<Tasks>(FindObjectsInactive.Include).addTask(task);
        if (eventAfterThis != null) eventAfterThis.playEvent(gameObject);
        Destroy(this);
    }
}
