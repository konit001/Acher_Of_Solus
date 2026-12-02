using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Dialogue : MonoBehaviour
{
    public static Dialogue instance;

    [Header("UI")]
    public GameObject dialogueUi;
    public Image player;
    public Image Other;
    public Color speakingColor = Color.white;
    public Color idleColor = Color.gray;
    public GameObject playerNameUi;
    public TextMeshProUGUI playerName;
    public GameObject OtherNameUi;
    public TextMeshProUGUI OtherName;
    public TextMeshProUGUI dialogueText;


    [Header("Characters")]
    public CharacterData[] characters;
    public DialogueLine[] dialogueLines;
    private int index;
    private float typingSpeed = 0.05f;
    public bool isActive = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        dialogueText.text = "";
    }

    void Update()
    {
        if (isActive)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (dialogueText.text == dialogueLines[index].text)
                {
                    nextLine();
                }
                else
                {
                    StopAllCoroutines();
                    dialogueText.text = dialogueLines[index].text;
                }
            }
        }
    }

    public void startDialogue(DialogueLine[] lines)
    {
        DialogueLine firstOtherLine = System.Array.Find(lines, line => line.speaker != "player");

        if (firstOtherLine != null)
        {
            CharacterData other = System.Array.Find(characters, data => data.id == firstOtherLine.speaker);

            if (other != null)
            {
                Other.sprite = other.portrait;
                OtherName.text = other.displayName;
            }
        }

        dialogueLines = lines;
        isActive = true;
        index = 0;
        dialogueText.text = "";

        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        DialogueLine line = dialogueLines[index];

        bool isPlayerSpeaking = line.speaker == "player";
        Image portraitImage = isPlayerSpeaking ? player : Other;
        TextMeshProUGUI nameText = isPlayerSpeaking ? playerName : OtherName;

        playerNameUi.SetActive(isPlayerSpeaking);
        OtherNameUi.SetActive(!isPlayerSpeaking);

        CharacterData speaker = System.Array.Find(characters, data => data.id == line.speaker);

        if (speaker != null)
        {
            portraitImage.sprite = speaker.portrait;
            nameText.text = speaker.displayName;
        }
        player.color = isPlayerSpeaking ? speakingColor : idleColor;
        Other.color = isPlayerSpeaking ? idleColor : speakingColor;


        foreach (char c in line.text.ToCharArray())
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    public void nextLine()
    {
        if (index < dialogueLines.Length - 1)
        {
            index++;
            dialogueText.text = "";
            StartCoroutine(TypeLine());
        }
        else
        {
            HideDialogueUI();
            dialogueText.text = "";
            isActive = false;
        }
    }

    public void ShowDialogueUI()
    {
        dialogueUi.SetActive(true);
    }
    public void HideDialogueUI()
    {
        dialogueUi.SetActive(false);
    }
}
