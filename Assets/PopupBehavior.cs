using TMPro;
using UnityEngine;

public class PopupBehavior : MonoBehaviour
{
    //Inicialización variables

    //Customizables
    [SerializeField] private float moveSpeed = 1f; //Velocidad de drifteo hacia arriba
    [SerializeField] private float desvanecimiento = 0.3f; //Velocidad de desvanecimiento


    //Dependencias
    private TextMeshPro tmp;

    void Start()
    {
        //Obtención dependencias
        tmp = GetComponent<TextMeshPro>();
    }

    void Update()
    {
        transform.position += new Vector3(0f, moveSpeed * Time.deltaTime, 0f);
        tmp.color = new Color(tmp.color.r, tmp.color.g, tmp.color.b, tmp.color.a - desvanecimiento * Time.deltaTime);
        if (tmp.color.a < 0f)
        {
            Destroy(gameObject);
        }
    }
}
