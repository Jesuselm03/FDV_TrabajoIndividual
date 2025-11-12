using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    public TextMeshProUGUI textoPuntuacion;
    public int puntuacion = 0;
    public int valorAntorcha = 10;

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        ActualizarTextoPuntuacion();
        Time.timeScale = 1;
    }

    public void SumarPuntos(int puntosASumar)
    {
        puntuacion += puntosASumar;
        ActualizarTextoPuntuacion();
    }

    public void IncrementarValorAntorcha(int aumento)
    {
        valorAntorcha += aumento;
        Debug.Log("¡El valor de las antorchas ha aumentado a " + valorAntorcha + "!");
    }

    void ActualizarTextoPuntuacion()
    {
        textoPuntuacion.text = "Puntos: " + puntuacion;
    }
}