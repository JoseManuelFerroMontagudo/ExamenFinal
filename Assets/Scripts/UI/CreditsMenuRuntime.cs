using UnityEngine;
using UnityEngine.UI;

public class CreditsMenuRuntime : MonoBehaviour
{
    void Start()
    {
        var menuCard = transform.Find("MainMenuPanel/MenuCard");
        if (menuCard == null)
        {
            var card = GameObject.Find("MenuCard");
            menuCard = card != null ? card.transform : null;
        }
        if (menuCard == null) return;

        if (menuCard.Find("CreditsButton") != null) return;
        var template = menuCard.Find("HowToPlayButton")?.gameObject;
        if (template == null) return;

        var credits = Instantiate(template, menuCard);
        credits.name = "CreditsButton";
        var rect = credits.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -470f);
        rect.sizeDelta = new Vector2(430f, 68f);

        var text = credits.GetComponentInChildren<Text>(true);
        if (text != null) text.text = "CRÉDITOS";

        var nav = credits.AddComponent<CreditsNavigation>();
        var button = credits.GetComponent<Button>();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(nav.OpenCredits);

        var quit = menuCard.Find("QuitButton") as RectTransform;
        if (quit != null) quit.anchoredPosition = new Vector2(0f, -550f);
    }
}
