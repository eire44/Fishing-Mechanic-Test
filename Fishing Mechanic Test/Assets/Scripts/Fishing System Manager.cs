using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishingSystemManager : MonoBehaviour
{
    [Header("Referencias")]
    Mov_Fish mov_Fish;
    Mov_Bar mov_Bar;

    void Start()
    {
        mov_Fish = FindObjectOfType<Mov_Fish>();
        mov_Bar = FindObjectOfType<Mov_Bar>();
    }

    void Update()
    {
        if(!mov_Fish.fished)
        {
            if (Input.GetMouseButton(0))
            {
                mov_Bar.moverBarra(true);
                mov_Fish.MoverImagen();
            }
            else
            {
                mov_Bar.moverBarra(false);
            }
        }
    }
}
