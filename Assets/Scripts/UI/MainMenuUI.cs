using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("Кнопки")]
    public Button playButton;
    public Button quitButton;

   //   void Start()
 //     {
   //       playButton.onClick.AddListener(OnPlay);
   //       quitButton.onClick.AddListener(Application.Quit);
  //    }
public Button noExitButton;

void Start()
{
    playButton  .onClick.AddListener(() => SceneManager.LoadScene("1_CarSelect"));
     // noExitButton.onClick.AddListener(() => SceneManager.LoadScene("4_Screensaver"));
}
    public void OnPlay()
    {
        // Прямая загрузка без SceneLoader
        SceneManager.LoadScene("1_CarSelect");
    }
}
