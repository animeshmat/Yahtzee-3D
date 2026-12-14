using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Rules : MonoBehaviour
{
    GameObject[] pages;
    Button previous;
    Button next;
    int page;

    Camera gameCamera;
    AudioListener gameListener;
    EventSystem gameEvents;
    GameObject scorecard;
    bool cursorWasVisible;
    CursorLockMode cursorWasLocked;

    void Awake()
    {
        Transform canvas = null;
        foreach (GameObject root in gameObject.scene.GetRootGameObjects())
        {
            if (root.name == "Canvas")
            {
                canvas = root.transform;
                break;
            }
        }

        pages = new[]
        {
            canvas.Find("Upper_Rule").gameObject,
            canvas.Find("Lower_Rule").gameObject,
            canvas.Find("Yathzee_Rule").gameObject
        };

        previous = canvas.Find("Previous").GetComponent<Button>();
        next = canvas.Find("Next").GetComponent<Button>();
        previous.onClick.AddListener(ShowPrevious);
        next.onClick.AddListener(ShowNext);

        for (int i = 0; i < pages.Length; i++)
        {
            RawImage image = pages[i].GetComponent<RawImage>();
            if (image != null)
                image.raycastTarget = false;
        }

        Show(0);
        PauseTable();
    }

    void PauseTable()
    {
        Scene rules = gameObject.scene;
        foreach (Camera cam in FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            if (cam.gameObject.scene == rules)
                continue;

            gameCamera = cam;
            gameCamera.enabled = false;
            gameListener = cam.GetComponent<AudioListener>();
            if (gameListener != null)
                gameListener.enabled = false;
        }

        foreach (EventSystem events in FindObjectsByType<EventSystem>(FindObjectsSortMode.None))
        {
            if (events.gameObject.scene == rules)
                continue;

            gameEvents = events;
            gameEvents.enabled = false;
        }

        foreach (Canvas board in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (board.gameObject.scene == rules)
                continue;

            scorecard = board.gameObject;
            scorecard.SetActive(false);
        }

        cursorWasVisible = Cursor.visible;
        cursorWasLocked = Cursor.lockState;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0f;
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        Cursor.visible = cursorWasVisible;
        Cursor.lockState = cursorWasLocked;

        if (gameCamera != null)
            gameCamera.enabled = true;
        if (gameListener != null)
            gameListener.enabled = true;
        if (gameEvents != null)
            gameEvents.enabled = true;
        if (scorecard != null)
            scorecard.SetActive(true);
    }

    public void ShowNext()
    {
        if (page < pages.Length - 1)
            Show(page + 1);
    }

    public void ShowPrevious()
    {
        if (page > 0)
            Show(page - 1);
    }

    void Show(int index)
    {
        page = index;
        for (int i = 0; i < pages.Length; i++)
            pages[i].SetActive(i == page);

        previous.interactable = page > 0;
        next.interactable = page < pages.Length - 1;
    }

    public void Bac()
    {
        if (SceneManager.sceneCount > 1)
            SceneManager.UnloadSceneAsync(gameObject.scene);
        else
            SceneManager.LoadScene(1);
    }
}
