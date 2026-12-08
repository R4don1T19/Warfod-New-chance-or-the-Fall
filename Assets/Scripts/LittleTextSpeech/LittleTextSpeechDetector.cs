using UnityEngine;

public class LittleTextSpeechDetector : MonoBehaviour
{
    public bool IsReady { get; private set; }
    public LittleTextSpeechGraph LTS;
    public GameObject LTSObject;

    private string ZoneID => gameObject.name;

    private void Update()
    {
        // Пока мы в зоне, шлем сигнал
        if (IsReady)
            IconsUIEventTrigger.OnChangeIconUI(ZoneID, "LTS");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("LTS"))
        {
            IsReady = true;
            LTS = collision.GetComponent<LittleTextSpeechObject>().graph;
            LTSObject = collision.gameObject;

            IconsUIEventTrigger.OnChangeIconUI(ZoneID, "LTS"); // Мгновенный отклик
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("LTS"))
        {
            IsReady = false;
            LTS = null;
            LTSObject = null;

            IconsUIEventTrigger.OnChangeIconUI(ZoneID, "Empty"); // Мгновенный отклик
        }
    }
}