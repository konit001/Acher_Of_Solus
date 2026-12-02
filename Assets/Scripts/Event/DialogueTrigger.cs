using UnityEngine;
using System.Collections;
using TMPro;

public class DialogueTrigger : EventTrigger
{
    public string dialogueId;
    public EventTrigger eventAfterDialogue;

    [Header("Dialogue Bar")]
    public GameObject dialogueBar;
    public TextMeshProUGUI dialogueText;
    public CharacterData[] characters;
    public float typingSpeed = 0.05f;
    public float lineDelay = 2f;

    IEnumerator OnTriggerEnter2D(Collider2D other)
    {
        yield break;
    }
}