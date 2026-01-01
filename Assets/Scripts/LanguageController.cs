using UnityEngine;

public class LanguageController : MonoBehaviour
{
    [SerializeField] private MonoBehaviour[] viewBehaviours;

    private ILocalizableView[] localizableViews;
    private ILocalizationService currentLocalization;

    private void Awake()
    {
        localizableViews = new ILocalizableView[viewBehaviours.Length];

        for (int i = 0; i < viewBehaviours.Length; i++)
        {
            localizableViews[i] = viewBehaviours[i] as ILocalizableView;

            if (localizableViews[i] == null)
            {
                Debug.LogError(
                    $"{viewBehaviours[i].name} does NOT implement ILocalizableView"
                );
            }
        }
    }

    private void Start()
    {
        string savedLanguage = PlayerPrefs.GetString("language", "en");
        switch (savedLanguage)
        {
            case "en":
                SetEnglish();
                break;
            case "ru":
                SetRussian();
                break;
            case "ua":
                SetUkrainian();
                break;
            default:
                SetEnglish();
                break;
        }
    }

    public void SetEnglish()
    {
        currentLocalization = new EnglishLocalization();
        ApplyLocalization();
        PlayerPrefs.SetString("language", "en");

    }

    public void SetRussian()
    {
        currentLocalization = new RussianLocalization();
        ApplyLocalization();
        PlayerPrefs.SetString("language", "ru");
    }

    public void SetUkrainian()
    {
        currentLocalization = new UkrainianLocalization();
        ApplyLocalization();
        PlayerPrefs.SetString("language", "ua");
    }

    private void ApplyLocalization()
    {
        foreach (var view in localizableViews)
            view.SetLocalization(currentLocalization);
    }
}
