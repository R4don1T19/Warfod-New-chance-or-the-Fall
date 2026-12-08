using UnityEngine;

public class MinigameDetect : MonoBehaviour
{
    [SerializeField] private bool isReady = false;
    [SerializeField] private MinigameNewsPaper newspaper;
    [SerializeField] private GameObject CutSceneToOn;

    private string ZoneID => gameObject.name;

    private void Update()
    {
        // Пока мы в зоне, шлем сигнал
        if (isReady)
            IconsUIEventTrigger.OnChangeIconUI(ZoneID, "Minigame");

        if (isReady && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(MinigameManager.Instance.StartMiniGame(newspaper, CutSceneToOn));
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("MG"))
        {
            isReady = true;
            CutSceneToOn = collision.GetComponent<MinigameObject>().CutSceneToOn;
            newspaper = collision.GetComponent<MinigameObject>().newspaper;

            IconsUIEventTrigger.OnChangeIconUI(ZoneID, "Minigame"); // Мгновенный отклик
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("MG"))
        {
            isReady = false;
            newspaper = null;
            CutSceneToOn = null;

            IconsUIEventTrigger.OnChangeIconUI(ZoneID, "Empty"); // Мгновенный отклик
        }
    }
}