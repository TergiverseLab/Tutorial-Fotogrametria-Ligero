using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Trigger todo-en-uno: al entrar el jugador en la zona,
/// reproduce una secuencia de subtítulos (cada uno con su duración y fades)
/// y/o reproduce un audio.
///
/// CONFIGURACIÓN:
/// 1. Crea un GameObject vacío
/// 2. Añade un Box Collider y marca "Is Trigger"
/// 3. Añade este script
/// 4. Para subtítulos: arrastra el Text de tu Canvas al campo "Subtitle UI"
///    y añade líneas en "Subtitle Lines" (puedes añadir tantas como quieras con +)
/// 5. Para audio: arrastra tu archivo de audio (mp3/wav/ogg) al campo "Audio Clip"
/// 6. El jugador debe llamarse "player" o tener tag "Player"
/// </summary>

[System.Serializable]
public class SubtitleLine
{
    [TextArea(1, 3)]
    [Tooltip("Texto del subtítulo")]
    public string text = "";

    [Tooltip("Segundos que se mantiene en pantalla (sin contar fades)")]
    public float duration = 3f;

    [Tooltip("Segundos para aparecer gradualmente")]
    public float fadeIn = 0.5f;

    [Tooltip("Segundos para desaparecer gradualmente")]
    public float fadeOut = 0.5f;
}

public class SimpleZoneTrigger : MonoBehaviour
{
    [Header("=== SUBTITULOS ===")]
    [Tooltip("Arrastra aquí el componente Text de tu Canvas")]
    public Text subtitleUI;

    [Tooltip("Lista de líneas de subtítulos. Pulsa + para añadir más.")]
    public SubtitleLine[] subtitleLines;

    [Header("=== AUDIO ===")]
    [Tooltip("Arrastra aquí tu archivo de audio (mp3, wav, ogg)")]
    public AudioClip audioClip;

    [Tooltip("Volumen del audio (0 a 1)")]
    [Range(0f, 1f)]
    public float audioVolume = 1f;

    [Tooltip("Segundos para que el audio suba de volumen al entrar")]
    public float audioFadeIn = 1f;

    [Tooltip("Si el audio debe sonar en bucle (música ambiente)")]
    public bool audioLoop = false;

    [Header("=== OPCIONES ===")]
    [Tooltip("Si está activado, el trigger se desactiva tras la primera vez")]
    public bool soloUnaVez = true;

    [Tooltip("Nombre del objeto del jugador (Molleindustria usa 'player')")]
    public string nombreJugador = "player";

    private bool yaActivado = false;
    private AudioSource audioSource;
    private Coroutine subtitleRoutine;
    private Coroutine audioRoutine;

    void Awake()
    {
        // Crear AudioSource automáticamente si hay clip
        if (audioClip != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = audioClip;
            audioSource.playOnAwake = false;
            audioSource.loop = audioLoop;
            audioSource.volume = 0f;
            audioSource.spatialBlend = 0f; // 2D
        }
    }

    void Start()
    {
        // Subtítulo invisible al inicio
        if (subtitleUI != null)
        {
            Color c = subtitleUI.color;
            subtitleUI.color = new Color(c.r, c.g, c.b, 0f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        bool esJugador = (other.gameObject.name == nombreJugador) || other.CompareTag("Player");
        if (!esJugador) return;
        if (soloUnaVez && yaActivado) return;

        yaActivado = true;

        if (subtitleUI != null && subtitleLines != null && subtitleLines.Length > 0)
        {
            if (subtitleRoutine != null) StopCoroutine(subtitleRoutine);
            subtitleRoutine = StartCoroutine(MostrarSubtitulos());
        }

        if (audioSource != null && audioClip != null)
        {
            if (audioRoutine != null) StopCoroutine(audioRoutine);
            audioRoutine = StartCoroutine(ReproducirAudio());
        }
    }

    private IEnumerator MostrarSubtitulos()
    {
        Color baseColor = subtitleUI.color;

        foreach (SubtitleLine line in subtitleLines)
        {
            if (string.IsNullOrEmpty(line.text)) continue;

            subtitleUI.text = line.text;

            // FADE IN
            float t = 0f;
            while (t < line.fadeIn)
            {
                t += Time.deltaTime;
                float alpha = Mathf.Clamp01(t / Mathf.Max(line.fadeIn, 0.001f));
                subtitleUI.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
                yield return null;
            }
            subtitleUI.color = new Color(baseColor.r, baseColor.g, baseColor.b, 1f);

            // MOSTRAR
            yield return new WaitForSeconds(line.duration);

            // FADE OUT
            t = 0f;
            while (t < line.fadeOut)
            {
                t += Time.deltaTime;
                float alpha = 1f - Mathf.Clamp01(t / Mathf.Max(line.fadeOut, 0.001f));
                subtitleUI.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
                yield return null;
            }
            subtitleUI.color = new Color(baseColor.r, baseColor.g, baseColor.b, 0f);
        }

        subtitleUI.text = "";
    }

    private IEnumerator ReproducirAudio()
    {
        audioSource.volume = 0f;
        audioSource.Play();

        float t = 0f;
        while (t < audioFadeIn)
        {
            t += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(0f, audioVolume, t / Mathf.Max(audioFadeIn, 0.001f));
            yield return null;
        }
        audioSource.volume = audioVolume;
    }
}
