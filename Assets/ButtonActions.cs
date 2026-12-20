using UnityEngine;
public class ButtonActions : MonoBehaviour
{
    public void Play() { SceneLoader.Load("Game"); }
    public void Menu() { SceneLoader.Load("MainMenu"); }
    public void Quit()
    {
    #if UNITY_EDITOR
     UnityEditor.EditorApplication.isPlaying = false;
    #else
            Application.Quit();
    #endif
    }
}
