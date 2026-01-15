using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    //Inicialización variables

    //Variables de estado
    static bool onGround = true;
    private bool saltoCancelado = false; //Variable que controla si hemos cancelado ya un salto para evitar seguir reduciendo la velocidad en subsecuentes pulsaciones
    private float horizontal = 0;
    private Vector3 respawnLocation;

    //Variables customizables
    public int dañoLava;
    [SerializeField] static int vida = 100;
    [SerializeField] private float fuerzaSalto = 2f;
    [SerializeField] private float velocidad = 2f;
    [SerializeField] private float bonusTiempo = 50f; //Bonus de tiempo que dan los checkpoints

    //Importaciones
    private Rigidbody2D rb;
    [SerializeField] private GameObject pies;
    public LayerMask capaSolidos;
    public GameObject popupPrefab;
    [SerializeField] private GameManager gameManager;
    private SpriteRenderer sr;

    void Start()
    {
        //Carga de dependencias
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        //Asignaciones iniciales
        respawnLocation = transform.position;
    }

    private void FixedUpdate()
    {
        //Recuperar estado onGround al tocar suelo
        onGround = Physics2D.OverlapPoint(pies.transform.position, capaSolidos);

        //Reiniciar cancelación del salto
        if (onGround)
        {
            saltoCancelado = false;
        }

        //Mover horizontalmente
        rb.linearVelocityX = horizontal * velocidad;
    }

    public void Saltar(InputAction.CallbackContext context)
    {
        if (context.performed && onGround) {
            rb.linearVelocityY = fuerzaSalto;
            onGround = false;
        }

        if (context.canceled && !saltoCancelado)
        {
            rb.linearVelocityY = rb.linearVelocityY / 2;
            saltoCancelado = true;
        }
    }

    public void Mover(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();
        horizontal = input.x;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision.gameObject.name);
        if (collision.gameObject.CompareTag("Checkpoint"))
        {
            //Obtener componente animator del checkpoint
            Animator animator = collision.gameObject.GetComponent<Animator>();
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

            //Si el checkpoint está apagado corremos el código. Si no, no.
            if (stateInfo.IsName("Apagado")) {
                //Iniciar animación subida
                animator.SetTrigger("On");

                //Popup de "Checkpoint!"
                GenerarPopup(collision.gameObject.transform.position, "Checkpoint Activado!", Color.green);

                GameManager.tiempo += bonusTiempo; //Bonus de tiempo
                respawnLocation = transform.position; //Actualización de la posición de respawn
            }
        }

        if (collision.gameObject.CompareTag("Lava"))
        {
            //Volver al checkpoint al tocar la lava
            RestarVida(dañoLava);
            transform.position = respawnLocation;
        }

        if (collision.gameObject.CompareTag("Goal"))
        {
            gameManager.FinalizarJuego(true);
            sr.enabled = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Seguir movimiento de objetos que tengan la tag movil
        if (collision.gameObject.CompareTag("Plataformovil"))
        {
            transform.parent = collision.gameObject.transform;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        //Dejar de seguir objetos al quitar colisión
        if (collision.gameObject.CompareTag("Plataformovil"))
        {
            transform.parent = null;
        }
    }

    private void GenerarPopup(Vector3 posicion, string texto, Color color)
    {
        GameObject popup = Instantiate(popupPrefab);
        popup.transform.position = posicion;
        TextMeshPro tmp = popup.GetComponent<TextMeshPro>();
        tmp.text = texto;
        tmp.color = color;
        
    }

    public void RestarVida(int cantidad)
    {
        vida -= cantidad;
        gameManager.ActualizarBarra(vida);
        if (vida <= 0)
        {
            Morir();
        }
    }
    private void Morir()
    {
        sr.enabled = false;
        gameManager.FinalizarJuego();
    }
}
