// (c) Copyright Evolite Studio. All rights reserved.
// Website: https://www.evolite-studio.com
// Twitter: @EvoliteStudio
#if UNITY_EDITOR
using System;
using UnityEngine;
using UnityEditor;

namespace EvoliteStudio.Tools
{
    public class ArabicWriter : EditorWindow
    {
        private string _startRt = "";
        private string _endRt = "";
        private Color _color = Color.green;
        private string _richText = "";
        
        private readonly string[] _rtOptions = { "None", "", "Bold", "Italics", "Size", "Color", "Alignment", "Custom" };
        private readonly string[] _alignOptions = { "Right", "Center", "Left" };
        
        private int _selectedRt = 0;
        private int _selectedAlign = 0;
        private int _textLength = 0;
        private string _charCountStr = "0";
        
        private int _tempTextLength = 268;
        private int _rtSizeValue = 38;
        
        public string inputText = "";
        private string _outputText = "";
        
        public string[] slots = new string[7];
        private readonly string[] _slotsName = { "Slot 1:", "Slot 2:", "Slot 3:", "Slot 4:", "Slot 5:", "Slot 6:", "Slot 7:" };
        
        private Vector2 _scrollPosition;
        
        public bool easternArabicNumbers;
        private bool _diacritics = true;
        private bool _useRtl;
        private bool _focusMode;
        private bool _showSideMenu;
        
        public int mainTabIndex = 0;
        public int sideTabIndex = 0;
        
        private readonly string[] _mainTabs = { "Arabic Writer", "Clipboard" };
        
        private int _fontSize = 15;
        private const int MinFontSize = 10;
        private const int MaxFontSize = 35;
        private const string DefaultArabicText = "ﻪﻠﻟا نﺎﺤﺒﺳ";

        private GUIStyle _outputTextStyle;
        private GUIStyle _inputTextStyle;
        private GUIStyle _boldButtonStyle;
        private bool _stylesInitialized;

        [MenuItem("Tools/Arabic Writer/Arabic Writer window")]
        public static void ShowWindow()
        {
            ArabicWriter window = GetWindow<ArabicWriter>();
            Texture icon = AssetDatabase.LoadAssetAtPath<Texture>("Assets/ArabicWriter/Icon/LOGO.png");
            window.minSize = new Vector2(250, 210);
            window.titleContent = new GUIContent("Arabic Writer", icon);
        }

        private void OnEnable()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i] = EditorPrefs.GetString("Evolite_AW_Slot_" + i, "");
            }
            ProcessText();
        }

        private void OnDisable()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                EditorPrefs.SetString("Evolite_AW_Slot_" + i, slots[i]);
            }
        }

        private void InitializeStyles()
        {
            if (_stylesInitialized) return;
            
            _outputTextStyle = new GUIStyle(GUI.skin.textField) { alignment = TextAnchor.UpperRight, wordWrap = true };
            _inputTextStyle = new GUIStyle(GUI.skin.textField) { wordWrap = true };
            _boldButtonStyle = new GUIStyle(GUI.skin.button) { fontSize = 12, fontStyle = FontStyle.Bold };
            
            _stylesInitialized = true;
        }

        private void OnGUI()
        {
            InitializeStyles();
            
            _outputTextStyle.fontSize = _fontSize;
            _inputTextStyle.fontSize = _fontSize;

            DrawToolbar();

            _scrollPosition = GUILayout.BeginScrollView(_scrollPosition);
            
            using (new GUILayout.HorizontalScope())
            {
                if (position.width >= 550 || _showSideMenu)
                {
                    DrawSideMenu();
                }

                if (!_showSideMenu || position.width >= 550)
                {
                    using (new GUILayout.VerticalScope())
                    {
                        switch (mainTabIndex)
                        {
                            case 0:
                                DrawMainTab();
                                break;
                            case 1:
                                DrawClipboardTab();
                                break;
                        }
                    }
                }
            }
            
            GUILayout.EndScrollView();

            if (!_focusMode)
            {
                DrawFooter();
            }
        }

        private void DrawToolbar()
        {
            using (new GUILayout.HorizontalScope("toolbar"))
            {
                if (position.width <= 550)
                {
                    _showSideMenu = GUILayout.Toggle(_showSideMenu, new GUIContent(EditorGUIUtility.IconContent("d_UnityEditor.SceneHierarchyWindow@2x").image, "Side menu"), "toolbarButton", GUILayout.Width(40));
                }
                else
                {
                    _showSideMenu = false;
                }

                mainTabIndex = GUILayout.Toolbar(mainTabIndex, _mainTabs, "toolbarButton");
                _focusMode = GUILayout.Toggle(_focusMode, new GUIContent(EditorGUIUtility.IconContent("scenevis_hidden_hover@2x").image, "Focus"), "toolbarButton", GUILayout.Width(40));
                
                if (GUILayout.Button(new GUIContent(EditorGUIUtility.IconContent("Favorite@2x").image, "Save"), "toolbarDropDown", GUILayout.Width(40)))
                {
                    ShowSaveMenu();
                }
            }
        }

        private void DrawSideMenu()
        {
            GUIStyle boxStyle = _showSideMenu && position.width < 550 ? GUIStyle.none : "box";
            
            using (new GUILayout.VerticalScope(boxStyle, GUILayout.Width(position.width / 3.5f), GUILayout.ExpandHeight(true)))
            {
                GUIContent[] sideTabs = { EditorGUIUtility.IconContent("CreateAddNew"), EditorGUIUtility.IconContent("CustomTool@2x") };

                EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
                using (new GUILayout.HorizontalScope())
                {
                    sideTabIndex = GUILayout.Toolbar(sideTabIndex, sideTabs, "toolbarButton");
                }
                EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
                
                switch (sideTabIndex)
                {
                    case 0:
                        DrawSymbolTab();
                        break;
                    case 1:
                        DrawTextGeneratorTab();
                        break;
                }
            }
        }

        private void DrawMainTab()
        {
            using (new GUILayout.VerticalScope())
            {
                GUI.backgroundColor = Color.grey;
                using (new GUILayout.VerticalScope(EditorStyles.centeredGreyMiniLabel))
                {
                    using (new GUILayout.HorizontalScope())
                    {
                        GUILayout.Label("Type here:", "boldLabel");
                        GUILayout.FlexibleSpace();
                        GUILayout.Label(_charCountStr);
                    }

                    EditorGUI.BeginChangeCheck();
                    inputText = EditorGUILayout.TextArea(inputText, _inputTextStyle, GUILayout.MinHeight(64), GUILayout.ExpandHeight(true));
                    if (EditorGUI.EndChangeCheck())
                    {
                        ProcessText();
                    }

                    GUILayout.Label("Corrected text:", EditorStyles.boldLabel);
                    GUILayout.TextArea(_outputText, _outputTextStyle, GUILayout.MinHeight(64), GUILayout.ExpandHeight(true));
                }
                
                GUI.backgroundColor = Color.white;
                GUI.color = Color.white;

                using (new GUILayout.HorizontalScope("box"))
                {
                    GUI.backgroundColor = Color.cyan;
                    if (GUILayout.Button(new GUIContent("Copy", "Copy text"), _boldButtonStyle))
                    {
                        GUIUtility.systemCopyBuffer = _outputText;
                    }
                    GUI.backgroundColor = Color.red;
                    if (GUILayout.Button(new GUIContent("Delete", "Erase"), _boldButtonStyle))
                    {
                        GUI.FocusControl(null);
                        inputText = "";
                        _outputText = "";
                        ProcessText();
                    }
                }

                if (!_focusMode)
                {
                    DrawSettings();
                }
            }
        }

        private void DrawSettings()
        {
            GUI.backgroundColor = Color.white;

            EditorGUI.BeginChangeCheck();

            using (new GUILayout.HorizontalScope("box"))
                _useRtl = EditorGUILayout.Toggle("Enable RTL", _useRtl);
                
            GUI.backgroundColor = Color.white;
            
            using (new GUILayout.HorizontalScope("box"))
                easternArabicNumbers = EditorGUILayout.Toggle("Eastern Arabic Numbers", easternArabicNumbers);
                
            using (new GUILayout.HorizontalScope("box"))
                _diacritics = EditorGUILayout.Toggle("Show Diacritics", _diacritics);

            if (EditorGUI.EndChangeCheck())
            {
                ProcessText();
            }

            GUI.color = Color.white;
            EditorGUILayout.Space(20);
        }

        private void DrawClipboardTab()
        {
            using (new GUILayout.VerticalScope(EditorStyles.centeredGreyMiniLabel))
            {
                GUIContent trashIcon = EditorGUIUtility.IconContent("d_TreeEditor.Trash");
                GUIContent saveIcon = EditorGUIUtility.IconContent("d_SaveAs");
                GUI.backgroundColor = Color.grey;

                for (int i = 0; i < slots.Length; i++)
                {
                    GUILayout.Label(_slotsName[i], "boldLabel");
                    using (new GUILayout.HorizontalScope("box"))
                    {
                        GUILayout.Label(slots[i], "TextField");
                        if (GUILayout.Button(saveIcon, "ButtonLeft", GUILayout.Width(40)))
                        {
                            GUIUtility.systemCopyBuffer = slots[i];
                        }
                        if (GUILayout.Button(trashIcon, "ButtonRight", GUILayout.Width(40)))
                        {
                            slots[i] = "";
                        }
                    }
                }

                EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
                GUI.backgroundColor = Color.red;
                if (GUILayout.Button("Clear All", "LargeButton"))
                {
                    Array.Clear(slots, 0, slots.Length);
                    for (int i = 0; i < slots.Length; i++) slots[i] = "";
                }

                GUI.backgroundColor = Color.white;
            }
        }

        private void DrawSymbolTab()
        {
            GUILayout.Label("Click on a symbol to copy:", EditorStyles.largeLabel);
            DrawSymbolRow("•", "Bullet", "▪", "Black Small Square", "°", "Degree Sign", "←", "Leftwards Arrow");
            DrawSymbolRow("©", "Copyright Sign", "®", "Registered Sign", "℗", "Sound Recording Copyright", "™", "Trade Mark Sign");
            DrawSymbolRow("$", "Dollar Sign", "€", "Euro Sign", "ﷺ", "Peace be upon him", "\u20C1", "Saudi Riyal Sign");

            EditorGUILayout.Space(15);
            GUILayout.Label("Rich Text Codes:", EditorStyles.largeLabel);
            
            EditorGUI.BeginChangeCheck();
            _selectedRt = EditorGUILayout.Popup("Tag", _selectedRt, _rtOptions);
            EditorGUILayout.Space(5);
            
            switch (_selectedRt)
            {
                case 4:
                    _rtSizeValue = EditorGUILayout.IntSlider("Size Value", _rtSizeValue, 1, 1000);
                    break;
                case 5:
                    _color = EditorGUILayout.ColorField("Color", _color);
                    break;
                case 6:
                    _selectedAlign = EditorGUILayout.Popup("", _selectedAlign, _alignOptions);
                    break;
                case 7:
                    GUILayout.Label("Start");
                    _startRt = GUILayout.TextField(_startRt);
                    GUILayout.Label("End");
                    _endRt = GUILayout.TextField(_endRt);
                    GUILayout.Label("Result");
                    break;
            }

            if (EditorGUI.EndChangeCheck())
            {
                UpdateRichText();
            }

            EditorGUILayout.Space(5);
            GUILayout.TextField(_richText);
            EditorGUILayout.Space(5);
            
            if (GUILayout.Button(new GUIContent("Copy")))
            {
                GUIUtility.systemCopyBuffer = _richText;
            }
        }

        private void DrawSymbolRow(string s1, string t1, string s2, string t2, string s3, string t3, string s4, string t4)
        {
            using (new GUILayout.HorizontalScope("box"))
            {
                if (GUILayout.Button(new GUIContent(s1, t1), "ButtonLeft")) GUIUtility.systemCopyBuffer = s1;
                if (GUILayout.Button(new GUIContent(s2, t2), "ButtonMid")) GUIUtility.systemCopyBuffer = s2;
                if (GUILayout.Button(new GUIContent(s3, t3), "ButtonMid")) GUIUtility.systemCopyBuffer = s3;
                if (GUILayout.Button(new GUIContent(s4, t4), "ButtonRight")) GUIUtility.systemCopyBuffer = s4;
            }
        }

        private void DrawTextGeneratorTab()
        {
            GUIStyle wrappedStyle = new GUIStyle(EditorStyles.textArea) { wordWrap = true };

            GUILayout.Label("Arabic Hex:", EditorStyles.largeLabel);
            GUILayout.TextArea("0600-06FF,0750-077F,08A0-08FF,FB50-FDFF,FE70-FEFF,10E60-10E7F,1EE00-1EEFF,0030-0039,00D7,00F7,002B,2212,003D", wrappedStyle, GUILayout.Height(position.height / 5.9f));
            
            if (GUILayout.Button("Copy"))
            {
                GUIUtility.systemCopyBuffer = "0600-06FF,0750-077F,08A0-08FF,FB50-FDFF,FE70-FEFF,10E60-10E7F,1EE00-1EEFF,0030-0039,00D7,00F7,002B,2212,003D";
            }
            
            EditorGUILayout.Space(15);
            GUILayout.Label("Temporary Text:", EditorStyles.largeLabel);
            
            _tempTextLength = EditorGUILayout.IntSlider(_tempTextLength, 1, 268);
            GUILayout.TextArea("ﻫﺬا ﻧﺺ ﻣﺆﻗﺖ وﻳﻤﻜﻦ اﺳﺘﺒﺪاﻟﻪ ﻻﺣﻘﺎ، ﺗﻢ اﻧﺸﺎؤه ﺑﻮاﺳﻄﺔ اﻟﻜﺎﺗﺐ اﻟﻌﺮﺑﻲ اﻷداة اﻟﻤﺠﺎﻧﻴﺔ ﻟﻜﺘﺎﺑﺔ اﻟﻨﺼﻮص اﻟﻌﺮﺑﻴﺔ ﺑﺸﻜﻞ ﺻﺤﻴﺢ وﺳﺮﻳﻊ.\nﻳﻤﻜﻦ ﺗﻮﻟﻴﺪ ﻧﺼﻮص ﺑﻌﺪد اﻷﺣﺮف اﻟﺘﻲ ﺗﺮﻳﺪﻫﺎ، وﻳﻤﻜﻨﻚ اﻳﻀﺎ ﺗﻜﺮار اﻟﻨﺺ ﻋﺪة ﻣﺮات\nﻧﺘﻤﻨﯽ ان ﺗﻜﻮن ﻗﺪ اﺳﺘﻔﺪ ﻣﻦ ﻣﺰاﻳﺎ اﻟﻜﺎﺗﺐ اﻟﻌﺮﺑﻲ، ﻻ ﺗﻨﺲ ﻣﺸﺎرﻛﺘﻨﺎ آراﺋﻚ ﺣﻮل اﻷداة.", _tempTextLength, wrappedStyle);
        }

        private void DrawFooter()
        {
            GUI.backgroundColor = Color.white;
            using (new GUILayout.HorizontalScope("toolbar"))
            {
                if (GUILayout.Button(new GUIContent(EditorGUIUtility.IconContent("Linked@2x").image, "Links"), "toolbarButton", GUILayout.Width(40)))
                {
                    ShowLinksMenu();
                }
                
                GUILayout.Label(EditorGUIUtility.IconContent("d_TrueTypeFontImporter Icon"), GUILayout.Width(19), GUILayout.Height(19));
                _fontSize = Mathf.RoundToInt(GUILayout.HorizontalSlider(_fontSize, MinFontSize, MaxFontSize, GUILayout.Width(75)));
                GUILayout.Label(_fontSize.ToString());
                
                GUILayout.FlexibleSpace();
                GUILayout.Label("v3.0");
            }
        }

        private void ProcessText()
        {
            _textLength = string.IsNullOrEmpty(inputText) ? 0 : inputText.Length;
            _charCountStr = _textLength.ToString();

            if (string.IsNullOrEmpty(inputText) && string.IsNullOrEmpty(_outputText))
            {
                _outputText = DefaultArabicText;
            }
            else if (!string.IsNullOrEmpty(inputText))
            {
                _outputText = ArabicSupport.Fix(inputText, _diacritics, easternArabicNumbers);
            }
            else
            {
                _outputText = "";
            }

            if (_useRtl && !string.IsNullOrEmpty(_outputText))
            {
                _outputText = ReverseString(_outputText);
                _outputText = ReverseLines(_outputText);
            }

            UpdateRichText();
        }

        private void UpdateRichText()
        {
            switch (_selectedRt)
            {
                case 0:
                    _richText = "";
                    break;
                case 1:
                    _richText = _outputText;
                    break;
                case 2:
                    _richText = $"<b>{_outputText}</b>";
                    break;
                case 3:
                    _richText = $"<i>{_outputText}</i>";
                    break;
                case 4:
                    _richText = $"<size={_rtSizeValue}>{_outputText}</size>";
                    break;
                case 5:
                    _richText = $"<color=#{ColorUtility.ToHtmlStringRGB(_color)}>{_outputText}</color>";
                    break;
                case 6:
                    string alignTag = _selectedAlign == 0 ? "right" : _selectedAlign == 1 ? "center" : "left";
                    _richText = $"<align=\"{alignTag}\">{_outputText}</align>";
                    break;
                case 7:
                    _richText = string.IsNullOrEmpty(_endRt) ? $"<{_startRt}>{_outputText}" : $"<{_startRt}>{_outputText}</{_endRt}>";
                    break;
            }
        }

        private string ReverseString(string s)
        {
            char[] charArray = s.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }

        private string ReverseLines(string s)
        {
            string[] lines = s.Split('\n');
            Array.Reverse(lines);
            return string.Join("\n", lines);
        }

        private void ShowSaveMenu()
        {
            GenericMenu menu = new GenericMenu();
            for (int i = 0; i < slots.Length; i++)
            {
                int slotIndex = i;
                menu.AddItem(new GUIContent($"Slot {i + 1}"), false, () => slots[slotIndex] = _outputText);
            }
            menu.ShowAsContext();
        }

        private void ShowLinksMenu()
        {
            GenericMenu menu = new GenericMenu();
            menu.AddItem(new GUIContent("• Twitter"), false, () => Application.OpenURL("https://twitter.com/EvoliteStudio"));
            menu.AddItem(new GUIContent("• Discord"), false, () => Application.OpenURL("https://discord.gg/xaKv2qQ49Q"));
            menu.AddItem(new GUIContent("• Instagram"), false, () => Application.OpenURL("https://www.instagram.com/evolitestudio"));
            menu.AddItem(new GUIContent("• YouTube"), false, () => Application.OpenURL("https://www.youtube.com/@EvoliteStudio"));
            menu.AddItem(new GUIContent("• LinkedIn"), false, () => Application.OpenURL("https://www.linkedin.com/company/evolite-studio"));
            menu.AddItem(new GUIContent(""), false, () => { });
            menu.AddItem(new GUIContent("★★ Rate this Tool ★★"), false, () => Application.OpenURL("https://assetstore.unity.com/packages/slug/234295"));
            menu.AddItem(new GUIContent(""), false, () => { });
            menu.AddItem(new GUIContent("Email ✉"), false, () => Application.OpenURL("mailto:contact@evolite-studio.com"));
            menu.ShowAsContext();
        }
    }
}
#endif