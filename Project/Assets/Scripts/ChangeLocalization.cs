using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization.Settings;

public class ToggleLocalizationByKey : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            ToggleLanguage();
        }
    }

    void ToggleLanguage()
    {
        var current = LocalizationSettings.SelectedLocale;
        var locales = LocalizationSettings.AvailableLocales;

        LocalizationSettings.SelectedLocale =
            current.Identifier.Code == "en"
                ? locales.GetLocale("ja")
                : locales.GetLocale("en");
    }
}
