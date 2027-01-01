using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using Unity.Mathematics;

using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

using TMPro;

using SFB;
using Newtonsoft.Json.Linq;

namespace ProceduralMeshes {

    public class PseudocolorUI : MonoBehaviour
    {
        public int textureIndex;
        public int texturePseudocolorIndex;
        public List<List<int2>> textureBandRangeValues;
        List<bool> texturePseudocolorContinuous;
        public List<string> pseudocolorNames;
        public List<List<Color>> availablePseudocolorSteps;
        public List<List<float>> availablePseudoColorStepPositions;
        public List<bool> pseudocolorVisibilityToggles;
        private RectTransform panelRect;
        private RectTransform colorSetterRect; 
        public Color panelColour = new Color(0.75f, 0.75f, 0.75f, 1f);
        public Color headerColour = new Color(0.65f, 0.65f, 0.65f, 1f);
        public Color textColour = Color.black;
        public int titleHeight = 60;
        int activeGradientStop = 0;
        int numberOfGradientStops;
        private Image pseudocolorPreviewImage;
        private Texture2D pseudocolorPreviewTexture;
        private Image[] colorSliderImages = new Image[7];
        private Slider[] colorSliders = new Slider[7];
        private InputField[] colorInputs = new InputField[7];
        private readonly List<GradientStopMarker> gradientStopMarkers =
            new List<GradientStopMarker>();
        private InputField htmlColorInput;
        private InputField relativePositionInput;
        private Sprite UpTriangle;
        private Button deleteStopButton;
        private GameObject pseudocolorVisualizePanel;
        private Text pseudocolorNameLabel;
        LayerConfigurerUI layerConfigurer;
        LayerControllerUI owner;
        public Texture2D resizeCursor; 
        private const float ResizeHandleWidth = 10f;  
        private const float InitialPanelWidth = 1500f;
        private float minimumPanelWidth;      

        public void Initialize(int textureIndex, List<List<int2>> textureBandRangeValues, List<bool> texturePseudocolorContinuous, int texturePseudocolorIndex, List<string> pseudocolorNames, List<List<Color>> availablePseudocolorSteps, List<List<float>> availablePseudoColorStepPositions, List<bool> pseudocolorVisibilityToggles, Texture2D resizeCursor, LayerConfigurerUI layerConfigurer, LayerControllerUI owner)
        {
            this.textureIndex = textureIndex;
            this.textureBandRangeValues = textureBandRangeValues;
            this.texturePseudocolorContinuous = texturePseudocolorContinuous;
            UpTriangle = GetUpTriangleSprite();
            this.texturePseudocolorIndex = texturePseudocolorIndex;
            this.pseudocolorNames = pseudocolorNames;
            this.availablePseudocolorSteps = availablePseudocolorSteps;
            this.availablePseudoColorStepPositions = availablePseudoColorStepPositions;
            this.pseudocolorVisibilityToggles = pseudocolorVisibilityToggles;
            this.resizeCursor = resizeCursor;
            this.layerConfigurer = layerConfigurer;
            this.owner = owner;
            numberOfGradientStops = availablePseudocolorSteps[texturePseudocolorIndex].Count;
            GenerateUI();
        }

        public void GenerateUI()
        {
            // Remove any previously generated UI.
            Transform oldPanel = transform.Find("PseudocolorPanel");

            if (oldPanel != null)
                Destroy(oldPanel.gameObject);

            // Create the main panel.
            GameObject panel = CreateUIObject(
                "PseudocolorPanel",
                transform
            );

            panelRect = panel.GetComponent<RectTransform>();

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
            contentLayout.flexibleWidth = 1f;

            panel.AddComponent<PanelHeaderDragHandler>()
                .Initialize(parent as RectTransform);            

            VerticalLayoutGroup externalLayout =
                panel.AddComponent<VerticalLayoutGroup>();

            externalLayout.childAlignment = TextAnchor.UpperLeft;
            externalLayout.childControlWidth = true;
            externalLayout.childForceExpandWidth = true;
            externalLayout.childForceExpandHeight = false;

            LayoutElement headerLayout = CreateHeader(panel.transform);

            ContentSizeFitter panelSizeFitter =
                panel.AddComponent<ContentSizeFitter>();

            panelSizeFitter.horizontalFit =
                ContentSizeFitter.FitMode.Unconstrained;
            panelSizeFitter.verticalFit =
                ContentSizeFitter.FitMode.PreferredSize;

            GameObject mainPanel = CreatePanelWithoutHeader(panel.transform);

            LayoutElement mainPanelLayout =
                mainPanel.AddComponent<LayoutElement>();

            mainPanelLayout.flexibleWidth = 1f;

            RectTransform mainPanelRect = mainPanel.GetComponent<RectTransform>();

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(mainPanelRect);

            float requiredContentWidth = LayoutUtility.GetPreferredWidth(mainPanelRect);

            mainPanelLayout.minWidth = requiredContentWidth;
            mainPanelLayout.preferredWidth = InitialPanelWidth;

            headerLayout.minWidth = requiredContentWidth;
            headerLayout.preferredWidth = InitialPanelWidth;

            contentLayout.minWidth = requiredContentWidth;
            contentLayout.preferredWidth = InitialPanelWidth;

            minimumPanelWidth = requiredContentWidth + ResizeHandleWidth;
            panelRect.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal,
                InitialPanelWidth+ResizeHandleWidth
            );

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

            Text title = CreateText(
                "Title",
                header.transform,
                "Create/modify pseudocolor ramp",
                25,
                FontStyle.Bold,
                TextAnchor.MiddleLeft
            );

            RectTransform titleRect = title.GetComponent<RectTransform>();

            titleRect.anchorMin = new Vector2(0f, 0f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.offsetMin = new Vector2(12f, 0f);
            titleRect.offsetMax = new Vector2(-48f, 0f);

            //headerLayout.preferredWidth = title.preferredWidth + 64f;

            Button closeButton = CreateRoundedTextButton(
                "ClosePanelButton",
                header.transform,
                "x"
            );

            float closeButtonWidth =
                closeButton.GetComponent<LayoutElement>().preferredWidth;

            titleRect.offsetMax = new Vector2(-(closeButtonWidth + 24f), 0f);

            headerLayout.minWidth =
                title.preferredWidth + closeButtonWidth + 36f;
            headerLayout.preferredWidth = headerLayout.minWidth;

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

        public GameObject CreatePanelWithoutHeader(Transform parent)
        {

            // Create the main panel.
            GameObject panel = CreateUIObject(
                "PseudocolorConfigurePanel",
                parent
            );

            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = panelColour;


            RectTransform contentRect = panel.GetComponent<RectTransform>();

            contentRect.pivot = new Vector2(0.5f, 0.5f);
            contentRect.anchorMin = new Vector2(0.5f, 0.5f);
            contentRect.anchorMax = new Vector2(0.5f, 0.5f);
            contentRect.anchoredPosition = Vector2.zero;

            VerticalLayoutGroup externalLayout =
                panel.AddComponent<VerticalLayoutGroup>();

            externalLayout.spacing = 8f;
            externalLayout.padding = new RectOffset(12, 12, 12, 12);
            externalLayout.childControlWidth = true;
            externalLayout.childForceExpandHeight = false;
            externalLayout.childForceExpandWidth = true;

            CreateNameSourceManager(panel.transform);
            CreatePseudocolorPanel(panel.transform);
            CreateHSVRGBA(panel.transform);
            return panel;
        }

        private void CreateNameSourceManager(Transform parent)
        {
            GameObject row = CreateUIObject(
                "NameSourceManagerRow",
                parent
            );

            LayoutElement rowLayout = 
                row.AddComponent<LayoutElement>();

            rowLayout.preferredHeight = 14f;

            HorizontalLayoutGroup rowGroup =
                row.AddComponent<HorizontalLayoutGroup>();

            rowGroup.spacing = 9f;
            rowGroup.childAlignment = TextAnchor.MiddleLeft;

            rowGroup.childControlWidth = true;
            rowGroup.childControlHeight = true;

            rowGroup.childForceExpandWidth = false;
            rowGroup.childForceExpandHeight = false;     

            Text text = CreateText(
                "PseudocolorName",
                row.transform,
                pseudocolorNames[texturePseudocolorIndex],
                25,
                FontStyle.Bold,
                TextAnchor.MiddleLeft
            );

            text.horizontalOverflow = HorizontalWrapMode.Overflow;  

            LayoutElement textLayout = text.GetComponent<LayoutElement>();
            if (textLayout == null)
                textLayout = text.gameObject.AddComponent<LayoutElement>();

            textLayout.minHeight = 40f;
            textLayout.preferredHeight = 40f;
            textLayout.minWidth = text.preferredWidth;
            textLayout.preferredWidth = text.preferredWidth;
            textLayout.flexibleWidth = 1f;             

            pseudocolorNameLabel = text;

            CreatePseudocolorNameEditor(text);

            Button loadFromFileButton = CreateIconButton(
                row.transform,
                "Load from file"
            );

            Button saveToFileButton = CreateIconButton(
                row.transform,
                "Save to file"
            );

            loadFromFileButton.onClick.AddListener(LoadPseudocolorFromFile);
            saveToFileButton.onClick.AddListener(SavePseudocolorToFile);

            }

            private string GetPseudocolorFolder()
            {
                string folder = "SavedPseudocolors";
                return folder;
            }

            private void SavePseudocolorToFile()
            {
                string defaultName = pseudocolorNames[texturePseudocolorIndex]
                    .Replace(' ', '_');

                if (string.IsNullOrWhiteSpace(defaultName))
                    defaultName = "Pseudocolor";

                string path = StandaloneFileBrowser.SaveFilePanel(
                    "Save pseudocolor",
                    GetPseudocolorFolder(),
                    defaultName,
                    "json"
                );

                if (string.IsNullOrEmpty(path))
                    return;

                // Enforce .json even if the user enters another extension.
                path = Path.ChangeExtension(path, ".json");

                List<Color> colors = availablePseudocolorSteps[texturePseudocolorIndex];
                List<float> positions = availablePseudoColorStepPositions[texturePseudocolorIndex];

                var colorsJson = new JArray();
                foreach (Color color in colors)
                {
                    colorsJson.Add(new JObject
                    {
                        ["r"] = color.r,
                        ["g"] = color.g,
                        ["b"] = color.b,
                        ["a"] = color.a
                    });
                }

                var positionsJson = new JArray();
                foreach (float position in positions)
                    positionsJson.Add(position);

                var fileJson = new JObject
                {
                    //["version"] = 1,
                    ["colors"] = colorsJson,
                    ["positions"] = positionsJson,
                    ["continuous"] = texturePseudocolorContinuous[textureIndex],
                    ["name"] = pseudocolorNames[texturePseudocolorIndex]
                };

                try
                {
                    File.WriteAllText(path, fileJson.ToString());
                }
                catch (Exception exception)
                {
                    Debug.LogError($"Could not save pseudocolor to '{path}': {exception}");
                }
            }

            private void LoadPseudocolorFromFile()
            {
                bool oldContinuous = texturePseudocolorContinuous[textureIndex];
                string[] paths = StandaloneFileBrowser.OpenFilePanel(
                    "Load pseudocolor",
                    GetPseudocolorFolder(),
                    "json",
                    false
                );

                if (paths == null || paths.Length == 0 || string.IsNullOrEmpty(paths[0]))
                    return;

                string path = paths[0];

                if (!string.Equals(
                        Path.GetExtension(path),
                        ".json",
                        StringComparison.OrdinalIgnoreCase))
                {
                    Debug.LogWarning("Pseudocolor files must have a .json extension.");
                    return;
                }

                try
                {
                    JObject fileJson = JObject.Parse(File.ReadAllText(path));

                    if (!TryReadPseudocolorFile(
                            fileJson,
                            out List<Color> loadedColors,
                            out List<float> loadedPositions,
                            out bool loadedContinuous,
                            out string loadedName))
                    {
                        Debug.LogWarning(
                            $"'{path}' is not a valid pseudocolor file."
                        );
                        return;
                    }

                    // Validate the entire file before changing the current ramp.
                    availablePseudocolorSteps[texturePseudocolorIndex].Clear();
                    availablePseudocolorSteps[texturePseudocolorIndex].AddRange(loadedColors);

                    availablePseudoColorStepPositions[texturePseudocolorIndex].Clear();
                    availablePseudoColorStepPositions[texturePseudocolorIndex].AddRange(loadedPositions);

                    texturePseudocolorContinuous[textureIndex] = loadedContinuous;
                    pseudocolorNames[texturePseudocolorIndex] = loadedName;
                    numberOfGradientStops = loadedColors.Count;
                    activeGradientStop = 0;

                    foreach (GradientStopMarker marker in gradientStopMarkers)
                        Destroy(marker.gameObject);

                    gradientStopMarkers.Clear();

                    RectTransform previewRect =
                        pseudocolorVisualizePanel.GetComponent<RectTransform>();

                    for (int i = 0; i < numberOfGradientStops; i++)
                        CreateGradientStopMarker(previewRect, i);

                    deleteStopButton.interactable = numberOfGradientStops > 1;
                    pseudocolorNameLabel.text = loadedName;

                    RefreshPseudocolorPreview();
                    SelectGradientStop(0);
                    layerConfigurer.UpdateColorRampSprite(texturePseudocolorIndex);
                    if (texturePseudocolorContinuous[textureIndex] != oldContinuous)
                    {
                        layerConfigurer.OnPseudocolorContinuousChanged(texturePseudocolorContinuous[textureIndex]);   
                    }
                    owner.pseudocolorVisibilityToggles[textureIndex]=owner.DetermineTransparencyFlag(textureIndex);
                    owner.DetermineObscurationWithoutPriorKnowledge();
                    owner.textureInfoChanged = true;
                }
                catch (Exception exception)
                {
                    Debug.LogError($"Could not load pseudocolor from '{path}': {exception}");
                }
            }

            private bool TryReadPseudocolorFile(
                JObject fileJson,
                out List<Color> colors,
                out List<float> positions,
                out bool continuous,
                out string name)
            {
                colors = null;
                positions = null;
                continuous = false;
                name = null;

                if (
                    fileJson["colors"] is not JArray colorArray ||
                    fileJson["positions"] is not JArray positionArray ||
                    fileJson["continuous"]?.Type != JTokenType.Boolean ||
                    fileJson["name"]?.Type != JTokenType.String ||
                    colorArray.Count == 0 ||
                    colorArray.Count != positionArray.Count)
                {
                    return false;
                }

                var loadedColors = new List<Color>(colorArray.Count);
                var loadedPositions = new List<float>(positionArray.Count);

                for (int i = 0; i < colorArray.Count; i++)
                {
                    if (colorArray[i] is not JObject colorJson ||
                        !TryReadFiniteFloat(colorJson["r"], out float r) ||
                        !TryReadFiniteFloat(colorJson["g"], out float g) ||
                        !TryReadFiniteFloat(colorJson["b"], out float b) ||
                        !TryReadFiniteFloat(colorJson["a"], out float a) ||
                        !TryReadFiniteFloat(positionArray[i], out float position))
                    {
                        return false;
                    }

                    if (r < 0f || r > 1f ||
                        g < 0f || g > 1f ||
                        b < 0f || b > 1f ||
                        a < 0f || a > 1f ||
                        position < 0f || position > 1f ||
                        (i > 0 && position <= loadedPositions[i - 1]))
                    {
                        return false;
                    }

                    loadedColors.Add(new Color(r, g, b, a));
                    loadedPositions.Add(position);
                }

                colors = loadedColors;
                positions = loadedPositions;
                continuous = fileJson["continuous"].Value<bool>();
                name = fileJson["name"].Value<string>();
                return true;
            }

        private static bool TryReadFiniteFloat(JToken token, out float value)
        {
            value = 0f;

            if (token == null ||
                (token.Type != JTokenType.Float &&
                token.Type != JTokenType.Integer))
            {
                return false;
            }

            value = token.Value<float>();
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

            private void CreatePseudocolorNameEditor(Text label)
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
                background.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);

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
                    .AddComponent<NameDoubleClickHandler>()
                    .Initialize(this,texturePseudocolorIndex,label,editObject,input);

                input.onEndEdit.AddListener(value =>
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        pseudocolorNames[texturePseudocolorIndex] = value.Trim();

                    label.text = pseudocolorNames[texturePseudocolorIndex];
                    layerConfigurer.UpdateColorRampName(texturePseudocolorIndex);
                    label.enabled = true;
                    editObject.SetActive(false);
                });
            }


        private void CreatePseudocolorPanel(Transform parent)
        {

            GameObject panel = CreateUIObject(
                "PseudocolorVisualizePanel",
                parent
            );

            List<Gradient> gradient = CreateGradient(availablePseudocolorSteps[texturePseudocolorIndex]); 
            Sprite sprite = CreateRampPreview(gradient, availablePseudoColorStepPositions[texturePseudocolorIndex], texturePseudocolorContinuous[textureIndex]);

            Image panelImage = panel.AddComponent<Image>();
            panelImage.sprite = sprite;
            panelImage.raycastTarget = true;
            pseudocolorPreviewImage = panelImage;
            pseudocolorPreviewTexture = sprite.texture;

            for (int i = 0; i < availablePseudoColorStepPositions[texturePseudocolorIndex].Count; i++)
                CreateGradientStopMarker(panel.GetComponent<RectTransform>(), i);

            pseudocolorVisualizePanel = panel;

            LayoutElement layout = panel.AddComponent<LayoutElement>();

            RectTransform pseudocolorPanelRectTransform = panel.GetComponent<RectTransform>();
            panel.gameObject.AddComponent<PseudocolorGradientDoubleClickHandler>().Initialize(this, pseudocolorPanelRectTransform);

            layout.minHeight = 50f;
            layout.preferredHeight = 50f;
            layout.flexibleHeight = 0f;

            return;
        }

        private void CreateGradientStopMarker(RectTransform previewRect, int stopIndex)
        {
            GameObject markerObject = CreateUIObject($"StopMarker_{stopIndex}", previewRect);

            RectTransform markerRect = markerObject.GetComponent<RectTransform>();
            markerRect.anchorMin = new Vector2(0f, 0f);
            markerRect.anchorMax = new Vector2(0f, 1f);
            markerRect.pivot = new Vector2(0.5f, 0f);
            markerRect.sizeDelta = new Vector2(18f, 0f);

            Image hitArea = markerObject.AddComponent<Image>();
            hitArea.color = Color.clear;
            hitArea.raycastTarget = true;

            GameObject lineObject = CreateUIObject("Line", markerObject.transform);
            RectTransform lineRect = lineObject.GetComponent<RectTransform>();
            lineRect.anchorMin = new Vector2(0.5f, 0f);
            lineRect.anchorMax = new Vector2(0.5f, 1f);
            lineRect.offsetMin = new Vector2(-1f, 16f);
            lineRect.offsetMax = Vector2.zero;

            Image line = lineObject.AddComponent<Image>();
            line.color = Color.black;
            line.raycastTarget = false;

            GameObject squareObject = CreateUIObject("Square", markerObject.transform);
            RectTransform squareRect = squareObject.GetComponent<RectTransform>();
            squareRect.anchorMin = new Vector2(0.5f, 0f);
            squareRect.anchorMax = new Vector2(0.5f, 0f);
            squareRect.pivot = new Vector2(0.5f, 0f);
            squareRect.sizeDelta = new Vector2(12f, 8f);

            Image square = squareObject.AddComponent<Image>();
            square.color = Color.white;
            square.raycastTarget = false;

            GameObject triangleObject = CreateUIObject("Triangle", markerObject.transform);
            RectTransform triangleRect = triangleObject.GetComponent<RectTransform>();
            triangleRect.anchorMin = new Vector2(0.5f, 0f);
            triangleRect.anchorMax = new Vector2(0.5f, 0f);
            triangleRect.pivot = new Vector2(0.5f, 0f);
            triangleRect.anchoredPosition = new Vector2(0f, 8f);
            triangleRect.sizeDelta = new Vector2(12f, 8f);

            Image triangle = triangleObject.AddComponent<Image>();
            triangle.sprite = UpTriangle;
            triangle.raycastTarget = false;

            GradientStopMarker marker = markerObject.AddComponent<GradientStopMarker>();
            marker.Initialize(this, previewRect, stopIndex, line, square, triangle);
            marker.SetFraction(availablePseudoColorStepPositions[texturePseudocolorIndex][stopIndex]);
            marker.SetSelected(stopIndex == activeGradientStop);
            gradientStopMarkers.Insert(stopIndex,marker);
        }        

        private void SetMarkerFraction(RectTransform markerRect, float fraction)
        {
            fraction = Mathf.Clamp01(fraction);
            markerRect.anchorMin = new Vector2(fraction, 0f);
            markerRect.anchorMax = new Vector2(fraction, 1f);
            markerRect.anchoredPosition = Vector2.zero;
        }        

        private Sprite GetUpTriangleSprite()
        {
            const int width = 16;
            const int height = 8;

            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];

            for (int y = 0; y < height; y++)
            {
                int halfWidth = Mathf.RoundToInt(
                    (1f - y / (float)(height - 1)) * (width - 1) * 0.5f
                );

                for (int x = width / 2 - halfWidth; x <= width / 2 + halfWidth; x++)
                    pixels[y * width + x] = Color.white;
            }

            texture.SetPixels(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;

            return Sprite.Create(
                texture,
                new Rect(0f, 0f, width, height),
                new Vector2(0.5f, 0.5f)
            );
        }
    
        private void CreateStopPositionControl(Transform parent)
        {
            GameObject row = CreateUIObject(
                "StopPositionControlRow",
                parent
            );

            LayoutElement rowLayout =
                row.AddComponent<LayoutElement>();

            rowLayout.preferredHeight = 14f;

            HorizontalLayoutGroup rowGroup =
                row.AddComponent<HorizontalLayoutGroup>();

            rowGroup.spacing = 9f;
            rowGroup.childAlignment = TextAnchor.MiddleLeft;

            rowGroup.childControlWidth = true;
            rowGroup.childControlHeight = true;

            rowGroup.childForceExpandWidth = false;
            rowGroup.childForceExpandHeight = false;     

            Text text = CreateText(
                "RelativePosition",
                row.transform,
                "RelativePosition (%)",
                25,
                FontStyle.Bold,
                TextAnchor.MiddleCenter
            );

            text.horizontalOverflow = HorizontalWrapMode.Overflow;  

            LayoutElement textLayout = text.GetComponent<LayoutElement>();
            if (textLayout == null)
                textLayout = text.gameObject.AddComponent<LayoutElement>();

            textLayout.minWidth = text.preferredWidth;
            textLayout.preferredWidth = text.preferredWidth;
            textLayout.flexibleWidth = 0f;             

            relativePositionInput = CreateInputField(
                row.transform
            );

            LayoutElement inputLayout =
                relativePositionInput.gameObject.AddComponent<LayoutElement>();

            inputLayout.preferredWidth = 48f;
            inputLayout.minWidth = 48f;
            inputLayout.flexibleWidth = 0f;
            inputLayout.minHeight = 40f;
            inputLayout.preferredHeight = 40f;

            float initialValue = availablePseudoColorStepPositions[texturePseudocolorIndex][activeGradientStop]*100f;

            relativePositionInput.text = ((int)initialValue).ToString(CultureInfo.InvariantCulture);

            relativePositionInput.onEndEdit.AddListener(text =>
            {
                if (float.TryParse(
                    text, out float value))
                {
                    value = Mathf.Clamp(value, 0f, 100f);
                    UpdateStopPosition(value/100f);         
                }
                else
                {
                    // Revert input to previous relative position.
                    return;
                }
            });

            Button addStopButton = CreateIconButton(
                row.transform,
                "Add Stop"
            );

            addStopButton.onClick.AddListener(() =>
            {
                if (activeGradientStop == numberOfGradientStops-1)
                {
                    if (numberOfGradientStops == 1)
                    {
                        if (availablePseudoColorStepPositions[texturePseudocolorIndex][0] == 0f)
                        {
                            AddStop(1,0.5f);
                        }
                        else
                        {
                            AddStop(0,0.5f*availablePseudoColorStepPositions[texturePseudocolorIndex][0]);
                        }
                    }
                    else
                    {
                        AddStop(activeGradientStop,0.5f*(availablePseudoColorStepPositions[texturePseudocolorIndex][numberOfGradientStops-2]+availablePseudoColorStepPositions[texturePseudocolorIndex][numberOfGradientStops-1]));
                    }
                }
                else
                {
                        AddStop(activeGradientStop+1,0.5f*(availablePseudoColorStepPositions[texturePseudocolorIndex][activeGradientStop]+availablePseudoColorStepPositions[texturePseudocolorIndex][activeGradientStop+1]));                    
                }
            });        

            deleteStopButton = CreateIconButton(
                row.transform,
                "Delete Stop"
            );

            deleteStopButton.onClick.AddListener(() =>
            {
                DeleteCurrentStop();
            });               
        }

        private void DeleteCurrentStop()
        {
            availablePseudocolorSteps[texturePseudocolorIndex].RemoveAt(activeGradientStop);
            availablePseudoColorStepPositions[texturePseudocolorIndex].RemoveAt(activeGradientStop);
            GradientStopMarker marker = gradientStopMarkers[activeGradientStop];
            gradientStopMarkers.RemoveAt(activeGradientStop);
            Destroy(marker.gameObject);
            activeGradientStop = (int)Mathf.Max(0f,activeGradientStop-1);
            SelectGradientStop(activeGradientStop);
            numberOfGradientStops--;
            if (numberOfGradientStops < 2)
            {
                deleteStopButton.interactable = false;
            }
            for (int i = 0; i < gradientStopMarkers.Count; i++)
                gradientStopMarkers[i].SetStopIndex(i);

            SelectGradientStop(activeGradientStop);
            RefreshPseudocolorPreview();
            owner.textureInfoChanged = true;
        }

        private void AddStop(int Index, float position)
        {
            float lowerPosition = Index > 0 ? availablePseudoColorStepPositions[texturePseudocolorIndex][Index-1] : availablePseudoColorStepPositions[texturePseudocolorIndex][Index];
            float upperPosition = Index < numberOfGradientStops ? availablePseudoColorStepPositions[texturePseudocolorIndex][Index] : availablePseudoColorStepPositions[texturePseudocolorIndex][Index-1];
            Color lowerColor = Index > 0 ? availablePseudocolorSteps[texturePseudocolorIndex][Index-1] : availablePseudocolorSteps[texturePseudocolorIndex][Index];
            Color upperColor = Index < numberOfGradientStops ? availablePseudocolorSteps[texturePseudocolorIndex][Index] : availablePseudocolorSteps[texturePseudocolorIndex][Index-1];
            float t = (position - lowerPosition) / (upperPosition - lowerPosition);
            Color color = Color.Lerp(lowerColor,upperColor,t);
            availablePseudocolorSteps[texturePseudocolorIndex].Insert(Index,color);
            availablePseudoColorStepPositions[texturePseudocolorIndex].Insert(Index,position);
            CreateGradientStopMarker(pseudocolorVisualizePanel.GetComponent<RectTransform>(),Index);
            activeGradientStop = Index;
            SelectGradientStop(activeGradientStop);
            numberOfGradientStops++;
            if (numberOfGradientStops >= 2)
            {
                deleteStopButton.interactable = true;
            }
            for (int i = 0; i < gradientStopMarkers.Count; i++)
                gradientStopMarkers[i].SetStopIndex(i);

            SelectGradientStop(activeGradientStop);
            RefreshPseudocolorPreview();
            owner.textureInfoChanged = true;
        }

        private void SelectGradientStop(int stopIndex)
        {
            if (stopIndex < 0 ||
                stopIndex >= availablePseudoColorStepPositions[texturePseudocolorIndex].Count)
                return;

            activeGradientStop = stopIndex;

            for (int i = 0; i < gradientStopMarkers.Count; i++)
                gradientStopMarkers[i].SetSelected(i == activeGradientStop);

            for (int i = 0; i < colorSliderImages.Length; i++)
            {
                if (colorSliderImages[i] != null)
                    colorSliderImages[i].sprite = GetColorSliderSprite(i);
            }
            relativePositionInput.SetTextWithoutNotify(((int)(100*availablePseudoColorStepPositions[texturePseudocolorIndex][activeGradientStop])).ToString(CultureInfo.InvariantCulture));
            SetSlidersFromColor();
        }

        private void SetSlidersFromColor()
        {
            Color baseColor = availablePseudocolorSteps[texturePseudocolorIndex][activeGradientStop];
            Color.RGBToHSV(baseColor, out float hue, out float saturation, out float value);

            int intHue = (int)(hue*360f);
            int intSat = (int)(saturation*100f);
            if (Color.HSVToRGB(colorSliders[0].value,saturation,value) != baseColor)
            {
                colorSliders[0].SetValueWithoutNotify(intHue);
                colorInputs[0].SetTextWithoutNotify(intHue.ToString(CultureInfo.InvariantCulture));   
            }
            if(Color.HSVToRGB(hue,colorSliders[1].value,value) != baseColor){             
                colorSliders[1].SetValueWithoutNotify(intSat);
                colorInputs[1].SetTextWithoutNotify(intSat.ToString(CultureInfo.InvariantCulture));     
            }
            int intVal = (int)(value*100f);
            colorSliders[2].SetValueWithoutNotify(intVal);
            colorInputs[2].SetTextWithoutNotify(intVal.ToString(CultureInfo.InvariantCulture));            
            int intR = (int)(baseColor.r*255f);
            colorSliders[3].SetValueWithoutNotify(intR);
            colorInputs[3].SetTextWithoutNotify(intR.ToString(CultureInfo.InvariantCulture));  
            int intG = (int)(baseColor.g*255f);
            colorSliders[4].SetValueWithoutNotify(intG);
            colorInputs[4].SetTextWithoutNotify(intG.ToString(CultureInfo.InvariantCulture)); 
            int intB = (int)(baseColor.b*255f);
            colorSliders[5].SetValueWithoutNotify(intB);
            colorInputs[5].SetTextWithoutNotify(intB.ToString(CultureInfo.InvariantCulture)); 
            int intA = (int)(baseColor.a*100f);
            colorSliders[6].SetValueWithoutNotify(intA);
            colorInputs[6].SetTextWithoutNotify(intA.ToString(CultureInfo.InvariantCulture)); 
            if (htmlColorInput != null)
                htmlColorInput.SetTextWithoutNotify(FormatCurrentStopColor());
        }

        private void UpdateStopPosition(float value)
        {

            List<float> positions = availablePseudoColorStepPositions[texturePseudocolorIndex];
            List<Color> colors = availablePseudocolorSteps[texturePseudocolorIndex];

            int movingIndex = activeGradientStop;

            if (movingIndex > 0)
            {
                if (value < availablePseudoColorStepPositions[texturePseudocolorIndex][activeGradientStop - 1])
                {
                    while (value < availablePseudoColorStepPositions[texturePseudocolorIndex][movingIndex - 1])
                    {
                        SwapGradientStops(movingIndex-1, movingIndex);
                        movingIndex--;
                        if (movingIndex == 0)
                        {
                            break;
                        }
                    }
                }                
            }
            if (movingIndex < numberOfGradientStops - 1)
            {
                if (value > availablePseudoColorStepPositions[texturePseudocolorIndex][movingIndex + 1])
                {
                    while (value > availablePseudoColorStepPositions[texturePseudocolorIndex][movingIndex + 1])
                    {
                        SwapGradientStops(movingIndex, movingIndex + 1);
                        movingIndex++;
                        if (movingIndex == numberOfGradientStops - 1)
                        {
                            break;
                        }
                    }
                }                
            }

            activeGradientStop = movingIndex;
            positions[movingIndex] = value;


            for (int i = 0; i < gradientStopMarkers.Count; i++)
            {
                gradientStopMarkers[i].SetStopIndex(i);
                gradientStopMarkers[i].SetFraction(positions[i]);   
                availablePseudoColorStepPositions[texturePseudocolorIndex][i] = positions[i];
                gradientStopMarkers[i].SetSelected(i == activeGradientStop);
            }
            relativePositionInput.SetTextWithoutNotify(((int)(value*100)).ToString(CultureInfo.InvariantCulture));
            RefreshPseudocolorPreview();
            layerConfigurer.UpdateColorRampSprite(texturePseudocolorIndex);
            owner.UpdateThumbnailImage(textureIndex);
            owner.textureInfoChanged = true;
        }

        private void SwapGradientStops(int firstIndex, int secondIndex)
        {
            List<float> positions = availablePseudoColorStepPositions[texturePseudocolorIndex];
            float position = positions[firstIndex];
            positions[firstIndex] = positions[secondIndex];
            positions[secondIndex] = position;

            List<Color> colors = availablePseudocolorSteps[texturePseudocolorIndex];
            Color color = colors[firstIndex];
            colors[firstIndex] = colors[secondIndex];
            colors[secondIndex] = color;

            GradientStopMarker marker = gradientStopMarkers[firstIndex];
            gradientStopMarkers[firstIndex] = gradientStopMarkers[secondIndex];
            gradientStopMarkers[secondIndex] = marker;
        }

        public void RefreshPseudocolorPreview()
        {
            int height = 16;
            int width = pseudocolorPreviewTexture.width;
            List<Gradient> gradient = CreateGradient(availablePseudocolorSteps[texturePseudocolorIndex]); 
            Color[] newPixels = CreateRampPreviewAsPixels(gradient, availablePseudoColorStepPositions[texturePseudocolorIndex], texturePseudocolorContinuous[textureIndex], width, height);


            pseudocolorPreviewTexture.SetPixels(newPixels);
            pseudocolorPreviewTexture.Apply();
        }

        private void CreateHSVRGBA(Transform parent)
        {
            GameObject colorSetter = CreateUIObject(
                "ColorSetter",
                parent
            );            

            colorSetterRect = colorSetter.GetComponent<RectTransform>();

            colorSetterRect.pivot = new Vector2(0.5f, 0.5f);

            colorSetterRect.anchorMin = new Vector2(0.5f, 0.5f);
            colorSetterRect.anchorMax = new Vector2(0.5f, 0.5f);
            colorSetterRect.pivot = new Vector2(0.5f, 0.5f);
            colorSetterRect.anchoredPosition = Vector2.zero;

            VerticalLayoutGroup externalLayout =
                colorSetter.AddComponent<VerticalLayoutGroup>();

            externalLayout.spacing = 6f;
            externalLayout.padding = new RectOffset(0, 8, 0, 8);
            externalLayout.childControlWidth = true;
            externalLayout.childForceExpandHeight = false;
            externalLayout.childForceExpandWidth = true;

            CreateStopPositionControl(colorSetter.transform);
            Color baseColor = availablePseudocolorSteps[texturePseudocolorIndex][activeGradientStop];
            Color.RGBToHSV(baseColor, out float hue, out float saturation, out float value);            
            CreateSliderAndInputField(colorSetter.transform, 0, 360, (int)(360f*hue), 0, "H");
            CreateSliderAndInputField(colorSetter.transform, 0, 100, (int)(100f*saturation), 1, "S");
            CreateSliderAndInputField(colorSetter.transform, 0, 100, (int)(100f*value), 2, "V");
            CreateSliderAndInputField(colorSetter.transform, 0, 255, (int)(255f*baseColor.r), 3, "R");
            CreateSliderAndInputField(colorSetter.transform, 0, 255, (int)(255f*baseColor.g), 4, "G");
            CreateSliderAndInputField(colorSetter.transform, 0, 255, (int)(255f*baseColor.b), 5, "B");
            CreateSliderAndInputField(colorSetter.transform, 0, 100, (int)(100f*baseColor.a), 6, "A");
            CreateHTMLTagPanel(colorSetter.transform);
        }

        private void CreateHTMLTagPanel(Transform parent)
        {

            GameObject row = CreateUIObject(
                "HTMLRow",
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

            Text text = CreateText(
                "HTML",
                row.transform,
                "HTML notation",
                25,
                FontStyle.Bold,
                TextAnchor.MiddleCenter
            );

            text.horizontalOverflow = HorizontalWrapMode.Overflow;     


            LayoutElement textLayout = text.GetComponent<LayoutElement>();
            if (textLayout == null)
                textLayout = text.gameObject.AddComponent<LayoutElement>();

            textLayout.minWidth = text.preferredWidth;
            textLayout.preferredWidth = text.preferredWidth;
            textLayout.flexibleWidth = 0f;

            // Input field.
            InputField input = CreateInputField(
                row.transform
            );

            LayoutElement inputLayout =
                input.gameObject.AddComponent<LayoutElement>();

            inputLayout.preferredWidth = 120f;
            inputLayout.minWidth = 120f;
            inputLayout.flexibleWidth = 0f;
            inputLayout.minHeight = 40f;
            inputLayout.preferredHeight = 40f;

            input.contentType = InputField.ContentType.Standard;
            input.characterValidation = InputField.CharacterValidation.None;
            input.onValidateInput = ValidateHtmlColorCharacter;
            input.characterLimit = 9; // # plus eight hex digits
            htmlColorInput = input;
            input.text = FormatCurrentStopColor();

            input.onEndEdit.AddListener(text =>
            {
                if (ColorUtility.TryParseHtmlString(text, out Color parsedColor))
                {
                    if (text.Length == 7)
                    {
                        parsedColor.a = availablePseudocolorSteps[texturePseudocolorIndex][activeGradientStop].a;
                    }
                    ApplyStopColor(parsedColor);
                }
                else
                {
                    input.SetTextWithoutNotify(FormatCurrentStopColor());
                }
            });         
        }

        private char ValidateHtmlColorCharacter(
            string currentText,
            int charIndex,
            char addedChar)
        {
            if (addedChar == '#' &&
                charIndex == 0 &&
                (string.IsNullOrEmpty(currentText) || currentText[0] != '#'))
                return addedChar;

            bool isHex =
                (addedChar >= '0' && addedChar <= '9') ||
                (addedChar >= 'a' && addedChar <= 'f') ||
                (addedChar >= 'A' && addedChar <= 'F');

            return isHex ? addedChar : '\0';
        }

        private string FormatCurrentStopColor()
        {
            Color color = availablePseudocolorSteps[texturePseudocolorIndex][activeGradientStop];
            return "#" + ColorUtility.ToHtmlStringRGBA(color);
        }

        private void CreateSliderAndInputField(Transform parent, int minimumValue, int maximumValue, int initialValue, int parameterIndex, string parameterName)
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
            rowGroup.childAlignment = TextAnchor.MiddleCenter;

            rowGroup.childControlWidth = true;
            rowGroup.childControlHeight = true;

            rowGroup.childForceExpandWidth = false;
            rowGroup.childForceExpandHeight = false;          

            Text text = CreateText(
                "ParameterTag",
                row.transform,
                parameterName,
                25,
                FontStyle.Bold,
                TextAnchor.MiddleCenter
            );

            text.horizontalOverflow = HorizontalWrapMode.Overflow;  

            LayoutElement textLayout = text.GetComponent<LayoutElement>();
            if (textLayout == null)
                textLayout = text.gameObject.AddComponent<LayoutElement>();

            textLayout.minWidth = 40f;
            textLayout.preferredWidth = 40f;
            textLayout.flexibleWidth = 0f;   

            Slider slider = CreateSlider(row.transform, parameterIndex);

            colorSliders[parameterIndex] = slider;

            LayoutElement sliderLayout =
                slider.gameObject.AddComponent<LayoutElement>();

            sliderLayout.minWidth = 0f;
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

            colorInputs[parameterIndex] = input;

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
                int integerValue = (int)value;
                input.SetTextWithoutNotify(integerValue.ToString(CultureInfo.InvariantCulture));
                UpdateStopColor(integerValue, parameterIndex);
            });

            // Input updates slider and data.
            input.onEndEdit.AddListener(text =>
            {
                if (int.TryParse(
                    text, out int value))
                {
                    value = Mathf.Clamp(value, minimumValue, maximumValue);
                    slider.SetValueWithoutNotify(value);
                    input.SetTextWithoutNotify(value.ToString(CultureInfo.InvariantCulture));
                    UpdateStopColor(value, parameterIndex);         
                }
                else
                {
                    RevertStopColorInput(parameterIndex);
                }
            });
            
        }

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


        private Slider CreateSlider(Transform parent, int parameterIndex)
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

            //backgroundImage.color =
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

            backgroundImage.sprite = GetColorSliderSprite(parameterIndex);
            colorSliderImages[parameterIndex] = backgroundImage;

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
            handleAreaRect.offsetMin = new Vector2(3f, 0f);
            handleAreaRect.offsetMax = new Vector2(-3f, 0f);

            GameObject handle = CreateUIObject(
                "Handle",
                handleArea.transform
            );

            Image handleImage = handle.AddComponent<Image>();
            handleImage.color = Color.blue;

            RectTransform handleRect =
                handle.GetComponent<RectTransform>();

            handleRect.sizeDelta = new Vector2(8f, 0f);

            slider.fillRect = fillRect;
            slider.handleRect = handleRect;
            slider.targetGraphic = handleImage;

            return slider;
        }

        private void UpdateStopColor(int newParameterValue, int parameterIndex)
        {
            
            float realValue = (float)newParameterValue/colorSliders[parameterIndex].maxValue;
            Color baseColor = availablePseudocolorSteps[texturePseudocolorIndex][activeGradientStop];
            Color newColor = default;
            Color.RGBToHSV(baseColor, out float hue, out float saturation, out float value);

            if (parameterIndex == 0)
            {
                newColor = Color.HSVToRGB(realValue,(float)colorSliders[1].value/100f,value);
                newColor.a = baseColor.a;
            }
            else if (parameterIndex == 1)
            {
                newColor = Color.HSVToRGB((float)colorSliders[0].value/360f,realValue,value);    
                newColor.a = baseColor.a;            
            }
            else if (parameterIndex == 2)
            {
                newColor = Color.HSVToRGB((float)colorSliders[0].value/360f,(float)colorSliders[1].value/100f,realValue);  
                newColor.a = baseColor.a;       
            }
            else if (parameterIndex == 3)
            {
                newColor = new Color(realValue,baseColor.g,baseColor.b,baseColor.a);              
            }
            else if (parameterIndex == 4)
            {
                newColor = new Color(baseColor.r,realValue,baseColor.b,baseColor.a);              
            }
            else if (parameterIndex == 5)
            {
                newColor = new Color(baseColor.r,baseColor.g,realValue,baseColor.a);              
            }
            else
            {
                newColor = new Color(baseColor.r,baseColor.g,baseColor.b,realValue);   
            }
            float oldOpacity = availablePseudocolorSteps[texturePseudocolorIndex][activeGradientStop].a;
            ApplyStopColor(newColor);
            if (parameterIndex == 6 && (realValue >= 1f ||  oldOpacity >= 1f))
            {
                layerConfigurer.CheckForTransparencyInPseudocolor();
                owner.textureInfoChanged = true;
            }
            layerConfigurer.UpdateColorRampSprite(texturePseudocolorIndex);
            owner.UpdateThumbnailImage(textureIndex);
            return;
        }

        private void ApplyStopColor(Color color)
        {
            availablePseudocolorSteps[texturePseudocolorIndex][activeGradientStop] = color;

            RefreshPseudocolorPreview();
            SetSlidersFromColor();

            for (int i = 0; i < colorSliderImages.Length; i++)
            {
                if (colorSliderImages[i] != null)
                    colorSliderImages[i].sprite = GetColorSliderSprite(i);
            }
            layerConfigurer.UpdateColorRampSprite(texturePseudocolorIndex);
            owner.UpdateThumbnailImage(textureIndex);
            owner.textureInfoChanged = true;
        }

        private void RevertStopColorInput(int parameterIndex)
        {
            Color baseColor = availablePseudocolorSteps[texturePseudocolorIndex][activeGradientStop];
            Color.RGBToHSV(baseColor, out float hue, out float saturation, out float value);
            int integerValue = 0;
            if (parameterIndex == 0)
            {
                integerValue = (int)(360f*hue);
            }
            else if (parameterIndex == 1)
            {
                integerValue = (int)(100f*saturation);
            }
            else if (parameterIndex == 2)
            {
                integerValue = (int)(100f*value);       
            }
            else if (parameterIndex == 3)
            {
                integerValue = (int)(255f*baseColor.r);      
            }
            else if (parameterIndex == 4)
            {
                integerValue = (int)(255f*baseColor.g);          
            }
            else if (parameterIndex == 5)
            {
                integerValue=(int)(255f*baseColor.b);             
            }
            else
            {
                integerValue = (int)(100f*baseColor.a); 
            }
            colorInputs[parameterIndex].SetTextWithoutNotify(integerValue.ToString(CultureInfo.InvariantCulture));   
            return;
        }

        private Sprite GetColorSliderSprite(int parameterIndex)
        {
            Color baseColor = availablePseudocolorSteps[texturePseudocolorIndex][activeGradientStop];
            List<Color> stops = new List<Color>();
            List<float> stopPositions = new List<float>();
            Color.RGBToHSV(baseColor, out float hue, out float saturation, out float value);

            if (parameterIndex == 0)
            {
                for (int i = 0; i <= 6; i++)
                {
                    float position = i / 6f;
                    Color stop = Color.HSVToRGB(position, saturation, value);
                    stop.a = baseColor.a;

                    stops.Add(stop);
                    stopPositions.Add(position);
                }
            }
            else if (parameterIndex == 1)
            {
                Color noSaturation = Color.HSVToRGB(hue, 0f, value);
                Color fullSaturation = Color.HSVToRGB(hue, 1f, value);
                noSaturation.a = baseColor.a;
                fullSaturation.a = baseColor.a;

                stops.Add(noSaturation);
                stops.Add(fullSaturation);
                stopPositions.AddRange(new List<float> { 0f, 1f });
            }
            else if (parameterIndex == 2)
            {
                Color noValue = Color.HSVToRGB(hue, saturation, 0f);
                Color fullValue = Color.HSVToRGB(hue, saturation, 1f);
                noValue.a = baseColor.a;
                fullValue.a = baseColor.a;
                stops.Add(noValue);
                stops.Add(fullValue);
                stopPositions.AddRange(new List<float> { 0f, 1f });
            }
            else if (parameterIndex == 3)
            {
                stops.Add(new Color(0f, baseColor.g, baseColor.b, baseColor.a));
                stops.Add(new Color(1f, baseColor.g, baseColor.b, baseColor.a));
                stopPositions.AddRange(new List<float> { 0f, 1f });
            }
            else if (parameterIndex == 4)
            {
                stops.Add(new Color(baseColor.r, 0f, baseColor.b, baseColor.a));
                stops.Add(new Color(baseColor.r, 1f, baseColor.b, baseColor.a));
                stopPositions.AddRange(new List<float> { 0f, 1f });
            }
            else if (parameterIndex == 5)
            {
                stops.Add(new Color(baseColor.r, baseColor.g, 0f, baseColor.a));
                stops.Add(new Color(baseColor.r, baseColor.g, 1f, baseColor.a));
                stopPositions.AddRange(new List<float> { 0f, 1f });
            }
            else if (parameterIndex == 6)
            {
                stops.Add(new Color(baseColor.r, baseColor.g, baseColor.b, 0f));
                stops.Add(new Color(baseColor.r, baseColor.g, baseColor.b, 1f));
                stopPositions.AddRange(new List<float> { 0f, 1f });
            }
            List<Gradient> gradient = CreateGradient(stops); 
            Sprite sprite = CreateRampPreview(gradient, stopPositions, true);
            return sprite;
        }
        private List<Gradient> CreateGradient(List<Color> colorStops)
        {

            var gradient = new Gradient();

            if (numberOfGradientStops == 1)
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

        private Sprite CreateRampPreview(List<Gradient> ramp, List<float> positions, bool isContinuous)
        {

            const int width = 128;
            const int height = 16;

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = CreateRampPreviewAsPixels(ramp,positions,isContinuous, width, height);

            texture.SetPixels(pixels);
            texture.Apply();
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;

            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0, 0, width, height),
                new Vector2(0.5f, 0.5f)
            );

            return sprite;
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

        private sealed class GradientStopMarker :
            MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler
        {
            private PseudocolorUI owner;
            private RectTransform previewRect;
            private RectTransform markerRect;
            private int stopIndex;

            private Image lineImage;
            private Image squareImage;
            private Image triangleImage;

            public void Initialize(
                PseudocolorUI owner,
                RectTransform previewRect,
                int stopIndex,
                Image lineImage,
                Image squareImage,
                Image triangleImage)
            {
                this.owner = owner;
                this.previewRect = previewRect;
                this.stopIndex = stopIndex;
                this.lineImage = lineImage;
                this.squareImage = squareImage;
                this.triangleImage = triangleImage;
                markerRect = transform as RectTransform;
            }

            public void SetFraction(float fraction)
            {
                owner.SetMarkerFraction(markerRect, fraction);
            }

            public void SetStopIndex(int index)
            {
                stopIndex = index;
            }

            public void OnPointerDown(PointerEventData eventData)
            {
                owner.SelectGradientStop(stopIndex);
            }

            public void OnBeginDrag(PointerEventData eventData)
            {
                owner.SelectGradientStop(stopIndex);
                UpdatePosition(eventData);
            }

            public void OnDrag(PointerEventData eventData)
            {
                UpdatePosition(eventData);
            }

            public void SetSelected(bool isSelected)
            {
                Color markerColor = isSelected ? Color.blue : Color.white;

                lineImage.color = markerColor;
                squareImage.color = markerColor;
                triangleImage.color = markerColor;
            }

            private void UpdatePosition(PointerEventData eventData)
            {
                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    previewRect,
                    eventData.position,
                    eventData.pressEventCamera,
                    out Vector2 localPosition))
                    return;

                float fraction = Mathf.InverseLerp(
                    previewRect.rect.xMin,
                    previewRect.rect.xMax,
                    localPosition.x
                );

                owner.UpdateStopPosition(fraction);
            }
        }

        private sealed class PseudocolorGradientDoubleClickHandler :
            MonoBehaviour, IPointerClickHandler
        {
            private PseudocolorUI owner;
            private RectTransform targetPanel;

            public void Initialize(PseudocolorUI owner, RectTransform targetPanel)
            {
                this.owner = owner;
                this.targetPanel = targetPanel;
            }

            public void OnPointerClick(PointerEventData eventData)
            {
                if (eventData.clickCount < 2)
                    return;

                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        targetPanel,
                        eventData.position,
                        eventData.pressEventCamera,
                        out Vector2 localPosition))
                    return;

                Rect rect = targetPanel.rect;
                if (rect.width <= 0f)
                    return;

                float position = Mathf.InverseLerp(rect.xMin, rect.xMax, localPosition.x);

                List<float> positions =
                    owner.availablePseudoColorStepPositions[owner.texturePseudocolorIndex];

                int index = 0;
                while (positions[index] < position)
                {
                    index++;
                    if (index >= positions.Count)
                    {
                        break;
                    }                    
                }


                const float epsilon = 0.0001f;
                if (index > 0 && Mathf.Abs(positions[index - 1] - position) < epsilon)
                    return;
                if (index < positions.Count && Mathf.Abs(positions[index] - position) < epsilon)
                    return;

                owner.AddStop(index, position);
            }
        }

        private sealed class ResizeHandle : MonoBehaviour,
            IPointerEnterHandler, IPointerExitHandler,
            IBeginDragHandler, IDragHandler, IEndDragHandler
        {
            Texture2D resizeCursor;
            private PseudocolorUI owner;
            private RectTransform targetPanel;
            private bool dragging;
            private Vector2 dragStartPointer;
            private Vector2 dragStartPanelPosition;
            private float dragStartWidth;
            private RectTransform parentRect;
            public void Initialise(PseudocolorUI owner, RectTransform targetPanel, Texture2D resizeCursor)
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

                //owner.panelWidth = Mathf.RoundToInt(newWidth);
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate(targetPanel);
            }

            public void OnEndDrag(PointerEventData eventData)
            {
                dragging = false;
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            }
        }    

        private sealed class NameDoubleClickHandler :
            MonoBehaviour, IPointerClickHandler
        {
            private PseudocolorUI owner;
            private int texturePseudocolorIndex;
            private Text label;
            private GameObject editObject;
            private InputField input;

            public void Initialize(
                PseudocolorUI owner,
                int texturePseudocolorIndex,
                Text label,
                GameObject editObject,
                InputField input)
            {
                this.owner = owner;
                this.texturePseudocolorIndex = texturePseudocolorIndex;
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
                input.SetTextWithoutNotify(owner.pseudocolorNames[texturePseudocolorIndex]);
                input.Select();
                input.ActivateInputField();
            }
        }

        private sealed class PanelHeaderDragHandler :
            MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
        {
            private RectTransform panelRect;
            private Vector2 pointerOffset;
            private bool dragging;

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
                        current.GetComponent<GradientStopMarker>() != null ||
                        current.GetComponent<NameDoubleClickHandler>() != null ||
                        current.GetComponent<Toggle>() != null)
                        return true;
                }

                return false;
            }
        }


    }
}