using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI dialogueText;  // Assign DialogueText here
    public GameObject dialogueBox;        // Assign DialogueBox here (panel background)

    [Header("Dialogue Lines")]
    [TextArea(2, 5)] public string[] tutorialLines;
    [TextArea(2, 5)] public string[] level1Lines;
    [TextArea(2, 5)] public string[] level2Lines;

    private string[] currentLines;
    private int currentLine = 0;
    private bool dialogueLocked = false;

    void Start()
    {
        string scene = SceneManager.GetActiveScene().name;

        if (scene == "Tutorial")
            currentLines = tutorialLines;
        else if (scene == "Level1")
            currentLines = level1Lines;
        else if (scene == "Level2")
            currentLines = level2Lines;
        else
            currentLines = null;

        if (currentLines != null && currentLines.Length > 0)
        {
            dialogueBox.SetActive(true);
            DisplayLine();
        }
        else
        {
            dialogueBox.SetActive(false);
        }
    }

    void Update()
    {
        // Optional: handle advancing dialogue with Z key here or in Player script
    }

    public void AdvanceDialogue()
    {
        if (dialogueLocked || currentLines == null)
            return;

        currentLine++;

        if (currentLine < currentLines.Length)
        {
            DisplayLine();
        }
        else
        {
            EndDialogue();
        }
    }

    private void DisplayLine()
    {
        dialogueText.text = currentLines[currentLine];

        // Lock dialogue in tutorial for keys Q and P lines
        if (SceneManager.GetActiveScene().name == "Tutorial")
        {
            string line = currentLines[currentLine].ToLower();
            if (line.Contains("give it a try") && line.Contains("q"))
            {
                LockDialogue("Q");
            }
            else if (line.Contains("press the p key"))
            {
                LockDialogue("P");
            }
            else
            {
                dialogueLocked = false;
            }
        }
    }

    public void LockDialogue(string key)
    {
        dialogueLocked = true;
        Debug.Log($"Dialogue locked until player presses {key}");
    }

    public void UnlockDialogue(string key)
    {
        if (!dialogueLocked)
            return;

        string current = currentLines[currentLine].ToLower();
        if ((key == "Q" && current.Contains("q")) || (key == "P" && current.Contains("p")))
        {
            dialogueLocked = false;
            AdvanceDialogue();
        }
    }

    private void EndDialogue()
    {
        dialogueText.text = "";
        dialogueBox.SetActive(false);
    }

    public bool IsLocked()
    {
        return dialogueLocked;
    }
}
