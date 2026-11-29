
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Manages XR object interactions, including hover glow effects,
/// grab sound feedback, and Rigidbody movement when released.
/// Preserves the original material emission settings.
/// </summary>
public class ObjetoInteractivoXR : MonoBehaviour
{
    [Header("Efecto Glow")]
    [SerializeField] private Color colorGlow = Color.cyan;
    [SerializeField] private float intensidadGlow = 2f;

    [Header("Audio al agarrar")]
    [SerializeField] private AudioClip sonidoAgarrar;
    [SerializeField] private AudioSource fuenteAudio;

    [Header("Fisica del objeto")]
    [SerializeField] private bool detenerMovimientoAlSoltar = true;

    private XRBaseInteractable interactuable;
    private Rigidbody cuerpoFisico;

    private Renderer[] renderizadores;
    private Material[] materiales;

    private Color[] emisionesOriginales;
    private bool[] emisionActivadaOriginalmente;

    private bool tieneGlow = false;

    /// <summary>
    /// Initializes the required XR and physics components,
    /// collects all object materials, and stores their original
    /// emission settings for later restoration.
    /// </summary>
    private void Awake()
    {
        interactuable = GetComponent<XRBaseInteractable>();
        cuerpoFisico = GetComponent<Rigidbody>();

        renderizadores = GetComponentsInChildren<Renderer>();

        int cantidadMateriales = 0;

        foreach (Renderer renderizador in renderizadores)
        {
            cantidadMateriales += renderizador.materials.Length;
        }

        materiales = new Material[cantidadMateriales];
        emisionesOriginales = new Color[cantidadMateriales];
        emisionActivadaOriginalmente = new bool[cantidadMateriales];

        int indice = 0;

        foreach (Renderer renderizador in renderizadores)
        {
            foreach (Material material in renderizador.materials)
            {
                materiales[indice] = material;

                if (material.HasProperty("_EmissionColor"))
                {
                    emisionesOriginales[indice] =
                        material.GetColor("_EmissionColor");

                    emisionActivadaOriginalmente[indice] =
                        material.IsKeywordEnabled("_EMISSION");
                }

                indice++;
            }
        }

        if (fuenteAudio == null)
        {
            fuenteAudio = GetComponent<AudioSource>();
        }
    }

    /// <summary>
    /// Subscribes to XR hover and selection events
    /// to handle visual and audio interaction feedback.
    /// </summary>
    private void OnEnable()
    {
        if (interactuable != null)
        {
            interactuable.hoverEntered.AddListener(AlApuntar);
            interactuable.hoverExited.AddListener(AlDejarDeApuntar);
            interactuable.selectEntered.AddListener(AlAgarrar);
            interactuable.selectExited.AddListener(AlSoltar);
        }
    }

    /// <summary>
    /// Unsubscribes from XR interaction events and restores
    /// the object's original material appearance.
    /// </summary>
    private void OnDisable()
    {
        if (interactuable != null)
        {
            interactuable.hoverEntered.RemoveListener(AlApuntar);
            interactuable.hoverExited.RemoveListener(AlDejarDeApuntar);
            interactuable.selectEntered.RemoveListener(AlAgarrar);
            interactuable.selectExited.RemoveListener(AlSoltar);
        }

        DesactivarGlow();
    }

    /// <summary>
    /// Activates the glow effect when an XR interactor
    /// begins hovering over the object.
    /// </summary>
    private void AlApuntar(HoverEnterEventArgs argumentos)
    {
        ActivarGlow();
    }

    /// <summary>
    /// Removes the glow effect when no XR interactors
    /// are hovering over the object.
    /// </summary>
    private void AlDejarDeApuntar(HoverExitEventArgs argumentos)
    {
        if (interactuable != null &&
            interactuable.interactorsHovering.Count == 0)
        {
            DesactivarGlow();
        }
    }

    /// <summary>
    /// Plays the assigned audio clip whenever the object
    /// is grabbed by an XR interactor.
    /// </summary>
    private void AlAgarrar(SelectEnterEventArgs argumentos)
    {
        if (fuenteAudio != null && sonidoAgarrar != null)
        {
            fuenteAudio.PlayOneShot(sonidoAgarrar);
        }
    }

    /// <summary>
    /// Stops the object's linear and angular movement
    /// when it is released by an XR interactor.
    /// </summary>
    private void AlSoltar(SelectExitEventArgs args)
    {
        if (cuerpoFisico == null)
            return;

        cuerpoFisico.linearVelocity = Vector3.zero;
        cuerpoFisico.angularVelocity = Vector3.zero;

        Debug.Log("Borrador soltado. Velocidad inicial: " +
                  cuerpoFisico.linearVelocity);
    }

    /// <summary>
    /// Enables material emission to highlight the object
    /// when an XR interactor hovers over it.
    /// Only materials supporting emission are affected.
    /// </summary>
    private void ActivarGlow()
    {
        if (tieneGlow)
            return;

        tieneGlow = true;

        for (int i = 0; i < materiales.Length; i++)
        {
            Material material = materiales[i];

            if (material != null &&
                material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");

                material.SetColor(
                    "_EmissionColor",
                    colorGlow * intensidadGlow
                );
            }
        }
    }

    /// <summary>
    /// Restores each material's original emission color
    /// and emission keyword state.
    /// </summary>
    private void DesactivarGlow()
    {
        tieneGlow = false;

        for (int i = 0; i < materiales.Length; i++)
        {
            Material material = materiales[i];

            if (material != null &&
                material.HasProperty("_EmissionColor"))
            {
                material.SetColor(
                    "_EmissionColor",
                    emisionesOriginales[i]
                );

                if (emisionActivadaOriginalmente[i])
                {
                    material.EnableKeyword("_EMISSION");
                }
                else
                {
                    material.DisableKeyword("_EMISSION");
                }
            }
        }
    }
}
