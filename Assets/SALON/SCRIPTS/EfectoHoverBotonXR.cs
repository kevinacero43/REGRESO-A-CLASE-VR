
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Provides a smooth scaling effect for UI buttons when hovered
/// by a pointer, improving visual feedback during XR interactions.
/// </summary>
public class EfectoHoverBotonXR : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("Configuración de escala")]
    [Range(1f, 1.5f)]
    public float escalaAlApuntar = 1.10f;

    [Range(1f, 30f)]
    public float velocidadAnimacion = 12f;

    private Vector3 escalaOriginal;
    private Vector3 escalaObjetivo;

    /// <summary>
    /// Stores the button's initial scale to use as a reference
    /// for hover animations and restoring its original size.
    /// </summary>
    private void Awake()
    {
        escalaOriginal = transform.localScale;
        escalaObjetivo = escalaOriginal;
    }

    /// <summary>
    /// Smoothly interpolates the button's current scale toward
    /// its target scale using unscaled delta time.
    /// </summary>
    private void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            escalaObjetivo,
            Time.unscaledDeltaTime * velocidadAnimacion
        );
    }

    /// <summary>
    /// Increases the button's target scale when a pointer
    /// enters its interactive area.
    /// </summary>
    /// <param name="eventData">
    /// Contains information about the pointer triggering the event.
    /// </param>
    public void OnPointerEnter(PointerEventData eventData)
    {
        escalaObjetivo = escalaOriginal * escalaAlApuntar;

        Debug.Log("XR UI: Apuntando al botón " + gameObject.name);
    }

    /// <summary>
    /// Restores the button's target scale when the pointer
    /// leaves its interactive area.
    /// </summary>
    /// <param name="eventData">
    /// Contains information about the pointer triggering the event.
    /// </param>
    public void OnPointerExit(PointerEventData eventData)
    {
        escalaObjetivo = escalaOriginal;

        Debug.Log("XR UI: Dejando de apuntar al botón " + gameObject.name);
    }

    /// <summary>
    /// Resets the button to its original scale when the component
    /// is disabled, preventing it from remaining enlarged.
    /// </summary>
    private void OnDisable()
    {
        if (escalaOriginal != Vector3.zero)
        {
            transform.localScale = escalaOriginal;
            escalaObjetivo = escalaOriginal;
        }
    }
}
