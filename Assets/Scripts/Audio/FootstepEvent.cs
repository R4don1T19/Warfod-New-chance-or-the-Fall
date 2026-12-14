using UnityEngine;

/// <summary>
/// Звук шага, который вызывает сама анимация (Animation Event).
///
/// Куда вешать: на ТОТ ЖЕ объект, где стоит Animator. У игрока Animator лежит
/// на дочернем объекте со спрайтом, а не на корне MainPlayer — анимационные события
/// приходят только компонентам этого объекта.
///
/// Как вызывать: в клипе ходьбы (FrolanWalk) на кадре касания стопы ставится событие
/// с именем метода Footstep. Имя чувствительно к регистру.
///
/// Плюс такого подхода: звук привязан к кадру, поэтому шаги не «плывут» при смене
/// скорости анимации — если ускорить Walk-состояние, события поедут вместе с ним.
/// </summary>
[AddComponentMenu("Warfod/Footstep Event")]
[DisallowMultipleComponent]
public class FootstepEvent : MonoBehaviour
{
    [Header("Клипы (2–4 варианта одного шага)")]
    [SerializeField] private AudioClip[] steps;

    [Header("Звук")]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.35f;

    [SerializeField] private Vector2 pitchRange = new Vector2(0.94f, 1.06f);

    [Tooltip("Чередовать клипы по кругу (левая-правая), а не брать случайный")]
    [SerializeField] private bool alternate = true;

    private int next;

    /// <summary>
    /// Вызывается анимационным событием. Метод должен быть public и без аргументов
    /// (либо с одним параметром int/float/string).
    /// </summary>
    public void Footstep()
    {
        if (steps == null || steps.Length == 0) return;

        AudioClip clip;
        if (alternate)
        {
            clip = steps[next % steps.Length];
            next++;
        }
        else
        {
            clip = steps[Random.Range(0, steps.Length)];
        }

        SfxManager.PlayClip(clip, volume, Random.Range(pitchRange.x, pitchRange.y));
    }

    /// <summary>Сброс чередования — пригодится, если персонаж начинает идти заново.</summary>
    public void ResetAlternation()
    {
        next = 0;
    }
}
