using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using Unity.Mathematics;

using System;
using System.Collections.Generic;

using TMPro;

namespace ProceduralMeshes {

    public class LayerConfigurerUI : MonoBehaviour
    {
        private RectTransform panelRect;
        private LayoutElement stackLayout;
        public int textureIndex;
        public List<int3> textureBands;
        public List<string> textureNames;
        public List<int> textureNumberOfBands;
        public List<int> textureDisplayModes;
        public Color panelColour = new Color(0.85f, 0.85f, 0.85f, 0.85f);
        public Color headerColour = new Color(0.75f, 0.75f, 0.75f, 1f);
        public Color textColour = Color.black;
        public int titleHeight = 60;
        public int panelWidth = 400;
        public LayerControllerUI layerController;
        TMP_Dropdown singleBandDropdown;
        TMP_Dropdown multiBandDropdownRed;
        TMP_Dropdown multiBandDropdownGreen;
        TMP_Dropdown multiBandDropdownBlue;
        private static readonly string[] displayModeNames =
        {
            "Singleband grey",
            "Singleband pseudocolor",
            "Multiband color"
        };

        private GameObject[] displayModePanels;
        public void Initialize(int textureIndex, List<string> textureNames, List<int3> textureBands, List<int> textureNumberOfBands, List<int> textureDisplayModes, LayerControllerUI layerController)
        {
            this.textureIndex = textureIndex;
            this.textureNames = textureNames;
            this.textureBands = textureBands;
            this.textureNumberOfBands = textureNumberOfBands;
            this.textureDisplayModes = textureDisplayModes;
            this.layerController = layerController;
            GenerateUI();
        }
        public void GenerateUI()
        {

            // Create the main panel.
            GameObject panel = CreateUIObject(
                "LayerConfigurePanel",
                transform
            );

            panelRect = panel.GetComponent<RectTransform>();

            panelRect.pivot = new Vector2(0.5f, 0.5f);

            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;

            VerticalLayoutGroup externalLayout =
                panel.AddComponent<VerticalLayoutGroup>();

            externalLayout.childControlWidth = true;
            externalLayout.childForceExpandHeight = false;
            externalLayout.childForceExpandWidth = true;

            LayoutElement headerLayout = CreateHeader(panel.transform);
            
            panelRect.sizeDelta = new Vector2(headerLayout.preferredWidth, 0f);

            ContentSizeFitter panelSizeFitter =
                panel.AddComponent<ContentSizeFitter>();

            panelSizeFitter.horizontalFit =
                ContentSizeFitter.FitMode.Unconstrained;
            panelSizeFitter.verticalFit =
                ContentSizeFitter.FitMode.PreferredSize;

            // Stacked layout for texture display
            CreateConfigurePanel(panel.transform);
        }

        private LayoutElement CreateHeader(Transform parent)
        {
            GameObject header = CreateUIObject(
                "Header",
                parent
            );

            header.AddComponent<PanelHeaderDragHandler>()
                .Initialize(parent as RectTransform);            

            Image headerImage = header.AddComponent<Image>();
            headerImage.color = headerColour;

            LayoutElement headerLayout =
                header.AddComponent<LayoutElement>();

            headerLayout.minHeight = titleHeight;
            headerLayout.preferredHeight = titleHeight;
            headerLayout.flexibleHeight = 0f;
            headerLayout.flexibleWidth = 1f;

            Text title = CreateText(
                "Title",
                header.transform,
                "Configure Layer " + textureNames[textureIndex],
                25,
                FontStyle.Bold,
                TextAnchor.MiddleLeft
            );

            RectTransform titleRect = title.GetComponent<RectTransform>();

            titleRect.anchorMin = new Vector2(0f, 0f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.offsetMin = new Vector2(12f, 0f);
            titleRect.offsetMax = new Vector2(-52f, 0f);

            headerLayout.preferredWidth = title.preferredWidth + 64f;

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

            return headerLayout;
        }
        private void CreateConfigurePanel(Transform parent)
        {

            GameObject panel = CreateUIObject("ActualLayerConfigureUI", parent);

            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = panelColour;

            LayoutElement contentLayout = panel.AddComponent<LayoutElement>();
            contentLayout.minWidth = 0f;
            contentLayout.flexibleWidth = 1f;

            VerticalLayoutGroup panelLayout = panel.AddComponent<VerticalLayoutGroup>();
            panelLayout.spacing = 8f;
            panelLayout.padding = new RectOffset(8, 8, 8, 8);
            panelLayout.childAlignment = TextAnchor.UpperLeft;
            panelLayout.childControlWidth = true;
            panelLayout.childControlHeight = true;
            panelLayout.childForceExpandWidth = false;
            panelLayout.childForceExpandHeight = false;

            TMP_Dropdown dropdown = CreateDropdown(panel.transform, new List<string>(displayModeNames), 48f, textureDisplayModes[textureIndex]);

            GameObject stack = CreateUIObject("DisplayModeStack", panel.transform);

            stackLayout = stack.AddComponent<LayoutElement>();
            stackLayout.minHeight = 0f;
            stackLayout.preferredHeight = 0f;
            stackLayout.flexibleHeight = 1f;

            displayModePanels = new GameObject[displayModeNames.Length];
            for (int i = 0; i < displayModeNames.Length; i++)
                displayModePanels[i] = CreateModePanel(stack.transform, displayModeNames[i]);

            dropdown.onValueChanged.AddListener(SetVisibleDisplayMode);
            SetVisibleDisplayMode(dropdown.value);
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

            LayoutElement dropdownLayout = dropdown.GetComponent<LayoutElement>();
            if (dropdownLayout == null)
                dropdownLayout = dropdown.gameObject.AddComponent<LayoutElement>();

            dropdownLayout.minHeight = optionHeight;
            dropdownLayout.preferredHeight = optionHeight;
            dropdownLayout.flexibleHeight = 0f;

            if (dropdown.captionText != null)
            {
                dropdown.captionText.fontSize = 25f;
                dropdown.captionText.color = Color.black;
            }

            if (dropdown.itemText != null)
            {
                dropdown.itemText.fontSize = 25f;
                dropdown.itemText.color = Color.black;
            }

            TMP_Text optionText = dropdown.itemText;
            if (optionText != null)
            {
                RectTransform labelRect = optionText.rectTransform;
                labelRect.anchorMin = Vector2.zero;
                labelRect.anchorMax = Vector2.one;
                labelRect.offsetMin = new Vector2(24f, 0.5f);
                labelRect.offsetMax = new Vector2(-8f, 0.5f);

                optionText.margin = new Vector4(0f,0f,0f,0f);
                optionText.verticalAlignment = VerticalAlignmentOptions.Middle;
                optionText.enableAutoSizing = false;
                optionText.overflowMode = TextOverflowModes.Overflow;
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

            float longestLabelWidth = 0f;

            foreach (string option in options)
            {
                longestLabelWidth = Mathf.Max(
                    longestLabelWidth,
                    dropdown.itemText.GetPreferredValues(option, 10000f, 10000f).x
                );
            }

            const float dropdownPadding = 50f;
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
                templateRect.SetSizeWithCurrentAnchors(
                    RectTransform.Axis.Vertical,
                    displayModeNames.Length * optionHeight
                );

                templateRect.SetSizeWithCurrentAnchors(
                    RectTransform.Axis.Horizontal,
                    desiredWidth
                );                

                Transform content = templateRect.Find("Viewport/Content");
                RectTransform contentRect = content as RectTransform;
                contentRect.SetSizeWithCurrentAnchors(
                    RectTransform.Axis.Vertical,
                    optionHeight
                );
                if (contentRect != null)
                {
                    contentRect.SetSizeWithCurrentAnchors(
                        RectTransform.Axis.Horizontal,
                        desiredWidth
                    );
                    LayoutRebuilder.MarkLayoutForRebuild(contentRect);
                }
            }            

            dropdown.value = startingOption;

        return dropdown;
            
        }

        private TMP_Dropdown BandPicker(Transform parent, string bandName, int bandType, float bandLabelWidth)
        {
            GameObject bandPicker = CreateUIObject("BandPicker", parent);
            HorizontalLayoutGroup horizontalLayout = bandPicker.AddComponent<HorizontalLayoutGroup>();  
            horizontalLayout.childControlWidth = true;
            horizontalLayout.childControlHeight = true;
            horizontalLayout.childForceExpandWidth = false;
            horizontalLayout.childForceExpandHeight = false;          
            Text bandReferer = CreateText(
                            "BandReferer",
                            bandPicker.transform,
                            $"Band {bandName}",
                            20,
                            FontStyle.Bold,
                            TextAnchor.MiddleLeft
                        );            
            bandReferer.horizontalOverflow = HorizontalWrapMode.Overflow;
            bandReferer.verticalOverflow = VerticalWrapMode.Overflow;           

            LayoutElement labelLayout = bandReferer.gameObject.AddComponent<LayoutElement>();
            labelLayout.minWidth = bandLabelWidth;
            labelLayout.preferredWidth = bandLabelWidth;
            labelLayout.flexibleWidth = 0f;
            labelLayout.preferredHeight = 30f;      

            List<string> options = new List<string>();
            for (int i = 1; i <= textureNumberOfBands[textureIndex]; i++)
            {
                options.Add($"Band {i}");
            }
            TMP_Dropdown bandDropdown = CreateDropdown(bandPicker.transform, options, 30f,textureBands[textureIndex][bandType>0 ? bandType-1 : bandType]);
            bandDropdown.onValueChanged.AddListener((int selectedIndex) =>
            {
                PickBand(selectedIndex, bandType);
            });
            return bandDropdown;
        }

        private void PickBand(int bandIndex, int bandType)
        {
            int3 bands = textureBands[textureIndex];

            if (bandType == 0)
            {
                bands = new int3(bandIndex);
            }
            else if (bandType == 1)
            {
                bands.x = bandIndex;
            }
            else if (bandType == 2)
            {
                bands.y = bandIndex;
            }
            else if (bandType == 3)
            {
                bands.z = bandIndex;
            }

            textureBands[textureIndex] = bands;
            layerController.textureInfoChanged = true;
        }

        private GameObject CreateModePanel(Transform parent, string modeName)
        {
            GameObject modePanel = CreateUIObject(modeName, parent);


            RectTransform modeRect = modePanel.GetComponent<RectTransform>();
            modeRect.anchorMin = Vector2.zero;
            modeRect.anchorMax = Vector2.one;
            modeRect.offsetMin = Vector2.zero;
            modeRect.offsetMax = Vector2.zero;

            VerticalLayoutGroup layout = modePanel.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 8f;
            layout.padding = new RectOffset(8, 8, 8, 8);
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            if (modeName == "Singleband grey")
            {
                singleBandDropdown = BandPicker(modePanel.transform, "Grey",0, 105f);
            }
            else if (modeName == "Multiband color")
            {
                multiBandDropdownRed = BandPicker(modePanel.transform, "Red",1, 120f);
                multiBandDropdownGreen = BandPicker(modePanel.transform, "Green",2, 120f);
                multiBandDropdownBlue = BandPicker(modePanel.transform, "Blue",3, 120f);
            }


            /*Text heading = CreateText(
                "ModeTitle",
                modePanel.transform,
                modeName,
                20,
                FontStyle.Bold,
                TextAnchor.MiddleLeft
            );

            heading.horizontalOverflow = HorizontalWrapMode.Overflow;
            heading.verticalOverflow = VerticalWrapMode.Overflow;

            LayoutElement headingLayout = heading.gameObject.AddComponent<LayoutElement>();
            headingLayout.preferredHeight = 30f;*/

            return modePanel;
        }
        private void SetVisibleDisplayMode(int selectedIndex)
        {
            if (displayModePanels == null ||
                selectedIndex < 0 ||
                selectedIndex >= displayModePanels.Length)
                return;

            for (int i = 0; i < displayModePanels.Length; i++)
                displayModePanels[i].SetActive(i == selectedIndex);

            RectTransform selectedPanel =
                displayModePanels[selectedIndex].GetComponent<RectTransform>();

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(selectedPanel);


            stackLayout.preferredHeight =
                LayoutUtility.GetPreferredHeight(selectedPanel);

            RectTransform stackParent =
                stackLayout.transform.parent as RectTransform;

            if (stackParent != null)
                LayoutRebuilder.MarkLayoutForRebuild(stackParent);

            LayoutRebuilder.MarkLayoutForRebuild(panelRect);
            textureDisplayModes[textureIndex] = selectedIndex;
            if (selectedIndex == 0)
            {
                textureBands[textureIndex] = new int3(textureBands[textureIndex].x, textureBands[textureIndex].x, textureBands[textureIndex].x);
                singleBandDropdown.value = textureBands[textureIndex].x;
                layerController.textureInfoChanged = true;
            }
            else if (selectedIndex == 2)
            {
                multiBandDropdownRed.value = textureBands[textureIndex].x;
                multiBandDropdownGreen.value = textureBands[textureIndex].y;
                multiBandDropdownBlue.value = textureBands[textureIndex].z;
                layerController.textureInfoChanged = true;
            }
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

        private sealed class PanelHeaderDragHandler :
            MonoBehaviour, IBeginDragHandler, IDragHandler
        {
            private RectTransform panelRect;
            private Vector2 pointerOffset;

            public void Initialize(RectTransform panelRect)
            {
                this.panelRect = panelRect;
            }

            public void OnBeginDrag(PointerEventData eventData)
            {
                RectTransform parentRect = panelRect.parent as RectTransform;

                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    parentRect,
                    eventData.position,
                    eventData.pressEventCamera,
                    out Vector2 pointerPosition))
                {
                    pointerOffset = panelRect.anchoredPosition - pointerPosition;
                }
            }

            public void OnDrag(PointerEventData eventData)
            {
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
        }

    }
}