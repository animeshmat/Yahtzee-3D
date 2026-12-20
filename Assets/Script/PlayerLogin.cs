using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PlayerLogin : MonoBehaviour
{
    public string player1Name, player2Name;
    public GameObject player1NameField, player2NameField;

    private Text player1Text, player2Text;

    void Awake()
    {
        player1Text = player1NameField.GetComponent<Text>();
        player2Text = player2NameField.GetComponent<Text>();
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
            SubmitNames();
    }

    public void SubmitNames()
    {
        player1Name = player1Text.text;
        player2Name = player2Text.text;

        PlayerPrefs.SetString("username1", player1Name);
        PlayerPrefs.SetString("username2", player2Name);

        SceneManager.LoadScene(1);
    }
}
