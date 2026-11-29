
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class DiagnosticoSeguimientoXR : MonoBehaviour
{
    [Header("Referencias")]
    public Transform camaraXR;

    private TrackedPoseDriver trackedPoseDriver;
    private float proximoRegistro;

    private void Start()
    {
        if (camaraXR == null)
        {
            Debug.LogError("No se asignó la Main Camera.");
            enabled = false;
            return;
        }

        trackedPoseDriver =
            camaraXR.GetComponent<TrackedPoseDriver>();

        Debug.Log(
            "Tracked Pose Driver encontrado: " +
            (trackedPoseDriver != null)
        );
    }

    private void Update()
    {
        if (Time.unscaledTime < proximoRegistro)
            return;

        proximoRegistro = Time.unscaledTime + 2f;
        MostrarDispositivosXR();

        XRHMD visor = InputSystem.GetDevice<XRHMD>();

        if (visor == null)
        {
            Debug.LogWarning("No se detectó XRHMD.");
            return;
        }

        Vector3 posicionDispositivo =
            visor.centerEyePosition.ReadValue();

        Quaternion rotacionDispositivo =
            visor.centerEyeRotation.ReadValue();

        int estadoSeguimiento =
            visor.trackingState.ReadValue();

        Debug.Log(
            "===== DIAGNÓSTICO XR =====\n" +
            "Dispositivo: " + visor.displayName + "\n" +
            "Posición dispositivo: " +
            posicionDispositivo + "\n" +
            "Rotación dispositivo: " +
            rotacionDispositivo.eulerAngles + "\n" +
            "Tracking State: " +
            estadoSeguimiento + "\n" +
            "Posición cámara: " +
            camaraXR.localPosition + "\n" +
            "Rotación cámara: " +
            camaraXR.localEulerAngles
        );

        if (trackedPoseDriver != null)
        {
            var accionPosicion =
                trackedPoseDriver.positionInput.action;

            var accionRotacion =
                trackedPoseDriver.rotationInput.action;

            var accionEstado =
                trackedPoseDriver.trackingStateInput.action;

            Debug.Log(
                "===== TRACKED POSE DRIVER =====\n" +
                "Componente activo: " +
                trackedPoseDriver.isActiveAndEnabled + "\n" +
                "Acción posición activa: " +
                (accionPosicion != null &&
                 accionPosicion.enabled) + "\n" +
                "Acción rotación activa: " +
                (accionRotacion != null &&
                 accionRotacion.enabled) + "\n" +
                "Acción tracking activa: " +
                (accionEstado != null &&
                 accionEstado.enabled) + "\n" +
                "Valor acción posición: " +
                (accionPosicion != null
                    ? accionPosicion.ReadValue<Vector3>().ToString()
                    : "Sin acción") + "\n" +
                "Valor acción rotación: " +
                (accionRotacion != null
                    ? accionRotacion.ReadValue<Quaternion>()
                        .eulerAngles.ToString()
                    : "Sin acción") + "\n" +
                "Valor acción tracking: " +
                (accionEstado != null
                    ? accionEstado.ReadValue<int>().ToString()
                    : "Sin acción")

            );
        }
    }

    public void MostrarDispositivosXR()
    {
        Debug.Log("===== DISPOSITIVOS XR =====");

        foreach (var dispositivo in InputSystem.devices)
        {
            if (dispositivo is XRHMD visor)
            {
                Debug.Log(
                    "HMD: " + visor.displayName +
                    " | ID: " + visor.deviceId +
                    " | Posición: " +
                    visor.centerEyePosition.ReadValue() +
                    " | Rotación: " +
                    visor.centerEyeRotation.ReadValue().eulerAngles
                );
            }
        }
    }

}
