using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("SelectorNivel");
    }

    public void Tutorial()
    {
        Debug.Log("Abrir tutorial");
        SceneManager.LoadScene("Tutorial");
    }
    public void Nivel_1()
    {
        SceneManager.LoadScene("Nivel_1");
    }
    public void Nivel_2()
    {
        SceneManager.LoadScene("Nivel_2");
    }

    public void QuitGame()
    {
        Debug.Log("Salir del juego");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
