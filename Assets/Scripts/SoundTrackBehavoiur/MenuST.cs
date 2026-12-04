using UnityEngine;
using System.Collections;
public class MenuST : MonoBehaviour
{
    [SerializeField] AudioSource music;

    public IEnumerator FadeMusic(float duration)
    {
        float startVolume = music.volume;
        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            music.volume = Mathf.Lerp(startVolume, 0f, time / duration);
            yield return null;
        }

        music.volume = 0f;
        music.Stop();
    }
}
