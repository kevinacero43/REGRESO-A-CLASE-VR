
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.Interaction.Toolkit.UI;

public class DiagnosticoOrigenHoverXR : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        MostrarOrigen("ENTRADA HOVER", eventData);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        MostrarOrigen("SALIDA HOVER", eventData);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        MostrarOrigen("CLIC", eventData);
    }

    private void MostrarOrigen(
        string tipoEvento,
        PointerEventData eventData)
    {
        string origen = "No identificado";

        var sistema = EventSystem.current;

        if (sistema != null)
        {
            var modulo =
                sistema.currentInputModule as XRUIInputModule;

            if (modulo != null)
            {
                var interactor =
                    modulo.GetInteractor(eventData.pointerId);

                if (interactor is Component componente)
                {
                    origen = componente.gameObject.name +
                             " | " +
                             componente.GetType().Name;
                }
                else if (interactor == null)
                {
                    origen = "Puntero no XR (posible mouse)";
                }
            }
            else
            {
                origen = "El módulo activo no es XRUIInputModule";
            }
        }

        Debug.Log(
            "===== DIAGNÓSTICO UI XR =====\n" +
            "Evento: " + tipoEvento + "\n" +
            "Botón: " + gameObject.name + "\n" +
            "Pointer ID: " + eventData.pointerId + "\n" +
            "Origen: " + origen + "\n" +
            "Objeto detectado: " +
            (eventData.pointerCurrentRaycast.gameObject != null
                ? eventData.pointerCurrentRaycast.gameObject.name
                : "Ninguno")
        );
    }
}
