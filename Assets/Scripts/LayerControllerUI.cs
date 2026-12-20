using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using Unity.Mathematics;

using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace ProceduralMeshes {

public class LayerControllerUI : MonoBehaviour
{
    [Header("Project")]
    public string projectName = "PeaceVallis";

    [Header("Layer Data")]
    public List<int> textureOrder;
    public List<bool> visibilityToggles;
    public List<bool> trueVisibilityToggles;
    public List<bool> obscurationVisibilityToggles;
    public List<bool> pseudocolorVisibilityToggles;
    public List<float> textureOpacities;
    public List<string> textureNames;
    public List<float3> textureCenters;
    public List<float4> textureScopes;
    public List<int3> textureBands;
    public List<int> textureNumberOfBands;
    public List<int> textureDisplayModes;
    public List<int> textureOffsets;
    public List<int> textureGains;
    public List<List<int2>> textureBandRangeValues; 
    List<List<Color>> texturePseudocolorSteps;
    List<List<float>> texturePseudoColorStepPositions;
    List<bool> texturePseudocolorContinuous;
    public List<int> texturePseudocolorIndexes;
    public List<bool> coverageMatrix;
    int numberOfTextures;
    public Camera mainCamera;

    [Header("UI Settings")]
    private int panelWidth = 700;
    public int titleHeight = 60;
    private int thumbnailSize = 200;

    public int oldPanelWidth;
    public int oldTitleHeight;
    public int oldThumbnailSize;

    public float overallScaleFactor;
    public float VE;

    public Texture2D resizeCursor;
    public Texture2D grabCursor;
    public Texture2D dragCursor;

    public List<Texture2D> iconTextures;

    [Header("Colours")]
    public Color panelColour = new Color(0.15f, 0.15f, 0.15f, 0.7f);
    public Color headerColour = new Color(0.28f, 0.28f, 0.28f, 1f);
    public Color layerColour = new Color(0.22f, 0.22f, 0.22f, 0.85f);
    public Color textColour = Color.white;

    public bool textureInfoChanged = false;
    public bool textureToggleChanged = false;
    private RectTransform panelRect;
    private RectTransform contentRect;
    private ScrollRect layerScrollRect;

    private TooltipUI tooltip;
    private GameObject restorePanelButton;
    private bool blockDraggingInProgress = false;

    private List<Image> thumbnailImages = new List<Image>();

    public GameObject configurerCanvas;
    private LayerConfigurerUI layerConfigurer;

    public List<string> availablePseudocolorNames = new List<string> {"Greyscale", "Viridis", "Plasma", "Inferno", "Blue-White-Red"};
    public List<List<Color>> availablePseudocolorSteps =  new List<List<Color>>  {
            new List<Color> { new Color(0f,0f,0f,1f), new Color(1f,1f,1f,1f)},
            new List<Color> { new Color(0.266667f,0.003922f,0.329412f,1f), new Color(0.231373f,0.321569f,0.545098f,1f), new Color(0.129412f,0.568627f,0.549020f,1f), new Color(0.368627f,0.788235f,0.384314f,1f), new Color(0.992157f,0.905882f,0.145098f,1f) },
            new List<Color> { new Color(0.050980f,0.031373f,0.529412f,1f), new Color(0.494118f,0.011765f,0.658824f,1f), new Color(0.800000f,0.278431f,0.470588f,1f), new Color(0.972549f,0.584314f,0.250980f,1f), new Color(0.941176f,0.976471f,0.129412f,1f) },
            new List<Color> { new Color(0.000000f,0.000000f,0.015686f,1f), new Color(0.341176f,0.062745f,0.431373f,1f), new Color(0.737255f,0.215686f,0.329412f,1f), new Color(0.976471f,0.556863f,0.035294f,1f), new Color(0.988235f,1.000000f,0.643137f,1f) },
            new List<Color> { new Color(0.172549f,0.482353f,0.713725f,1f), new Color(0.670588f,0.850980f,0.913725f,1f), new Color(1.000000f,1.000000f,0.749020f,1f), new Color(0.992157f,0.682353f,0.380392f,1f), new Color(0.843137f,0.098039f,0.109804f,1f) }
        };

    List<List<float>> availablePseudoColorStepPositions = new List<List<float>> { new List<float> {0f, 1f}, new List<float> {0f,0.25f,0.5f,0.75f, 1f}, new List<float> {0f,0.25f,0.5f,0.75f, 1f}, new List<float> {0f,0.25f,0.5f,0.75f, 1f}, new List<float> {0f,0.25f,0.5f,0.75f, 1f}};


    public void Initialize (string projectName, List<int> textureOrder, List<bool> visibilityToggles, List<float> textureOpacities, List<string> textureNames, List<float4> textureScopes, List<float3> textureCenters, List<bool> coverageMatrix, int numberOfTextures, float VE, float overallScaleFactor, Camera mainCamera, Texture2D resizeCursor, Texture2D grabCursor, Texture2D dragCursor, List<Texture2D> iconTextures, List<int3> textureBands, List<int> textureNumberOfBands, List<int> textureDisplayModes, List<int> textureOffsets, List<int> textureGains, List<List<int2>> textureBandRangeValues,     List<List<Color>> texturePseudocolorSteps, List<List<float>> texturePseudoColorStepPositions, List<bool> texturePseudocolorContinuous, List<int> texturePseudocolorIndexes)
    {
        this.projectName = projectName;
        this.textureOrder = textureOrder;
        this.visibilityToggles = visibilityToggles;
        this.trueVisibilityToggles = new List<bool>(visibilityToggles);
        this.obscurationVisibilityToggles = new List<bool>(visibilityToggles);
        this.pseudocolorVisibilityToggles = new List<bool>(visibilityToggles);
        this.textureOpacities = textureOpacities;
        this.textureNames = textureNames;
        this.textureScopes = textureScopes;
        this.textureCenters = textureCenters;
        this.coverageMatrix = coverageMatrix;
        this.mainCamera = mainCamera;
        this.oldPanelWidth = panelWidth;
        this.oldThumbnailSize = thumbnailSize;
        this.oldTitleHeight = titleHeight;
        this.numberOfTextures = numberOfTextures;
        this.VE = VE;
        this.overallScaleFactor = overallScaleFactor;
        DetermineObscurationWithoutPriorKnowledge();
        this.resizeCursor = resizeCursor;
        this.grabCursor = grabCursor;  
        this.dragCursor = dragCursor;
        this.iconTextures = iconTextures;
        this.textureBands = textureBands;
        this.textureNumberOfBands = textureNumberOfBands;   
        this.textureDisplayModes = textureDisplayModes;
        this.textureOffsets = textureOffsets;
        this.textureGains = textureGains;
        this.textureBandRangeValues = textureBandRangeValues;
        this.texturePseudocolorSteps = texturePseudocolorSteps;
        this.texturePseudoColorStepPositions = texturePseudoColorStepPositions;
        this.texturePseudocolorContinuous = texturePseudocolorContinuous;
        this.texturePseudocolorIndexes = texturePseudocolorIndexes;
        GenerateUI();
    }

    public void DetermineObscurationWithoutPriorKnowledge()
    {
        int2 forInitial = DetermineInitialObscurer();
        DetermineObscuration(forInitial.x,forInitial.y);        
    }

    public int2 DetermineInitialObscurer()
    {
        int i = numberOfTextures-1;
        int ind = 0;
        for (i=numberOfTextures-1; i>=0; i--)
        {
            ind = textureOrder[i];
            if (textureOpacities[ind] >= 1f && trueVisibilityToggles[ind] && pseudocolorVisibilityToggles[ind])
            {
                break;
            }
        }    
        return new int2(ind,numberOfTextures-i-1);
    }

    public void DetermineObscuration(int textureIndex, int displayIndex)
    {
        int thresholder = numberOfTextures-1-displayIndex;
        for (int i=numberOfTextures-1; i>=0; i--)
        {
            int ind = textureOrder[i];
            bool oldToggle = visibilityToggles[ind];
            obscurationVisibilityToggles[ind]=!coverageMatrix[numberOfTextures*textureIndex+ind] || i>=thresholder;
            visibilityToggles[ind] = trueVisibilityToggles[ind] && textureOpacities[ind]>0f && obscurationVisibilityToggles[ind];
            textureToggleChanged = oldToggle!=visibilityToggles[ind];  
        }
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

        Transform oldRestoreButton = transform.Find("TextureLayersRestoreButton");
        if (oldRestoreButton != null)
            Destroy(oldRestoreButton.gameObject);

        CreateUIPanelWithoutTheResizeHandle(panel.transform);
        CreateResizeHandle(panel.transform, resizeCursor);
        CreateRestorePanelButton(transform, panel);
    }

    private void CreateUIPanelWithoutTheResizeHandle(Transform parent)
    {
        GameObject panel = CreateUIObject("ActualTextureUI", parent);
        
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

    private void CreateResizeHandle(Transform parent, Texture2D resizeCursor)
    {
        GameObject handle = CreateUIObject("ResizeHandle", parent);
        LayoutElement handleLayout = handle.AddComponent<LayoutElement>();
        handleLayout.minWidth = 20f;
        handleLayout.preferredWidth = 20f;
        handleLayout.flexibleWidth = 0f;


        RectTransform handleRect = handle.GetComponent<RectTransform>();
        handleRect.anchorMin = new Vector2(1f, 0f);
        handleRect.anchorMax = new Vector2(1f, 1f);
        handleRect.pivot = new Vector2(1f, 0.5f);
        handleRect.sizeDelta = new Vector2(20f, 0f);

        Image hitArea = handle.AddComponent<Image>();
        hitArea.color = new Color(1f, 1f, 1f, 0.01f);

        handle.AddComponent<ResizeHandle>().Initialise(this, panelRect, resizeCursor);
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
            25,
            FontStyle.Bold,
            TextAnchor.MiddleLeft
        );

        title.color = Color.white;

        RectTransform titleRect = title.GetComponent<RectTransform>();

        titleRect.anchorMin = new Vector2(0f, 0f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.offsetMin = new Vector2(12f, 0f);
        titleRect.offsetMax = new Vector2(-52f, 0f);

        Button minimizeButton = CreateRoundedTextButton(
            "MinimizePanelButton",
            header.transform,
            "-"
        );

        RectTransform minimizeRect = minimizeButton.GetComponent<RectTransform>();
        minimizeRect.anchorMin = new Vector2(1f, 0.5f);
        minimizeRect.anchorMax = new Vector2(1f, 0.5f);
        minimizeRect.pivot = new Vector2(1f, 0.5f);
        minimizeRect.anchoredPosition = new Vector2(-12f, 0f);

        minimizeButton.onClick.AddListener(() =>
        {
            parent.parent.gameObject.SetActive(false);
            restorePanelButton.SetActive(true);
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
        background.color = label.Length == 1 ? new Color(0.4f, 0.4f, 0.4f, 1f) : headerColour;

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

    private void CreateRestorePanelButton(Transform parent, GameObject panel)
    {
        Button restoreButton = CreateRoundedTextButton(
            "TextureLayersRestoreButton",
            parent,
            "Texture layers"
        );

        restorePanelButton = restoreButton.gameObject;

        RectTransform restoreRect = restoreButton.GetComponent<RectTransform>();
        restoreRect.anchorMin = new Vector2(0f, 1f);
        restoreRect.anchorMax = new Vector2(0f, 1f);
        restoreRect.pivot = new Vector2(0f, 1f);
        restoreRect.anchoredPosition = new Vector2(12f, -12f);

        restoreButton.onClick.AddListener(() =>
        {
            panel.SetActive(true);
            restorePanelButton.SetActive(false);
            RefreshLayerBlocks();
        });

        restorePanelButton.SetActive(false);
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
        layerScrollRect = scrollRect;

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

        layerScrollRect.viewport = viewportRect;
        layerScrollRect.content = contentRect;

        // Create layer blocks in textureOrder order.
        RefreshLayerBlocks();
    }

    private void AutoScrollWhileDragging(PointerEventData eventData)
    {
        if (layerScrollRect == null || layerScrollRect.viewport == null)
            return;

        RectTransform viewport = layerScrollRect.viewport;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            viewport,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPosition))
            return;

        const float edgeSize = 45f;
        const float scrollSpeed = 10f;

        float direction = 0f;

        float distanceFromTop = viewport.rect.yMax - localPosition.y;
        float distanceFromBottom = localPosition.y - viewport.rect.yMin;

        if (distanceFromTop < edgeSize)
        {
            direction = 1f;
        }
        else if (distanceFromBottom < edgeSize)
        {
            direction = -1f;
        }

        if (direction != 0f)
        {
            layerScrollRect.verticalNormalizedPosition = Mathf.Clamp01(
                layerScrollRect.verticalNormalizedPosition +
                direction * scrollSpeed * Time.unscaledDeltaTime
            );
        }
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
        thumbnailImages = new List<Image>();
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

        block.AddComponent<LayerBlockDragHandler>().Initialize(this, displayIndex, dragCursor, grabCursor);

        Image blockImage = block.AddComponent<Image>();
        blockImage.color = layerColour;

        LayoutElement blockLayout =
            block.AddComponent<LayoutElement>();

        blockLayout.minHeight = GetEffectiveThumbnailSize() + 10f;
        blockLayout.preferredHeight = GetEffectiveThumbnailSize() + 10f;
        blockLayout.flexibleHeight = 1f;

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
        blockLayoutGroup.childForceExpandHeight = false;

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
            22,
            FontStyle.Normal,
            TextAnchor.MiddleLeft
        );

        LayoutElement nameLayout =
            layerName.gameObject.AddComponent<LayoutElement>();

        nameLayout.preferredHeight = 27f;
        CreateLayerNameEditor(layerName, textureIndex);

        AddTooltip(
            layerName.gameObject,
            "Double-click to edit layer name"
        );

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

        rowLayout.preferredHeight = GetEffectiveThumbnailSize() - 35f - GetEffectiveSliderHeight();
        rowLayout.minHeight = rowLayout.preferredHeight;

        HorizontalLayoutGroup rowGroup =
            row.AddComponent<HorizontalLayoutGroup>();

        rowGroup.spacing = 7f;
        rowGroup.childAlignment = TextAnchor.MiddleLeft;

        rowGroup.childControlWidth = true;
        rowGroup.childControlHeight = true;

        rowGroup.childForceExpandWidth = false;
        rowGroup.childForceExpandHeight = false;

        // Visibility.
        Button eyeButton = CreateIconButton(
            row.transform,
            trueVisibilityToggles[textureIndex] ? iconTextures[0] : iconTextures[1],
            "Toggle layer visibility"
        );

        eyeButton.onClick.AddListener(() =>
        {
            trueVisibilityToggles[textureIndex] =
                !trueVisibilityToggles[textureIndex];

            bool oldToggle = visibilityToggles[textureIndex];
            visibilityToggles[textureIndex] = trueVisibilityToggles[textureIndex] && textureOpacities[textureIndex]>0f && obscurationVisibilityToggles[textureIndex];
            textureToggleChanged = oldToggle!=visibilityToggles[textureIndex]; 
            
            UpdateEyeButton(
                eyeButton,
                trueVisibilityToggles[textureIndex]
            );

            if (textureOpacities[textureIndex] >= 1f)
            {
                DetermineObscurationWithoutPriorKnowledge();
            }

            textureInfoChanged = true;

        });

        // Move to top
        Button toTopButton = CreateIconButton(
            row.transform,
            iconTextures[2],
            "Move to top"
        );

        if (displayIndex > 0)
        {
            toTopButton.interactable = true;
        }
        else
        {
            toTopButton.interactable = false;
            RawImage icon = toTopButton.GetComponentInChildren<RawImage>();
            icon.color = new Color(0.4f, 0.4f, 0.4f, 0.75f);
        }

        toTopButton.onClick.AddListener(() =>
        {
            MoveLayer(displayIndex, 0);
        });

        // Move up.
        Button upButton = CreateIconButton(
            row.transform,
            iconTextures[3],
            "Move layer up"
        );

        if (displayIndex > 0)
        {
            upButton.interactable = true;
        }
        else
        {
            upButton.interactable = false;
            RawImage icon = upButton.GetComponentInChildren<RawImage>();
            icon.color = new Color(0.4f, 0.4f, 0.4f, 0.75f);
        }


        upButton.onClick.AddListener(() =>
        {
            MoveLayer(displayIndex, displayIndex - 1);
        });

        // Move down.
        Button downButton = CreateIconButton(
            row.transform,
            iconTextures[4],
            "Move layer down"
        );

        if (displayIndex < numberOfTextures - 1)
        {
            downButton.interactable = true;
        }
        else
        {
            downButton.interactable = false;
            RawImage icon = downButton.GetComponentInChildren<RawImage>();
            icon.color = new Color(0.4f, 0.4f, 0.4f, 0.75f);
        }

        downButton.onClick.AddListener(() =>
        {
            MoveLayer(displayIndex, displayIndex + 1);
        });

        // Move to bottom.
        Button toBottomButton = CreateIconButton(
            row.transform,
            iconTextures[5],
            "Move to bottom"
        );

        if (displayIndex < numberOfTextures  - 1)
        {
            toBottomButton.interactable = true;
        }
        else
        {
            toBottomButton.interactable = false;
            RawImage icon = toBottomButton.GetComponentInChildren<RawImage>();
            icon.color = new Color(0.4f, 0.4f, 0.4f, 0.75f);
        }

        toBottomButton.onClick.AddListener(() =>
        {
            MoveLayer(displayIndex, numberOfTextures  - 1);
        });        

        // Zoom to layer.
        Button zoomButton = CreateIconButton(
            row.transform,
            iconTextures[6],
            "Zoom to layer"
        );

        zoomButton.onClick.AddListener(() =>
        {
            ZoomToLayer(textureIndex);
        });

        // Change texture properties.
        Button changePropertiesButton = CreateIconButton(
            row.transform,
            "Configure",
            "Change texture properties"
        );

        changePropertiesButton.onClick.AddListener(() =>
        {
            configurerCanvas = ChangeTextureProperties(textureIndex);
        });        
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
        rowGroup.childForceExpandHeight = false;

        // Slider.
        Slider slider = CreateSlider(row.transform);

        LayoutElement sliderLayout =
            slider.gameObject.AddComponent<LayoutElement>();

        sliderLayout.flexibleWidth = 1f;
        sliderLayout.minHeight = GetEffectiveSliderHeight();
        sliderLayout.preferredHeight = GetEffectiveSliderHeight();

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
        inputLayout.flexibleWidth = 0f;
        inputLayout.minHeight = GetEffectiveSliderHeight();
        inputLayout.preferredHeight = GetEffectiveSliderHeight();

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

    private float GetEffectiveSliderHeight()
    {
        float widthProgress = Mathf.InverseLerp(400f, 600f, panelWidth);
        return Mathf.Lerp(40f, 60f, widthProgress);
    }
    private void OnOpacityChanged(int textureIndex, float value)
    {
        float oldValue = textureOpacities[textureIndex];
        textureOpacities[textureIndex] = value;
        bool oldToggle = visibilityToggles[textureIndex];
        if (oldValue >= 1f)
        {
            DetermineObscurationWithoutPriorKnowledge();
        }
        else if (value >= 1f && pseudocolorVisibilityToggles[textureIndex])
        {
            DetermineObscuration(textureIndex, numberOfTextures - 1 - textureOrder.IndexOf(textureIndex));
        }
        else
        {
            visibilityToggles[textureIndex] = trueVisibilityToggles[textureIndex] && textureOpacities[textureIndex]>0f && obscurationVisibilityToggles[textureIndex];
            textureToggleChanged = oldToggle!=visibilityToggles[textureIndex];            
        }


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

        int displayThumbnailSize = GetEffectiveThumbnailSize();

        LayoutElement thumbnailLayout =
            thumbnailObject.AddComponent<LayoutElement>();

        thumbnailLayout.preferredWidth = displayThumbnailSize;
        thumbnailLayout.preferredHeight = displayThumbnailSize;
        thumbnailLayout.minWidth = displayThumbnailSize;
        thumbnailLayout.minHeight = displayThumbnailSize;

        Image thumbnailImage =
            thumbnailObject.AddComponent<Image>();

        thumbnailImage.color = Color.white;


        thumbnailImage.sprite = DrawThumbnailImage(textureIndex);

        thumbnailImage.preserveAspect = true;

        thumbnailImages.Add(thumbnailImage);
    }

    public void UpdateThumbnailImage(int textureIndex)
        {
            thumbnailImages[thumbnailImages.Count -1 -textureOrder.IndexOf(textureIndex)].sprite = DrawThumbnailImage(textureIndex);
        }
    private Sprite DrawThumbnailImage(int textureIndex)
        {

            float2 valueRangeRed = new float2 (textureBandRangeValues[textureIndex][textureBands[textureIndex].x].x/255f, textureBandRangeValues[textureIndex][textureBands[textureIndex].x].y/255f);
            float2 valueRangeGreen = new float2 (textureBandRangeValues[textureIndex][textureBands[textureIndex].y].x/255f, textureBandRangeValues[textureIndex][textureBands[textureIndex].y].y/255f);
            float2 valueRangeBlue = new float2 (textureBandRangeValues[textureIndex][textureBands[textureIndex].z].x/255f, textureBandRangeValues[textureIndex][textureBands[textureIndex].z].y/255f);
            var pixels = new Color[65536];
            var newPixels = new Color[65536];             
            var texture = new Texture2D(256, 256, TextureFormat.RGBA32, false);                    
            var trueTexture = new Texture2D(256, 256, TextureFormat.RGBA32, false);  
            if ((textureBands[textureIndex].x%3 == 0 && textureBands[textureIndex].y == textureBands[textureIndex].x +1 && textureBands[textureIndex].z == textureBands[textureIndex].y + 1) || textureDisplayModes[textureIndex] < 2)
            {
                string bonusString = textureBands[textureIndex].x > 2 ? $"_{(int)(textureBands[textureIndex].x/3)}" : "";  
                string path = Path.Combine(
                    "Projects",
                    projectName,
                    "0",
                    $"0_0_{textureIndex}{bonusString}.png"
                );
                if (!File.Exists(path)){
                    Debug.LogWarning(
                        $"Thumbnail not found: {path}"
                    );  
                    Array.Fill(pixels, new Color(0.3f,0.3f,0.3f,1f));        
                }
                else {       
                    ImageConversion.LoadImage(trueTexture, File.ReadAllBytes(path), false);
                    Array.Fill(pixels, new Color(0f, 0f, 0f, 1f));           
                    newPixels = trueTexture.GetPixels();   
                    for (var j=0; j<pixels.Length; j++)
                    {
                        if (newPixels[j].a > 0f)
                        {
                            if (textureDisplayModes[textureIndex] == 0)
                            {
                                float Value = ApplyGainOffset(newPixels[j].r,textureOffsets[textureIndex],textureGains[textureIndex],valueRangeRed);
                                pixels[j] = new Color(Value,Value,Value,newPixels[j].a);
                            }
                            else if (textureDisplayModes[textureIndex] == 1)
                            {
                                pixels[j] = GetPseudocolor(ApplyGainOffset(newPixels[j].r,textureOffsets[textureIndex],textureGains[textureIndex],valueRangeRed),texturePseudocolorSteps[textureIndex],texturePseudoColorStepPositions[textureIndex],texturePseudocolorContinuous[textureIndex]);                                
                            }
                            else
                            {
                                pixels[j] = ApplyGainOffsetMultiband(newPixels[j], textureOffsets[textureIndex], textureGains[textureIndex], valueRangeRed, valueRangeGreen, valueRangeBlue);
                            }
                        }
                    }  
                }               
            }
            else
            {
                string bonusStringRed = textureBands[textureIndex].x >2 ? $"_{(int)(textureBands[textureIndex].x/3)}" : "";
                string bonusStringGreen = textureBands[textureIndex].y >2 ? $"_{(int)(textureBands[textureIndex].y/3)}" : "";
                string bonusStringBlue = textureBands[textureIndex].z >2 ? $"_{(int)(textureBands[textureIndex].z/3)}" : "";                    
                string pathRed = Path.Combine(
                    "Projects",
                    projectName,
                    "0",
                    $"0_0_{textureIndex}{bonusStringRed}.png"
                );
                string pathGreen = Path.Combine(
                    "Projects",
                    projectName,
                    "0",
                    $"0_0_{textureIndex}{bonusStringGreen}.png"
                );
                string pathBlue = Path.Combine(
                    "Projects",
                    projectName,
                    "0",
                    $"0_0_{textureIndex}{bonusStringBlue}.png"
                );
                if (!File.Exists(pathRed)){
                    Debug.LogWarning(
                        $"Thumbnail not found: {pathRed}"
                    );  
                    Array.Fill(pixels, new Color(0.3f,0.3f,0.3f,1f));        
                }
                else if (!File.Exists(pathGreen)){
                    Debug.LogWarning(
                        $"Thumbnail not found: {pathGreen}"
                    );  
                    Array.Fill(pixels, new Color(0.3f,0.3f,0.3f,1f));        
                }
                else if (!File.Exists(pathBlue)){
                    Debug.LogWarning(
                        $"Thumbnail not found: {pathBlue}"
                    );  
                    Array.Fill(pixels, new Color(0.3f,0.3f,0.3f,1f));        
                }
                else
                {
                    var paths = new List<string> {pathRed,pathGreen,pathBlue};
                    var new_pixel_bank = new List<Color[]>();
                    Array.Fill(pixels, new Color(0f, 0f, 0f, 1f));
                    for (int channel = 0; channel < paths.Count; channel++)
                    {
                        trueTexture = new Texture2D(256, 256, TextureFormat.RGBA32, false);
                        Color[] new_pixels = new Color[65536];

                        ImageConversion.LoadImage(trueTexture, File.ReadAllBytes(paths[channel]), false);           
                        newPixels = trueTexture.GetPixels();  
                        new_pixel_bank.Add(newPixels); 
                    }  

                    for (var j=0; j<pixels.Length; j++)
                    {
                        float newA = Mathf.Min(new_pixel_bank[0][j].a,Mathf.Min(new_pixel_bank[1][j].a,new_pixel_bank[2][j].a));
                        if ( newA > 0f)
                        {
                            if (textureDisplayModes[textureIndex] == 1)
                            {
                                Color newSource = GetPseudocolor(ApplyGainOffset(GetPixelColorValue(new_pixel_bank[0][j],textureBands[textureIndex].x),textureOffsets[textureIndex],textureGains[textureIndex],valueRangeRed),texturePseudocolorSteps[textureIndex],texturePseudoColorStepPositions[textureIndex],texturePseudocolorContinuous[textureIndex]);                                
                                pixels[j] = newSource;
                            }
                            else
                            {
                                var red = GetPixelColorValue(new_pixel_bank[0][j],textureBands[textureIndex].x);
                                var green = GetPixelColorValue(new_pixel_bank[1][j],textureBands[textureIndex].y);
                                var blue = GetPixelColorValue(new_pixel_bank[2][j],textureBands[textureIndex].z);
                                Color preprocessedColor = new Color(red, green, blue, newA);
                                pixels[j] = ApplyGainOffsetMultiband(preprocessedColor, textureOffsets[textureIndex], textureGains[textureIndex], valueRangeRed, valueRangeGreen, valueRangeBlue);
                            }
                        }
                    }
                }           

            }


            texture.SetPixels(pixels);
            texture.Apply();
                
            return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));

        }

        private float GetPixelColorValue(Color color, int bandNumber)
        {
            if (bandNumber%3 == 0)
            {
                return color.r;
            }
            else if (bandNumber%3 == 1)
            {
                return color.g;
            }
            else
            {
                return color.b;
            }
        }

        private static Color ApplyGainOffsetMultiband(Color source, int Offset, int Gain, float2 valueRangeRed, float2 valueRangeGreen, float2 valueRangeBlue)
        {
            return new Color(ApplyGainOffset(source.r, Offset, Gain, valueRangeRed),ApplyGainOffset(source.g, Offset, Gain, valueRangeGreen),ApplyGainOffset(source.b, Offset, Gain, valueRangeBlue));
        }

        private static float ApplyGainOffset(float value, float Offset, float Gain, float2 valueRange)
        {
            return Mathf.Min(1f,Mathf.Max(0f,((value-valueRange.x)/(valueRange.y-valueRange.x)-0.5f)*Mathf.Exp(0.05f*Gain)+0.5f+Offset/255f));
        }
        private static Color GetPseudocolor(
            float value,
            List<Color> pseudocolorSteps,
            List<float> pseudocolorStepPositions,
            bool continuous)
        {
            int count = pseudocolorStepPositions.Count;

            if (value < pseudocolorStepPositions[0])
                return pseudocolorSteps[0];

            if (value >= pseudocolorStepPositions[count - 1])
                return pseudocolorSteps[count - 1];

            // Find the first position greater than value.
            int upperIndex = 1;
            while (value >= pseudocolorStepPositions[upperIndex])
                upperIndex++;

            int lowerIndex = upperIndex - 1;

            if (!continuous)
                return pseudocolorSteps[lowerIndex];

            float lowerPosition = pseudocolorStepPositions[lowerIndex];
            float upperPosition = pseudocolorStepPositions[upperIndex];
            float t = (value - lowerPosition) / (upperPosition - lowerPosition);

            return Color.Lerp(pseudocolorSteps[lowerIndex], pseudocolorSteps[upperIndex], t);
        }

    private int GetEffectiveThumbnailSize()
    {
        if (panelWidth >= 600f)
            return thumbnailSize;

        float scale = Mathf.InverseLerp(400f, 600f, panelWidth);
        return Mathf.RoundToInt(Mathf.Lerp(100f, thumbnailSize, scale));
    }

    private void UpdateThumbnailSizes()
    {
        if (contentRect == null)
            return;

        int size = GetEffectiveThumbnailSize();

        for (int i = 0; i < contentRect.childCount; i++)
        {
            Transform thumbnail = contentRect.GetChild(i).Find("Thumbnail");
            if (thumbnail == null)
                continue;

            LayoutElement layout = thumbnail.GetComponent<LayoutElement>();
            if (layout == null)
                continue;

            layout.preferredWidth = size;
            layout.preferredHeight = size;
            layout.minWidth = size;
            layout.minHeight = size;

            Transform block = contentRect.GetChild(i);

            float blockHeight = size + 10f;
            LayoutElement blockLayout = block.GetComponent<LayoutElement>();
            if (blockLayout != null)
            {
                blockLayout.minHeight = blockHeight;
                blockLayout.preferredHeight = blockHeight;
            }

            Transform controlsRow = block.Find("LeftColumn/ControlsRow");
            LayoutElement controlsLayout = controlsRow != null
                ? controlsRow.GetComponent<LayoutElement>()
                : null;

            if (controlsLayout != null)
            {
                float controlsHeight = size - 35f - GetEffectiveSliderHeight();
                controlsLayout.minHeight = controlsHeight;
                controlsLayout.preferredHeight = controlsHeight;
            }

        }

        LayoutRebuilder.MarkLayoutForRebuild(panelRect);
        LayoutRebuilder.MarkLayoutForRebuild(contentRect);
    }

    private void UpdateSliderHeights()
    {
        if (contentRect == null)
            return;

        float height = GetEffectiveSliderHeight();

        for (int i = 0; i < contentRect.childCount; i++)
        {
            Transform slider = contentRect.GetChild(i)
                .Find("LeftColumn/OpacityRow/Slider");

            if (slider == null)
                continue;

            LayoutElement layout = slider.GetComponent<LayoutElement>();
            if (layout == null)
                continue;

            layout.minHeight = height;
            layout.preferredHeight = height;

            Transform input = contentRect.GetChild(i)
                .Find("LeftColumn/OpacityRow/OpacityInput");

            if (input == null)
                continue;

            LayoutElement layout2 = input.GetComponent<LayoutElement>();
            if (layout2 == null)
                continue;

            layout2.minHeight = height;
            layout2.preferredHeight = height;            
        }

        LayoutRebuilder.MarkLayoutForRebuild(contentRect);
    }    

    // ---------------------------------------------------------
    // BUTTON CREATION
    // ---------------------------------------------------------

    private Button CreateIconButton(
        Transform parent,
        Texture2D iconTexture,
        string tooltipText)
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

        AddTooltip(buttonObject, tooltipText);

        return button;
    }

    private Button CreateIconButton(
        Transform parent,
        string symbol,
        string tooltipText)
    {
        GameObject buttonObject = CreateUIObject(
            symbol,
            parent
        );

        Image buttonBackground = buttonObject.AddComponent<Image>();
        buttonBackground.color = new Color(0.3f, 0.3f, 0.3f, 1f);

        Outline border = buttonObject.AddComponent<Outline>();
        border.effectColor = new Color(1f, 1f, 1f, 0.18f);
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

        AddTooltip(buttonObject, tooltipText);

        return button;
    }


    private void UpdateEyeButton(
        Button button,
        bool visible)
    {
        RawImage icon = button.GetComponentInChildren<RawImage>();

        if (icon == null)
            return;

        icon.texture = iconTextures[visible ? 0 : 1];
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

        return input;
    }

    private void CreateLayerNameEditor(Text label, int textureIndex)
    {
        label.raycastTarget = true;

        GameObject editObject = CreateUIObject(
            "LayerNameInput",
            label.transform
        );

        RectTransform editRect = editObject.GetComponent<RectTransform>();
        editRect.anchorMin = Vector2.zero;
        editRect.anchorMax = Vector2.one;
        editRect.offsetMin = Vector2.zero;
        editRect.offsetMax = Vector2.zero;

        Image background = editObject.AddComponent<Image>();
        background.color = new Color(0.1f, 0.1f, 0.1f, 1f);

        InputField input = editObject.AddComponent<InputField>();
        input.targetGraphic = background;
        input.contentType = InputField.ContentType.Standard;
        input.lineType = InputField.LineType.SingleLine;

        input.customCaretColor = true;
        input.caretColor = Color.white;
        input.caretWidth = 2;
        input.caretBlinkRate = 0.55f;
        input.selectionColor = new Color(0.2f, 0.55f, 0.9f, 0.5f);

        Text inputText = CreateText(
            "Text",
            editObject.transform,
            "",
            22,
            FontStyle.Normal,
            TextAnchor.MiddleLeft
        );

        RectTransform inputTextRect = inputText.GetComponent<RectTransform>();
        inputTextRect.anchorMin = Vector2.zero;
        inputTextRect.anchorMax = Vector2.one;
        inputTextRect.offsetMin = new Vector2(4f, 0f);
        inputTextRect.offsetMax = new Vector2(-4f, 0f);

        input.textComponent = inputText;
        editObject.SetActive(false);

        label.gameObject
            .AddComponent<LayerNameDoubleClickHandler>()
            .Initialize(this, textureIndex, label, editObject, input);

        input.onEndEdit.AddListener(value =>
        {
            if (!string.IsNullOrWhiteSpace(value))
                textureNames[textureIndex] = value.Trim();

            label.text = textureNames[textureIndex];
            if (layerConfigurer != null)
            {
                if (layerConfigurer.textureIndex == textureIndex)
                    layerConfigurer.UpdateHeaderName("Configure Layer " + textureNames[textureIndex]);                
            }
            label.enabled = true;
            editObject.SetActive(false);
            textureInfoChanged = true;
        });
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
        if (textureOpacities[textureOrder[numberOfTextures-1-toIndex]] >= 1f)
        {
            DetermineObscuration(textureID,toIndex);
        }
        else if (!obscurationVisibilityToggles[textureID])
        {
            obscurationVisibilityToggles[textureID] = true;
            for (int i=numberOfTextures-1; i>toIndex; i--)
            {
                textureID = textureOrder[i];
                bool oldToggle = visibilityToggles[textureID];
                obscurationVisibilityToggles[textureID] = (obscurationVisibilityToggles[textureID] || (textureOpacities[textureOrder[i]]>=1f && !coverageMatrix[numberOfTextures*textureOrder[i]+textureID])) && pseudocolorVisibilityToggles[textureID];   
                visibilityToggles[textureID] = trueVisibilityToggles[textureID] && textureOpacities[textureID]>0f && obscurationVisibilityToggles[textureID];     
                textureToggleChanged = oldToggle != visibilityToggles[textureID];       
            }
        }
        RefreshLayerBlocks();
    }

    private void ZoomToLayer(int textureIndex)
    {

        float horizontalScaleFactor = overallScaleFactor*(textureScopes[textureIndex].z-textureScopes[textureIndex].x)/128f;
        float verticalScaleFactor = overallScaleFactor*(textureScopes[textureIndex].w-textureScopes[textureIndex].y)/128f;
        float averageScaleFactor = (horizontalScaleFactor+verticalScaleFactor)/2f;

        mainCamera.transform.position = new Vector3(overallScaleFactor*textureScopes[textureIndex].x+5f*horizontalScaleFactor,VE*textureCenters[textureIndex].y+20f*averageScaleFactor,overallScaleFactor*textureScopes[textureIndex].y-18f*verticalScaleFactor);
        mainCamera.transform.rotation = Quaternion.Euler(30f, 13f, 0f);
    }
		public GameObject ChangeTextureProperties(int textureIndex)
		{
			// Create the Canvas GameObject
			GameObject canvasObject = new GameObject("LayerConfigureUI_Canvas");

			// Add Canvas
			Canvas canvas = canvasObject.AddComponent<Canvas>();

			// Configure Canvas
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 11;

			// Add CanvasScaler
			CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();

			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1920, 1080);
			scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			scaler.matchWidthOrHeight = 0.5f;

			// Add GraphicRaycaster
			canvasObject.AddComponent<GraphicRaycaster>();

			// Add LayerControllerUI
			layerConfigurer =
				canvasObject.AddComponent<LayerConfigurerUI>();

			// Initialize it with your project data
			layerConfigurer.Initialize(
				textureIndex,
                textureNames,
                textureBands, 
                textureNumberOfBands,
                textureDisplayModes,
                textureOffsets,
                textureGains,
                textureBandRangeValues,
                texturePseudocolorSteps,
                texturePseudoColorStepPositions,
                texturePseudocolorContinuous,
                texturePseudocolorIndexes,
                availablePseudocolorNames,
                availablePseudocolorSteps,
                availablePseudoColorStepPositions,
                pseudocolorVisibilityToggles,
                resizeCursor,
                this
			);

			return canvasObject;
		}

    private sealed class LayerNameDoubleClickHandler :
        MonoBehaviour, IPointerClickHandler
    {
        private LayerControllerUI owner;
        private int textureIndex;
        private Text label;
        private GameObject editObject;
        private InputField input;

        public void Initialize(
            LayerControllerUI owner,
            int textureIndex,
            Text label,
            GameObject editObject,
            InputField input)
        {
            this.owner = owner;
            this.textureIndex = textureIndex;
            this.label = label;
            this.editObject = editObject;
            this.input = input;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.clickCount < 2 || editObject.activeSelf)
                return;

            label.enabled = false;
            editObject.SetActive(true);
            input.SetTextWithoutNotify(owner.textureNames[textureIndex]);
            input.Select();
            input.ActivateInputField();
        }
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
            18,
            FontStyle.Normal,
            TextAnchor.MiddleCenter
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
            enter.callback.RemoveAllListeners();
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
            transform.SetAsLastSibling();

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

            tooltipRect.localPosition = new Vector3(
                localPosition.x + 12f,
                localPosition.y - 20f,
                tooltipRect.localPosition.z
            );
        }
    }    

private sealed class LayerBlockDragHandler : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{

    Texture2D dragCursor;
    Texture2D grabCursor;
    private LayerControllerUI owner;
    private int startIndex;

    private RectTransform originalParent;
    private RectTransform dragPlaceholder;
    private int originalSiblingIndex;
    private Vector3 pointerOffset;
    private CanvasGroup dragCanvasGroup;
    private bool addedCanvasGroup;
    private bool originalBlocksRaycasts;

    private PointerEventData cursorPointerData;
    private readonly List<RaycastResult> cursorRaycastResults =
        new List<RaycastResult>();
    private int cursorState;

    public void Initialize(LayerControllerUI owner, int displayIndex, Texture2D dragCursor, Texture2D grabCursor)
    {
        this.owner = owner;
        startIndex = displayIndex;
        this.dragCursor = dragCursor;
        this.grabCursor = grabCursor;
    }
    private void Update()
    {
        if (owner.blockDraggingInProgress)
        {
            SetDragCursor(2);
            return;
        }

        EventSystem eventSystem = EventSystem.current;
        RectTransform block = transform as RectTransform;

        if (eventSystem == null ||
            !RectTransformUtility.RectangleContainsScreenPoint(
                block,
                Input.mousePosition,
                GetEventCamera()))
        {
            SetDragCursor(0);
            return;
        }

        if (cursorPointerData == null)
            cursorPointerData = new PointerEventData(eventSystem);

        cursorPointerData.position = Input.mousePosition;
        cursorRaycastResults.Clear();
        eventSystem.RaycastAll(cursorPointerData, cursorRaycastResults);

        GameObject hitObject = cursorRaycastResults.Count > 0
            ? cursorRaycastResults[0].gameObject
            : null;

        bool hitThisBlock = hitObject != null &&
            (hitObject.transform == transform ||
            hitObject.transform.IsChildOf(transform));

        SetDragCursor(hitThisBlock && !IsControl(hitObject) ? 1 : 0);
    }

    private Camera GetEventCamera()
    {
        Canvas canvas = GetComponentInParent<Canvas>();

        return canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;
    }

    private void SetDragCursor(int state)
    {
        if (cursorState == state)
            return;

        if (state == 1)
        {
            Cursor.SetCursor(grabCursor, new Vector2(8f, 8f), CursorMode.Auto);
        }
        else if (state == 2)
        {
            Cursor.SetCursor(dragCursor, new Vector2(8f, 8f), CursorMode.Auto);
        }
        else
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }

        cursorState = state;
    }

    private bool IsControl(GameObject hoveredObject)
    {
        if (hoveredObject == null)
            return false;

        for (Transform current = hoveredObject.transform;
            current != null && current != transform;
            current = current.parent)
        {
                if (current.GetComponent<Button>() != null ||
                current.GetComponent<Slider>() != null ||
                current.GetComponent<InputField>() != null ||
                current.GetComponent<Text>() != null)
                return true;
        }

        return false;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (StartedOnControl(eventData.pointerPress))
            return;

        RectTransform block = transform as RectTransform;

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
            block,
            eventData.position,
            eventData.pressEventCamera,
            out Vector3 pointerWorldPosition))
        {
            pointerOffset = block.position - pointerWorldPosition;
        }

        originalParent = block.parent as RectTransform;
        originalSiblingIndex = block.GetSiblingIndex();

        CreatePlaceholder(block);
        block.GetComponent<LayoutElement>().ignoreLayout = true;
        block.SetParent(owner.transform, true);
        block.SetAsLastSibling();

        dragCanvasGroup = block.GetComponent<CanvasGroup>();
        if (dragCanvasGroup == null)
        {
            dragCanvasGroup = block.gameObject.AddComponent<CanvasGroup>();
            addedCanvasGroup = true;
        }
        else
        {
            originalBlocksRaycasts = dragCanvasGroup.blocksRaycasts;
        }

        dragCanvasGroup.blocksRaycasts = false;
        owner.blockDraggingInProgress = true;
        UpdateDraggedPosition(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (owner.blockDraggingInProgress)
        {
            owner.AutoScrollWhileDragging(eventData);
            UpdateDraggedPosition(eventData);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!owner.blockDraggingInProgress)
            return;

        int targetIndex = FindNearestLayerIndex(eventData);
        RestoreBlockToLayout();

        if (targetIndex >= 0 && targetIndex != startIndex)
            owner.MoveLayer(startIndex, targetIndex);
    }

    private void CreatePlaceholder(RectTransform block)
    {
        dragPlaceholder = owner.CreateUIObject(
            "LayerBlockPlaceholder",
            originalParent
        ).GetComponent<RectTransform>();

        LayoutElement sourceLayout = block.GetComponent<LayoutElement>();
        LayoutElement placeholderLayout =
            dragPlaceholder.gameObject.AddComponent<LayoutElement>();

        placeholderLayout.minHeight = sourceLayout.minHeight;
        placeholderLayout.preferredHeight = sourceLayout.preferredHeight;
        placeholderLayout.flexibleHeight = sourceLayout.flexibleHeight;

        dragPlaceholder.SetSiblingIndex(originalSiblingIndex);
    }

    private void UpdateDraggedPosition(PointerEventData eventData)
    {
        RectTransform block = transform as RectTransform;
        RectTransform canvasRect = owner.transform as RectTransform;

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvasRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector3 pointerWorldPosition))
        {
            block.position = pointerWorldPosition + pointerOffset;
        }
    }

    private void RestoreBlockToLayout()
    {
        owner.blockDraggingInProgress = false;

        RectTransform block = transform as RectTransform;
        block.SetParent(originalParent, true);
        block.GetComponent<LayoutElement>().ignoreLayout = false;
        block.SetSiblingIndex(originalSiblingIndex);

        if (dragPlaceholder != null)
            Destroy(dragPlaceholder.gameObject);

        if (addedCanvasGroup)
            Destroy(dragCanvasGroup);
        else if (dragCanvasGroup != null)
            dragCanvasGroup.blocksRaycasts = originalBlocksRaycasts;

        pointerOffset = Vector3.zero;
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
                current.GetComponent<InputField>() != null)
                return true;
        }

        return false;
    }

    private int FindNearestLayerIndex(PointerEventData eventData)
    {
        int nearestIndex = -1;
        float nearestDistance = float.MaxValue;
        Camera camera = eventData.pressEventCamera;

        for (int i = 0; i < owner.contentRect.childCount; i++)
        {
            RectTransform layer =
                owner.contentRect.GetChild(i) as RectTransform;

            Vector3 center = layer.TransformPoint(layer.rect.center);
            Vector2 screenCenter =
                RectTransformUtility.WorldToScreenPoint(camera, center);

            float distance = Mathf.Abs(eventData.position.y - screenCenter.y);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestIndex = i;
            }
        }

        return nearestIndex;
    }
}
    private sealed class ResizeHandle : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler,
        IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        Texture2D resizeCursor;
        private LayerControllerUI owner;
        private RectTransform targetPanel;
        private bool dragging;

        public void Initialise(LayerControllerUI owner, RectTransform targetPanel, Texture2D resizeCursor)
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
                owner.panelWidth = Mathf.Max(400, Mathf.RoundToInt(localPosition.x));
                targetPanel.sizeDelta = new Vector2(owner.panelWidth, 0f);
                owner.oldPanelWidth = owner.panelWidth;
                owner.UpdateThumbnailSizes();
                owner.UpdateSliderHeights();
            }
        }
    }    

}
}

