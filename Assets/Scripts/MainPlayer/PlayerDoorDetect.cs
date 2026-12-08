using UnityEngine;

public class PlayerDoorDetect : MonoBehaviour
{
    internal string ToID;
    internal string FromID;
    internal string SceneToLoad;
    internal bool readyToEnter = false;

    private string ZoneID => gameObject.name;

    private void Update()
    {
        // Пока мы в зоне, шлем сигнал
        if (readyToEnter)
            IconsUIEventTrigger.OnChangeIconUI(ZoneID, "Door");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Door"))
        {
            if (!other.GetComponentInChildren<LocationsDoorID>().IsAbleToEnter) return;
            readyToEnter = true;
            ToID = other.GetComponentInChildren<LocationsDoorID>().ToID;
            FromID = other.GetComponentInChildren<LocationsDoorID>().ToID;
            SceneToLoad = other.GetComponentInChildren<LocationsDoorID>().SceneToLoad;

            IconsUIEventTrigger.OnChangeIconUI(ZoneID, "Door"); // Мгновенный отклик
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Door"))
        {
            readyToEnter = false;
            ToID = null;
            FromID = null;
            SceneToLoad = null;

            IconsUIEventTrigger.OnChangeIconUI(ZoneID, "Empty"); // Мгновенный отклик
        }
    }
}