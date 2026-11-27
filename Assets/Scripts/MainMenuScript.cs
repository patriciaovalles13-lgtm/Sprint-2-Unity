using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject levelSelectPanel;
    [SerializeField] private GameObject settingPanel;
    [SerializeField] private AudioSource backgroundMusic;

    //Brings Player to level 1
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    //Brings Player to Level selector where they can choose from the levels there are
    public void OpenLevelSelector()
    {
        mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
        settingPanel.SetActive(false);
    }

    //Allows the player to go back to the main menu
    public void BackToMainMenu()
    {
        mainMenuPanel.SetActive(true);
        levelSelectPanel.SetActive(false);
        settingPanel.SetActive(false);
    }

    //Opens the settings menu
    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(false);
        settingPanel.SetActive(true);
    }

    //Connected to the Level 1 and Level 2 Buttons
    //When the user clicks on one, it will get the levelIndex and take them there
    public void LoadLevel(int levelIndex)
    {
        SceneManager.LoadScene(levelIndex);
    }

    //Allows the player to turn off or turn on the music
    public void BackgroundMusicToggle(bool musicOn)
    {
       if (backgroundMusic != null)
       {
          backgroundMusic.mute = !musicOn;
       }
       
    }
}
