//Script Reutilizado

using UnityEngine;
using Unity.Cinemachine;

public class ControlZoom : MonoBehaviour
{
    public CinemachineCamera camaraVirtual;

    public float velocidadZoom = 5f;
    public float zoomMinimo = 2f;
    public float zoomMaximo = 15f;

    void Update()
    {
        if (camaraVirtual == null)
        {
            return;
        }

        float tamañoActual = camaraVirtual.Lens.OrthographicSize;

        if (Input.GetKey(KeyCode.C))
        {
            tamañoActual -= velocidadZoom * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.S))
        {
            tamañoActual += velocidadZoom * Time.deltaTime;
        }
        camaraVirtual.Lens.OrthographicSize = Mathf.Clamp(tamañoActual, zoomMinimo, zoomMaximo);
    }
}