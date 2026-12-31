using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using Unity.Mathematics;

using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace ProceduralMeshes {

    public class NameVersionUI : MonoBehaviour
    {

        public string oldVersionName;
        public Color panelColour = new Color(0.85f, 0.85f, 0.85f, 0.85f);
        public Color headerColour = new Color(0.75f, 0.75f, 0.75f, 1f);
        public Color textColour = Color.black;        
        public ProceduralMeshSimplerApproach owner;
        public GameObject verticalExaggerationUI;
        private InputField Nameinput;
        private Button launchButton;
        private GameObject inputObject;
        private RectTransform panelRect;
        public int titleHeight = 60;  
        public bool branching;      
        public void Initialize(string oldVersionName, bool branching, GameObject verticalExaggerationUI, ProceduralMeshSimplerApproach owner)
        {
            this.oldVersionName = oldVersionName;
            this.verticalExaggerationUI = verticalExaggerationUI;
            this.owner = owner;
            this.branching = branching;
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
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;

            Image panelImage = panelObject.AddComponent<Image>();
            panelImage.color = panelColour;
            panelImage.raycastTarget = true;

            VerticalLayoutGroup layout = panelObject.AddComponent<VerticalLayoutGroup>();
            //layout.padding = new RectOffset(15, 30, 15, 30);
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            ContentSizeFitter fitter = panelObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;  
            CreateHeader(panelObject.transform);
            CreateMainPanel(panelObject.transform);            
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
            panelImage.color = panelColour;
            panelImage.raycastTarget = false;

            VerticalLayoutGroup layout = panelObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(15, 30, 15, 30);
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            
            if (branching)
            {
                CreateText("SaveMessage", panelObject.transform, $"Changes saved for version {oldVersionName}. Future changes will be saved to a new version.", 20, FontStyle.Bold,TextAnchor.MiddleLeft);              
            }
            CreateSetNameRow(panelObject.transform);              
            Nameinput = CreateInputField(panelObject.transform);
            Nameinput.text = "New version";
            Nameinput.onEndEdit.AddListener(value =>
            {
                if (launchButton != null)
                {
                    launchButton.interactable = value.Length > 0;
                }
            });

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(panelRect);

            LayoutElement inputLayout = inputObject.AddComponent<LayoutElement>();
            LayoutElement mainPanelLayout = panelObject.AddComponent<LayoutElement>();

            float desiredWidth = Mathf.Min(LayoutUtility.GetPreferredWidth(panelRect),900f);

            mainPanelLayout.minWidth = desiredWidth;
            mainPanelLayout.preferredWidth = desiredWidth;

            panelRect.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal,
                desiredWidth
            );

            inputLayout.minWidth = desiredWidth - 30f;
            inputLayout.preferredWidth = inputLayout.minWidth;
            inputLayout.minHeight = 40f;
            inputLayout.preferredHeight = 40f;

            CreateLaunchButton(panelObject.transform);
        }

        private void CreateSetNameRow(Transform parent)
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
            Text remaneMessage = CreateText("RenameMessage", row.transform, "Set the name for the new version:", 25, FontStyle.Bold,TextAnchor.MiddleLeft); 

            GameObject spacer = CreateUIObject("FlexibleSpacer", row.transform);
            LayoutElement spacerLayout = spacer.AddComponent<LayoutElement>();
            spacerLayout.flexibleWidth = 1f;
        }

        private InputField CreateInputField(Transform parent)
        {
            inputObject = CreateUIObject(
                "OpacityInput",
                parent
            );

            Image inputBackground =
                inputObject.AddComponent<Image>();

            inputBackground.color =
                new Color(0.1f, 0.1f, 0.1f, 1f);

            InputField input =
                inputObject.AddComponent<InputField>();

            input.lineType =
                InputField.LineType.SingleLine;

            // Text.
            Text text = CreateText(
                "Text",
                inputObject.transform,
                "New version",
                19,
                FontStyle.Normal,
                TextAnchor.MiddleCenter
            );

            text.color = Color.white;

            RectTransform textRect =
                text.GetComponent<RectTransform>();

            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(3f, 1f);
            textRect.offsetMax = new Vector2(-3f, -1f);

            input.textComponent = text;

            // Placeholder.
            Text placeholder = CreateText(
                "Placeholder",
                inputObject.transform,
                "0.00",
                19,
                FontStyle.Italic,
                TextAnchor.MiddleCenter
            );

            placeholder.color =
                new Color(0.6f, 0.6f, 0.6f);

            RectTransform placeholderRect =
                placeholder.GetComponent<RectTransform>();

            placeholderRect.anchorMin = Vector2.zero;
            placeholderRect.anchorMax = Vector2.one;
            placeholderRect.offsetMin = new Vector2(3f, 1f);
            placeholderRect.offsetMax = new Vector2(-3f, -1f);

            input.placeholder = placeholder;

            input.customCaretColor = true;
            input.caretColor = Color.white;
            input.caretWidth = 2;
            input.caretBlinkRate = 0.55f;
            input.selectionColor = new Color(0.2f, 0.55f, 0.9f, 0.5f);

            return input;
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
            launchButton = CreateIconButton(row.transform, "Set version name");
            launchButton.onClick.AddListener(SetVersionName);
        }


        private void SetVersionName()
        {
            owner.versionName = Nameinput.text;
            verticalExaggerationUI.GetComponent<VerticalExaggerationUI>().versionName = Nameinput.text;
            verticalExaggerationUI.GetComponent<VerticalExaggerationUI>().currentVersionText.text = $"Current project version: {Nameinput.text}";   
            verticalExaggerationUI.GetComponent<VerticalExaggerationUI>().projectNumberOfVersions++;
            owner.projectNumberOfVersions++;
            Destroy(owner.nameVersionUICanvasObject);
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
                branching ? "Branching out to new version" : "Starting a new version",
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