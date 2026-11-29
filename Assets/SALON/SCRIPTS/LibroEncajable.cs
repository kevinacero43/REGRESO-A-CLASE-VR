
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Manages XR grab interactions and snap zone placement for a book.
/// Handles placement previews, physics states, and resetting the book
/// to its original position.
/// </summary>
[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(Rigidbody))]
public class LibroEncajable : MonoBehaviour
{
    [Header("Identificación")]
    public string identificadorLibro = "Libro01";

    [Header("Zona de destino")]
    public ZonaSnapLibro zonaDestino;

    private XRGrabInteractable objetoAgarrable;
    private Rigidbody cuerpoFisico;

    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;
    private Transform padreInicial;

    private bool gravedadInicial;
    private bool cinematicoInicial;

    private bool estaColocado;
    private bool estaEncajando;

    public bool EstaColocado => estaColocado;
    public bool EstaEncajando => estaEncajando;

    /// <summary>
    /// Retrieves the required XR and physics components and stores
    /// the book's initial transform and Rigidbody configuration.
    /// </summary>
    private void Awake()
    {
        objetoAgarrable = GetComponent<XRGrabInteractable>();
        cuerpoFisico = GetComponent<Rigidbody>();

        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
        padreInicial = transform.parent;

        gravedadInicial = cuerpoFisico.useGravity;
        cinematicoInicial = cuerpoFisico.isKinematic;
    }

    /// <summary>
    /// Subscribes to XR grab and release events.
    /// </summary>
    private void OnEnable()
    {
        objetoAgarrable.selectEntered.AddListener(AlAgarrar);
        objetoAgarrable.selectExited.AddListener(AlSoltar);
    }

    /// <summary>
    /// Unsubscribes from XR interaction events to prevent
    /// callbacks when the component is disabled.
    /// </summary>
    private void OnDisable()
    {
        if (objetoAgarrable == null)
            return;

        objetoAgarrable.selectEntered.RemoveListener(AlAgarrar);
        objetoAgarrable.selectExited.RemoveListener(AlSoltar);
    }

    /// <summary>
    /// Displays the assigned snap zone preview when the book is grabbed,
    /// provided it has not already been placed or started snapping.
    /// </summary>
    private void AlAgarrar(SelectEnterEventArgs args)
    {
        if (estaColocado || estaEncajando || zonaDestino == null)
            return;

        zonaDestino.MostrarPrevisualizacion(this);
    }

    /// <summary>
    /// Attempts to snap the book into its destination when released.
    /// Hides the placement preview if the book is outside its snap zone.
    /// </summary>
    private void AlSoltar(SelectExitEventArgs args)
    {
        if (estaColocado || estaEncajando || zonaDestino == null)
            return;

        if (zonaDestino.ContieneLibro(this))
        {
            zonaDestino.Encajar(this);
        }
        else
        {
            zonaDestino.OcultarPrevisualizacion(this);
        }
    }

    /// <summary>
    /// Prepares the book for snapping by clearing its velocity,
    /// disabling gravity, and switching the Rigidbody to kinematic mode.
    /// </summary>
    public void PrepararEncaje()
    {
        estaEncajando = true;

        cuerpoFisico.linearVelocity = Vector3.zero;
        cuerpoFisico.angularVelocity = Vector3.zero;

        cuerpoFisico.useGravity = false;
        cuerpoFisico.isKinematic = true;
    }

    /// <summary>
    /// Marks the book as successfully placed, stops its movement,
    /// and disables further XR grab interactions.
    /// </summary>
    public void FinalizarEncaje()
    {
        estaColocado = true;
        estaEncajando = false;

        cuerpoFisico.linearVelocity = Vector3.zero;
        cuerpoFisico.angularVelocity = Vector3.zero;

        objetoAgarrable.enabled = false;
    }

    /// <summary>
    /// Enables or disables XR grabbing when the book is not
    /// already placed or currently snapping.
    /// </summary>
    /// <param name="habilitar">
    /// Whether XR grab interactions should be enabled.
    /// </param>
    public void HabilitarInteraccion(bool habilitar)
    {
        if (estaColocado || estaEncajando)
            return;

        if (objetoAgarrable != null)
            objetoAgarrable.enabled = habilitar;
    }

    /// <summary>
    /// Restores the book's initial placement, physics settings,
    /// and XR interaction state for a new game session.
    /// </summary>
    public void ReiniciarLibro()
    {
        estaColocado = false;
        estaEncajando = false;

        if (objetoAgarrable != null)
            objetoAgarrable.enabled = true;

        transform.SetParent(padreInicial);
        transform.SetPositionAndRotation(
            posicionInicial,
            rotacionInicial
        );

        if (cuerpoFisico != null)
        {
            cuerpoFisico.linearVelocity = Vector3.zero;
            cuerpoFisico.angularVelocity = Vector3.zero;

            cuerpoFisico.useGravity = gravedadInicial;
            cuerpoFisico.isKinematic = cinematicoInicial;
        }
    }
}
