
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Manages the book placement game, including its timer,
/// progress tracking, game states, and user interface.
/// </summary>
public class AdministradorJuegoLibros : MonoBehaviour
{
    [Header("Configuración")]
    public int totalLibros = 5;
    public float tiempoLimite = 90f;

    [Header("Libros y zonas")]
    public LibroEncajable[] libros;
    public ZonaSnapLibro[] zonas;

    [Header("Paneles de interfaz")]
    public GameObject panelMenu;
    public GameObject panelJuego;
    public GameObject panelVictoria;
    public GameObject panelDerrota;
    public GameObject panelCreditos;

    [Header("Botones")]
    public GameObject botonCreditos;

    [Header("Textos de interfaz")]
    public TMP_Text textoContador;
    public TMP_Text textoTemporizador;

    private int librosColocados;
    private float tiempoRestante;

    private bool partidaEnCurso;
    private bool partidaTerminada;

    /// <summary>
    /// Stores registered books to prevent duplicate placement counts.
    /// </summary>
    private readonly HashSet<LibroEncajable> librosRegistrados =
        new HashSet<LibroEncajable>();

    public bool PartidaEnCurso => partidaEnCurso;

    /// <summary>
    /// Initializes the game state and displays the main menu.
    /// </summary>
    private void Start()
    {
        ReiniciarEstadoInicial();
        MostrarMenu();
    }

    /// <summary>
    /// Updates the countdown timer while the game is running.
    /// Ends the game when the time limit is reached.
    /// </summary>
    private void Update()
    {
        if (!partidaEnCurso || partidaTerminada)
            return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            ActualizarInterfaz();
            TerminarPartida(false);
            return;
        }

        ActualizarInterfaz();
    }

    /// <summary>
    /// Starts a new game session, enables book interactions,
    /// and displays the gameplay interface.
    /// </summary>
    public void IniciarJuego()
    {
        ReiniciarEstadoInicial();

        partidaEnCurso = true;
        partidaTerminada = false;

        CambiarPanel(panelMenu, false);
        CambiarPanel(panelJuego, true);
        CambiarPanel(panelVictoria, false);
        CambiarPanel(panelDerrota, false);
        CambiarPanel(panelCreditos, false);

        CambiarPanel(botonCreditos, false);

        if (libros != null)
        {
            foreach (LibroEncajable libro in libros)
            {
                if (libro != null)
                    libro.HabilitarInteraccion(true);
            }
        }

        ActualizarInterfaz();
    }

    /// <summary>
    /// Registers a successfully placed book and checks
    /// whether all required books have been collected.
    /// Each book can only be registered once.
    /// </summary>
    /// <param name="libro">The book placed in its snap zone.</param>
    public void RegistrarLibroColocado(LibroEncajable libro)
    {
        if (!partidaEnCurso || partidaTerminada)
            return;

        if (libro == null || librosRegistrados.Contains(libro))
            return;

        librosRegistrados.Add(libro);
        librosColocados++;

        ActualizarInterfaz();

        if (librosColocados >= totalLibros)
            TerminarPartida(true);
    }

    /// <summary>
    /// Ends the current session, displays the appropriate result panel,
    /// and disables further book interactions.
    /// </summary>
    /// <param name="victoria">
    /// True if all books were placed successfully; false if time ran out.
    /// </param>
    private void TerminarPartida(bool victoria)
    {
        if (partidaTerminada)
            return;

        partidaEnCurso = false;
        partidaTerminada = true;

        CambiarPanel(panelJuego, false);
        CambiarPanel(panelVictoria, victoria);
        CambiarPanel(panelDerrota, !victoria);
        CambiarPanel(panelCreditos, false);

        CambiarPanel(botonCreditos, true);

        if (libros != null)
        {
            foreach (LibroEncajable libro in libros)
            {
                if (libro != null)
                    libro.HabilitarInteraccion(false);
            }
        }
    }

    /// <summary>
    /// Resets the game and returns the player to the main menu.
    /// </summary>
    public void ReiniciarJuego()
    {
        ReiniciarEstadoInicial();
        MostrarMenu();
    }

    /// <summary>
    /// Hides the other interface panels and opens the credits screen.
    /// </summary>
    public void MostrarCreditos()
    {
        CambiarPanel(panelMenu, false);
        CambiarPanel(panelJuego, false);
        CambiarPanel(panelVictoria, false);
        CambiarPanel(panelDerrota, false);

        CambiarPanel(botonCreditos, false);
        CambiarPanel(panelCreditos, true);
    }

    /// <summary>
    /// Resets the game state and returns from the credits screen
    /// to the main menu.
    /// </summary>
    public void VolverDesdeCreditos()
    {
        ReiniciarEstadoInicial();
        MostrarMenu();
    }

    /// <summary>
    /// Restores the initial game state by resetting the timer,
    /// placed book count, snap zones, and book positions.
    /// Book interactions remain disabled until the game starts.
    /// </summary>
    private void ReiniciarEstadoInicial()
    {
        partidaEnCurso = false;
        partidaTerminada = false;

        librosColocados = 0;
        tiempoRestante = tiempoLimite;

        librosRegistrados.Clear();

        if (zonas != null)
        {
            foreach (ZonaSnapLibro zona in zonas)
            {
                if (zona != null)
                    zona.ReiniciarZona();
            }
        }

        if (libros != null)
        {
            foreach (LibroEncajable libro in libros)
            {
                if (libro != null)
                    libro.ReiniciarLibro();
            }

            foreach (LibroEncajable libro in libros)
            {
                if (libro != null)
                    libro.HabilitarInteraccion(false);
            }
        }

        ActualizarInterfaz();
    }

    /// <summary>
    /// Displays the main menu and hides the remaining interface panels.
    /// </summary>
    private void MostrarMenu()
    {
        CambiarPanel(panelMenu, true);
        CambiarPanel(panelJuego, false);
        CambiarPanel(panelVictoria, false);
        CambiarPanel(panelDerrota, false);
        CambiarPanel(panelCreditos, false);

        CambiarPanel(botonCreditos, true);
    }

    /// <summary>
    /// Changes the active state of a UI panel if it exists.
    /// </summary>
    /// <param name="panel">The UI GameObject to update.</param>
    /// <param name="activo">Whether the panel should be active.</param>
    private void CambiarPanel(GameObject panel, bool activo)
    {
        if (panel != null)
            panel.SetActive(activo);
    }

    /// <summary>
    /// Updates the book progress counter and formats
    /// the remaining time as MM:SS.
    /// </summary>
    private void ActualizarInterfaz()
    {
        if (textoContador != null)
        {
            textoContador.text =
                librosColocados +
                "/" + totalLibros;
        }

        if (textoTemporizador != null)
        {
            int segundosTotales =
                Mathf.CeilToInt(tiempoRestante);

            int minutos = segundosTotales / 60;
            int segundos = segundosTotales % 60;

            textoTemporizador.text =
                minutos.ToString("00") + ":" +
                segundos.ToString("00");
        }
    }
}
