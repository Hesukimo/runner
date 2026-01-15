using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    //Inicialización de variables
    [SerializeField] public static float tiempo = 150f; //Tiempo en segundos que tiene el jugador para completar el nivel

    //Importaciones
    [SerializeField] private GameObject textTimeObject; //Objeto del texto que muestra el tiempo
    [SerializeField] private TextMeshProUGUI textResult; //Objeto del texto que muestra el resultado del juego
    [SerializeField] private RectTransform rt;
    private TextMeshProUGUI textTime;

    void Start()
    {
        //Carga de dependencias
        textTime = textTimeObject.GetComponent<TextMeshProUGUI>();
    }


    void Update()
    {
        //Actualización del contador de tiempo
        if (tiempo > 0)
        {
            tiempo -= Time.deltaTime;
            textTime.text = "Tiempo: " + (int)tiempo;
        }
    }

    public void ActualizarBarra(int valor)
    {
        Debug.Log(valor);
        rt.sizeDelta = new Vector2((valor / 100f) * 500f, rt.sizeDelta.y);
    }

    public void FinalizarJuego(bool win = false)
    {
        textResult.enabled = true;
        if (win)
        {
            textResult.text = "FELICIDADES!\nTIEMPO: " + tiempo;
        }
    }
}
