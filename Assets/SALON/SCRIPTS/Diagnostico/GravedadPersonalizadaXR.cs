
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GravedadPersonalizadaXR : MonoBehaviour
{
    [Range(0.1f, 1f)]
    public float multiplicadorGravedad = 0.65f;

    private Rigidbody cuerpoFisico;

    private void Awake()
    {
        cuerpoFisico = GetComponent<Rigidbody>();
        cuerpoFisico.useGravity = false;
    }

    private void FixedUpdate()
    {
        if (cuerpoFisico.isKinematic)
            return;

        cuerpoFisico.AddForce(
            Physics.gravity * multiplicadorGravedad,
            ForceMode.Acceleration
        );
    }
}
