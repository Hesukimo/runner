using UnityEngine;

public class CameraScript : MonoBehaviour
{
    //Dependencias
    [SerializeField] private GameObject jugador;
    [SerializeField] private BoxCollider2D limites;

    private float minx, miny, maxx, maxy;
    private float velMovimiento = 0.05f;
    private Vector2 posObj;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        minx = limites.bounds.min.x;
        miny = limites.bounds.min.y;
        maxx = limites.bounds.max.x;
        maxy = limites.bounds.max.y;
    }

    private void LateUpdate()
    {
        posObj = jugador.transform.position;
        posObj = new Vector2(Mathf.Clamp(posObj.x, minx, maxx), Mathf.Clamp(posObj.y, miny, maxy));
        transform.position = Vector3.Lerp(transform.position, posObj, velMovimiento);
    }
}
