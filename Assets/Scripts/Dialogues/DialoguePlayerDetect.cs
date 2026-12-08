using UnityEngine;

public class DialoguePlayerDetect : MonoBehaviour
{
    public GameObject DialogueObject => dialogueObject;
    [SerializeField] private DialoguesGraph CurrentDialogue;
    [SerializeField] private bool ReadyToTalk = false;
    [SerializeField] private GameObject dialogueObject;

    private string ZoneID => gameObject.name;

    private void Update()
    {
        // Пока мы в зоне, шлем сигнал
        if (ReadyToTalk)
            IconsUIEventTrigger.OnChangeIconUI(ZoneID, "Dialogue");

        if (GameplayLock.Instance.IsBusy) return;

        if (DialogueManager.Instance.TimeToEndDialogue)
        {
            if (Input.GetKeyDown(KeyCode.E))
                DialogueManager.Instance.EndDialogue(dialogueObject);
        }
        else if (ReadyToTalk)
        {
            if (DialogueManager.Instance.TypeCoroutine != null) return;
            if (Input.GetKeyDown(KeyCode.E))
                DialogueManager.Instance.StartDialogue(CurrentDialogue);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("DialogueObject"))
        {
            dialogueObject = collision.gameObject;
            CurrentDialogue = collision.GetComponent<DialogueObject>().Dialogue;
            ReadyToTalk = true;

            IconsUIEventTrigger.OnChangeIconUI(ZoneID, "Dialogue"); // Мгновенный отклик
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("DialogueObject"))
        {
            dialogueObject = null;
            CurrentDialogue = null;
            ReadyToTalk = false;

            IconsUIEventTrigger.OnChangeIconUI(ZoneID, "Empty"); // Мгновенный отклик
        }
    }
}