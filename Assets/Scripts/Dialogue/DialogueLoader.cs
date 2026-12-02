using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class DialogueLine
{
    public string speaker;
    public string text;
}

[Serializable]
public class DialogueEntry
{
    public string id;
    public DialogueLine[] lines;
}

[Serializable]
public class DialogueDatabase
{
    public DialogueEntry[] dialogues;
}

public class DialogueLoader : MonoBehaviour
{
    public static DialogueLoader instance;
    public List<TextAsset> dialogueJson;
    private Dictionary<string, DialogueLine[]> dialogueDict;


    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            LoadDialogues();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void LoadDialogues()
    {
        dialogueDict = new Dictionary<string, DialogueLine[]>();

        if (dialogueJson == null)
        {
            return;
        }

        foreach (TextAsset jsonFile in dialogueJson)
        {
            if (jsonFile == null)
            {
                continue;
            }

            DialogueDatabase db = JsonUtility.FromJson<DialogueDatabase>(jsonFile.text);

            if (db == null || db.dialogues == null)
            {
                continue;
            }

            foreach (DialogueEntry entry in db.dialogues)
            {
                if (!dialogueDict.ContainsKey(entry.id))
                {
                    dialogueDict.Add(entry.id, entry.lines);
                }
            }
        }
    }

    public DialogueLine[] GetLines(string id)
    {
        if (dialogueDict.TryGetValue(id, out DialogueLine[] lines))
        {
            return lines;
        }

        return new DialogueLine[0];
    }
}
