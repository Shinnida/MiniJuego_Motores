using System;
using UnityEngine;

public class PlayerColor : MonoBehaviour
{
    public static event Action<Color> OnColorChanged;

    public Color[] colores = { Color.red, Color.green, Color.blue };
    private int indiceColor = 0;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.color = colores[indiceColor];
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            indiceColor++;
            if (indiceColor >= colores.Length)
                indiceColor = 0;

            sr.color = colores[indiceColor];

            // Usamos Action<Color>
            OnColorChanged?.Invoke(sr.color);
        }
    }
}
