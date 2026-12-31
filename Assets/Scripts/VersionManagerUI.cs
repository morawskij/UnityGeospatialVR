using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using Unity.Mathematics;

using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TMPro;

namespace ProceduralMeshes {

    public class VersionManagerUI : MonoBehaviour
    {
        public string currentVersionPath;
        public Color panelColour = new Color(0.85f, 0.85f, 0.85f, 0.85f);
        public Color headerColour = new Color(0.75f, 0.75f, 0.75f, 1f);
        public Color textColour = Color.black;       
        string currentProject;
        List<string> projectNames = new List<string>();
        List<int> numberOfVersions = new List<int>();
        List<List<string>> versionNames = new List<List<string>>();
        List<List<string>> versionPaths = new List<List<string>>();
        private readonly List<bool> expandedProjects = new List<bool>();
        private readonly List<Transform> versionContainers = new List<Transform>();
        private readonly List<Text> expandArrowLabels = new List<Text>();
        private RectTransform panelRect;
        private int titleHeight = 60;   
        public Texture2D binIcon; 
        private TooltipUI tooltip;
        public void Initialize(string currentVersionPath, Texture2D binIcon)
        {
            this.currentVersionPath = currentVersionPath;
            this.currentProject = currentVersionPath.Split("/")[1];
            this.binIcon = binIcon;
            GetProjectNamesAndVersions();
            GenerateUI();
        }

        private void GenerateUI()
        {
            Transform oldPanel = transform.Find("VersionNamerUI");

            if (oldPanel != null)
                Destroy(oldPanel.gameObject);

            GameObject panelObject = CreateUIObject(
                "VersionNamerUI",
                transform
            );

            panelRect = panelObject.GetComponent<RectTransform>();

            panelObject.AddComponent<PanelHeaderDragHandler>()
                .Initialize(panelRect);   

            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 1f);
            panelRect.anchoredPosition = Vector2.zero;

            Image panelImage = panelObject.AddComponent<Image>();
            panelImage.color = panelColour;
            panelImage.raycastTarget = true;

            VerticalLayoutGroup layout = panelObject.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            ContentSizeFitter fitter = panelObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;  
            CreateHeader(panelObject.transform);
            expandedProjects.Clear();
            versionContainers.Clear();
            expandArrowLabels.Clear();
            CreateMainPanel(panelObject.transform);        
            Canvas.ForceUpdateCanvases();
            panelRect.anchoredPosition = new Vector2(
                0f,
                panelRect.rect.height * 0.5f
            );    
        }


        private void CreateHeader(Transform parent)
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
                "Project & version manager",
                25,
                FontStyle.Bold,
                TextAnchor.MiddleLeft
            );

            RectTransform titleRect = headerName.GetComponent<RectTransform>();

            titleRect.anchorMin = new Vector2(0f, 0f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.offsetMin = new Vector2(12f, 0f);
            titleRect.offsetMax = new Vector2(-52f, 0f);

            headerLayout.preferredWidth = headerName.preferredWidth + 64f;

            Button closeButton = CreateRoundedTextButton(
                "ClosePanelButton",
                header.transform,
                "x"
            );

            RectTransform closeRect = closeButton.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(1f, 0.5f);
            closeRect.anchorMax = new Vector2(1f, 0.5f);
            closeRect.pivot = new Vector2(1f, 0.5f);
            closeRect.anchoredPosition = new Vector2(-12f, 0f);

            closeButton.onClick.AddListener(() =>
            {
                Destroy(parent.parent.gameObject);
            });
        }

        private Button CreateRoundedTextButton(
            string objectName,
            Transform parent,
            string label)
        {
            GameObject buttonObject = CreateUIObject(objectName, parent);

            Image background = buttonObject.AddComponent<Image>();
            background.sprite =
                Resources.Load<Sprite>("UI/RoundedButton");
            background.type = Image.Type.Sliced;
            background.color = new Color(0.6f, 0.6f, 0.6f, 1f);

            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = background;

            LayoutElement layout = buttonObject.AddComponent<LayoutElement>();

            Text text = CreateText(
                "Label",
                buttonObject.transform,
                label,
                25,
                FontStyle.Bold,
                TextAnchor.MiddleCenter
            );

            text.horizontalOverflow = HorizontalWrapMode.Overflow;

            layout.minWidth = label.Length > 1 ? text.preferredWidth + 40f : text.preferredWidth + 24f;
            layout.preferredWidth = layout.minWidth;
            layout.minHeight = label.Length > 1 ? text.preferredHeight + 15f : text.preferredHeight + 2f;
            layout.preferredHeight = layout.minHeight;

            RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
            buttonRect.sizeDelta = new Vector2(
                layout.preferredWidth,
                layout.preferredHeight
            );

            RectTransform textRect = text.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            return button;
        } 
        private void CreateMainPanel(Transform parent)
        {

            GameObject panelObject = CreateUIObject(
                "VersionNameUIMainPanel",
                parent
            );

            RectTransform panelRect = panelObject.GetComponent<RectTransform>();

            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;

            Image panelImage = panelObject.AddComponent<Image>();
            panelImage.color = new Color(0.9f,0.9f,0.9f,1f);
            panelImage.raycastTarget = false;

            VerticalLayoutGroup layout = panelObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(15, 15, 15, 15);
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            for(int i = 0; i<projectNames.Count; i++)
            {
                CreateProjectSubgroup(panelObject.transform, i);
            }
            Canvas.ForceUpdateCanvases();

            RectTransform mainPanelRect = panelObject.GetComponent<RectTransform>();
            float expandedWidth = LayoutUtility.GetPreferredWidth(mainPanelRect);
            float fixedWidth = Mathf.Min(expandedWidth, 900f);

            LayoutElement widthConstraint = panelObject.AddComponent<LayoutElement>();
            widthConstraint.minWidth = fixedWidth;
            widthConstraint.preferredWidth = fixedWidth;
            widthConstraint.flexibleWidth = 0f;

            for (int i = 0; i < versionContainers.Count; i++)
            {
                versionContainers[i].gameObject.SetActive(expandedProjects[i]);
            }

            tooltip = CreateTooltip();
        }        

        public void CreateProjectSubgroup(Transform parent, int i)
        {
            GameObject subgroup = CreateUIObject("ProjectSubgroup", parent);

            VerticalLayoutGroup subgroupLayout =
                subgroup.AddComponent<VerticalLayoutGroup>();

            subgroupLayout.childControlWidth = true;
            subgroupLayout.childControlHeight = true;
            subgroupLayout.childForceExpandWidth = true;
            subgroupLayout.childForceExpandHeight = false;

            bool isExpanded = projectNames[i] == currentProject;
            expandedProjects.Add(isExpanded);

            CreateManagerRow(subgroup.transform, projectNames[i], true, i, 0);

            GameObject versionContainer = CreateUIObject(
                "VersionRows",
                subgroup.transform
            );

            VerticalLayoutGroup versionLayout =
                versionContainer.AddComponent<VerticalLayoutGroup>();

            versionLayout.childControlWidth = true;
            versionLayout.childControlHeight = true;
            versionLayout.childForceExpandWidth = true;
            versionLayout.childForceExpandHeight = false;

            versionContainers.Add(versionContainer.transform);

            for (int j = 0; j < numberOfVersions[i]; j++)
            {
                CreateManagerRow(
                    versionContainer.transform,
                    versionNames[i][j],
                    false,
                    i,
                    j
                );
            }

        }

        public void CreateManagerRow(Transform parent, string name, bool isProject, int i, int j)
        {
            GameObject row = CreateUIObject(
                "ManagerRow",
                parent
            );

            LayoutElement rowLayout =
                row.AddComponent<LayoutElement>();

            rowLayout.preferredHeight = 40f;

            Image rowImage = row.AddComponent<Image>();

            rowImage.color = isProject ? (name == currentProject ? new Color(0.27f,0.27f,0.8f,1f) : new Color(0.9f,0.9f,0.9f,1f)) : (currentVersionPath == versionPaths[i][j] ? new Color(0.32f,0.32f,0.8f,1f) : (j%2==0 ? new Color(0.55f,0.55f,0.55f,1f) : new Color(0.725f,0.725f,0.725f,1f)));
            rowImage.raycastTarget = false;

            HorizontalLayoutGroup rowGroup =
                row.AddComponent<HorizontalLayoutGroup>();

            rowGroup.spacing = 15f;
            rowGroup.childAlignment = TextAnchor.MiddleLeft;

            rowGroup.childControlWidth = true;
            rowGroup.childControlHeight = true;

            rowGroup.childForceExpandWidth = false;
            rowGroup.childForceExpandHeight = false;

            if (isProject)
            {
                CreateExpandButton(row.transform, i, rowImage.color);
            }
            else
            {
                GameObject indent = CreateUIObject("FixedIndent", row.transform);
                LayoutElement indentLayout = indent.AddComponent<LayoutElement>();
                indentLayout.minWidth = 40f;
                indentLayout.preferredWidth = 40f;
                indentLayout.flexibleWidth = 0f;
            }

            TMP_Text nameText = CreateNameLabel(row.transform, name);
            float naturalWidth = nameText.GetPreferredValues(
                name,
                Mathf.Infinity,
                Mathf.Infinity
            ).x;

            LayoutElement nameLayout =
                nameText.gameObject.AddComponent<LayoutElement>();

            nameLayout.minWidth = 0f;
            nameLayout.preferredWidth = Mathf.Min(naturalWidth, 600f);
            nameLayout.flexibleWidth = 0f;

            if (naturalWidth > 600f)
            {
                AddTooltip(nameText.gameObject, name);
            }


            GameObject spacer = CreateUIObject("FlexibleSpacer", row.transform);
            LayoutElement spacerLayout = spacer.AddComponent<LayoutElement>();
            spacerLayout.flexibleWidth = 1f;            
            Button renameButton = CreateIconButton(row.transform,"Rename");
            renameButton.onClick.AddListener(() => {ActivateRename(isProject,i,j);});
            Button deleteButton = CreateIconButton(row.transform,binIcon);
            deleteButton.onClick.AddListener(() => {ConfirmDeleteRequest(isProject,i,j);});
            if (isProject)
            {
                GameObject antiIndent = CreateUIObject("FixedAntIndent", row.transform);
                LayoutElement antiIndentLayout = antiIndent.AddComponent<LayoutElement>();
                antiIndentLayout.minWidth = 8f;
                antiIndentLayout.preferredWidth = 8f;
                antiIndentLayout.flexibleWidth = 0f;
            }
        }

        private TMP_Text CreateNameLabel(Transform parent, string value)
        {
            GameObject labelObject = CreateUIObject("NameLabel", parent);
            TMP_Text label = labelObject.AddComponent<TextMeshProUGUI>();

            label.text = value;
            label.fontSize = 20f;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.overflowMode = TextOverflowModes.Ellipsis;
            label.color = textColour;
            label.raycastTarget = true;

            return label;
        }

        public void CreateExpandButton(Transform parent, int i, Color color)
        {
            Button expandButton = CreateInconspicuousButton(
                parent,
                expandedProjects[i] ? "▼" : "▶", color
            );

            Text arrowLabel = expandButton.GetComponentInChildren<Text>();
            expandArrowLabels.Add(arrowLabel);

            expandButton.onClick.AddListener(() => ExpandVersionCatalogue(i));
        }

        public void ExpandVersionCatalogue(int i)
        {
            expandedProjects[i] = !expandedProjects[i];
            versionContainers[i].gameObject.SetActive(expandedProjects[i]);
            expandArrowLabels[i].text = expandedProjects[i] ? "▼" : "▶";
        }

        public void ActivateRename(bool isProject, int i, int j)
        {
            Debug.Log("Rename activated");
            return;
        }

        public void ConfirmDeleteRequest(bool isProject, int i, int j)
        {
            Debug.Log("Delete request registered");
            return;
        }

        public void GetProjectNamesAndVersions()
        {
            string[] subdirectories = Directory.GetDirectories("Projects");
            int i = 0;
            foreach (string subdir in subdirectories)
            {
                projectNames.Add(subdir.Split("/")[1]);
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

        private Button CreateInconspicuousButton(
            Transform parent,
            string symbol, 
            Color color)
        {
            GameObject buttonObject = CreateUIObject(
                symbol,
                parent
            );

            Image buttonBackground = buttonObject.AddComponent<Image>();
            buttonBackground.color = color;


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
    

    private Button CreateIconButton(
        Transform parent,
        Texture2D iconTexture)
    {
        GameObject buttonObject = CreateUIObject(
            "IconButton",
            parent
        );

        Image buttonBackground = buttonObject.AddComponent<Image>();
        buttonBackground.color = new Color(0.5f, 0.5f, 0.5f, 1f);

        Outline border = buttonObject.AddComponent<Outline>();
        border.effectColor = new Color(1f, 1f, 1f, 0.18f);
        border.effectDistance = new Vector2(2f, 2f);
        border.useGraphicAlpha = true;

        Shadow shadow = buttonObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
        shadow.effectDistance = new Vector2(0f, -2f);
        shadow.useGraphicAlpha = true;

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = buttonBackground;

        LayoutElement layout = buttonObject.AddComponent<LayoutElement>();
        //layout.preferredWidth = 16f;
        //layout.minWidth = 16f;
        layout.preferredHeight = 32f;
        layout.preferredWidth = 32f;

        RawImage icon = CreateUIObject("Icon", buttonObject.transform)
            .AddComponent<RawImage>();

        icon.texture = iconTexture;
        icon.raycastTarget = false;

        RectTransform iconRect = icon.rectTransform;
        iconRect.anchorMin = Vector2.zero;
        iconRect.anchorMax = Vector2.one;
        iconRect.offsetMin = new Vector2(3f, 3f);
        iconRect.offsetMax = new Vector2(-3f, -3f);

        return button;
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
            buttonBackground.color = new Color(0.8f, 0.8f, 0.8f, 1f);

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
    
        private TooltipUI CreateTooltip()
        {
            GameObject tooltipObject = CreateUIObject(
                "Tooltip",
                transform
            );

            RectTransform tooltipRect =
                tooltipObject.GetComponent<RectTransform>();

            tooltipRect.anchorMin = new Vector2(0f, 0f);
            tooltipRect.anchorMax = new Vector2(0f, 0f);
            tooltipRect.pivot = new Vector2(0f, 0f);

            Image background = tooltipObject.AddComponent<Image>();

            background.color =
                new Color(0.08f, 0.08f, 0.08f, 0.95f);

            Text text = CreateText(
                "TooltipText",
                tooltipObject.transform,
                "",
                18,
                FontStyle.Normal,
                TextAnchor.MiddleCenter,
                Color.white
            );

            RectTransform textRect =
                text.GetComponent<RectTransform>();

            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(5f, 2f);
            textRect.offsetMax = new Vector2(-5f, -2f);

            background.raycastTarget = false;

            tooltipObject.SetActive(false);

            TooltipUI tooltipComponent =
                tooltipObject.AddComponent<TooltipUI>();

            tooltipComponent.Initialise(
                tooltipRect,
                text,
                transform as RectTransform
            );

            return tooltipComponent;
        }

        private void AddTooltip(
            GameObject target,
            string tooltipText)
        {
            EventTrigger trigger =
                target.GetComponent<EventTrigger>();

            if (trigger == null)
                trigger = target.AddComponent<EventTrigger>();

            if (trigger.triggers == null)
                trigger.triggers = new List<EventTrigger.Entry>();

            EventTrigger.Entry enter =
                new EventTrigger.Entry();

            enter.eventID =
                EventTriggerType.PointerEnter;

            enter.callback.AddListener(eventData =>
            {
                tooltip.Show(tooltipText);
            });

            trigger.triggers.Add(enter);

            EventTrigger.Entry exit =
                new EventTrigger.Entry();

            exit.eventID =
                EventTriggerType.PointerExit;

            exit.callback.AddListener(eventData =>
            {
                tooltip.Hide();
            });

            trigger.triggers.Add(exit);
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
            TextAnchor alignment,
            Color color)
        {
        
            GameObject textObject = CreateUIObject(objectName,parent);

            Text textComponent =
                textObject.AddComponent<Text>();

            textComponent.text = text;
            textComponent.font = Resources.GetBuiltinResource<Font>(
                "LegacyRuntime.ttf"
            );

            textComponent.horizontalOverflow = HorizontalWrapMode.Wrap;

            textComponent.fontSize = fontSize;
            textComponent.fontStyle = fontStyle;
            textComponent.alignment = alignment;
            textComponent.color = color;

            textComponent.raycastTarget = false;

            return textComponent;
        }

        private Text CreateText(
            string objectName,
            Transform parent,
            string text,
            int fontSize,
            FontStyle fontStyle,
            TextAnchor alignment)
        {
        
            GameObject textObject = CreateUIObject(objectName,parent);

            Text textComponent =
                textObject.AddComponent<Text>();

            textComponent.text = text;
            textComponent.font = Resources.GetBuiltinResource<Font>(
                "LegacyRuntime.ttf"
            );

            textComponent.horizontalOverflow = HorizontalWrapMode.Wrap;

            textComponent.fontSize = fontSize;
            textComponent.fontStyle = fontStyle;
            textComponent.alignment = alignment;
            textComponent.color = textColour;

            textComponent.raycastTarget = false;

            return textComponent;
        }

        private class TooltipUI : MonoBehaviour
            {
                private RectTransform tooltipRect;
                private Text tooltipText;
                private RectTransform canvasRect;

                public void Initialise(
                    RectTransform tooltipRect,
                    Text tooltipText,
                    RectTransform canvasRect)
                {
                    this.tooltipRect = tooltipRect;
                    this.tooltipText = tooltipText;
                    this.canvasRect = canvasRect;
                }

                public void Show(string message)
                {
                    tooltipText.text = message;
                    gameObject.SetActive(true);
                    transform.SetAsLastSibling();

                    float width = Mathf.Min(tooltipText.preferredWidth + 15f, 900f);
                    tooltipRect.SetSizeWithCurrentAnchors(
                        RectTransform.Axis.Horizontal,
                        width
                    );

                    Canvas.ForceUpdateCanvases();
                    LayoutRebuilder.ForceRebuildLayoutImmediate(
                        tooltipText.rectTransform
                    );

                    float height = tooltipText.preferredHeight + 15f;
                    tooltipRect.SetSizeWithCurrentAnchors(
                        RectTransform.Axis.Vertical,
                        height
                    );
                }

                public void Hide()
                {
                    gameObject.SetActive(false);
                }

                private void Update()
                {
                    if (!gameObject.activeSelf)
                        return;

                    Vector2 localPosition;

                    Canvas canvas = canvasRect.GetComponentInParent<Canvas>();

                    Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay
                        ? null
                        : canvas.worldCamera;

                    RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        canvasRect,
                        Input.mousePosition,
                        uiCamera,
                        out localPosition
                    );

                    tooltipRect.localPosition = new Vector3(
                        localPosition.x + 12f,
                        localPosition.y - 20f,
                        tooltipRect.localPosition.z
                    );
                }
            }    

        private sealed class PanelHeaderDragHandler :
            MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
        {
            private RectTransform panelRect;
            private Vector2 pointerOffset;
            public bool dragging;
            public void Initialize(RectTransform panelRect)
            {
                this.panelRect = panelRect;
            }

            public void OnBeginDrag(PointerEventData eventData)
            {
                dragging = false;
                if (StartedOnControl(eventData.pointerPress))
                    return;

                RectTransform parentRect = panelRect.parent as RectTransform;

                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    parentRect,
                    eventData.position,
                    eventData.pressEventCamera,
                    out Vector2 pointerPosition))
                {
                    pointerOffset = panelRect.anchoredPosition - pointerPosition;
                    dragging = true;
                }
            }

            public void OnDrag(PointerEventData eventData)
            {
                if (!dragging)
                    return;

                RectTransform parentRect = panelRect.parent as RectTransform;

                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    parentRect,
                    eventData.position,
                    eventData.pressEventCamera,
                    out Vector2 pointerPosition))
                {
                    panelRect.anchoredPosition = pointerPosition + pointerOffset;
                }
            }

            public void OnEndDrag(PointerEventData eventData)
            {
                dragging = false;
            }            

            private bool StartedOnControl(GameObject pressedObject)
            {
                if (pressedObject == null)
                    return false;

                for (Transform current = pressedObject.transform;
                    current != null && current != transform;
                    current = current.parent)
                {
                    if (current.GetComponent<Button>() != null ||
                        current.GetComponent<InputField>() != null)
                        return true;
                }

                return false;
            }

        }

    }

}