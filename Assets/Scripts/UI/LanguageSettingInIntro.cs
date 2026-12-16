using System.Collections.Generic;
using AHAKuo.Signalia.LocalizationStandalone.Framework;
using AHAKuo.Signalia.LocalizationStandalone.Internal;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class LanguageSettingInIntro : MonoBehaviour
{
    int indexLang = 0;


[SerializeField] private InputActionReference nextLanguageAction;
[SerializeField] private InputActionReference prevLanguageAction;
    //[SerializeField] TextMeshProUGUI languageTxt;
    [SerializeField] SimpleLocalizedText languageTxt;

    [SerializeField] List<string> languages = new();

    [SerializeField] Button nextLang;
    [SerializeField] Button prevLang;


    private readonly string[] languageList = new string[]
   {
        "Arabic",
        "English",
        "Korean",
        "Spanish",
        "Chinese",
        "Japanese",
        "French",
        "Polish",
        "Russian",
        "Portuguese (Brazil)",
        "German",
        "Chinese (Traditional)"
        
   };


    private void Awake()
    {
        SIGS.InitializeLocalization();

    }private void OnEnable()
{
    if (nextLanguageAction != null)
    {
        nextLanguageAction.action.Enable();
        nextLanguageAction.action.performed += OnNextLanguagePerformed;
    }

    if (prevLanguageAction != null)
    {
        prevLanguageAction.action.Enable();
        prevLanguageAction.action.performed += OnPrevLanguagePerformed;
    }
}

private void OnDisable()
{
    if (nextLanguageAction != null)
    {
        nextLanguageAction.action.performed -= OnNextLanguagePerformed;
    }

    if (prevLanguageAction != null)
    {
        prevLanguageAction.action.performed -= OnPrevLanguagePerformed;
    }
}

private void OnNextLanguagePerformed(InputAction.CallbackContext ctx)
{
    NextLanguage();
}

private void OnPrevLanguagePerformed(InputAction.CallbackContext ctx)
{
    PreviouseLanguage();
}

    private void Start()
    {


        if (nextLang != null)
        {
            nextLang.onClick.AddListener(NextLanguage);
        }

        if (prevLang != null)
        {
            prevLang.onClick.AddListener(PreviouseLanguage);
        }

        for (int i = 0; i < languages.Count; i++)
        {
          //  Debug.Log("lang: " + languages[i]);

        }
        SetLanguageIndex();
    }



    void SetLanguageIndex()
    {
        string currentL = LocalizationRuntime.CurrentLanguageCode;

        indexLang = languages.FindIndex(l => l == currentL);
        languageTxt.SetKey(languageList[indexLang]);




    }


    public void PreviouseLanguage()
    {

        indexLang = (indexLang - 1 + languages.Count) % languages.Count;
        SetLanguage();

    }


    public void NextLanguage()
    {

        indexLang = (indexLang + 1) % languages.Count;
        SetLanguage();

    }



    public void SetLanguage()
    {

        LocalizationRuntime.ChangeLanguage(languages[indexLang], save: true);
        languageTxt.SetKey(languageList[indexLang]);

    }
}
