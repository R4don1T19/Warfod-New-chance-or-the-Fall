using UnityEngine;

/// <summary>
/// Шаги игрока. Вешается на тот же объект, где лежит PlayerBaseMovement.
///
/// Шаг срабатывает по пройденному расстоянию, а не по таймеру: идёшь быстрее — шаги чаще,
/// стоишь — тишина. Пока игрок заблокирован (диалог, интеракция), шагов нет.
/// </summary>
[AddComponentMenu("Warfod/Footstep Sfx")]
[RequireComponent(typeof(PlayerBaseMovement))]
public class FootstepSfx : MonoBehaviour
{
    [Header("Клипы шагов (2–4 варианта одного шага)")]
    [SerializeField] private AudioClip[] steps;

    [Header("Ритм")]
    [Tooltip("Один шаг на каждые N единиц пройденного пути. Уменьшить — шаги чаще.")]
    [SerializeField] private float stepDistance = 1.1f;

    [Tooltip("Минимальная пауза между шагами: страховка от дрожания на месте")]
    [SerializeField] private float minInterval = 0.16f;

    [Tooltip("Прыжок позиции больше этого — считаем телепортом (переход между локациями)")]
    [SerializeField] private float teleportDistance = 2f;

    [Header("Звук")]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.35f;

    [SerializeField] private Vector2 pitchRange = new Vector2(0.94f, 1.06f);

    private float travelled;
    private float lastStepTime;
    private Vector3 lastPosition;
    private int variant;

    private void Start()
    {
        lastPosition = transform.position;
    }

    private void Update()
    {
        PlayerBaseMovement player = PlayerBaseMovement.Instance;

        if (player == null || !player.enabled)
        {
            ResetTracking();
            return;
        }

        Vector3 current = transform.position;
        float dx = Mathf.Abs(current.x - lastPosition.x);

        // Переход между локациями: позицию меняют мгновенно, шаг при этом не нужен
        if (dx > teleportDistance)
        {
            lastPosition = current;
            travelled = 0f;
            return;
        }

        travelled += dx;
        lastPosition = current;

        if (travelled < stepDistance) return;
        if (Time.time - lastStepTime < minInterval) return;

        travelled = 0f;
        lastStepTime = Time.time;
        PlayStep();
    }

    private void ResetTracking()
    {
        lastPosition = transform.position;
        travelled = 0f;
    }

    private void PlayStep()
    {
        if (steps == null || steps.Length == 0) return;

        // чередуем варианты, чтобы «левая» и «правая» не звучали одинаково
        AudioClip clip = steps[variant % steps.Length];
        variant++;

        SfxManager.PlayClip(clip, volume, Random.Range(pitchRange.x, pitchRange.y));
    }
}
