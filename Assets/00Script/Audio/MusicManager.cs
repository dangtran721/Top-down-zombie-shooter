using Unity.VisualScripting;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    bool _isMenuMusicOn;
    
    void Awake ()
    {
        this.MainMenu();
    }
    void Start()
    {
        EventBus.Instance.Sub(EventKeys.k_MenuMusic, EventMainMenu);
        EventBus.Instance.Sub(EventKeys.k_MapMusic, MapMusic);
    }
    void MainMenu()
    {
        // Settings mở từ Pause vẫn giữ nhạc map
        if (!UIStateMain.Instance.IsInRun && !_isMenuMusicOn)

        {
            AudioManager.Instance.PlayMusic("MenuMusic", 2f);
            Debug.Log("menuMusic");
            _isMenuMusicOn = true;   
        }
    }
    void EventMainMenu(object[] data)
    {
        this.MainMenu();
    }

    void MapMusic(object[] data)
    {
        _isMenuMusicOn = false;
        switch ((int)data[0])
        {
            case 0:
                AudioManager.Instance.PlayMusic("JungleMusic", 2f);
                break;
            case 1:
                AudioManager.Instance.PlayMusic("DesertMusic", 2f);
                break;
        }
    }
}
