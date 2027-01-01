using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using Unity.Mathematics;

using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace ProceduralMeshes {
    public class WarningPanelUI : MonoBehaviour
    {
        public string warningMessage;
        public bool possibleToMoveOn;
        private RectTransform panelRect; 
        public ProceduralMeshSimplerApproach owner;
        public Color panelColour = new Color(0.75f, 0.75f, 0.75f, 1f);
        public Color headerColour = new Color(0.55f, 0.55f, 0.55f, 1f);
        public Color textColour = Color.black;        
        public int titleHeight = 60; 
        public Texture2D confirmChoiceTexture;
        public Texture2D denyChoiceTexture;

        private Action<bool> onClose;

        public void Initialize(string warningMessage, bool possibleToMoveOn, ProceduralMeshSimplerApproach owner, Texture2D confirmChoiceTexture, Texture2D denyChoiceTexture, Action<bool> onClose)
        {
            this.warningMessage = warningMessage;
            this.possibleToMoveOn = possibleToMoveOn;
            this.owner = owner;
            this.confirmChoiceTexture = confirmChoiceTexture;
            this.denyChoiceTexture = denyChoiceTexture;
            this.onClose = onClose;
            GenerateUI();
        }

        private void GenerateUI()
        {
            Transform oldPanel = transform.Find("WarningPanelUI");

            if (oldPanel != null)
                Destroy(oldPanel.gameObject);

            GameObject panelObject = CreateUIObject(
                "WarningPanelUI",
                transform
            );

            panelRect = panelObject.GetComponent<RectTransform>();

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
            layout.spacing = 18f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            Text warningText =CreateText("WarningMessage", panelObject.transform, warningMessage, 22, FontStyle.Bold,TextAnchor.MiddleLeft);   

            LayoutElement warningTextLayout =
                warningText.gameObject.AddComponent<LayoutElement>();

            warningTextLayout.preferredWidth =
                Mathf.Min(warningText.preferredWidth, 1155f);
            warningTextLayout.flexibleWidth = 0f;

            CreateButtonRow(panelObject.transform);           
        }

        private void CreateButtonRow(Transform parent)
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

            rowGroup.spacing = 100f;
            rowGroup.childAlignment = TextAnchor.MiddleLeft;

            rowGroup.childControlWidth = true;
            rowGroup.childControlHeight = true;

            rowGroup.childForceExpandWidth = false;
            rowGroup.childForceExpandHeight = false;
            if (possibleToMoveOn)
            {
                Button proceedButton = CreateIconButton(row.transform, "Proceed", confirmChoiceTexture);
                proceedButton.onClick.AddListener(() => {CloseWith(true);});                
            }     
            Button cancelButton = CreateIconButton(row.transform, "Cancel", denyChoiceTexture);  
            cancelButton.onClick.AddListener(() => {CloseWith(false);});           
        }

        private void CloseWith(bool outcome)
        {
            onClose?.Invoke(outcome);
            Destroy(owner.warningMessageUICanvasObject);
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
                "Warning!",
                25,
                FontStyle.Bold,
                TextAnchor.MiddleCenter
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
            string symbol,
            Texture2D visual)
        {
            GameObject buttonObject = CreateUIObject(
                symbol,
                parent
            );

            Image buttonBackground = buttonObject.AddComponent<Image>();
            buttonBackground.color = new Color(0.5f, 0.5f, 0.5f, 1f);

            Outline border = buttonObject.AddComponent<Outline>();
            border.effectColor = new Color(0f, 0f, 0f, 0.8f);
            border.effectDistance = new Vector2(2f, 2f);
            border.useGraphicAlpha = true;

            Shadow shadow = buttonObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
            shadow.effectDistance = new Vector2(0f, -2f);
            shadow.useGraphicAlpha = true;

            Button button =
                buttonObject.AddComponent<Button>();

            button.targetGraphic = buttonBackground;

            LayoutElement layout =
                buttonObject.AddComponent<LayoutElement>();

            layout.preferredHeight = 40f;

            RawImage icon = CreateUIObject("Icon", buttonObject.transform)
            .AddComponent<RawImage>();

            icon.texture = visual;
            icon.raycastTarget = false;

            Text notIcon = CreateText(
                "NotIcon",
                buttonObject.transform,
                symbol,
                20,
                FontStyle.Bold,
                TextAnchor.MiddleCenter
            );

            const float iconSize = 40f;
            const float leftPadding = 18f;
            const float gap = 6f;
            const float rightPadding = 18f;

            const float textWidthSlack = 12f;
            float textWidth = notIcon.preferredWidth + textWidthSlack;

            layout.minWidth =
                leftPadding + iconSize + gap + textWidth + rightPadding;
            layout.preferredWidth = layout.minWidth;
            layout.flexibleWidth = 0f;

            notIcon.horizontalOverflow = HorizontalWrapMode.Overflow;

            RectTransform iconRect = icon.rectTransform;
            iconRect.anchorMin = new Vector2(0f, 0.5f);
            iconRect.anchorMax = new Vector2(0f, 0.5f);
            iconRect.pivot = new Vector2(0f, 0.5f);
            iconRect.anchoredPosition = new Vector2(leftPadding, 0f);
            iconRect.sizeDelta = new Vector2(iconSize, iconSize);

            RectTransform notIconRect = notIcon.rectTransform;
            notIconRect.anchorMin = Vector2.zero;
            notIconRect.anchorMax = Vector2.one;
            notIconRect.offsetMin = new Vector2(leftPadding + iconSize + gap, 0f);
            notIconRect.offsetMax = new Vector2(-rightPadding, 0f);
            notIcon.raycastTarget = false;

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
    }
}
