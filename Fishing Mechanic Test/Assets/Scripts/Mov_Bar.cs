using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mov_Bar : MonoBehaviour
{
    [Header("Referencias")]
    public RectTransform imgFondo;
    RectTransform imgBar;

    [Header("Variables")]
    float inicio;
    float final;

    [Header("Resistencia")]
    public float velocidadRetroceso = 100f;
    float progreso;

    void Start()
    {
        imgBar = GetComponent<RectTransform>();

        inicio = imgFondo.rect.xMin;
        final = imgFondo.rect.xMax;

        progreso = inicio;

        ActualizarPosicion();
    }


    public void moverBarra(bool retrocediendo)
    {
        if (retrocediendo)
        {
            progreso -= velocidadRetroceso * Time.deltaTime;

            if (progreso <= 0f)
            {
                retrocediendo = false;
                Debug.Log("¡La barra ha retrocedido completamente!");
            }
        } 
        else
        {
            progreso += velocidadRetroceso * Time.deltaTime;
        }

        progreso = Mathf.Clamp(progreso, inicio, final);

        ActualizarPosicion();
    }

    void ActualizarPosicion()
    {
        Vector2 posicion = imgBar.anchoredPosition;
        posicion.x = progreso;
        imgBar.anchoredPosition = posicion;
    }
}
