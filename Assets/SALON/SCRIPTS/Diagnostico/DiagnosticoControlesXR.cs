
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class DiagnosticoControlesXR : MonoBehaviour
{
    [Header("Controladores del XR Origin")]
    public Transform controladorIzquierdo;
    public Transform controladorDerecho;

    private float siguienteRegistro;

    private void Update()
    {
        if (Time.unscaledTime < siguienteRegistro)
            return;

        siguienteRegistro = Time.unscaledTime + 2f;

        Debug.Log("===== CONTROLADORES XR =====");

        foreach (var dispositivo in InputSystem.devices)
        {
            if (dispositivo is XRController control)
            {
                string mano = "Desconocida";

                if (control.usages.Contains(
                    UnityEngine.InputSystem.CommonUsages.LeftHand))
                    mano = "Izquierda";

                if (control.usages.Contains(
                    UnityEngine.InputSystem.CommonUsages.RightHand))
                    mano = "Derecha";

                Debug.Log(
                    "Dispositivo: " + control.displayName +
                    "\nMano: " + mano +
                    "\nPosición: " +
                    control.devicePosition.ReadValue() +
                    "\nRotación: " +
                    control.deviceRotation.ReadValue().eulerAngles +
                    "\nTracking State: " +
                    control.trackingState.ReadValue()
                );
            }
        }

        MostrarTransform(
            "CONTROL IZQUIERDO",
            controladorIzquierdo
        );

        MostrarTransform(
            "CONTROL DERECHO",
            controladorDerecho
        );
    }

    private void MostrarTransform(
        string nombre,
        Transform objetivo)
    {
        if (objetivo == null)
        {
            Debug.LogWarning(nombre + ": Sin asignar.");
            return;
        }

        TrackedPoseDriver driver =
            objetivo.GetComponent<TrackedPoseDriver>();

        Debug.Log(
            "===== " + nombre + " =====\n" +
            "Posición local: " +
            objetivo.localPosition + "\n" +
            "Rotación local: " +
            objetivo.localEulerAngles + "\n" +
            "Tracked Pose Driver: " +
            (driver != null
                ? driver.isActiveAndEnabled.ToString()
                : "NO ENCONTRADO")
        );
    }
}
