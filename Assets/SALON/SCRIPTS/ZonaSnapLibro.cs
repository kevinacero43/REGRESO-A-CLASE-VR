
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages a book snap zone in the XR environment.
/// Detects matching books, displays placement previews,
/// animates the snapping process, and notifies the game manager
/// when a book is successfully placed.
/// </summary>
public class ZonaSnapLibro : MonoBehaviour
{
    [Header("Identificación")]
    public string identificadorEsperado = "Libro01";

    [Header("Punto de encaje")]
    public Transform puntoEncaje;

    [Header("Elementos visuales")]
    public GameObject resaltadoZona;
    public GameObject siluetaLibro;

    [Header("Animación")]
    [Min(0.05f)]
    public float duracionEncaje = 0.35f;

    [Header("Sonido")]
    public AudioSource fuenteAudio;
    public AudioClip sonidoEncaje;

    [Header("Administrador del juego")]
    public AdministradorJuegoLibros administradorJuego;

    /// <summary>
    /// Stores books currently detected inside the snap zone
    /// to prevent duplicate entries.
    /// </summary>
    private readonly HashSet<LibroEncajable> librosDentro =
        new HashSet<LibroEncajable>();

    private LibroEncajable libroEnPrevisualizacion;

    private bool ocupado;
    private bool encajando;

    /// <summary>
    /// Initializes the snap zone with its visual indicators hidden.
    /// </summary>
    private void Awake()
    {
        ActualizarElementosVisuales(false);
    }

    /// <summary>
    /// Detects books entering the trigger area and registers
    /// those matching the expected book identifier.
    /// </summary>
    /// <param name="otro">The collider entering the trigger.</param>
    private void OnTriggerEnter(Collider otro)
    {
        LibroEncajable libro =
            otro.GetComponentInParent<LibroEncajable>();

        if (libro == null)
            return;

        if (libro.identificadorLibro != identificadorEsperado)
            return;

        librosDentro.Add(libro);
    }

    /// <summary>
    /// Removes a book from the detected collection
    /// when its collider exits the snap zone.
    /// </summary>
    /// <param name="otro">The collider leaving the trigger.</param>
    private void OnTriggerExit(Collider otro)
    {
        LibroEncajable libro =
            otro.GetComponentInParent<LibroEncajable>();

        if (libro == null)
            return;

        librosDentro.Remove(libro);
    }

    /// <summary>
    /// Checks whether a specific book is currently
    /// registered inside this snap zone.
    /// </summary>
    /// <param name="libro">The book to check.</param>
    /// <returns>True if the book is inside the zone; otherwise, false.</returns>
    public bool ContieneLibro(LibroEncajable libro)
    {
        return libro != null && librosDentro.Contains(libro);
    }

    /// <summary>
    /// Displays the placement highlight and book silhouette
    /// when a matching book is selected during gameplay.
    /// </summary>
    /// <param name="libro">The book requesting the placement preview.</param>
    public void MostrarPrevisualizacion(LibroEncajable libro)
    {
        if (!PuedeInteractuar() || libro == null)
            return;

        if (ocupado || encajando)
            return;

        if (libro.identificadorLibro != identificadorEsperado)
            return;

        libroEnPrevisualizacion = libro;
        ActualizarElementosVisuales(true);
    }

    /// <summary>
    /// Hides the placement preview when the associated book
    /// is released outside the snap zone.
    /// </summary>
    /// <param name="libro">The book associated with the preview.</param>
    public void OcultarPrevisualizacion(LibroEncajable libro)
    {
        if (libroEnPrevisualizacion != libro)
            return;

        if (ocupado || encajando)
            return;

        libroEnPrevisualizacion = null;
        ActualizarElementosVisuales(false);
    }

    /// <summary>
    /// Validates the book and snap zone state before starting
    /// the placement animation. Prepares the book's physics
    /// and prevents simultaneous snapping operations.
    /// </summary>
    /// <param name="libro">The book to snap into its destination.</param>
    public void Encajar(LibroEncajable libro)
    {
        if (!PuedeInteractuar() || libro == null)
            return;

        if (ocupado || encajando)
            return;

        if (puntoEncaje == null)
        {
            Debug.LogError(
                "ZonaSnapLibro: falta asignar Punto Encaje en " +
                gameObject.name
            );
            return;
        }

        if (libro.identificadorLibro != identificadorEsperado)
            return;

        if (!ContieneLibro(libro))
            return;

        encajando = true;
        libroEnPrevisualizacion = libro;

        libro.PrepararEncaje();

        StartCoroutine(AnimarEncaje(libro));
    }

    /// <summary>
    /// Smoothly moves and rotates the book toward the snap point.
    /// Once completed, finalizes placement, plays the snap sound,
    /// and registers the book with the game manager.
    /// </summary>
    /// <param name="libro">The book being animated into position.</param>
    /// <returns>An enumerator used to run the animation as a coroutine.</returns>
    private IEnumerator AnimarEncaje(LibroEncajable libro)
    {
        Transform objeto = libro.transform;

        Vector3 posicionInicial = objeto.position;
        Quaternion rotacionInicial = objeto.rotation;

        Vector3 posicionFinal = puntoEncaje.position;
        Quaternion rotacionFinal = puntoEncaje.rotation;

        float tiempo = 0f;

        while (tiempo < duracionEncaje)
        {
            tiempo += Time.deltaTime;

            float progreso = Mathf.Clamp01(
                tiempo / duracionEncaje
            );

            float suavizado = Mathf.SmoothStep(
                0f,
                1f,
                progreso
            );

            objeto.SetPositionAndRotation(
                Vector3.Lerp(
                    posicionInicial,
                    posicionFinal,
                    suavizado
                ),
                Quaternion.Slerp(
                    rotacionInicial,
                    rotacionFinal,
                    suavizado
                )
            );

            yield return null;
        }

        objeto.SetPositionAndRotation(
            posicionFinal,
            rotacionFinal
        );

        libro.FinalizarEncaje();

        ocupado = true;
        encajando = false;

        ActualizarElementosVisuales(false);
        libroEnPrevisualizacion = null;

        if (fuenteAudio != null && sonidoEncaje != null)
        {
            fuenteAudio.PlayOneShot(sonidoEncaje);
        }

        if (administradorJuego != null)
        {
            administradorJuego.RegistrarLibroColocado(libro);
        }
    }

    /// <summary>
    /// Determines whether the snap zone can process interactions
    /// based on the current game state.
    /// </summary>
    /// <returns>
    /// True if no game manager is assigned or the game is running.
    /// </returns>
    private bool PuedeInteractuar()
    {
        return administradorJuego == null ||
               administradorJuego.PartidaEnCurso;
    }

    /// <summary>
    /// Shows or hides the placement highlight and book silhouette.
    /// </summary>
    /// <param name="mostrar">Whether the visual indicators should be visible.</param>
    private void ActualizarElementosVisuales(bool mostrar)
    {
        if (resaltadoZona != null)
            resaltadoZona.SetActive(mostrar);

        if (siluetaLibro != null)
            siluetaLibro.SetActive(mostrar);
    }

    /// <summary>
    /// Stops active snapping animations, clears detected books,
    /// and restores the snap zone to its initial state.
    /// </summary>
    public void ReiniciarZona()
    {
        StopAllCoroutines();

        ocupado = false;
        encajando = false;
        libroEnPrevisualizacion = null;

        librosDentro.Clear();

        ActualizarElementosVisuales(false);
    }
}
