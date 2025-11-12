using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float velocidad = 5f;
    public float fuerzaSalto = 10f;
    private float movimientoHorizontal;
    private bool estaMirandoDerecha = true;

    private bool estaEnSuelo = true;

    private Rigidbody2D rb;
    private Animator anim;

    public Transform puntoAtaque;
    public float radioAtaque = 0.5f;
    public LayerMask capaEnemigos;

    public GameObject[] bandidosADesactivar;
    private int bandidosDesactivados = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        movimientoHorizontal = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(movimientoHorizontal * velocidad, rb.linearVelocity.y);


        anim.SetFloat("Velocidad", Mathf.Abs(movimientoHorizontal));

        if (movimientoHorizontal > 0 && !estaMirandoDerecha)
        {
            Girar();
        }
        else if (movimientoHorizontal < 0 && estaMirandoDerecha)
        {
            Girar();
        }

        if (Input.GetButtonDown("Jump") && estaEnSuelo)
        {
            rb.AddForce(new Vector2(0f, fuerzaSalto), ForceMode2D.Impulse);
            estaEnSuelo = false;
            anim.SetBool("EstaSaltando", true);
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            Atacar();
        }
    }

    void Atacar()
    {
        anim.SetTrigger("Atacar");

        Collider2D[] enemigosGolpeados = Physics2D.OverlapCircleAll(puntoAtaque.position, radioAtaque, capaEnemigos);

        foreach(Collider2D enemigo in enemigosGolpeados)
        {
            ControlBandido bandido = enemigo.GetComponent<ControlBandido>();
            if (bandido != null)
            {
                bandido.Morir();
            }
        }
    }

    void Girar()
    {
        estaMirandoDerecha = !estaMirandoDerecha;
        transform.Rotate(0f, 180f, 0f);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Suelo"))
        {
            estaEnSuelo = true;
            anim.SetBool("EstaSaltando", false);
        }

        if (other.gameObject.CompareTag("PlataformaEspecial"))
        {
            estaEnSuelo = true;
            anim.SetBool("EstaSaltando", false);

            if(bandidosDesactivados < bandidosADesactivar.Length)
            {
                bandidosADesactivar[bandidosDesactivados].SetActive(false);
                bandidosDesactivados++;
                

                GameManager.instancia.IncrementarValorAntorcha(5);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Antorcha"))
        {
            GameManager.instancia.SumarPuntos(GameManager.instancia.valorAntorcha);
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("CofreFinal"))
        {
            Debug.Log("¡HAS GANADO!");
            Time.timeScale = 0;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (puntoAtaque == null) return;
        Gizmos.DrawWireSphere(puntoAtaque.position, radioAtaque);
    }
}
