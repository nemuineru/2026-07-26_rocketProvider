using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TransitionsPlus;
using UnityEngine.Localization.Settings;

public class ScenePlayer : MonoBehaviour
{
    public enum LocaleType
    {
        Japanese,
        English
    }

    public LocaleType currentLocale = LocaleType.Japanese;

    static public ScenePlayer instance;

    [SerializeField]
    TransitionAnimator transitionsPlus;

    [SerializeField]
    GameObject gameInstructSet, gameTitleSet;

    public MenuType currentMenuType = MenuType.StartUP;

    public string LoadSceneName;

    Camera mainCamera;

    [SerializeField]
    bool isOnSelectScreen = false;

    public enum MenuType
    {
        StartUP,
        MainMenu,
        Options,
        Credits
    }
    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        mainCamera = Camera.main;
    }

    float playTime = 0f;

    // Update is called once per frame
    void Update()
    {
        //gameInstructSet.SetActive(currentMenuType == MenuType.MainMenu);
        gameTitleSet.SetActive(currentMenuType == MenuType.StartUP);

        //WEBGLではEscapeキーでの終了は無効. そうしないとハングアップする
        if(InputInstance.self.escapePressedTime == 1)
        {
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #elif UNITY_STANDALONE || UNITY_STANDALONE_WIN
                Application.Quit();
            #endif
        }
        if( playTime >= transitionsPlus.profile.duration){
            SceneManager.LoadScene(LoadSceneName);
        }

        if(Input.anyKeyDown && !isOnSelectScreen)
        {
            isOnSelectScreen = true;
            currentMenuType = MenuType.MainMenu;
        }

        playTime += Time.deltaTime * (transitionsPlus.isPlaying ? 1 : 0);
        if(mainCamera != null)
        {
            {
                mainCamera.transform.rotation = Quaternion.Lerp(
                    mainCamera.transform.rotation,
                    isOnSelectScreen ? Quaternion.Euler(0f, 0f, 0f) : Quaternion.Euler(60f, 0f, 0f), // 例: カメラの角度を設定
                    .1f
                );
            }
        }
    }

    public void StartTransition(string sceneName)
    {
        LoadSceneName = sceneName;
        transitionsPlus.Play();
    }

    public void SetMenuType(string menuType)
    {
        currentMenuType = (MenuType)System.Enum.Parse(typeof(MenuType), menuType);
    }

    public async void SetLocale(string enumLocale)
    {
        var locale = LocalizationSettings.AvailableLocales.Locales.Find((x) => x.Identifier.Code == enumLocale);

        // Localeの設定
        LocalizationSettings.SelectedLocale = locale;

        // 初期化待ち
        await LocalizationSettings.InitializationOperation.Task;
        Debug.Log("Setting locale to: " + LocalizationSettings.SelectedLocale.ToString() );
    }

    public void SetCamAngle()
    {
    }
    
}
