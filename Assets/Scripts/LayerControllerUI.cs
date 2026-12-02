using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;



public class LayerControllerUI : MonoBehaviour
{
    [Header("Project")]
    public string projectName = "PeaceVallis";

    [Header("Layer Data")]
    public List<int> textureOrder;
    public List<bool> visibilityToggles;
    public List<bool> trueVisibilityToggles;
    public List<float> textureOpacities;
    public List<string> textureNames;
    int numberOfTextures;
    public Camera mainCamera;

    [Header("UI Settings")]
    private int panelWidth = 900;
    public int titleHeight = 60;
    public int layerHeight = 250;
    public int thumbnailSize = 200;

    public int oldPanelWidth;
    public int oldTitleHeight;
    public int oldLayerHeight;
    public int oldThumbnailSize;

    [Header("Colours")]
    public Color panelColour = new Color(0.15f, 0.15f, 0.15f, 0.7f);
    public Color headerColour = new Color(0.28f, 0.28f, 0.28f, 1f);
    public Color layerColour = new Color(0.22f, 0.22f, 0.22f, 0.85f);
    public Color iconActiveColour = Color.black;
    public Color iconInactiveColour = new Color(0.55f, 0.55f, 0.55f);
    public Color textColour = Color.white;

    public bool textureInfoChanged = false;
    public bool textureToggleChanged = false;
    private RectTransform panelRect;
    private RectTransform contentRect;

    private TooltipUI tooltip;

    public void Initialize (string projectName, List<int> textureOrder, List<bool> visibilityToggles, List<float> textureOpacities, List<string> textureNames, int numberOfTextures, Camera mainCamera)
    {
        this.projectName = projectName;
        this.textureOrder = textureOrder;
        this.visibilityToggles = visibilityToggles;
        this.trueVisibilityToggles = new List<bool>(visibilityToggles);
        this.textureOpacities = textureOpacities;
        this.textureNames = textureNames;
        this.mainCamera = mainCamera;
        this.oldPanelWidth = panelWidth;
        this.oldLayerHeight = layerHeight;
        this.oldThumbnailSize = thumbnailSize;
        this.oldTitleHeight = titleHeight;
        this.numberOfTextures = numberOfTextures;
        GenerateUI();
    }

    public bool ReportTextureInfoChanged()
    {
        if (textureInfoChanged)
        {
            textureInfoChanged = false;
            return true;            
        }
        else
        {
            return false;
        }

    }

    public bool ReportTextureToggleChanged()
    {
        if (textureToggleChanged)
        {
            textureToggleChanged = false;
            return true;            
        }
        else
        {
            return false;
        }

    }

    public void OnValidate ()
    {
        if (panelRect != null)
        {
            if (panelWidth!=oldPanelWidth){
                panelRect.sizeDelta = new Vector2(panelWidth, 0f);
                oldPanelWidth = panelWidth;
            }
            else if (titleHeight != oldTitleHeight || thumbnailSize != oldThumbnailSize || layerHeight!= oldLayerHeight)
            {
                GenerateUI();
                oldTitleHeight = titleHeight;
                oldThumbnailSize = thumbnailSize;
                oldLayerHeight = layerHeight;
            }            
        }

    }

    public void GenerateUI()
    {
        // Remove any previously generated UI.
        Transform oldPanel = transform.Find("TextureLayersPanel");

        if (oldPanel != null)
            Destroy(oldPanel.gameObject);

        // Create the main panel.
        GameObject panel = CreateUIObject(
            "TextureLayersPanel",
            transform
        );

        panelRect = panel.GetComponent<RectTransform>();

        // Anchor to the left side and stretch vertically.
        panelRect.anchorMin = new Vector2(0f, 0f);
        panelRect.anchorMax = new Vector2(0f, 1f);
        panelRect.pivot = new Vector2(0f, 0.5f);

        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = new Vector2(panelWidth, 0f);

        Image panelImage = panel.AddComponent<Image>();
        panelImage.color = panelColour;

        //Horizontal layout to accomodate the resize handle
        HorizontalLayoutGroup externalLayout =
            panel.AddComponent<HorizontalLayoutGroup>();

        externalLayout.childControlWidth = true;
        externalLayout.childForceExpandWidth = false;

        CreateUIPanelWithoutTheResizeHandle(panel.transform);
        CreateResizeHandle(panel.transform);
    }

    private void CreateUIPanelWithoutTheResizeHandle(Transform parent)
    {
        GameObject panel = CreateUIObject("Actual texture UI", parent);
        
        LayoutElement contentLayout = panel.AddComponent<LayoutElement>();
        contentLayout.minWidth = 0f;
        contentLayout.flexibleWidth = 1f;

        // Main vertical layout.
        VerticalLayoutGroup panelLayout =
            panel.AddComponent<VerticalLayoutGroup>();

        panelLayout.spacing = 0f;
        panelLayout.padding = new RectOffset(0, 0, 0, 0);
        panelLayout.childAlignment = TextAnchor.UpperLeft;
        panelLayout.childControlWidth = true;
        panelLayout.childControlHeight = true;
        panelLayout.childForceExpandWidth = true;
        panelLayout.childForceExpandHeight = false;

        // Header.
        CreateHeader(panel.transform);

        // Scrollable layer list.
        CreateScrollView(panel.transform);

        // Tooltip system.
        tooltip = CreateTooltip();
    }

    private void CreateResizeHandle(Transform parent)
    {
        GameObject handle = CreateUIObject("ResizeHandle", parent);
        LayoutElement handleLayout = handle.AddComponent<LayoutElement>();
        handleLayout.minWidth = 10f;
        handleLayout.preferredWidth = 10f;
        handleLayout.flexibleWidth = 0f;

        RectTransform handleRect = handle.GetComponent<RectTransform>();
        handleRect.anchorMin = new Vector2(1f, 0f);
        handleRect.anchorMax = new Vector2(1f, 1f);
        handleRect.pivot = new Vector2(1f, 0.5f);
        handleRect.sizeDelta = new Vector2(10f, 0f);

        Image hitArea = handle.AddComponent<Image>();
        hitArea.color = new Color(1f, 1f, 1f, 0.01f);

        handle.AddComponent<ResizeHandle>().Initialise(this, panelRect);
    }    

    // ---------------------------------------------------------
    // HEADER
    // ---------------------------------------------------------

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

        Text title = CreateText(
            "Title",
            header.transform,
            "Texture layers",
            19,
            FontStyle.Bold,
            TextAnchor.MiddleLeft
        );

        title.color = Color.white;

        RectTransform titleRect = title.GetComponent<RectTransform>();

        titleRect.anchorMin = new Vector2(0f, 0f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.offsetMin = new Vector2(12f, 0f);
        titleRect.offsetMax = new Vector2(-12f, 0f);
    }

    // ---------------------------------------------------------
    // SCROLL VIEW
    // ---------------------------------------------------------

    private void CreateScrollView(Transform parent)
    {
        GameObject scrollObject = CreateUIObject(
            "ScrollView",
            parent
        );

        LayoutElement scrollLayout =
            scrollObject.AddComponent<LayoutElement>();

        scrollLayout.flexibleHeight = 1f;
        scrollLayout.flexibleWidth = 1f;

        ScrollRect scrollRect =
            scrollObject.AddComponent<ScrollRect>();

        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;

        Image scrollBackground = scrollObject.AddComponent<Image>();
        scrollBackground.color = new Color(0f, 0f, 0f, 0f);

        // Viewport.
        GameObject viewport = CreateUIObject(
            "Viewport",
            scrollObject.transform
        );

        RectTransform viewportRect =
            viewport.GetComponent<RectTransform>();

        viewportRect.anchorMin = Vector2.zero;
        viewportRect.anchorMax = Vector2.one;
        viewportRect.offsetMin = Vector2.zero;
        viewportRect.offsetMax = Vector2.zero;

        Image viewportImage = viewport.AddComponent<Image>();
        viewportImage.color = new Color(1f, 1f, 1f, 0.01f);

        Mask viewportMask = viewport.AddComponent<Mask>();
        viewportMask.showMaskGraphic = false;

        // Content.
        GameObject content = CreateUIObject(
            "Content",
            viewport.transform
        );

        contentRect = content.GetComponent<RectTransform>();

        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);

        contentRect.anchoredPosition = Vector2.zero;
        contentRect.sizeDelta = new Vector2(0f, 0f);

        VerticalLayoutGroup contentLayout =
            content.AddComponent<VerticalLayoutGroup>();

        contentLayout.spacing = 3f;
        contentLayout.padding = new RectOffset(4, 4, 4, 4);

        contentLayout.childAlignment = TextAnchor.UpperCenter;
        contentLayout.childControlWidth = true;
        contentLayout.childControlHeight = true;
        contentLayout.childForceExpandWidth = true;
        contentLayout.childForceExpandHeight = false;

        ContentSizeFitter fitter =
            content.AddComponent<ContentSizeFitter>();

        fitter.horizontalFit =
            ContentSizeFitter.FitMode.Unconstrained;

        fitter.verticalFit =
            ContentSizeFitter.FitMode.PreferredSize;

        scrollRect.viewport = viewportRect;
        scrollRect.content = contentRect;

        // Create layer blocks in textureOrder order.
        RefreshLayerBlocks();
    }

    // ---------------------------------------------------------
    // LAYER BLOCK GENERATION
    // ---------------------------------------------------------

    public void RefreshLayerBlocks()
    {
        if (contentRect == null)
            return;

        // Clear existing blocks.
        for (int i = contentRect.childCount - 1; i >= 0; i--)
        {
            Destroy(contentRect.GetChild(i).gameObject);
        }
        // Iterate through display order.
        for (int displayIndex = 0;
             displayIndex < numberOfTextures;
             displayIndex++)
        {
            int textureIndex = textureOrder[numberOfTextures-displayIndex-1];

            CreateLayerBlock(
                displayIndex,
                textureIndex
            );
        }
    }

    private void CreateLayerBlock(
        int displayIndex,
        int textureIndex)
    {
        GameObject block = CreateUIObject(
            "LayerBlock_" + textureIndex,
            contentRect
        );

        Image blockImage = block.AddComponent<Image>();
        blockImage.color = layerColour;

        LayoutElement blockLayout =
            block.AddComponent<LayoutElement>();

        blockLayout.minHeight = layerHeight;
        blockLayout.preferredHeight = layerHeight;
        blockLayout.flexibleHeight = 0f;

        // Horizontal layout:
        // Left controls and text + thumbnail on right.
        HorizontalLayoutGroup blockLayoutGroup =
            block.AddComponent<HorizontalLayoutGroup>();

        blockLayoutGroup.padding =
            new RectOffset(5, 5, 5, 5);

        blockLayoutGroup.spacing = 5f;

        blockLayoutGroup.childAlignment =
            TextAnchor.MiddleCenter;

        blockLayoutGroup.childControlWidth = true;
        blockLayoutGroup.childControlHeight = true;

        blockLayoutGroup.childForceExpandWidth = false;
        blockLayoutGroup.childForceExpandHeight = true;

        // LEFT SIDE.
        GameObject leftColumn = CreateUIObject(
            "LeftColumn",
            block.transform
        );

        LayoutElement leftLayout =
            leftColumn.AddComponent<LayoutElement>();

        leftLayout.minWidth = 0f;
        leftLayout.flexibleWidth = 1f;

        VerticalLayoutGroup leftVertical =
            leftColumn.AddComponent<VerticalLayoutGroup>();

        leftVertical.spacing = 2f;
        leftVertical.childControlWidth = true;
        leftVertical.childControlHeight = true;
        leftVertical.childForceExpandWidth = true;
        leftVertical.childForceExpandHeight = false;

        // Row 1: buttons.
        CreateControlsRow(
            leftColumn.transform,
            displayIndex,
            textureIndex
        );

        // Row 2: layer name.
        Text layerName = CreateText(
            "LayerName",
            leftColumn.transform,
            textureNames[textureIndex],
            17,
            FontStyle.Normal,
            TextAnchor.MiddleLeft
        );

        LayoutElement nameLayout =
            layerName.gameObject.AddComponent<LayoutElement>();

        nameLayout.preferredHeight = 23f;

        // Row 3: opacity.
        CreateOpacityRow(
            leftColumn.transform,
            textureIndex
        );

        // RIGHT SIDE: thumbnail.
        CreateThumbnail(
            block.transform,
            textureIndex
        );
    }

    // ---------------------------------------------------------
    // BUTTON ROW
    // ---------------------------------------------------------

    private void CreateControlsRow(
        Transform parent,
        int displayIndex,
        int textureIndex)
    {
        GameObject row = CreateUIObject(
            "ControlsRow",
            parent
        );

        LayoutElement rowLayout =
            row.AddComponent<LayoutElement>();

        rowLayout.preferredHeight = 28f;
        rowLayout.minHeight = 28f;

        HorizontalLayoutGroup rowGroup =
            row.AddComponent<HorizontalLayoutGroup>();

        rowGroup.spacing = 3f;
        rowGroup.childAlignment = TextAnchor.MiddleLeft;

        rowGroup.childControlWidth = false;
        rowGroup.childControlHeight = true;

        rowGroup.childForceExpandWidth = false;
        rowGroup.childForceExpandHeight = true;

        // Visibility.
        Button eyeButton = CreateIconButton(
            row.transform,
            trueVisibilityToggles[textureIndex] ? "●" : "○",
            "Toggle layer visibility",
            trueVisibilityToggles[textureIndex]
                ? iconActiveColour
                : iconInactiveColour
        );

        eyeButton.onClick.AddListener(() =>
        {
            trueVisibilityToggles[textureIndex] =
                !trueVisibilityToggles[textureIndex];

            bool oldToggle = visibilityToggles[textureIndex];
            visibilityToggles[textureIndex] = trueVisibilityToggles[textureIndex] && textureOpacities[textureIndex]>0f;
            textureToggleChanged = oldToggle!=visibilityToggles[textureIndex]; 

            UpdateEyeButton(
                eyeButton,
                trueVisibilityToggles[textureIndex]
            );

            textureInfoChanged = true;

            //OnVisibilityChanged(textureIndex);
        });

        // Move up.
        Button upButton = CreateIconButton(
            row.transform,
            "↑",
            "Move layer up",
            displayIndex == 0
                ? iconInactiveColour
                : iconActiveColour
        );

        upButton.interactable = displayIndex > 0;

        upButton.onClick.AddListener(() =>
        {
            MoveLayer(displayIndex, displayIndex - 1);
        });

        // Move down.
        Button downButton = CreateIconButton(
            row.transform,
            "↓",
            "Move layer down",
            displayIndex == textureOrder.Count - 1
                ? iconInactiveColour
                : iconActiveColour
        );

        downButton.interactable =
            displayIndex < textureOrder.Count - 1;

        downButton.onClick.AddListener(() =>
        {
            MoveLayer(displayIndex, displayIndex + 1);
        });

        // Zoom to layer.
        Button zoomButton = CreateIconButton(
            row.transform,
            "⌕",
            "Zoom to layer",
            iconActiveColour
        );

        zoomButton.onClick.AddListener(() =>
        {
            ZoomToLayer(textureIndex);
        });

        // Drag handle.
        Button dragButton = CreateIconButton(
            row.transform,
            "≡",
            "Drag to reorder",
            iconActiveColour
        );

        // Drag functionality will be implemented separately.
    }

    // ---------------------------------------------------------
    // OPACITY ROW
    // ---------------------------------------------------------

    private void CreateOpacityRow(
        Transform parent,
        int textureIndex)
    {
        GameObject row = CreateUIObject(
            "OpacityRow",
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
        rowGroup.childForceExpandHeight = true;

        // Slider.
        Slider slider = CreateSlider(row.transform);

        LayoutElement sliderLayout =
            slider.gameObject.AddComponent<LayoutElement>();

        sliderLayout.flexibleWidth = 1f;

        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = textureOpacities[textureIndex];

        // Input field.
        InputField input = CreateInputField(
            row.transform
        );

        LayoutElement inputLayout =
            input.gameObject.AddComponent<LayoutElement>();

        inputLayout.preferredWidth = 48f;
        inputLayout.minWidth = 48f;

        input.text = textureOpacities[textureIndex]
            .ToString("0.00", CultureInfo.InvariantCulture);

        // Slider updates input and data.
        slider.onValueChanged.AddListener(value =>
        {
            OnOpacityChanged(textureIndex, value);

            input.SetTextWithoutNotify(
                value.ToString("0.00", CultureInfo.InvariantCulture)
            );

            textureInfoChanged = true;

        });

        // Input updates slider and data.
        input.onEndEdit.AddListener(text =>
        {
            if (float.TryParse(
                text,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out float value))
            {
                value = Mathf.Clamp01(value);

                OnOpacityChanged(textureIndex, value);

                slider.SetValueWithoutNotify(value);

                input.SetTextWithoutNotify(
                    value.ToString("0.00", CultureInfo.InvariantCulture)
                );

            textureInfoChanged = true;            

            }
            else
            {
                // Invalid entry: restore previous value.
                input.SetTextWithoutNotify(
                    textureOpacities[textureIndex]
                    .ToString("0.00", CultureInfo.InvariantCulture)
                );
            }
        });
    }

    private void OnOpacityChanged(int textureIndex, float value)
    {
        textureOpacities[textureIndex] = value;
        bool oldToggle = visibilityToggles[textureIndex];
        visibilityToggles[textureIndex] = trueVisibilityToggles[textureIndex] && textureOpacities[textureIndex]>0f;
        textureToggleChanged = oldToggle!=visibilityToggles[textureIndex]; 
    }

    // ---------------------------------------------------------
    // THUMBNAIL
    // ---------------------------------------------------------

    private void CreateThumbnail(
        Transform parent,
        int textureIndex)
    {
        GameObject thumbnailObject = CreateUIObject(
            "Thumbnail",
            parent
        );

        LayoutElement thumbnailLayout =
            thumbnailObject.AddComponent<LayoutElement>();

        thumbnailLayout.preferredWidth = thumbnailSize;
        thumbnailLayout.preferredHeight = thumbnailSize;
        thumbnailLayout.minWidth = thumbnailSize;
        thumbnailLayout.minHeight = thumbnailSize;

        Image thumbnailImage =
            thumbnailObject.AddComponent<Image>();

        thumbnailImage.color = Color.white;

        // Construct path to texture.
        string fullPath = Path.Combine(
            "Projects",
            projectName,
            "0",
            $"0_0_{textureIndex}.png"
        );

        if (!File.Exists(fullPath))
        {
            Debug.LogWarning(
                $"Thumbnail not found: {fullPath}"
            );

            thumbnailImage.color =
                new Color(0.3f, 0.3f, 0.3f, 1f);

            return;
        }

        byte[] imageBytes = File.ReadAllBytes(fullPath);

        Texture2D texture = new Texture2D(
            256,
            256,
            TextureFormat.RGBA32,
            false
        );

        Texture2D trueTexture = new Texture2D(
            256,
            256,
            TextureFormat.RGBA32,
            false
        );

        var pixels = new Color[65536];
        var newPixels = new Color[65536];
        Array.Fill(pixels, new Color(0f, 0f, 0f, 1f));

        ImageConversion.LoadImage(trueTexture, imageBytes, false);
        newPixels = trueTexture.GetPixels(); 

        for (var j=0; j<pixels.Length; j++)
        {
            if (newPixels[j].a > 0f)
            {
                pixels[j] = newPixels[j];
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        thumbnailImage.sprite = Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f)
        );

        thumbnailImage.preserveAspect = true;
    }

    private static Color Over(Color source, Color destination)
    {
        float outAlpha = source.a + destination.a * (1f - source.a);
        if (outAlpha <= 0f)
            return Color.clear;

        Color result;
        result.a = outAlpha;
        result.r = (source.r * source.a +
                    destination.r * destination.a * (1f - source.a)) / outAlpha;
        result.g = (source.g * source.a +
                    destination.g * destination.a * (1f - source.a)) / outAlpha;
        result.b = (source.b * source.a +
                    destination.b * destination.a * (1f - source.a)) / outAlpha;
        return result;
    }

    // ---------------------------------------------------------
    // BUTTON CREATION
    // ---------------------------------------------------------

    private Button CreateIconButton(
        Transform parent,
        string symbol,
        string tooltipText,
        Color iconColour)
    {
        GameObject buttonObject = CreateUIObject(
            symbol,
            parent
        );

        Image buttonBackground =
            buttonObject.AddComponent<Image>();

        buttonBackground.color =
            new Color(0f, 0f, 0f, 0f);

        Button button =
            buttonObject.AddComponent<Button>();

        button.targetGraphic = buttonBackground;

        LayoutElement layout =
            buttonObject.AddComponent<LayoutElement>();

        layout.preferredWidth = 26f;
        layout.minWidth = 26f;

        layout.preferredHeight = 26f;

        Text icon = CreateText(
            "Icon",
            buttonObject.transform,
            symbol,
            18,
            FontStyle.Bold,
            TextAnchor.MiddleCenter
        );

        icon.color = iconColour;

        RectTransform iconRect =
            icon.GetComponent<RectTransform>();

        iconRect.anchorMin = Vector2.zero;
        iconRect.anchorMax = Vector2.one;
        iconRect.offsetMin = Vector2.zero;
        iconRect.offsetMax = Vector2.zero;

        AddTooltip(buttonObject, tooltipText);

        return button;
    }

    private void UpdateEyeButton(
        Button button,
        bool visible)
    {
        Text icon = button.GetComponentInChildren<Text>();

        if (icon == null)
            return;

        icon.text = visible ? "●" : "○";

        icon.color = visible
            ? iconActiveColour
            : iconInactiveColour;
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

        backgroundRect.anchorMin = new Vector2(0f, 0.25f);
        backgroundRect.anchorMax = new Vector2(1f, 0.75f);
        backgroundRect.offsetMin = Vector2.zero;
        backgroundRect.offsetMax = Vector2.zero;

        // Fill.
        GameObject fillArea = CreateUIObject(
            "FillArea",
            sliderObject.transform
        );

        RectTransform fillAreaRect =
            fillArea.GetComponent<RectTransform>();

        fillAreaRect.anchorMin = new Vector2(0f, 0.25f);
        fillAreaRect.anchorMax = new Vector2(1f, 0.75f);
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
            "OpacityInput",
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
            12,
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
            12,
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

        return input;
    }

    // ---------------------------------------------------------
    // LAYER ORDER
    // ---------------------------------------------------------

    private void MoveLayer(
        int fromIndex,
        int toIndex)
    {
        if (fromIndex < 0 ||
            fromIndex >= textureOrder.Count ||
            toIndex < 0 ||
            toIndex >= textureOrder.Count)
        {
            return;
        }

        int textureID = textureOrder[numberOfTextures-1-fromIndex];

        textureOrder.RemoveAt(numberOfTextures-1-fromIndex);
        textureOrder.Insert(numberOfTextures-1-toIndex, textureID);
        textureInfoChanged = true;
        RefreshLayerBlocks();
    }

    private void ZoomToLayer(int textureIndex)
    {
        // TODO:
        // Implement camera movement / ZoomToLayer functionality.
    }

    // ---------------------------------------------------------
    // TOOLTIP
    // ---------------------------------------------------------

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
            12,
            FontStyle.Normal,
            TextAnchor.MiddleCenter
        );

        RectTransform textRect =
            text.GetComponent<RectTransform>();

        textRect.offsetMin = new Vector2(5f, 2f);
        textRect.offsetMax = new Vector2(-5f, -2f);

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

    // ---------------------------------------------------------
    // GENERAL UI HELPERS
    // ---------------------------------------------------------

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

    public class TooltipUI : MonoBehaviour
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

            LayoutRebuilder.ForceRebuildLayoutImmediate(
                tooltipRect
            );

            tooltipRect.sizeDelta = new Vector2(
                tooltipText.preferredWidth + 10f,
                tooltipText.preferredHeight + 4f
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

            tooltipRect.anchoredPosition = localPosition +
                new Vector2(12f, -20f);
        }
    }    
    private sealed class ResizeHandle : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler,
        IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private static Texture2D resizeCursor;
        private LayerControllerUI owner;
        private RectTransform targetPanel;
        private bool dragging;

        public void Initialise(LayerControllerUI owner, RectTransform targetPanel)
        {
            this.owner = owner;
            this.targetPanel = targetPanel;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (resizeCursor == null)
                resizeCursor = CreateResizeCursor();

            Cursor.SetCursor(resizeCursor, new Vector2(8f, 8f), CursorMode.Auto);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!dragging)
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            dragging = true;
            ResizeToPointer(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            ResizeToPointer(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            dragging = false;
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }

        private void ResizeToPointer(PointerEventData eventData)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                targetPanel, eventData.position, eventData.pressEventCamera,
                out Vector2 localPosition))
            {
                owner.panelWidth = Mathf.RoundToInt(localPosition.x);
                targetPanel.sizeDelta = new Vector2(owner.panelWidth, 0f);
                owner.oldPanelWidth = owner.panelWidth;
            }
        }

        private static Texture2D CreateResizeCursor()
        {
            const int size = 16;
            Texture2D cursor = new Texture2D(size, size, TextureFormat.RGBA32, false);
            cursor.name = "HorizontalResizeCursor";
            cursor.hideFlags = HideFlags.HideAndDontSave;
            cursor.filterMode = FilterMode.Point;

            Color[] pixels = new Color[size * size];
            for (int x = 3; x <= 12; x++)
                pixels[7 * size + x] = Color.black;

            for (int offset = 0; offset <= 4; offset++)
            {
                pixels[(7 - offset) * size + (3 + offset)] = Color.black;
                pixels[(7 + offset) * size + (3 + offset)] = Color.black;
                pixels[(7 - offset) * size + (12 - offset)] = Color.black;
                pixels[(7 + offset) * size + (12 - offset)] = Color.black;
            }

            cursor.SetPixels(pixels);
            cursor.Apply();
            return cursor;
        }
    }    

}


