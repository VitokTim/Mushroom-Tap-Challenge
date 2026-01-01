using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MushroomsTextView : MonoBehaviour, ILocalizableView
{
    [Header("UI Texts")]
    [SerializeField] private Text textUIGoodMushroom;
    [SerializeField] private Text textUIBadMushroom;
    [SerializeField] private Text collectMushroomText;
    [SerializeField] private Text collectTextButton;

    [Header("Localization Keys")]
    [SerializeField] private string goodMushroomKey;
    [SerializeField] private string badMushroomKey;
    [SerializeField] private string collectMushroomKey;
    [SerializeField] private string collectButtonKey;

    private ILocalizationService localization;

    public void SetLocalization(ILocalizationService localization)
    {
        this.localization = localization;
        Refresh();
    }

    public void Refresh()
    {
        if (localization == null) return;
        if (textUIGoodMushroom == null || textUIBadMushroom == null) return;
        textUIGoodMushroom.text = localization.Get(goodMushroomKey);
        textUIBadMushroom.text = localization.Get(badMushroomKey);

        if (collectMushroomText == null || collectTextButton == null) return;
        collectMushroomText.text = localization.Get(collectMushroomKey);
        collectTextButton.text = localization.Get(collectButtonKey);
    }
}
