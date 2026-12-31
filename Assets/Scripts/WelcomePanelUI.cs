using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using Unity.Mathematics;

using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;

using TMPro;


namespace ProceduralMeshes {
    public class WelcomePanelUI : MonoBehaviour
    {
        int currentProjectSelection;
        List<string> projectNames = new List<string>();
        List<int> numberOfVersions = new List<int>();
        TMP_Dropdown projectDropdown;
        TMP_Dropdown versionDropdown;
        ProceduralMeshSimplerApproach owner;
        public Color panelColour = new Color(0.15f, 0.15f, 0.15f, 0.7f);
        public Color headerColour = new Color(0.28f, 0.28f, 0.28f, 1f);
        public Color textColour = Color.white;
        public int titleHeight = 60;
        List<List<string>> versionNames = new List<List<string>>();
        List<List<string>> versionPaths = new List<List<string>>();
        public void Initialize(ProceduralMeshSimplerApproach owner)
        {
            this.owner = owner;
            GetProjectNamesAndVersions();
            GenerateUI();
        }

        public void GenerateUI()
        {
            // Create the main panel.
            GameObject panel = CreateUIObject(
                "WelcomePanel",
                transform
            );

            RectTransform panelRect = panel.GetComponent<RectTransform>();

            panelRect.pivot = new Vector2(0.5f, 0.5f);

            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;

            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = panelColour;
            panelImage.raycastTarget = false;

            VerticalLayoutGroup externalLayout =
                panel.AddComponent<VerticalLayoutGroup>();

            externalLayout.childControlWidth = true;
            externalLayout.childForceExpandWidth = true;
            externalLayout.childControlHeight = true;

            ContentSizeFitter outerSizeFitter =
                panel.AddComponent<ContentSizeFitter>();
            outerSizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            outerSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            CreateHeader(panel.transform);
            CreateMainPanel(panel.transform);
        }

        private LayoutElement CreateHeader(Transform parent)
        {
            GameObject header = CreateUIObject(
                "Header",
                parent
            );         

            Image headerImage = header.AddComponent<Image>();
            headerImage.color = headerColour;

            LayoutElement headerLayout =
                header.AddComponent<LayoutElement>();

            headerLayout.minHeight = titleHeight;
            headerLayout.preferredHeight = titleHeight;
            headerLayout.flexibleHeight = 0f;
            headerLayout.flexibleWidth = 1f;

            Text headerName = CreateText(
                "Title",
                header.transform,
                "Welcome",
                25,
                FontStyle.Bold,
                TextAnchor.MiddleCenter
            );

            headerName.horizontalOverflow = HorizontalWrapMode.Overflow;
            headerName.verticalOverflow = VerticalWrapMode.Overflow;   

            RectTransform titleRect = headerName.GetComponent<RectTransform>();

            titleRect.anchorMin = new Vector2(0f, 0f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.offsetMin = new Vector2(12f, 0f);
            titleRect.offsetMax = new Vector2(-52f, 0f);

            headerLayout.preferredWidth = headerName.preferredWidth;

            return headerLayout;
        }

        private void CreateMainPanel(Transform parent)
        {

            GameObject panel = CreateUIObject("WelcomeMainPanel", parent);

            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = panelColour;

            LayoutElement contentLayout = panel.AddComponent<LayoutElement>();
            contentLayout.minWidth = 0f;
            contentLayout.flexibleWidth = 1f;

            VerticalLayoutGroup panelLayout = panel.AddComponent<VerticalLayoutGroup>();
            panelLayout.spacing = 12f;
            panelLayout.padding = new RectOffset(12, 12, 12, 12);
            panelLayout.childAlignment = TextAnchor.UpperLeft;
            panelLayout.childControlWidth = true;
            panelLayout.childControlHeight = true;
            panelLayout.childForceExpandWidth = false;
            panelLayout.childForceExpandHeight = true;

            CreateDropdownAreas(panel.transform);

            projectDropdown.onValueChanged.AddListener(value => {UpdateVersionDropdown(value);});
            CreateLaunchButton(panel.transform);
        }

        private void CreateDropdownAreas(Transform parent)
        {

            GameObject panel = CreateUIObject("WelcomeMainPanelDropdowns", parent);

            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = panelColour;

            LayoutElement contentLayout = panel.AddComponent<LayoutElement>();
            contentLayout.minWidth = 0f;
            contentLayout.flexibleWidth = 1f;

            HorizontalLayoutGroup panelLayout = panel.AddComponent<HorizontalLayoutGroup>();
            panelLayout.spacing = 12f;
            panelLayout.padding = new RectOffset(12, 12, 12, 12);
            panelLayout.childAlignment = TextAnchor.UpperLeft;
            panelLayout.childControlWidth = true;
            panelLayout.childControlHeight = true;
            panelLayout.childForceExpandWidth = false;
            panelLayout.childForceExpandHeight = true;

            projectDropdown = CreateDropdownWithHeader(panel.transform, "Choose project", projectNames);
            versionDropdown = CreateDropdownWithHeader(panel.transform, "Choose version", GetVersionOptions(currentProjectSelection));            
        }

        public void CreateLaunchButton(Transform parent)
        {

            GameObject row = CreateUIObject(
                "LaunchButtonRow",
                parent
            );

            LayoutElement rowLayout =
                row.AddComponent<LayoutElement>();

            rowLayout.preferredHeight = 40f;

            HorizontalLayoutGroup rowGroup =
                row.AddComponent<HorizontalLayoutGroup>();

            rowGroup.spacing = 5f;
            rowGroup.childAlignment = TextAnchor.MiddleLeft;

            rowGroup.childControlWidth = true;
            rowGroup.childControlHeight = true;

            rowGroup.childForceExpandWidth = false;
            rowGroup.childForceExpandHeight = false;     

            GameObject spacer = CreateUIObject("FlexibleSpacer", row.transform);
            LayoutElement spacerLayout = spacer.AddComponent<LayoutElement>();
            spacerLayout.flexibleWidth = 1f;
            Button launchButton = CreateIconButton(row.transform, "Launch");
            launchButton.onClick.AddListener(LaunchProject);
        }

        public void LaunchProject()
        {
            owner.projectName = projectNames[currentProjectSelection];
            bool notNewVersion = versionDropdown.value > 0;
            if (notNewVersion)
            {
                owner.versionName = versionNames[currentProjectSelection][versionDropdown.value-1];
            }
            else
            {
                owner.versionName = "Unnamed";
            }
            owner.LoadProjectMetadata(notNewVersion ? versionPaths[currentProjectSelection][versionDropdown.value-1] : null, notNewVersion ? numberOfVersions[currentProjectSelection] : numberOfVersions[currentProjectSelection]+1);
            if (!notNewVersion)
                owner.CreateNameVersionUI(false);
        }

        public void UpdateVersionDropdown(int projectIndex)
        {
            currentProjectSelection = projectIndex;
            versionDropdown.ClearOptions();
            versionDropdown.AddOptions(GetVersionOptions(currentProjectSelection));
            versionDropdown.value = Math.Max(0,Math.Min(versionDropdown.options.Count-1, 1));
        }

        public Text CreateDropdownHeader(Transform parent, string header)
        {

            GameObject row = CreateUIObject(
                "DropdownHeaderRow",
                parent
            );

            LayoutElement rowLayout =
                row.AddComponent<LayoutElement>();

            rowLayout.preferredHeight = 40f;

            HorizontalLayoutGroup rowGroup =
                row.AddComponent<HorizontalLayoutGroup>();

            rowGroup.spacing = 5f;
            rowGroup.childAlignment = TextAnchor.MiddleLeft;

            rowGroup.childControlWidth = true;
            rowGroup.childControlHeight = true;

            rowGroup.childForceExpandWidth = false;
            rowGroup.childForceExpandHeight = false;     

            Text headerText = CreateText(
                "Title",
                row.transform,
                header,
                25,
                FontStyle.Bold,
                TextAnchor.MiddleCenter
            );   

            headerText.horizontalOverflow = HorizontalWrapMode.Overflow;
            headerText.verticalOverflow = VerticalWrapMode.Overflow;   

            GameObject spacer = CreateUIObject("FlexibleSpacer", row.transform);
            LayoutElement spacerLayout = spacer.AddComponent<LayoutElement>();
            spacerLayout.flexibleWidth = 1f;
            return headerText;
        }        

        public TMP_Dropdown CreateDropdownWithHeader (Transform parent, string header, List<string> options)
        {

            GameObject panel = CreateUIObject("UIDropdownWithHeader", parent);

            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = panelColour;

            LayoutElement contentLayout = panel.AddComponent<LayoutElement>();
            contentLayout.minWidth = 0f;
            contentLayout.flexibleWidth = 0f;

            VerticalLayoutGroup panelLayout = panel.AddComponent<VerticalLayoutGroup>();
            panelLayout.spacing = 12f;
            panelLayout.padding = new RectOffset(12, 12, 12, 12);
            panelLayout.childAlignment = TextAnchor.UpperLeft;
            panelLayout.childControlWidth = true;
            panelLayout.childControlHeight = true;
            panelLayout.childForceExpandWidth = true;
            panelLayout.childForceExpandHeight = true;    

            Text headerText = CreateDropdownHeader(panel.transform,header);     

            TMP_Dropdown dropdown =
                CreateDropdown(panel.transform, options, 48f, Math.Max(options.Count, 1));

            LayoutElement dropdownLayout = dropdown.GetComponent<LayoutElement>();
            contentLayout.preferredWidth =
                Mathf.Max(headerText.preferredWidth, dropdownLayout.preferredWidth)
                + panelLayout.padding.horizontal;

            return dropdown;
        }

        private Button CreateIconButton(
            Transform parent,
            string symbol)
        {
            GameObject buttonObject = CreateUIObject(
                symbol,
                parent
            );

            Image buttonBackground = buttonObject.AddComponent<Image>();
            buttonBackground.color = new Color(0.1f, 0.1f, 0.8f, 1f);

            Outline border = buttonObject.AddComponent<Outline>();
            border.effectColor = new Color(0f, 0f, 0f, 0.9f);
            border.effectDistance = new Vector2(2f, 2f);
            border.useGraphicAlpha = true;

            Shadow shadow = buttonObject.AddComponent<Shadow>();
            border.effectColor = new Color(0f, 0f, 0f, 1f);
            shadow.effectDistance = new Vector2(2f, -2f);
            shadow.useGraphicAlpha = true;

            Button button =
                buttonObject.AddComponent<Button>();

            button.targetGraphic = buttonBackground;

            LayoutElement layout =
                buttonObject.AddComponent<LayoutElement>();

            layout.preferredHeight = 32f;

            Text icon = CreateText(
                "Icon",
                buttonObject.transform,
                symbol,
                20,
                FontStyle.Bold,
                TextAnchor.MiddleCenter
            );

            layout.preferredWidth = Mathf.Ceil(icon.preferredWidth) + 12f;
            layout.minWidth = layout.preferredWidth;

            RectTransform iconRect =
                icon.GetComponent<RectTransform>();

            iconRect.anchorMin = Vector2.zero;
            iconRect.anchorMax = Vector2.one;
            iconRect.offsetMin = Vector2.zero;
            iconRect.offsetMax = Vector2.zero;

            return button;
        }

        private TMP_Dropdown CreateDropdown(Transform parent, List<string> options, float optionHeight, int startingOption)
        {

            TMP_Dropdown dropdownPrefab = Resources.Load<TMP_Dropdown>("UI/ModeDropdown");
            if (dropdownPrefab == null)
            {
                Debug.LogError("Missing Resources/UI/ModeDropdown dropdown prefab.");
                return null;
            }            

            TMP_Dropdown dropdown = Instantiate(dropdownPrefab, parent, false);

            if (dropdown.itemImage != null)
                dropdown.itemImage.gameObject.SetActive(false);

            if (dropdown.captionImage != null)
                dropdown.captionImage.gameObject.SetActive(false);

            dropdown.itemImage = null;
            dropdown.captionImage = null;


            LayoutElement dropdownLayout = dropdown.GetComponent<LayoutElement>();
            if (dropdownLayout == null)
                dropdownLayout = dropdown.gameObject.AddComponent<LayoutElement>();

            dropdownLayout.minHeight = optionHeight;
            dropdownLayout.preferredHeight = optionHeight;
            dropdownLayout.flexibleHeight = 0f;          

            if (dropdown.itemText != null)
            {
                RectTransform labelRect = dropdown.itemText.rectTransform;
                labelRect.offsetMin = new Vector2(24f, 0.5f);
                labelRect.offsetMax = new Vector2(-8f, 0.5f);
            }

            Toggle templateItem = dropdown.template != null
                ? dropdown.template.GetComponentInChildren<Toggle>(true)
                : null;     

            if (templateItem != null)
            {
                
                RectTransform itemRect = templateItem.transform as RectTransform;

                LayoutElement itemLayout = templateItem.GetComponent<LayoutElement>();
                if (itemLayout == null)
                    itemLayout = templateItem.gameObject.AddComponent<LayoutElement>();

                itemLayout.minHeight = optionHeight;
                itemLayout.preferredHeight = optionHeight;
                itemRect.SetSizeWithCurrentAnchors(
                    RectTransform.Axis.Vertical,
                    optionHeight
                );
            }            

            dropdown.ClearOptions();
            dropdown.AddOptions(options);

            if (dropdown.itemText != null)
            {
                dropdown.itemText.fontSize = 25f;
                dropdown.itemText.textWrappingMode = TextWrappingModes.NoWrap;
                dropdown.itemText.enableAutoSizing = false;
            }

            float longestLabelWidth = 0f;

            foreach (string option in options)
            {
                longestLabelWidth = Mathf.Max(
                    longestLabelWidth,
                    dropdown.itemText.GetPreferredValues(option, 10000f, 10000f).x
                );
                if (longestLabelWidth > 1000f)
                {
                    longestLabelWidth = 1000f;
                    break;
                }
            }

            const float dropdownPadding = 70f;

            float desiredWidth = Mathf.Ceil(longestLabelWidth + dropdownPadding);

            dropdownLayout.minWidth = desiredWidth;
            dropdownLayout.preferredWidth = desiredWidth;
            dropdownLayout.flexibleWidth = 0f;

            RectTransform dropdownRect = dropdown.transform as RectTransform;
            dropdownRect.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal,
                desiredWidth
            );

            if (dropdown.template != null)
            {
                RectTransform templateRect = dropdown.template;
                float contentHeight = options.Count * optionHeight;
                float maxVisibleHeight = 6f * optionHeight;

                templateRect.SetSizeWithCurrentAnchors(
                    RectTransform.Axis.Vertical,
                    Mathf.Min(contentHeight, maxVisibleHeight)
                );
                templateRect.SetSizeWithCurrentAnchors(
                    RectTransform.Axis.Horizontal,
                    desiredWidth
                );

                Transform content = templateRect.Find("Viewport/Content");
                RectTransform contentRect = content as RectTransform;

                if (contentRect != null)
                {
                    contentRect.anchorMin = new Vector2(0f, 1f);
                    contentRect.anchorMax = new Vector2(1f, 1f);
                    contentRect.pivot = new Vector2(0.5f, 1f);

                    contentRect.SetSizeWithCurrentAnchors(
                        RectTransform.Axis.Vertical,
                        optionHeight
                    );

                    LayoutRebuilder.MarkLayoutForRebuild(contentRect);
                }
            }          

            dropdown.value = startingOption;

            if (dropdown.captionText != null)
            {
                TMP_Text caption = dropdown.captionText;
                RectTransform captionRect = caption.rectTransform;

                captionRect.anchorMin = Vector2.zero;
                captionRect.anchorMax = Vector2.one;
                captionRect.offsetMin = new Vector2(24f, 0.5f);
                captionRect.offsetMax = new Vector2(-36f, 0.5f);

                caption.fontSize = 25f;
                caption.color = Color.black;
                caption.margin = Vector4.zero;
                caption.verticalAlignment = VerticalAlignmentOptions.Middle;
                caption.textWrappingMode = TextWrappingModes.NoWrap;
                caption.enableAutoSizing = false;
                caption.overflowMode = TextOverflowModes.Ellipsis;
            }

            dropdown.RefreshShownValue();

            if (dropdown.itemText != null)
            {
                dropdown.itemText.color = Color.black;
                dropdown.itemText.overflowMode = TextOverflowModes.Ellipsis;
            }

        return dropdown;
            
        }


        private GameObject CreateUIObject(
            string objectName,
            Transform parent)
        {
            GameObject obj = new GameObject(
                objectName,
                typeof(RectTransform)
            );

            obj.transform.SetParent(parent, false);

            return obj;
        }

        private Text CreateText(
            string objectName,
            Transform parent,
            string text,
            int fontSize,
            FontStyle fontStyle,
            TextAnchor alignment)
        {
            GameObject textObject = CreateUIObject(
                objectName,
                parent
            );

            Text textComponent =
                textObject.AddComponent<Text>();

            textComponent.text = text;
            textComponent.font = Resources.GetBuiltinResource<Font>(
                "LegacyRuntime.ttf"
            );

            textComponent.fontSize = fontSize;
            textComponent.fontStyle = fontStyle;
            textComponent.alignment = alignment;
            textComponent.color = textColour;

            textComponent.raycastTarget = false;

            return textComponent;
        }

        public List<string> GetVersionOptions(int i)
        {
            List<string> toReturn = new List<string> {$"<b>Create new</b>"};
            toReturn.AddRange(versionNames[i]);
            return toReturn;
        }

        public void GetProjectNamesAndVersions()
        {
            string[] subdirectories = Directory.GetDirectories("Projects");
            currentProjectSelection = (int)Mathf.Max(1,subdirectories.Length-1);
            int i = 0;
            foreach (string subdir in subdirectories)
            {
                projectNames.Add(Path.GetFileName(subdir));
                versionNames.Add(new List<string>());
                versionPaths.Add(new List<string>());
                List<string> versionFiles = new List<string>(Directory.EnumerateFiles(subdir,"project_metadata_*.json"));
                versionFiles.Sort(StringComparer.OrdinalIgnoreCase);
                int subdirNumberOfVersions = 0;
                foreach (string verFil in versionFiles)
                {
                    string pendingVersionName = GetJsonParameter(verFil,"versionName");
                    if (pendingVersionName != null)
                    {
                        subdirNumberOfVersions++;                 
                        versionNames[i].Add(pendingVersionName);
                        versionPaths[i].Add(verFil);                        
                    }
                }
                numberOfVersions.Add(subdirNumberOfVersions);
                i++;
            }
        }

        public static string GetJsonParameter(string filePath, string targetKey)
        {
            using var streamReader = new StreamReader(filePath);
            using var jsonReader = new JsonTextReader(streamReader);

            while (jsonReader.Read())
            {
                // Check if the current token is a property name matching your target
                if (jsonReader.TokenType == JsonToken.PropertyName && 
                    jsonReader.Value?.ToString() == targetKey)
                {
                    // Advance to the property's value token
                    if (jsonReader.Read())
                    {
                        return jsonReader.Value?.ToString();
                    }
                }
            }

            return null; // Key not found
        }
    }
}