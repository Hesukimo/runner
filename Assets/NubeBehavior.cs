using UnityEngine;

public class NubeBehavior : MonoBehaviour
{
    //Inicialización variables

    //Customizables
    [SerializeField] private float vel = 0.5f;
    private float lerpVel = 0.05f;
    [SerializeField] private float fadeRate = 0.05f;

    //Variables de estado
    private Color iniColor;
    private Vector3 iniPos;
    private bool bajando = false;

    //Dependencias
    private Rigidbody2D rb;
    private GameObject player;
    private SpriteRenderer sr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Asignación valores
        iniPos = transform.position;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        iniColor = sr.color;
    }

    void FixedUpdate()
    {
        if (bajando)
        {
            rb.linearVelocityY = -vel;
            player.GetComponent<Rigidbody2D>().linearVelocityY += rb.linearVelocityY;
            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, sr.color.a - fadeRate);
        }
        else
        {
            sr.color = Color.Lerp(sr.color, iniColor, fadeRate);
            rb.linearVelocityY = 0;
            rb.position = Vector3.Lerp(rb.position, iniPos, lerpVel);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Player")
        {
            Debug.Log("ENTRO");
            bajando = true;
            player = collision.gameObject;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Player")
        {
            Debug.Log("SALIO");
            bajando = false;
        }
    }
}
