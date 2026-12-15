using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class NPCChecker : MonoBehaviour
{
    public GameObject NoNPCPopUp;
    public GameObject dialogueSystem;
    public GameObject EndDialogueButton;

    public GameObject touchScreenControls;
    public GameObject player;

    private void Start()
    {
        NoNPCPopUp.SetActive(false);
        dialogueSystem.SetActive(false);
    }

    public Collider CurrentNpcsInRange;

    public void CheckForNpc()
    {
        if (CurrentNpcsInRange != null)
        {
            // Call the method on the NPC's DialogueComponent to start the dialogue
            DialogueComponent dialogueComponent = CurrentNpcsInRange.GetComponent<DialogueComponent>();
            if (dialogueComponent != null)
            {
                dialogueComponent.StartDialogue();
                player.GetComponent<PlayerController>().canMove = false;

                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(EndDialogueButton);
            }
        }
        else
        {
            StartCoroutine(PopUpTimer());
        }
    }

    public void CloseDialogue()
    {
        if (CurrentNpcsInRange != null)
        {
            DialogueComponent dialogueComponent = CurrentNpcsInRange.GetComponent<DialogueComponent>();
            if (dialogueComponent != null)
            {
                dialogueComponent.EndDialogue();
                player.GetComponent<PlayerController>().canMove = true;
            }
        }
    }

    IEnumerator PopUpTimer()
    {
        NoNPCPopUp.SetActive(true);
        yield return new WaitForSeconds(2);
        NoNPCPopUp.SetActive(false);
    }
}
