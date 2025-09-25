using UnityEngine;

public class CambioGlobalColor : MonoBehaviour
{
    public Color[] colores = { Color.red, Color.green, Color.blue };
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        PlayerColor.OnColorChanged += CambiarColor;
    }

    void OnDisable()
    {
        PlayerColor.OnColorChanged -= CambiarColor;
    }

    void CambiarColor(Color colorJugador)
    {
        Color nuevoColor = colorJugador;

        while (nuevoColor == colorJugador)
        {
            int indice = Random.Range(0, colores.Length);
            nuevoColor = colores[indice];
        }

        sr.color = nuevoColor;
    }
}
