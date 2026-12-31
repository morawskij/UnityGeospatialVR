using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using Unity.Mathematics;

using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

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
        public List<int> textureOffsets;
        public List<int> textureGains;
        public List<List<int2>> textureBandRangeValues;
        List<bool> texturePseudocolorContinuous;
        public List<int> texturePseudocolorIndexes;
        public List<string> availablePseudocolorNames;
        public List<List<Color>> availablePseudocolorSteps;
        public List<List<float>> availablePseudoColorStepPositions;
        public List<List<string>> textureBandNames;
        public List<bool> pseudocolorVisibilityToggles;
        public Color panelColour = new Color(0.85f, 0.85f, 0.85f, 0.85f);
        public Color headerColour = new Color(0.75f, 0.75f, 0.75f, 1f);
        public Color textColour = Color.black;
        public int titleHeight = 60;
        public int panelWidth = 400;
        public LayerControllerUI layerController;
        TMP_Dropdown pseudocolorRampDropdown;
        InputField singleBandMinValue;
        InputField singleBandMaxValue;
        InputField multiBandRedMinValue;
        InputField multiBandRedMaxValue;
        InputField multiBandGreenMinValue;
        InputField multiBandGreenMaxValue;
        InputField multiBandBlueMinValue;
        InputField multiBandBlueMaxValue;
        Button modifyButton;
        PseudocolorUI pseudocolorUI;
        BandRenameUI bandRenameUI;
        public Text headerName;
        private static readonly string[] displayModeNames =
        {
            "Singleband grey",
            "Singleband pseudocolor",
            "Multiband color"
        };
        private List<Sprite> colorRampPreviewSprites;
        private List<Texture2D> colorRampPreviewTextures;  

        private List<Sprite> colorRampPreviewSpritesNonContinuous;
        private List<Texture2D> colorRampPreviewTexturesNonContinuous;       

        public Texture2D resizeCursor; 
        public Texture2D resizeCursor90; 
        private const float ResizeHandleWidth = 10f;  
        private float minimumPanelWidth;      

        private readonly List<TMP_Dropdown> bandDropdowns =
            new List<TMP_Dropdown>();

        private readonly List<int> bandDropdownTypes =
            new List<int>();

        private GameObject[] displayModePanels;
        public void Initialize(int textureIndex, List<string> textureNames, List<int3> textureBands, List<int> textureNumberOfBands, List<int> textureDisplayModes, List<int> textureOffsets, List<int> textureGains, List<List<int2>> textureBandRangeValues, List<bool> texturePseudocolorContinuous, List<int> texturePseudocolorIndexes, List<string> availablePseudocolorNames, List<List<Color>> availablePseudocolorSteps, List<List<float>> availablePseudoColorStepPositions, List<List<string>> textureBandNames, List<bool> pseudocolorVisibilityToggles, Texture2D resizeCursor, Texture2D resizeCursor90, LayerControllerUI layerController)
        {
            this.textureIndex = textureIndex;
            this.textureNames = textureNames;
            this.textureBands = textureBands;
            this.textureNumberOfBands = textureNumberOfBands;
            this.textureDisplayModes = textureDisplayModes;
            this.layerController = layerController;
            this.textureOffsets = textureOffsets;
            this.textureGains = textureGains;
            this.textureBandRangeValues = textureBandRangeValues;
            this.texturePseudocolorContinuous = texturePseudocolorContinuous;
            this.texturePseudocolorIndexes = texturePseudocolorIndexes;
            this.availablePseudocolorNames = availablePseudocolorNames;
            this.availablePseudocolorSteps = availablePseudocolorSteps;
            this.availablePseudoColorStepPositions = availablePseudoColorStepPositions;
            this.textureBandNames = textureBandNames;
            this.pseudocolorVisibilityToggles = pseudocolorVisibilityToggles;
            this.resizeCursor = resizeCursor;
            this.resizeCursor90 = resizeCursor90;
            this.colorRampPreviewSprites = new List<Sprite>();
            this.colorRampPreviewTextures = new List<Texture2D>();
            this.colorRampPreviewSpritesNonContinuous = new List<Sprite>();
            this.colorRampPreviewTexturesNonContinuous = new List<Texture2D>();
            GenerateUI();
        }

		public void CreateBandRenameUI()
		{
			// Create the Canvas GameObject
			GameObject canvasObject = new GameObject("UI_Canvas_Band_Rename");

			// Add Canvas
			Canvas canvas = canvasObject.AddComponent<Canvas>();

			// Configure Canvas
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 12;

			// Add CanvasScaler
			CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();

			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1920, 1080);
			scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			scaler.matchWidthOrHeight = 0.5f;

			// Add GraphicRaycaster
			canvasObject.AddComponent<GraphicRaycaster>();

			bandRenameUI =
				canvasObject.AddComponent<BandRenameUI>();

			// Initialize it with your project data
			bandRenameUI.Initialize(textureIndex, textureNames, textureBandNames, textureNumberOfBands[textureIndex], resizeCursor, resizeCursor90, this);
		}

        public void GenerateUI()
        {
            // Remove any previously generated UI.
            Transform oldPanel = transform.Find("LayerConfigurePanel");

            if (oldPanel != null)
                Destroy(oldPanel.gameObject);

            bandDropdowns.Clear();
            bandDropdownTypes.Clear();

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

            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = panelColour;
            panelImage.raycastTarget = false;

            //Horizontal layout to accomodate the resize handle
            HorizontalLayoutGroup externalLayout =
                panel.AddComponent<HorizontalLayoutGroup>();

            externalLayout.childControlWidth = true;
            externalLayout.childForceExpandWidth = false;
            externalLayout.childControlHeight = true;

            ContentSizeFitter outerSizeFitter =
                panel.AddComponent<ContentSizeFitter>();
            outerSizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            outerSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            CreateUIPanelWithoutResizeHandle(panel.transform);
            CreateResizeHandle(panel.transform, resizeCursor);
        }

        public void CreateUIPanelWithoutResizeHandle(Transform parent)
        {

            // Create the main panel.
            GameObject panel = CreateUIObject(
                "LayerConfigurePanel",
                parent
            );

            LayoutElement contentLayout = panel.AddComponent<LayoutElement>();
            contentLayout.minWidth = 0f;
            contentLayout.flexibleWidth = 1f;

            panel.AddComponent<PanelHeaderDragHandler>()
                .Initialize(parent as RectTransform);   

            VerticalLayoutGroup externalLayout =
                panel.AddComponent<VerticalLayoutGroup>();

            externalLayout.childControlWidth = true;
            externalLayout.childForceExpandHeight = false;
            externalLayout.childForceExpandWidth = true;

            LayoutElement headerLayout = CreateHeader(panel.transform);
            
            panelRect.sizeDelta = new Vector2(headerLayout.preferredWidth + ResizeHandleWidth, 0f);

            ContentSizeFitter panelSizeFitter =
                panel.AddComponent<ContentSizeFitter>();

            panelSizeFitter.horizontalFit =
                ContentSizeFitter.FitMode.Unconstrained;
            panelSizeFitter.verticalFit =
                ContentSizeFitter.FitMode.PreferredSize;

            CreateConfigurePanel(panel.transform);
        }

        private void CreateResizeHandle(Transform parent, Texture2D resizeCursor)
        {
            GameObject handle = CreateUIObject("ResizeHandle", parent);
            LayoutElement handleLayout = handle.AddComponent<LayoutElement>();
            handleLayout.minWidth = ResizeHandleWidth;
            handleLayout.preferredWidth = ResizeHandleWidth;
            handleLayout.flexibleWidth = 0f;


            RectTransform handleRect = handle.GetComponent<RectTransform>();
            handleRect.anchorMin = new Vector2(1f, 0f);
            handleRect.anchorMax = new Vector2(1f, 1f);
            handleRect.pivot = new Vector2(0f, 0.5f);
            handleRect.sizeDelta = new Vector2(ResizeHandleWidth, 0f);

            Image hitArea = handle.AddComponent<Image>();
            hitArea.color = new Color(1f, 1f, 1f, 0.01f);

            handle.AddComponent<ResizeHandle>().Initialise(this, panelRect, resizeCursor);
        }    

        public void UpdateHeaderName(string newName)
        {
            headerName.text = "Configure Layer " + newName;
            if (bandRenameUI != null)
            {
                bandRenameUI.UpdateHeaderName(newName);
            }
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

            headerName = CreateText(
                "Title",
                header.transform,
                "Configure Layer " + textureNames[textureIndex],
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
            panelLayout.childForceExpandWidth = true;
            panelLayout.childForceExpandHeight = false;

            GameObject uppermostRow = CreateUppermostRow(panel.transform);

            GameObject stack = CreateUIObject("DisplayModeStack", panel.transform);

            stackLayout = stack.AddComponent<LayoutElement>();
            stackLayout.minHeight = 0f;
            stackLayout.preferredHeight = 0f;
            stackLayout.flexibleHeight = 1f;
            stackLayout.flexibleWidth = 1f;

            displayModePanels = new GameObject[displayModeNames.Length];
            for (int i = 0; i < displayModeNames.Length; i++)
                displayModePanels[i] = CreateModePanel(stack.transform, displayModeNames[i]);

            SetVisibleDisplayMode(textureDisplayModes[textureIndex]);    
            CreateBrightnessContrastArea(panel.transform);

            Canvas.ForceUpdateCanvases();

            float widestModePanelWidth = LayoutUtility.GetPreferredWidth(
                uppermostRow.GetComponent<RectTransform>()
            );

            for (int i = 0; i < displayModePanels.Length; i++)
            {
                GameObject modePanel = displayModePanels[i];
                bool wasActive = modePanel.activeSelf;
                modePanel.SetActive(true);

                RectTransform modePanelRect = modePanel.GetComponent<RectTransform>();
                LayoutRebuilder.ForceRebuildLayoutImmediate(modePanelRect);
                widestModePanelWidth = Mathf.Max(
                    widestModePanelWidth,
                    LayoutUtility.GetPreferredWidth(modePanelRect)
                );

                modePanel.SetActive(wasActive);
            }

            // The configure panel has 8 units of horizontal padding on each side.
            float requiredWidth = widestModePanelWidth + 16f;
            minimumPanelWidth = requiredWidth + ResizeHandleWidth;
            float currentContentWidth = Mathf.Max(
                0f,
                panelRect.rect.width - ResizeHandleWidth
            );
            float targetContentWidth = Mathf.Max(currentContentWidth, requiredWidth);

            panelRect.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal,
                targetContentWidth + ResizeHandleWidth
            );  
        }

        private GameObject CreateUppermostRow(Transform parent)
        {
            GameObject row = CreateUIObject(
                "UppermostRow",
                parent
            );

            LayoutElement rowLayout =
                row.AddComponent<LayoutElement>();

            rowLayout.preferredHeight = 14f;

            HorizontalLayoutGroup rowGroup =
                row.AddComponent<HorizontalLayoutGroup>();

            rowGroup.spacing = 5f;
            rowGroup.childAlignment = TextAnchor.MiddleLeft;

            rowGroup.childControlWidth = true;
            rowGroup.childControlHeight = true;

            rowGroup.childForceExpandWidth = false;
            rowGroup.childForceExpandHeight = false;      

            TMP_Dropdown dropdown = CreateDropdown(row.transform, new List<string>(displayModeNames), 48f, textureDisplayModes[textureIndex], true);   

            dropdown.onValueChanged.AddListener(SetVisibleDisplayMode);  

            GameObject spacer = CreateUIObject("FlexibleSpacer", row.transform);
            LayoutElement spacerLayout = spacer.AddComponent<LayoutElement>();
            spacerLayout.flexibleWidth = 1f;

            Button customBandNamesButton = CreateIconButton(row.transform, "Customize band names");

            customBandNamesButton.onClick.AddListener(() => 
            {
                CreateBandRenameUI();
            }
            );
            return  row;
        }

        private TMP_Dropdown CreateDropdown(Transform parent, List<string> options, float optionHeight, int startingOption, bool widthBasedOnContent, bool useImages = false)
        {

            TMP_Dropdown dropdownPrefab = Resources.Load<TMP_Dropdown>("UI/ModeDropdown");
            if (dropdownPrefab == null)
            {
                Debug.LogError("Missing Resources/UI/ModeDropdown dropdown prefab.");
                return null;
            }            

            TMP_Dropdown dropdown = Instantiate(dropdownPrefab, parent, false);

            if (!useImages)
            {
                if (dropdown.itemImage != null)
                    dropdown.itemImage.gameObject.SetActive(false);

                if (dropdown.captionImage != null)
                    dropdown.captionImage.gameObject.SetActive(false);

                dropdown.itemImage = null;
                dropdown.captionImage = null;
            }

            LayoutElement dropdownLayout = dropdown.GetComponent<LayoutElement>();
            if (dropdownLayout == null)
                dropdownLayout = dropdown.gameObject.AddComponent<LayoutElement>();

            dropdownLayout.minHeight = optionHeight;
            dropdownLayout.preferredHeight = optionHeight;
            dropdownLayout.flexibleHeight = 0f;          

            const float previewWidth = 120f;
            const float previewHeight = 20f;
            const float previewLeft = 8f;
            const float textGap = 8f;

            float textLeft = useImages
                ? previewLeft + previewWidth + textGap
                : 24f;

            if (dropdown.itemText != null)
            {
                RectTransform labelRect = dropdown.itemText.rectTransform;
                labelRect.offsetMin = new Vector2(textLeft, 0.5f);
                labelRect.offsetMax = new Vector2(-8f, 0.5f);
            }

            if (useImages)
            {
                ConfigureRampImage(dropdown.itemImage, previewLeft, previewWidth, previewHeight);
                ConfigureRampImage(dropdown.captionImage, previewLeft, previewWidth, previewHeight);

                if (dropdown.itemText != null)
                {
                    RectTransform textRect = dropdown.itemText.rectTransform;
                    textRect.offsetMin = new Vector2(
                        previewLeft + previewWidth + textGap,
                        0.5f
                    );
                }

                if (dropdown.captionText != null)
                {
                    RectTransform textRect = dropdown.captionText.rectTransform;
                    textRect.offsetMin = new Vector2(
                        previewLeft + previewWidth + textGap,
                        0f
                    );
                }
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
            float previewSpace = useImages ? previewLeft + previewWidth + textGap : 0f;

            float desiredWidth = useImages
                ? 300f
                : Mathf.Ceil(longestLabelWidth + dropdownPadding + previewSpace);

            dropdownLayout.minWidth = desiredWidth;
            dropdownLayout.preferredWidth = desiredWidth;
            dropdownLayout.flexibleWidth = useImages ? 1f : 0f;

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
                    options.Count * optionHeight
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

            if (dropdown.captionText != null)
            {
                TMP_Text caption = dropdown.captionText;
                RectTransform captionRect = caption.rectTransform;

                captionRect.anchorMin = Vector2.zero;
                captionRect.anchorMax = Vector2.one;
                captionRect.offsetMin = new Vector2(textLeft, 0.5f);
                captionRect.offsetMax = new Vector2(-36f, 0.5f);

                caption.fontSize = 25f;
                caption.color = Color.black;
                caption.margin = Vector4.zero;
                caption.verticalAlignment = VerticalAlignmentOptions.Middle;
                caption.textWrappingMode = TextWrappingModes.NoWrap;
                caption.enableAutoSizing = false;
                caption.overflowMode = widthBasedOnContent ? TextOverflowModes.Overflow : TextOverflowModes.Ellipsis;
            }

            dropdown.RefreshShownValue();

            if (dropdown.itemText != null)
            {
                dropdown.itemText.color = Color.black;
                dropdown.itemText.overflowMode = widthBasedOnContent ? TextOverflowModes.Overflow : TextOverflowModes.Ellipsis;
            }

        return dropdown;
            
        }

        private void ConfigureRampImage(
            Image image,
            float left,
            float width,
            float height)
        {
            if (image == null)
                return;

            image.gameObject.SetActive(true);
            image.enabled = true;
            image.preserveAspect = false;
            image.raycastTarget = false;

            LayoutElement layout = image.GetComponent<LayoutElement>();
            if (layout == null)
                layout = image.gameObject.AddComponent<LayoutElement>();
            layout.ignoreLayout = true;

            RectTransform rect = image.rectTransform;
            rect.anchorMin = new Vector2(0f, 0.5f);
            rect.anchorMax = new Vector2(0f, 0.5f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.anchoredPosition = new Vector2(left, 0f);
            rect.sizeDelta = new Vector2(width, height);
        }

        public void RefreshBandDropdownOptions()
        {
            if (textureIndex < 0 || textureIndex >= textureBandNames.Count)
                return;

            List<string> currentNames = textureBandNames[textureIndex];

            for (int i = 0; i < bandDropdowns.Count; i++)
            {
                TMP_Dropdown dropdown = bandDropdowns[i];
                if (dropdown == null)
                    continue;

                int bandType = bandDropdownTypes[i];
                int selectedBand;

                switch (bandType)
                {
                    case 2:
                        selectedBand = textureBands[textureIndex].y;
                        break;
                    case 3:
                        selectedBand = textureBands[textureIndex].z;
                        break;
                    default: // Types 0 and 1 use x.
                        selectedBand = textureBands[textureIndex].x;
                        break;
                }

                dropdown.ClearOptions();
                dropdown.AddOptions(new List<string>(currentNames));

                if (currentNames.Count > 0)
                {
                    dropdown.SetValueWithoutNotify(
                        Mathf.Clamp(selectedBand, 0, currentNames.Count - 1)
                    );
                }

                dropdown.RefreshShownValue();
            }
        }

        private void BandPicker(Transform parent, string bandName, int bandType, float bandLabelWidth)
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

            TMP_Dropdown bandDropdown = CreateDropdown(bandPicker.transform, textureBandNames[textureIndex], 30f,textureBands[textureIndex][bandType>0 ? bandType-1 : bandType], false);
            
            bandDropdowns.Add(bandDropdown);
            bandDropdownTypes.Add(bandType);
            
            const float bandDropdownWidth = 220f;

            LayoutElement bandDropdownLayout =
                bandDropdown.GetComponent<LayoutElement>();

            bandDropdownLayout.minWidth = bandDropdownWidth;
            bandDropdownLayout.preferredWidth = bandDropdownWidth;
            bandDropdownLayout.flexibleWidth = 0f;

            RectTransform bandDropdownRect =
                bandDropdown.transform as RectTransform;

            bandDropdownRect.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal,
                bandDropdownWidth
            );

            if (bandDropdown.template != null)
            {
                bandDropdown.template.SetSizeWithCurrentAnchors(
                    RectTransform.Axis.Horizontal,
                    bandDropdownWidth
                );

                RectTransform contentRect =
                    bandDropdown.template.Find("Viewport/Content") as RectTransform;

                if (contentRect != null)
                {
                    contentRect.SetSizeWithCurrentAnchors(
                        RectTransform.Axis.Horizontal,
                        bandDropdownWidth
                    );
                }
            }
            
            bandDropdown.onValueChanged.AddListener((int selectedIndex) =>
            {
                PickBand(selectedIndex, bandType);
            });

            Text minReferer = CreateText(
                            "MinReferer",
                            bandPicker.transform,
                            "Min:",
                            20,
                            FontStyle.Bold,
                            TextAnchor.MiddleCenter
                        );    

            LayoutElement minRefererLayout = minReferer.gameObject.AddComponent<LayoutElement>();
            minRefererLayout.minWidth = 70f;
            minRefererLayout.preferredWidth = 70f;
            minRefererLayout.flexibleWidth = 0f;
            minRefererLayout.preferredHeight = 30f;                          

            minReferer.horizontalOverflow = HorizontalWrapMode.Overflow;
            minReferer.verticalOverflow = VerticalWrapMode.Overflow;                              

            InputField inputMin = CreateInputField(
                bandPicker.transform
            );

            inputMin.contentType = InputField.ContentType.IntegerNumber;
            inputMin.characterLimit = 0;

            LayoutElement inputMinLayout =
                inputMin.gameObject.AddComponent<LayoutElement>();

            inputMinLayout.preferredWidth = 60f;
            inputMinLayout.minWidth = 60f;
            inputMinLayout.flexibleWidth = 0f;
            inputMinLayout.minHeight = 40f;
            inputMinLayout.preferredHeight = 40f;

            inputMin.text = textureBandRangeValues[textureIndex][textureBands[textureIndex][bandType>0 ? bandType-1 : bandType]].x
                .ToString("0", CultureInfo.InvariantCulture);

            inputMin.onEndEdit.AddListener(text =>
            {
                if (int.TryParse(
                    text, out int value))
                {
                    value = Mathf.Min(value,textureBandRangeValues[textureIndex][textureBands[textureIndex][bandType>0 ? bandType-1 : bandType]].y);
                    textureBandRangeValues[textureIndex][textureBands[textureIndex][bandType>0 ? bandType-1 : bandType]] = new int2(value,textureBandRangeValues[textureIndex][textureBands[textureIndex][bandType>0 ? bandType-1 : bandType]].y);

                    inputMin.SetTextWithoutNotify(
                        value.ToString(CultureInfo.InvariantCulture)
                    );
                    layerController.UpdateThumbnailImage(textureIndex);

                    layerController.textureInfoChanged = true;            

                }
                else
                {
                    // Invalid entry: restore previous value.
                    inputMin.SetTextWithoutNotify(
                        textureBandRangeValues[textureIndex][textureBands[textureIndex][bandType>0 ? bandType-1 : bandType]].x
                        .ToString(CultureInfo.InvariantCulture)
                    );
                }
            });     

            Text maxReferer = CreateText(
                            "MaxReferer",
                            bandPicker.transform,
                            "Max:",
                            20,
                            FontStyle.Bold,
                            TextAnchor.MiddleCenter
                        );    

            LayoutElement maxRefererLayout = maxReferer.gameObject.AddComponent<LayoutElement>();
            maxRefererLayout.minWidth = 70f;
            maxRefererLayout.preferredWidth = 70f;
            maxRefererLayout.flexibleWidth = 0f;
            maxRefererLayout.preferredHeight = 30f; 

            maxReferer.horizontalOverflow = HorizontalWrapMode.Overflow;
            maxReferer.verticalOverflow = VerticalWrapMode.Overflow;   

            InputField inputMax = CreateInputField(
                bandPicker.transform
            );

            inputMax.contentType = InputField.ContentType.IntegerNumber;
            inputMax.characterLimit = 0;

            LayoutElement inputMaxLayout =
                inputMax.gameObject.AddComponent<LayoutElement>();

            inputMaxLayout.preferredWidth = 60f;
            inputMaxLayout.minWidth = 60f;
            inputMaxLayout.flexibleWidth = 0f;
            inputMaxLayout.minHeight = 40f;
            inputMaxLayout.preferredHeight = 40f;

            inputMax.text = textureBandRangeValues[textureIndex][textureBands[textureIndex][bandType>0 ? bandType-1 : bandType]].y
                .ToString("0", CultureInfo.InvariantCulture);

            inputMax.onEndEdit.AddListener(text =>
            {
                if (int.TryParse(
                    text, out int value))
                {
                    value = Mathf.Max(value,textureBandRangeValues[textureIndex][textureBands[textureIndex][bandType>0 ? bandType-1 : bandType]].x);
                    textureBandRangeValues[textureIndex][textureBands[textureIndex][bandType>0 ? bandType-1 : bandType]] = new int2(textureBandRangeValues[textureIndex][textureBands[textureIndex][bandType>0 ? bandType-1 : bandType]].x,value);

                    inputMax.SetTextWithoutNotify(
                        value.ToString(CultureInfo.InvariantCulture)
                    );

                    layerController.UpdateThumbnailImage(textureIndex);
                    layerController.textureInfoChanged = true;            

                }
                else
                {
                    // Invalid entry: restore previous value.
                    inputMax.SetTextWithoutNotify(
                        textureBandRangeValues[textureIndex][textureBands[textureIndex][bandType>0 ? bandType-1 : bandType]].y
                        .ToString(CultureInfo.InvariantCulture)
                    );
                }
            });                            

            if (bandType == 0)
            {
                singleBandMinValue = inputMin;
                singleBandMaxValue = inputMax;
            }
            else if (bandType == 1)
            {
                multiBandRedMinValue = inputMin;
                multiBandRedMaxValue = inputMax;                
            }
            else if (bandType == 2)
            {
                multiBandGreenMinValue = inputMin;
                multiBandGreenMaxValue = inputMax;                
            }
            else
            {
                multiBandBlueMinValue = inputMin;
                multiBandBlueMaxValue = inputMax;                
            }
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
            if (bandType == 0)
            {
                singleBandMinValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].x].x
                .ToString(CultureInfo.InvariantCulture);
                singleBandMaxValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].x].y
                .ToString(CultureInfo.InvariantCulture);
            }
            else if (bandType == 1)
            {
                multiBandRedMinValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].x].x
                .ToString(CultureInfo.InvariantCulture);
                multiBandRedMaxValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].x].y
                .ToString(CultureInfo.InvariantCulture);
            }
            else if (bandType == 2)
            {
                multiBandGreenMinValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].y].x
                .ToString(CultureInfo.InvariantCulture);
                multiBandGreenMaxValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].y].y
                .ToString(CultureInfo.InvariantCulture);                
            }
            else if (bandType == 3)
            {
                multiBandBlueMinValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].z].x
                .ToString(CultureInfo.InvariantCulture);
                multiBandBlueMaxValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].z].y
                .ToString(CultureInfo.InvariantCulture);                
            }
            layerController.UpdateThumbnailImage(textureIndex);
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
                BandPicker(modePanel.transform, "Grey",0, 105f);
            }
            else if (modeName == "Singleband pseudocolor")
            {
                BandPicker(modePanel.transform, "Pseudocolor",0, 200f);
                CreatePseudocolorManagementArea(modePanel.transform);
            }
            else if (modeName == "Multiband color")
            {
                BandPicker(modePanel.transform, "Red",1, 120f);
                BandPicker(modePanel.transform, "Green",2, 120f);
                BandPicker(modePanel.transform, "Blue",3, 120f);
            }

            return modePanel;
        }

        private void CreatePseudocolorManagementArea(Transform parent)
        {
            GameObject pseudocolorManager =
                CreateUIObject("PseudocolorManagement", parent);

            HorizontalLayoutGroup layout =
                pseudocolorManager.AddComponent<HorizontalLayoutGroup>();

            layout.spacing = 8f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            pseudocolorRampDropdown =
                ColorRampDropdown(pseudocolorManager.transform);

            Toggle continuousToggle =
                CreatePseudocolorContinuousToggle(pseudocolorManager.transform);

            continuousToggle.SetIsOnWithoutNotify(
                texturePseudocolorContinuous[textureIndex]
            );

            continuousToggle.onValueChanged.AddListener(isContinuous =>
            {
                OnPseudocolorContinuousChanged(isContinuous);
                UpdateColorRampDropdownSprites(isContinuous);
            });

            modifyButton = CreateIconButton(pseudocolorManager.transform, "Modify"); 

            modifyButton.gameObject.AddComponent<PseudocolorHandler>()
            .Initialize(textureIndex, textureBandRangeValues, texturePseudocolorContinuous, texturePseudocolorIndexes[textureIndex], availablePseudocolorNames, availablePseudocolorSteps, availablePseudoColorStepPositions, pseudocolorVisibilityToggles, resizeCursor, this, layerController);
                        
        }

        public void OnPseudocolorContinuousChanged(bool isContinuous)
        {
            texturePseudocolorContinuous[textureIndex] = isContinuous;
            UpdateColorRampDropdownSprites(isContinuous);
            if (pseudocolorUI != null)
            {
                pseudocolorUI.RefreshPseudocolorPreview();
            }
            layerController.textureInfoChanged = true;            
        }

        private void UpdateColorRampDropdownSprites(
            bool isContinuous)
        {
            List<Sprite> previews = isContinuous
                ? colorRampPreviewSprites
                : colorRampPreviewSpritesNonContinuous;

            for (int i = 0; i < pseudocolorRampDropdown.options.Count-1; i++)
            {
                pseudocolorRampDropdown.options[i+1].image = previews[i];
                pseudocolorRampDropdown.options[i+1].text = availablePseudocolorNames[i];
            }
            pseudocolorRampDropdown.RefreshShownValue();
            layerController.UpdateThumbnailImage(textureIndex);
        }

        public void UpdateColorRampSprite(int pseudocolorIndex)
        {
            List<Gradient> ramp = CreateGradient(availablePseudocolorSteps[pseudocolorIndex]);
            pseudocolorRampDropdown.options[pseudocolorIndex+1].image = CreateRampPreview(ramp,availablePseudoColorStepPositions[texturePseudocolorIndexes[textureIndex]],pseudocolorIndex, false);
            pseudocolorRampDropdown.options[pseudocolorIndex+1].text = availablePseudocolorNames[pseudocolorIndex];
            pseudocolorRampDropdown.RefreshShownValue();
        }

        public void UpdateColorRampName(int pseudocolorIndex)
        {
            pseudocolorRampDropdown.options[pseudocolorIndex+1].text = availablePseudocolorNames[pseudocolorIndex];
            pseudocolorRampDropdown.RefreshShownValue();
        }

        private Toggle CreatePseudocolorContinuousToggle(Transform parent)
        {
            GameObject toggleObject = CreateUIObject("ContinuousToggle", parent);
            RectTransform toggleRect = toggleObject.GetComponent<RectTransform>();
            toggleRect.sizeDelta = new Vector2(24f, 24f);

            LayoutElement toggleLayout = toggleObject.AddComponent<LayoutElement>();
            toggleLayout.minWidth = 24f;
            toggleLayout.preferredWidth = 24f;
            toggleLayout.minHeight = 24f;
            toggleLayout.preferredHeight = 24f;

            Image background = toggleObject.AddComponent<Image>();
            background.color = Color.white;

            Toggle toggle = toggleObject.AddComponent<Toggle>();
            toggle.targetGraphic = background;

            GameObject checkmarkObject =
                CreateUIObject("Checkmark", toggleObject.transform);

            RectTransform checkmarkRect =
                checkmarkObject.GetComponent<RectTransform>();
            checkmarkRect.anchorMin = new Vector2(0.5f, 0.5f);
            checkmarkRect.anchorMax = new Vector2(0.5f, 0.5f);
            checkmarkRect.sizeDelta = new Vector2(14f, 14f);

            Image checkmark = checkmarkObject.AddComponent<Image>();
            checkmark.color = Color.black;
            toggle.graphic = checkmark;

            Text label = CreateText(
                "ContinuousLabel",
                parent,
                "Continuous",
                18,
                FontStyle.Normal,
                TextAnchor.MiddleLeft
            );

            LayoutElement labelLayout = label.gameObject.AddComponent<LayoutElement>();
            labelLayout.minWidth = label.preferredWidth;
            labelLayout.preferredWidth = label.preferredWidth;
            labelLayout.minHeight = 24f;
            labelLayout.preferredHeight = 24f;

            return toggle;
        }

        private TMP_Dropdown ColorRampDropdown(Transform parent)
        {

            var dropdown = CreateDropdown(
                parent,
                new List<string>(availablePseudocolorNames),
                48f,
                texturePseudocolorIndexes[textureIndex],
                false,
                useImages: true
            );

            dropdown.ClearOptions();

            dropdown.options.Add(new TMP_Dropdown.OptionData("Create new custom", null, Color.white));

            for (int i = 0; i < availablePseudocolorNames.Count; i++)
            {
                List<Gradient> ramp = CreateGradient(availablePseudocolorSteps[i]);

                Sprite preview = CreateRampPreview(ramp, availablePseudoColorStepPositions[i], i, true);
                dropdown.options.Add(
                    new TMP_Dropdown.OptionData(availablePseudocolorNames[i], preview, Color.white)
                );
            }

            dropdown.SetValueWithoutNotify(texturePseudocolorIndexes[textureIndex]+1);
            dropdown.RefreshShownValue();

            ApplyColorRamp(dropdown.value);

            dropdown.onValueChanged.AddListener(selectedIndex =>
            {
                ApplyColorRamp(selectedIndex);
            });

            return dropdown;
        }

        private List<Gradient> CreateGradient(List<Color> colorStops)
        {

            var gradient = new Gradient();

            if (colorStops.Count == 1)
            {
                var colorKeys = new GradientColorKey[1];
                var alphaKeys = new GradientAlphaKey[1];

                colorKeys[0] = new GradientColorKey(colorStops[0], 0f); 
                alphaKeys[0] = new GradientAlphaKey(colorStops[0].a, 0f); 

                gradient.SetKeys(
                    colorKeys,
                    alphaKeys
                );
                return new List<Gradient> {gradient};
            }
            else
            {

                var colorKeys = new GradientColorKey[2];
                var alphaKeys = new GradientAlphaKey[2];
                List<Gradient> toReturn = new List<Gradient>();

                for (int i = 1; i < colorStops.Count; i++)
                {
                    colorKeys[0] = new GradientColorKey(colorStops[i-1], 0f); 
                    alphaKeys[0] = new GradientAlphaKey(colorStops[i-1].a, 0f); 
                    colorKeys[1] = new GradientColorKey(colorStops[i], 1f); 
                    alphaKeys[1] = new GradientAlphaKey(colorStops[i].a, 1f); 

                    gradient = new Gradient();
                    gradient.SetKeys(
                        colorKeys,
                        alphaKeys
                    );
                    toReturn.Add(gradient);
                    
                }

                return toReturn;

            }

        }      

        private Color[] CreateRampPreviewAsPixels(List<Gradient> ramp, List<float> positions, bool isContinuous, int width, int height)
        {
            Color color = default;
            var pixels = new Color[width * height];     

            if (positions.Count == 1)
            {
                Array.Fill(pixels,ramp[0].Evaluate(0f));
            }

            else if (isContinuous)
            {

                int x = 0;

                for (int i = 0; i < ramp.Count; i++)
                {
                    while((float) x / (float)(width - 1) <= positions[i + 1])
                        {
                            color = ramp[i].Evaluate(Mathf.Max(0f,x / (float)(width - 1) - positions[i])/(positions[i+1]-positions[i]));
                            for (int y = 0; y < height; y++)
                                pixels[y * width + x] = color;  
                            x++;                      
                        }   
                }                       
                color = ramp[ramp.Count-1].Evaluate(1f);
                while (x < width)
                {
                    for (int y = 0; y < height; y++)
                        pixels[y * width + x] = color;  
                    x++;                                      
                }
            }

            else
            {
                int x2 = 0;

                for (int i = 0; i < ramp.Count; i++)
                {
                    color = ramp[i].Evaluate(0f);
                    while((float) x2 / (float)(width - 1) <= positions[i + 1])
                        {
                            for (int y = 0; y < height; y++)
                                pixels[y * width + x2] = color;  
                            x2++;                      
                        }   
                }    
                color = ramp[ramp.Count-1].Evaluate(1f);
                while (x2< width)
                {
                    for (int y = 0; y < height; y++)
                        pixels[y * width + x2] = color;  
                    x2++;                                      
                }
                
            }
            return pixels;
        }

        private Sprite CreateRampPreview(List<Gradient> ramp, List<float> positions, int pseudocolorIndex, bool needsCreation)
        {

            const int width = 128;
            const int height = 16;

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var texture2 = new Texture2D(width, height, TextureFormat.RGBA32, false);

            Color[] pixels = CreateRampPreviewAsPixels(ramp, positions, true, width, height);

            texture.SetPixels(pixels);
            texture.Apply();
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;

            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0, 0, width, height),
                new Vector2(0.5f, 0.5f)
            );


            if (needsCreation)
            {
                colorRampPreviewTextures.Insert(pseudocolorIndex,texture);
                colorRampPreviewSprites.Insert(pseudocolorIndex,sprite);                
            }
            else
            {
            colorRampPreviewTextures[pseudocolorIndex] = texture;
            colorRampPreviewSprites[pseudocolorIndex] = sprite;                
            }

            Color[] pixels2 = CreateRampPreviewAsPixels(ramp,positions, false, width, height);

            texture2.SetPixels(pixels2);
            texture2.Apply();
            texture2.wrapMode = TextureWrapMode.Clamp;
            texture2.filterMode = FilterMode.Bilinear;

            Sprite spriteNonContinuous = Sprite.Create(
                texture2,
                new Rect(0, 0, width, height),
                new Vector2(0.5f, 0.5f)
            );

            if (needsCreation)
            {
                colorRampPreviewTexturesNonContinuous.Insert(pseudocolorIndex,texture2);
                colorRampPreviewSpritesNonContinuous.Insert(pseudocolorIndex,spriteNonContinuous);
            }
            else
            {
                colorRampPreviewTexturesNonContinuous[pseudocolorIndex] = texture2;
                colorRampPreviewSpritesNonContinuous[pseudocolorIndex] = spriteNonContinuous;                
            }

            return texturePseudocolorContinuous[textureIndex] ? sprite : spriteNonContinuous;
        }        

        private void ApplyColorRamp(int selectedIndex)
        {
            if (selectedIndex > 0)
            {
                texturePseudocolorIndexes[textureIndex] = selectedIndex-1;

                if (modifyButton!=null)
                    modifyButton.GetComponent<PseudocolorHandler>().texturePseudocolorIndex = selectedIndex-1;
                layerController.UpdateThumbnailImage(textureIndex);
                layerController.textureInfoChanged = true;                
            }
            else
            {
                int texturePseudocolorIndex = 0;
                List<Color> textureMyPseudocolorSteps = new List<Color> {Color.white, Color.red};
                List<float> textureMyPseudoColorStepPositions = new List<float> {0f, 1f};
                bool textureMyPseudocolorContinuous = true;
                string pseudocolorName = "My pseudocolor";
                availablePseudocolorNames.Insert(0,pseudocolorName);
                availablePseudocolorSteps.Insert(0,textureMyPseudocolorSteps);
                availablePseudoColorStepPositions.Insert(0,textureMyPseudoColorStepPositions);
                
                List<Gradient> ramp = CreateGradient(textureMyPseudocolorSteps);

                Sprite preview = CreateRampPreview(ramp, textureMyPseudoColorStepPositions, 0, true);
                pseudocolorRampDropdown.options.Insert(1,
                    new TMP_Dropdown.OptionData(pseudocolorName, preview, Color.white)
                );                

                pseudocolorRampDropdown.SetValueWithoutNotify(1);
                pseudocolorRampDropdown.RefreshShownValue();

                texturePseudocolorContinuous[textureIndex] = textureMyPseudocolorContinuous;
                availablePseudocolorSteps[texturePseudocolorIndexes[textureIndex]] = textureMyPseudocolorSteps;
                availablePseudoColorStepPositions[texturePseudocolorIndexes[textureIndex]] = textureMyPseudoColorStepPositions;
                layerController.textureInfoChanged = true;

                GameObject canvasObject = new GameObject("PseudocolorUI_Canvas");

                // Add Canvas
                Canvas canvas = canvasObject.AddComponent<Canvas>();

                // Configure Canvas
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 12;

                // Add CanvasScaler
                CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();

                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.matchWidthOrHeight = 0.5f;

                // Add GraphicRaycaster
                canvasObject.AddComponent<GraphicRaycaster>();

                pseudocolorUI = canvasObject.AddComponent<PseudocolorUI>();

                // Initialize it with your project data
                pseudocolorUI.Initialize(textureIndex, textureBandRangeValues, texturePseudocolorContinuous, texturePseudocolorIndex, availablePseudocolorNames, availablePseudocolorSteps, availablePseudoColorStepPositions, pseudocolorVisibilityToggles, resizeCursor, this, layerController);                
            }
        }        

        private void CreateBrightnessContrastArea(Transform parent)
        {
            GameObject brightnessContrastArea = CreateUIObject("BrightnessContrastArea", parent);

            VerticalLayoutGroup layout = brightnessContrastArea.AddComponent<VerticalLayoutGroup>();
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            CreateParameterControlArea(brightnessContrastArea.transform, "Brightness", -255, 255);
            CreateParameterControlArea(brightnessContrastArea.transform, "Contrast", -100, 100);
        }

        private void CreateParameterControlArea(Transform parent, string parameterName, int minimumValue, int maximumValue)
        {
            GameObject parameterArea = CreateUIObject($"{parameterName}ControlArea",parent);
            VerticalLayoutGroup layout = parameterArea.AddComponent<VerticalLayoutGroup>();
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
    
            Text parameterReferer = CreateText(
                            "BandReferer",
                            parameterArea.transform,
                            parameterName,
                            20,
                            FontStyle.Bold,
                            TextAnchor.MiddleLeft
                        );            
            parameterReferer.horizontalOverflow = HorizontalWrapMode.Overflow;
            parameterReferer.verticalOverflow = VerticalWrapMode.Overflow; 

            bool contrast = parameterName == "Contrast";   

            CreateSliderAndInputField(parameterArea.transform, minimumValue, maximumValue, contrast ? textureGains[textureIndex] : textureOffsets[textureIndex], contrast);
        } 

        private void CreateSliderAndInputField(Transform parent, int minimumValue, int maximumValue, int initialValue, bool contrast)
        {

            GameObject row = CreateUIObject(
                "ControlRow",
                parent
            );

            LayoutElement rowLayout =
                row.AddComponent<LayoutElement>();

            rowLayout.preferredHeight = 14f;

            HorizontalLayoutGroup rowGroup =
                row.AddComponent<HorizontalLayoutGroup>();

            rowGroup.spacing = 5f;
            rowGroup.childAlignment = TextAnchor.MiddleLeft;

            rowGroup.childControlWidth = true;
            rowGroup.childControlHeight = true;

            rowGroup.childForceExpandWidth = false;
            rowGroup.childForceExpandHeight = false;            

            Slider slider = CreateSlider(row.transform);

            LayoutElement sliderLayout =
                slider.gameObject.AddComponent<LayoutElement>();

            sliderLayout.flexibleWidth = 1f;
            sliderLayout.minHeight = 40f;
            sliderLayout.preferredHeight = 40f;

            slider.minValue = minimumValue;
            slider.maxValue = maximumValue;
            slider.wholeNumbers = true;

            initialValue = Mathf.Clamp(initialValue, minimumValue, maximumValue);
            slider.value = initialValue;

            // Input field.
            InputField input = CreateInputField(
                row.transform
            );

            input.contentType = InputField.ContentType.IntegerNumber;
            input.characterLimit = 0;

            LayoutElement inputLayout =
                input.gameObject.AddComponent<LayoutElement>();

            inputLayout.preferredWidth = 48f;
            inputLayout.minWidth = 48f;
            inputLayout.flexibleWidth = 0f;
            inputLayout.minHeight = 40f;
            inputLayout.preferredHeight = 40f;

            input.text = initialValue
                .ToString("0", CultureInfo.InvariantCulture);

            slider.onValueChanged.AddListener(value =>
            {
                int integerValue = Mathf.Clamp(
                    Mathf.RoundToInt(value),
                    minimumValue,
                    maximumValue
                );

                if (contrast)
                    textureGains[textureIndex] = integerValue;
                else
                    textureOffsets[textureIndex] = integerValue;

                input.SetTextWithoutNotify(
                    integerValue.ToString(CultureInfo.InvariantCulture)
                );

                layerController.UpdateThumbnailImage(textureIndex);

                layerController.textureInfoChanged = true;
            });

            // Input updates slider and data.
            input.onEndEdit.AddListener(text =>
            {
                if (int.TryParse(
                    text, out int value))
                {
                    value = Mathf.Clamp(value, minimumValue, maximumValue);

                    if (contrast)
                    {
                        textureGains[textureIndex] = value;
                    }
                    else
                    {
                        textureOffsets[textureIndex] = value;
                    }

                    slider.SetValueWithoutNotify(value);

                    input.SetTextWithoutNotify(
                        value.ToString(CultureInfo.InvariantCulture)
                    );

                    layerController.UpdateThumbnailImage(textureIndex);
                    layerController.textureInfoChanged = true;            

                }
                else
                {
                    // Invalid entry: restore previous value.
                    input.SetTextWithoutNotify(
                        (contrast ? textureGains[textureIndex] : textureOffsets[textureIndex])
                        .ToString(CultureInfo.InvariantCulture)
                    );
                }
            });
            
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

            int oldIndex = textureDisplayModes[textureIndex];
            textureDisplayModes[textureIndex] = selectedIndex;

            if (textureDisplayModes[textureIndex] == 1 || oldIndex == 1)
            {
                CheckForTransparencyInPseudocolor();
            }

            if (selectedIndex <= 1)
            {
                textureBands[textureIndex] = new int3(textureBands[textureIndex].x, textureBands[textureIndex].x, textureBands[textureIndex].x);
                bandDropdowns[selectedIndex].value = textureBands[textureIndex].x;
                singleBandMinValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].x].x
                .ToString(CultureInfo.InvariantCulture);
                singleBandMaxValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].x].y
                .ToString(CultureInfo.InvariantCulture);
            }
            else if (selectedIndex == 2)
            {
                bandDropdowns[2].value = textureBands[textureIndex].x;
                bandDropdowns[3].value = textureBands[textureIndex].y;
                bandDropdowns[4].value = textureBands[textureIndex].z;
                multiBandRedMinValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].x].x
                .ToString(CultureInfo.InvariantCulture);
                multiBandRedMaxValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].x].y
                .ToString(CultureInfo.InvariantCulture);
                multiBandGreenMinValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].y].x
                .ToString(CultureInfo.InvariantCulture);
                multiBandGreenMaxValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].y].y
                .ToString(CultureInfo.InvariantCulture);
                multiBandBlueMinValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].z].x
                .ToString(CultureInfo.InvariantCulture);
                multiBandBlueMaxValue.text = textureBandRangeValues[textureIndex][textureBands[textureIndex].z].y
                .ToString(CultureInfo.InvariantCulture);
            }

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(selectedPanel);

            stackLayout.preferredHeight =
                LayoutUtility.GetPreferredHeight(selectedPanel);

            RectTransform stackParent =
                stackLayout.transform.parent as RectTransform;

            if (stackParent != null)
                LayoutRebuilder.MarkLayoutForRebuild(stackParent);

            LayoutRebuilder.MarkLayoutForRebuild(panelRect);
            layerController.UpdateThumbnailImage(textureIndex);
            layerController.textureInfoChanged = true;
        }

        private bool DetermineTransparencyFlag()
        {
            if (textureDisplayModes[textureIndex] != 1)
            {
                return true;
            }
            else
            {
                bool newFlag = true;
                for (int i = 0; i < availablePseudocolorSteps[texturePseudocolorIndexes[textureIndex]].Count; i++)
                {
                    newFlag = newFlag && availablePseudocolorSteps[texturePseudocolorIndexes[textureIndex]][i].a >= 1f;
                    if (!newFlag)
                    {
                        break;
                    }
                }
                return newFlag;                 
            }         
        }

        public void CheckForTransparencyInPseudocolor()
        {
            bool newFlag = DetermineTransparencyFlag();
            bool oldFlag = pseudocolorVisibilityToggles[textureIndex];
            pseudocolorVisibilityToggles[textureIndex] = newFlag;
            if (newFlag != oldFlag)
            {
                layerController.DetermineObscurationWithoutPriorKnowledge();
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

        // ---------------------------------------------------------
        // SLIDER CREATION
        // ---------------------------------------------------------

        private Slider CreateSlider(Transform parent)
        {
            GameObject sliderObject = CreateUIObject(
                "Slider",
                parent
            );

            Slider slider = sliderObject.AddComponent<Slider>();

            slider.direction = Slider.Direction.LeftToRight;

            // Background.
            GameObject background = CreateUIObject(
                "Background",
                sliderObject.transform
            );

            Image backgroundImage =
                background.AddComponent<Image>();

            backgroundImage.color =
                new Color(0.12f, 0.12f, 0.12f, 1f);

            RectTransform backgroundRect =
                background.GetComponent<RectTransform>();

            backgroundRect.anchorMin = new Vector2(0f, 0.1f);
            backgroundRect.anchorMax = new Vector2(1f, 0.9f);
            backgroundRect.offsetMin = Vector2.zero;
            backgroundRect.offsetMax = Vector2.zero;

            // Fill.
            GameObject fillArea = CreateUIObject(
                "FillArea",
                sliderObject.transform
            );

            RectTransform fillAreaRect =
                fillArea.GetComponent<RectTransform>();

            fillAreaRect.anchorMin = new Vector2(0f, 0.1f);
            fillAreaRect.anchorMax = new Vector2(1f, 0.9f);
            fillAreaRect.offsetMin = new Vector2(3f, 0f);
            fillAreaRect.offsetMax = new Vector2(-3f, 0f);

            GameObject fill = CreateUIObject(
                "Fill",
                fillArea.transform
            );

            Image fillImage = fill.AddComponent<Image>();
            fillImage.color = new Color(0.3f, 0.65f, 0.9f);

            RectTransform fillRect =
                fill.GetComponent<RectTransform>();

            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;

            // Handle.
            GameObject handleArea = CreateUIObject(
                "HandleArea",
                sliderObject.transform
            );

            RectTransform handleAreaRect =
                handleArea.GetComponent<RectTransform>();

            handleAreaRect.anchorMin = Vector2.zero;
            handleAreaRect.anchorMax = Vector2.one;
            handleAreaRect.offsetMin = new Vector2(5f, 0f);
            handleAreaRect.offsetMax = new Vector2(-5f, 0f);

            GameObject handle = CreateUIObject(
                "Handle",
                handleArea.transform
            );

            Image handleImage = handle.AddComponent<Image>();
            handleImage.color = Color.white;

            RectTransform handleRect =
                handle.GetComponent<RectTransform>();

            handleRect.sizeDelta = new Vector2(12f, 0f);

            slider.fillRect = fillRect;
            slider.handleRect = handleRect;
            slider.targetGraphic = handleImage;

            return slider;
        }

        // ---------------------------------------------------------
        // INPUT FIELD CREATION
        // ---------------------------------------------------------

        private InputField CreateInputField(Transform parent)
        {
            GameObject inputObject = CreateUIObject(
                "TextInput",
                parent
            );

            Image inputBackground =
                inputObject.AddComponent<Image>();

            inputBackground.color =
                new Color(0.1f, 0.1f, 0.1f, 1f);

            InputField input =
                inputObject.AddComponent<InputField>();

            input.contentType =
                InputField.ContentType.DecimalNumber;

            input.characterLimit = 6;

            input.lineType =
                InputField.LineType.SingleLine;

            // Text.
            Text text = CreateText(
                "Text",
                inputObject.transform,
                "",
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

        private sealed class PseudocolorHandler :
            MonoBehaviour, IPointerClickHandler
        {
            public int textureIndex;
            public int texturePseudocolorIndex;
            public List<List<int2>> textureBandRangeValues;
            List<bool> texturePseudocolorContinuous;
            List<string> pseudocolorNames;
            List<List<Color>> availablePseudocolorSteps;
            List<List<float>> availablePseudoColorStepPositions;
            List<bool> pseudocolorVisibilityToggles;
            Texture2D resizeCursor;
            LayerConfigurerUI layerConfigurer;
            LayerControllerUI layerController;

            public void Initialize(
                int textureIndex,
                List<List<int2>> textureBandRangeValues,
                List<bool> texturePseudocolorContinuous,
                int texturePseudocolorIndex,
                List<string> pseudocolorNames,
                List<List<Color>> availablePseudocolorSteps,
                List<List<float>> availablePseudoColorStepPositions,
                List<bool> pseudocolorVisibilityToggles,
                Texture2D resizeCursor,
                LayerConfigurerUI layerConfigurer,
                LayerControllerUI layerController)
            {
                this.textureIndex = textureIndex;
                this.textureBandRangeValues = textureBandRangeValues;
                this.texturePseudocolorContinuous = texturePseudocolorContinuous;
                this.texturePseudocolorIndex = texturePseudocolorIndex;
                this.pseudocolorNames = pseudocolorNames;
                this.availablePseudocolorSteps = availablePseudocolorSteps;
                this.availablePseudoColorStepPositions = availablePseudoColorStepPositions;
                this.pseudocolorVisibilityToggles = pseudocolorVisibilityToggles;
                this.resizeCursor = resizeCursor;
                this.layerConfigurer = layerConfigurer;
                this.layerController = layerController;
            }

            public void OnPointerClick(PointerEventData eventData)
            {

                GameObject canvasObject = new GameObject("PseudocolorUI_Canvas");

                // Add Canvas
                Canvas canvas = canvasObject.AddComponent<Canvas>();

                // Configure Canvas
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 12;

                // Add CanvasScaler
                CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();

                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.matchWidthOrHeight = 0.5f;

                // Add GraphicRaycaster
                canvasObject.AddComponent<GraphicRaycaster>();

                PseudocolorUI pseudocolorUI = canvasObject.AddComponent<PseudocolorUI>();

                // Initialize it with your project data
                pseudocolorUI.Initialize(textureIndex, textureBandRangeValues, texturePseudocolorContinuous, texturePseudocolorIndex, pseudocolorNames, availablePseudocolorSteps, availablePseudoColorStepPositions, pseudocolorVisibilityToggles, resizeCursor, layerConfigurer, layerController);                
                layerConfigurer.pseudocolorUI = pseudocolorUI;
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
                        current.GetComponent<Slider>() != null ||
                        current.GetComponent<InputField>() != null ||
                        current.GetComponent<TMP_Dropdown>() != null ||
                        current.GetComponent<Toggle>() != null)
                        return true;
                }

                return false;
            }

        }

        private sealed class ResizeHandle : MonoBehaviour,
            IPointerEnterHandler, IPointerExitHandler,
            IBeginDragHandler, IDragHandler, IEndDragHandler
        {
            Texture2D resizeCursor;
            private LayerConfigurerUI owner;
            private RectTransform targetPanel;
            private bool dragging;
            private Vector2 dragStartPointer;
            private Vector2 dragStartPanelPosition;
            private float dragStartWidth;
            private RectTransform parentRect;
            public void Initialise(LayerConfigurerUI owner, RectTransform targetPanel, Texture2D resizeCursor)
            {
                this.owner = owner;
                this.targetPanel = targetPanel;
                this.resizeCursor = resizeCursor;
            }

            public void OnPointerEnter(PointerEventData eventData)
            {
                Cursor.SetCursor(resizeCursor, new Vector2(8f, 8f), CursorMode.Auto);
            }

            public void OnPointerExit(PointerEventData eventData)
            {
                if (!dragging)
                    Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            }

            public void OnBeginDrag(PointerEventData eventData)
            {
                parentRect = targetPanel.parent as RectTransform;

                if (parentRect == null ||
                    !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        parentRect,
                        eventData.position,
                        eventData.pressEventCamera,
                        out dragStartPointer))
                    return;

                dragging = true;
                dragStartWidth = targetPanel.rect.width;
                dragStartPanelPosition = targetPanel.anchoredPosition;
            }

            public void OnDrag(PointerEventData eventData)
            {
                if (!dragging ||
                    !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        parentRect,
                        eventData.position,
                        eventData.pressEventCamera,
                        out Vector2 currentPointer))
                    return;

                float newWidth = Mathf.Max(
                    owner.minimumPanelWidth,
                    dragStartWidth + currentPointer.x - dragStartPointer.x
                );
                float widthChange = newWidth - dragStartWidth;

                targetPanel.SetSizeWithCurrentAnchors(
                    RectTransform.Axis.Horizontal,
                    newWidth
                );

                // Keep the left edge fixed while the centered panel grows or shrinks.
                targetPanel.anchoredPosition =
                    dragStartPanelPosition + new Vector2(widthChange * 0.5f, 0f);

                owner.panelWidth = Mathf.RoundToInt(newWidth);
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate(targetPanel);
            }

            public void OnEndDrag(PointerEventData eventData)
            {
                dragging = false;
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            }
        }    
    }
}