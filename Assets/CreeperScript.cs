using UnityEngine;

public class CreeperScript : MonoBehaviour
{
    //Customizable
    [SerializeField] private float moveSpeed;
    [SerializeField] private float daño;
    [SerializeField] private float distExplosion;
    [SerializeField] private float tamañoExplosion;

    //Info
    enum ESTADO
    {
        ANDANDO,
        PETANDO,
        MUERTO
    }

    //Estado
    private float direction = -1;
    private ESTADO estado = ESTADO.ANDANDO;
    private float playerDist;
    private Vector3 scaleObj;

    //Dependencias
    private Rigidbody2D rb;
    public LayerMask capaSolidos;
    public LayerMask capaPlayer;
    [SerializeField] Transform playerPos;
    private SpriteRenderer sr;
    [SerializeField] Sprite explosionSprite;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        if (Random.Range(0, 1) < 0.5f)
        {
            direction = -1;
        } else
        {
            direction = 1;
        }
    }

    private void FixedUpdate()
    {
        //Cálculo distancia jugador
        playerDist = Vector2.Distance(transform.position, playerPos.position);

        //Actualización de tamaño
        transform.localScale = Vector3.Lerp(transform.localScale, scaleObj, 0.05f);

        //Cambio de estado
        if (estado != ESTADO.MUERTO)
        {
            if (playerDist < distExplosion)
            {
                estado = ESTADO.PETANDO;
            }
            else
            {
                estado = ESTADO.ANDANDO;
            }
        }

        //Comportamiento estados
        switch (estado)
        {
            case ESTADO.ANDANDO:
                //RaycastHit2D hitWall = Physics2D.Raycast(transform.position, new Vector2(direction, 0), 1f);
                RaycastHit2D hitFloor = Physics2D.Raycast(rb.position, Vector2.down, 2f, capaSolidos);
                if (!hitFloor)
                {
                    direction = -direction;
                }

                rb.position += new Vector2(direction * moveSpeed * Time.deltaTime, 0f);
                scaleObj = new Vector2(1f, 1f);
                break;
            case ESTADO.PETANDO:
                rb.position += new Vector2(direction * (moveSpeed / 2) * Time.deltaTime, 0f);
                scaleObj = new Vector2(tamañoExplosion, tamañoExplosion);
                if (Vector2.Distance(transform.localScale, scaleObj) < 0.05f)
                {
                    estado = ESTADO.MUERTO;
                    if (Physics2D.OverlapCircle(transform.position, distExplosion * 2, capaPlayer))
                    {
                        playerPos.gameObject.GetComponent<PlayerControl>().RestarVida((int)daño);
                    }
                }
                break;
            case ESTADO.MUERTO:
                sr.sprite = explosionSprite;
                sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, sr.color.a - 0.05f);
                scaleObj = new Vector2(tamañoExplosion * 1.5f, tamañoExplosion * 1.5f);
                if (sr.color.a < 0f)
                {
                    Destroy(gameObject);
                }
                break;
        }

        //Orientación sprite
        if (rb.linearVelocityX > 0f)
        {
            sr.flipX = true;
        } else if (rb.linearVelocityX < 0f)
        {
            sr.flipX = false;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Vector3 origin = transform.position;
        Vector3 end = origin + (Vector3)(Vector2.down * 2f);

        Gizmos.DrawLine(origin, end);
        Gizmos.DrawSphere(end, 0.05f);
    }
}
