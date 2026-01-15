using UnityEngine;

public class PlataformovilScript : MonoBehaviour
{
    //Variables customizables
    [SerializeField] private float moveTime = 0.25f;

    //Dependencias
    [SerializeField] private GameObject pos1;
    [SerializeField] private GameObject pos2;

    //Estado
    private Vector3 posObj;
    public Vector3 velocity = new Vector3(0f, 0f, 0f);

    void Start()
    {
        //Asignación valores
        posObj = pos1.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.SmoothDamp(transform.position, posObj, ref velocity, moveTime);

        if (Vector3.Distance(transform.position, posObj) < 0.25f)
        {
            if (posObj == pos1.transform.position)
            {
                posObj = pos2.transform.position;
            } else
            {
                posObj = pos1.transform.position;
            }
        }
    }
}
