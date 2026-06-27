using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject creditPanel;
    [SerializeField] private GameObject optionsPanel;

    private void Start()
    {
        EnsureExitButton();
        SanRoqueFmodMenuAudio.ShowMainLayer();
    }

    // Start Game
    public void StartGame()
    {
        SceneManager.LoadScene("Main_Scene");
    }

    // Credits Panel
    public void ShowCreditPanel()
    {
        creditPanel.SetActive(true);
    }

    public void HideCreditPanel()
    {
        creditPanel.SetActive(false);
    }

    // Options Panel
    public void ShowOptionsPanel()
    {
        optionsPanel.SetActive(true);
        SanRoqueFmodMenuAudio.ShowOptionsLayer();
    }

    public void HideOptionsPanel()
    {
        optionsPanel.SetActive(false);
        SanRoqueFmodMenuAudio.ShowMainLayer();
    }

    public void ExitGame()
    {
        SanRoqueFmodMenuAudio.ShowExitLayer();
        SanRoqueFmodAudio.PlayOneShot(SanRoqueFmodEvent.MenuExitHover);

#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void EnsureExitButton()
    {
        if (GameObject.Find("Exit_Button") != null) return;

        GameObject template = GameObject.Find("Options_Button");
        if (template == null) template = GameObject.Find("Credits_Button");
        if (template == null) return;

        Transform parent = template.transform.parent;
        GameObject exitButton = Instantiate(template, parent);
        exitButton.name = "Exit_Button";

        RectTransform rectTransform = exitButton.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = new Vector2(0f, 0f);
            rectTransform.sizeDelta = new Vector2(150f, 30f);
        }

        TextMeshProUGUI label = exitButton.GetComponentInChildren<TextMeshProUGUI>(true);
        if (label != null)
            label.text = "SALIR";

        Button button = exitButton.GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(ExitGame);
        }
    }
}
