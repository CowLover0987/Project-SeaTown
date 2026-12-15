using UnityEngine;
using TMPro;

public class DialogueComponent : MonoBehaviour
{
    [Header("Text Boxes")]
    public TMP_Text characterName;
    public TMP_Text dialogueText;

    [Header("Components")]
    public GameObject dialogueUI;
    public NPCChecker npcChecker;
    public GameObject player;

    [Header("Dialogue")]
    public DialogueObject dialogueContent;

    public void StartDialogue()
    {
        if (dialogueContent != null)
        {
            dialogueUI.SetActive(true);
            characterName.text = dialogueContent.NPCname;
            dialogueText.text = dialogueContent.dialogueText;
        }
        else
        {
            Debug.LogWarning("Dialogue content is not assigned for " + gameObject.name);
        }
    }

    public void EndDialogue()
    {
        dialogueUI.SetActive(false);

        if (characterName.text == "Octavia")
        {
            player.GetComponent<PlayerMovement>().ActivateBabyOcto();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            npcChecker.CurrentNpcsInRange = GetComponent<Collider>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            npcChecker.CurrentNpcsInRange = null;
        }
    }
}
