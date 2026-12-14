using System.Collections;
using UnityEngine;

/// <summary>
/// Шаг катсцены: проигрывает звук (или несколько с повтором) и ждёт заданное время.
///
/// Один компонент закрывает оба случая:
///   * стук в дверь — Count = 3, Interval = 0.25, клип knock
///   * закрытие двери — Count = 1, Delay Before = 0.4, клип door_close
///
/// Кладётся на объект катсцены и перетаскивается в список Steps у CutSceneMain.
/// Звук идёт через SfxManager, который живёт между сценами, поэтому SceneChangeStep
/// его не обрывает.
/// </summary>
[AddComponentMenu("Warfod/Cutscene/Sfx Step")]
public class SfxStep : CutSceneStep
{
    [Header("Клипы (можно один)")]
    [SerializeField] private AudioClip[] clips;

    [Header("Повторы: стук в дверь — 3 удара с интервалом 0.25")]
    [Range(1, 10)]
    [SerializeField] private int count = 1;

    [SerializeField] private float interval = 0.25f;

    [Header("Тайминги")]
    [Tooltip("Пауза перед первым звуком")]
    [SerializeField] private float delayBefore;

    [Tooltip("Пауза после последнего звука, чтобы катсцена не побежала дальше раньше времени")]
    [SerializeField] private float tailAfter;

    [Header("Звук")]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.8f;

    [SerializeField] private Vector2 pitchRange = new Vector2(0.97f, 1.03f);

    public override IEnumerator Run()
    {
        if (delayBefore > 0f)
            yield return new WaitForSeconds(delayBefore);

        for (int i = 0; i < count; i++)
        {
            SfxManager.PlayRandomClip(clips, volume, pitchRange);

            if (i < count - 1 && interval > 0f)
                yield return new WaitForSeconds(interval);
        }

        if (tailAfter > 0f)
            yield return new WaitForSeconds(tailAfter);
    }
}
