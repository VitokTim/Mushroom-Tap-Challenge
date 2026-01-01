using UnityEngine;
using TMPro;

public class MenuView : MonoBehaviour, ILocalizableView
{
    [Header("UI Elements")]
    [SerializeField] private TMP_Text startText;
    [SerializeField] private TMP_Text exitText;
    [SerializeField] private TMP_Text languageText;
    [SerializeField] private TMP_Text backText;
    [SerializeField] private TMP_Text selectLevelText;
    [SerializeField] private TMP_Text backLevelText;

    [Header("Localization Keys")]
    [SerializeField] private string startKey;
    [SerializeField] private string exitKey;
    [SerializeField] private string languageKey;
    [SerializeField] private string backKey;
    [SerializeField] private string selectLevelKey;

    private ILocalizationService localization;

    public void SetLocalization(ILocalizationService localization)
    {
        this.localization = localization;
        Refresh();
    }

    public void Refresh()
    {
        startText.text = localization.Get(startKey);
        exitText.text = localization.Get(exitKey);
        languageText.text = localization.Get(languageKey);
        backText.text = localization.Get(backKey);
        selectLevelText.text = localization.Get(selectLevelKey);
        backLevelText.text = localization.Get(backKey);
    }
}
