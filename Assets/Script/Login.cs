using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Login : MonoBehaviour
{
    public string Pl1, Pl2;
    public GameObject T1, T2;
    private Text name1, name2;

    void Awake()
    {
        name1 = T1.GetComponent<Text>();
        name2 = T2.GetComponent<Text>();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
            Log();
    }

    public void Log()
    {
        Pl1 = name1.text;
        Pl2 = name2.text;

        PlayerPrefs.SetString("username1", Pl1);
        PlayerPrefs.SetString("username2", Pl2);

        SceneManager.LoadScene(1);
    }
}
