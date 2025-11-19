using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class localis : MonoBehaviour
{
    private string currentLanguage;
    private void Awake()
    {
        if(!PlayerPrefs.HasKey("Language"))
        {
            if (Application.systemLanguage == SystemLanguage.Russian)
                PlayerPrefs.SetString("Language", "ru_RU");
            else if (Application.systemLanguage == SystemLanguage.Turkish)
                PlayerPrefs.SetString("Language", "tr_TR");
            else
                PlayerPrefs.SetString("Language", "en_US");
        }
        currentLanguage = PlayerPrefs.GetString("Language");
    }
}
