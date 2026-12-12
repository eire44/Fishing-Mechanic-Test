using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mov_Fish : MonoBehaviour
{
    [Header("Referencias")]
    public RectTransform imgFondo;
    RectTransform imgFish;

    [Header("Settings")]
    public float velocidad = 200f;
    float inicio;
    float final;

    [HideInInspector] public bool fished = false;

    void Start()
    {
        imgFish = GetComponent<RectTransform>();

        inicio = imgFondo.rect.xMin;
        final = imgFondo.rect.xMax;

        Vector2 posicion = imgFish.anchoredPosition;
        posicion.x = inicio;
        imgFish.anchoredPosition = posicion;
    }

    public void MoverImagen()
    {
        Vector2 posicion = imgFish.anchoredPosition;

        posicion.x += velocidad * Time.deltaTime;

        posicion.x = Mathf.Clamp(posicion.x, inicio, final);

        imgFish.anchoredPosition = posicion;

        if (posicion.x >= final)
        {
            Debug.Log("llegó el pez");
            fished = true;
        }
    }
}
