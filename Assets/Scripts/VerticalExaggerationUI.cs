using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using Unity.Mathematics;

using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace ProceduralMeshes {
        public class VerticalExaggerationUI : MonoBehaviour
    {
        public float VE;
        public float speedFactor;
        public bool withRespectToZero;
        public float maxVE;
        public int maxZoomLevel;
        public int maximumDescentLevel;
        public int titleHeight = 60;
        public bool VEChanged = false;
        public bool SpeedChanged = true;
        public bool MaxZoomLevelChanged = false;
        public int projectVersion;
        public int projectNumberOfVersions;
        public Color panelColour = new Color(0.15f, 0.15f, 0.15f, 0.7f);
        public Color headerColour = new Color(0.28f, 0.28f, 0.28f, 1f);
        public Color textColour = Color.white;
        public ProceduralMeshSimplerApproach owner;
        private GameObject restorePanelButton;
        private RectTransform contentRect;
        private RectTransform panelRect;
        private Slider VESlider;
        private InputField maxZoomLevelInput;
        private Button increaseMaxZoomButton;
        private Button decreaseMaxZoomButton;
        private Text currentVersionText;
        private GameObject branchingInfoUI;
        private int remainingBranchingInfoLifetime;

        public void Initialize (float VE, float speedFactor, bool withRespectToZero, float maxVE, int maxZoomLevel, int maximumDescentLevel, int projectVersion, int projectNumberOfVersions, ProceduralMeshSimplerApproach owner)
        {
            this.VE = VE;
            this.speedFactor = speedFactor;
            this.withRespectToZero = withRespectToZero;
            this.maxVE = maxVE;
            this.maxZoomLevel = maxZoomLevel;
            this.maximumDescentLevel = maximumDescentLevel-1;
            this.projectVersion = projectVersion;
            this.projectNumberOfVersions = projectNumberOfVersions;
            this.owner = owner;
            GenerateUI();
        }

        public void Update()
        {
            if (branchingInfoUI != null)
            {
                remainingBranchingInfoLifetime--;
                if (remainingBranchingInfoLifetime <= 0)
                {
                    Destroy(branchingInfoUI);
                }
            }
        }

        public bool ReportVEChanged()
        {
            if (VEChanged)
            {
                VEChanged = false;
                return true;            
            }
            else
            {
                return false;
            }

        }

        public float GetVEValue()
        {
            return VE;
        }
        public bool GetWithRespectToZeroValue()
        {
            return withRespectToZero;
        }

        public bool ReportSpeedFactorChanged()
        {
            if (SpeedChanged)
            {
                SpeedChanged = false;
                return true;            
            }
            else
            {
                return false;
            }

        }

        public float GetSpeedFactorValue()
        {
            return speedFactor;
        }

        public bool ReportMaxZoomLevelChanged()
        {
            if (MaxZoomLevelChanged)
            {
                MaxZoomLevelChanged = false;
                return true;            
            }
            else
            {
                return false;
            }

        }

        public int GetMaxZoomLevelValue()
        {
            return maxZoomLevel;
        }

        private void GenerateUI()
        {
            GameObject panel = CreateUIObject("ActualVESettingsUI", transform);
        
            LayoutElement contentLayout = panel.AddComponent<LayoutElement>();
            contentLayout.minWidth = 0f;
            contentLayout.flexibleWidth = 0f;

            panelRect = panel.GetComponent<RectTransform>();

            panelRect.anchorMin = new Vector2(1f, 1f);
            panelRect.anchorMax = new Vector2(1f, 1f);
            panelRect.pivot = new Vector2(1f, 1f);

            //panelRect.anchoredPosition = new Vector2 (1f,0f);
            //panelRect.sizeDelta = new Vector2(panelWidth, 0f);

            // Main vertical layout.
            VerticalLayoutGroup panelLayout =
                panel.AddComponent<VerticalLayoutGroup>();

            panelLayout.spacing = 0f;
            panelLayout.padding = new RectOffset(0, 0, 0, 0);
            panelLayout.childAlignment = TextAnchor.UpperLeft;
            panelLayout.childControlWidth = true;
            panelLayout.childControlHeight = true;
            panelLayout.childForceExpandWidth = true;

            ContentSizeFitter panelFitter = panel.AddComponent<ContentSizeFitter>();
            panelFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            panelFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            panelLayout.childForceExpandHeight = false;

            // Header.
            CreateHeader(panel.transform);
            CreateSettingsPanel(panel.transform);

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(panelRect);

            RectTransform parentRect = (RectTransform)panel.transform.parent;
            float availableWidth = parentRect.rect.width - 24f;
            float contentWidth = LayoutUtility.GetPreferredWidth(panelRect);

            panelRect.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal,
                Mathf.Min(contentWidth, availableWidth)
            );

            CreateRestorePanelButton(transform, panel);   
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

            Text title = CreateText(
                "Title",
                header.transform,
                "Project settings",
                25,
                FontStyle.Bold,
                TextAnchor.MiddleLeft
            );

            title.color = Color.white;
            title.horizontalOverflow = HorizontalWrapMode.Wrap;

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
                parent.gameObject.SetActive(false);
                restorePanelButton.SetActive(true);
            });
            headerLayout.preferredWidth = Mathf.Max(
                title.preferredWidth + 64f,
                minimizeButton.GetComponent<LayoutElement>().preferredWidth + 24f
            );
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
                "ProjectSettingsRestoreButton",
                parent,
                "ProjectSettings"
            );

            restorePanelButton = restoreButton.gameObject;

            RectTransform restoreRect = restoreButton.GetComponent<RectTransform>();
            restoreRect.anchorMin = new Vector2(1f, 1f);
            restoreRect.anchorMax = new Vector2(1f, 1f);
            restoreRect.pivot = new Vector2(1f, 1f);
            restoreRect.anchoredPosition = new Vector2(-12f, -12f);

            restoreButton.onClick.AddListener(() =>
            {
                panel.SetActive(true);
                restorePanelButton.SetActive(false);
            });

            restorePanelButton.SetActive(false);
        }        

        private void CreateSettingsPanel(Transform parent)
        {
            GameObject settingsPanel = CreateUIObject(
                "SettingsPanel",
                parent
            );

            LayoutElement settingsPanelLayout =
                settingsPanel.AddComponent<LayoutElement>();

            settingsPanelLayout.flexibleHeight = 0f;
            settingsPanelLayout.flexibleWidth = 0f;


            Image backgroundImage = settingsPanel.AddComponent<Image>();
            backgroundImage.color = panelColour;  

            contentRect = settingsPanel.GetComponent<RectTransform>();

            contentRect.anchorMin = new Vector2(0f, 1f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.pivot = new Vector2(0.5f, 1f);

            contentRect.anchoredPosition = Vector2.zero;
            contentRect.sizeDelta = new Vector2(0f, 0f);

            VerticalLayoutGroup contentLayout =
                settingsPanel.AddComponent<VerticalLayoutGroup>();

            contentLayout.spacing = 9f;
            contentLayout.padding = new RectOffset(15, 15, 15, 15);

            contentLayout.childAlignment = TextAnchor.UpperCenter;
            contentLayout.childControlWidth = true;
            contentLayout.childControlHeight = true;
            contentLayout.childForceExpandWidth = true;
            contentLayout.childForceExpandHeight = false;          

            Text VEtext = CreateText("VELabel", settingsPanel.transform, "Vertical exaggeration (VE)", 23, FontStyle.Bold, TextAnchor.MiddleLeft);
            VEtext.horizontalOverflow = HorizontalWrapMode.Wrap;
            VESlider = CreateSliderAndInputField(settingsPanel.transform, 0f, maxVE, VE, true);
            CreateMaxVERedifine(settingsPanel.transform);
            Toggle withRespectToZeroToggle = CreateToggleRow(settingsPanel.transform,"Scale with respect to current view center");
            withRespectToZeroToggle.SetIsOnWithoutNotify(
                !withRespectToZero
            );

            withRespectToZeroToggle.onValueChanged.AddListener(value =>
            {
                withRespectToZero = !value;
                VEChanged = true;
            });
            Text SpeedFactortext = CreateText("SpeedFactorLabel", settingsPanel.transform, "Camera speed adjustment", 23, FontStyle.Bold, TextAnchor.MiddleLeft);
            Slider CameraSpeedFactorSlider = CreateSliderAndInputField(settingsPanel.transform, -1f, 1f, Mathf.Log10(speedFactor), false);            
            CreateMaxZoomLevelControlArea(settingsPanel.transform);

            currentVersionText = CreateText("CurrentVersionText", settingsPanel.transform, $"Current project version: {projectVersion}", 23, FontStyle.Bold, TextAnchor.MiddleLeft);
            Button versionBranchingButton = CreateIconButton(settingsPanel.transform, "Branch out to new version"); 
            versionBranchingButton.onClick.AddListener(BranchOutToNewVersion);
        }

        private void BranchOutToNewVersion()
        {
            owner.SaveProjectMetadata(owner.projectVersion);
            projectNumberOfVersions++;
            branchingInfoUI = CreateBranchInformingUI(projectVersion, projectNumberOfVersions);
            remainingBranchingInfoLifetime = 700;
            owner.projectNumberOfVersions++;
            owner.projectVersion = projectNumberOfVersions;
            projectVersion = projectNumberOfVersions;
            currentVersionText.text = $"Current project version: {projectVersion}";     
        }

        private void CreateMaxZoomLevelControlArea(Transform parent)
        {
            GameObject row = CreateUIObject("MaxZoomRow", parent);

            LayoutElement rowLayout = row.AddComponent<LayoutElement>();
            rowLayout.preferredHeight = 40f;

            HorizontalLayoutGroup rowGroup = row.AddComponent<HorizontalLayoutGroup>();
            rowGroup.spacing = 5f;
            rowGroup.childAlignment = TextAnchor.MiddleLeft;
            rowGroup.childControlWidth = true;
            rowGroup.childControlHeight = true;
            rowGroup.childForceExpandWidth = false;
            rowGroup.childForceExpandHeight = false;

            Text label = CreateText(
                "MaxZoomLabel",
                row.transform,
                "Set maximum zoom level",
                18,
                FontStyle.Normal,
                TextAnchor.MiddleLeft
            );

            maxZoomLevelInput = CreateInputField(row.transform);
            maxZoomLevelInput.contentType = InputField.ContentType.IntegerNumber;
            maxZoomLevelInput.characterLimit = 0;

            LayoutElement inputLayout =
                maxZoomLevelInput.gameObject.AddComponent<LayoutElement>();
            inputLayout.minWidth = 60f;
            inputLayout.preferredWidth = 60f;
            inputLayout.minHeight = 40f;
            inputLayout.preferredHeight = 40f;
            inputLayout.flexibleWidth = 0f;

            GameObject buttons = CreateUIObject("MaxZoomStepButtons", row.transform);

            LayoutElement buttonsLayout = buttons.AddComponent<LayoutElement>();
            buttonsLayout.minWidth = 24f;
            buttonsLayout.preferredWidth = 24f;
            buttonsLayout.minHeight = 40f;
            buttonsLayout.preferredHeight = 40f;

            VerticalLayoutGroup buttonsLayoutGroup =
                buttons.AddComponent<VerticalLayoutGroup>();
            buttonsLayoutGroup.spacing = 2f;
            buttonsLayoutGroup.childAlignment = TextAnchor.MiddleCenter;
            buttonsLayoutGroup.childControlWidth = true;
            buttonsLayoutGroup.childControlHeight = true;
            buttonsLayoutGroup.childForceExpandWidth = true;
            buttonsLayoutGroup.childForceExpandHeight = false;

            increaseMaxZoomButton = CreateMaxZoomStepButton(buttons.transform, "▲");
            decreaseMaxZoomButton = CreateMaxZoomStepButton(buttons.transform, "▼");

            maxZoomLevel = Mathf.Clamp(maxZoomLevel, 0, maximumDescentLevel);
            maxZoomLevelInput.text = maxZoomLevel.ToString(CultureInfo.InvariantCulture);

            maxZoomLevelInput.onEndEdit.AddListener(text =>
            {
                if (int.TryParse(
                    text,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out int value))
                {
                    SetMaxZoomLevel(value);
                }
                else
                {
                    maxZoomLevelInput.SetTextWithoutNotify(
                        maxZoomLevel.ToString(CultureInfo.InvariantCulture)
                    );
                }
            });

            increaseMaxZoomButton.onClick.AddListener(() =>
                SetMaxZoomLevel(maxZoomLevel + 1));
            decreaseMaxZoomButton.onClick.AddListener(() =>
                SetMaxZoomLevel(maxZoomLevel - 1));

            RefreshMaxZoomButtons();
        }

        private Button CreateMaxZoomStepButton(Transform parent, string arrow)
        {
            GameObject buttonObject = CreateUIObject("StepButton", parent);

            Image background = buttonObject.AddComponent<Image>();
            background.color = new Color(0.4f, 0.4f, 0.4f, 1f);

            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = background;

            LayoutElement layout = buttonObject.AddComponent<LayoutElement>();
            layout.minWidth = 24f;
            layout.preferredWidth = 24f;
            layout.minHeight = 19f;
            layout.preferredHeight = 19f;

            Text arrowText = CreateText(
                "Arrow",
                buttonObject.transform,
                arrow,
                12,
                FontStyle.Bold,
                TextAnchor.MiddleCenter
            );

            arrowText.raycastTarget = false;

            RectTransform arrowRect = arrowText.GetComponent<RectTransform>();
            arrowRect.anchorMin = Vector2.zero;
            arrowRect.anchorMax = Vector2.one;
            arrowRect.offsetMin = Vector2.zero;
            arrowRect.offsetMax = Vector2.zero;

            return button;
        }

        private void SetMaxZoomLevel(int value)
        {
            int newValue = Mathf.Clamp(value, 0, Mathf.Max(0, maximumDescentLevel));

            if (newValue != maxZoomLevel)
            {
                maxZoomLevel = newValue;
                MaxZoomLevelChanged = true;
            }

            maxZoomLevelInput.SetTextWithoutNotify(
                maxZoomLevel.ToString(CultureInfo.InvariantCulture)
            );

            RefreshMaxZoomButtons();
        }

        private void RefreshMaxZoomButtons()
        {
            SetMaxZoomButtonState(
                increaseMaxZoomButton,
                maxZoomLevel < maximumDescentLevel
            );
            SetMaxZoomButtonState(
                decreaseMaxZoomButton,
                maxZoomLevel > 0
            );
        }

        private void SetMaxZoomButtonState(Button button, bool active)
        {
            button.interactable = active;

            Color color = active
                ? new Color(0.6f, 0.6f, 0.6f, 1f)
                : new Color(0.6f, 0.6f, 0.6f, 0.5f);

            button.GetComponent<Image>().color = color;
            button.GetComponentInChildren<Text>().color = Color.black;
        }

        private Toggle CreateToggleRow(Transform parent, string label)
        {
            GameObject toggleRow = CreateUIObject("ToggleRow", parent);

            LayoutElement rowLayout =
                toggleRow.AddComponent<LayoutElement>();

            rowLayout.preferredHeight = 14f;

            HorizontalLayoutGroup rowGroup =
                toggleRow.AddComponent<HorizontalLayoutGroup>();

            rowGroup.spacing = 5f;
            rowGroup.childAlignment = TextAnchor.MiddleLeft;

            rowGroup.childControlWidth = true;
            rowGroup.childControlHeight = true;

            rowGroup.childForceExpandWidth = false;
            rowGroup.childForceExpandHeight = false;     

            return CreateToggle(toggleRow.transform, label);

        }       

        private Toggle CreateToggle(Transform parent, string label)
        {
            GameObject toggleObject = CreateUIObject("WithRespectToZeroToggle", parent);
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

            Text labelText = CreateText(
                "Label",
                parent,
                label,
                18,
                FontStyle.Normal,
                TextAnchor.MiddleLeft
            );

            LayoutElement labelLayout = labelText.gameObject.AddComponent<LayoutElement>();
            labelLayout.minWidth = labelText.preferredWidth;
            labelLayout.preferredWidth = labelText.preferredWidth;
            labelLayout.minHeight = 24f;
            labelLayout.preferredHeight = 24f;

            return toggle;
        }

        private Slider CreateSliderAndInputField(Transform parent, float minimumValue, float maximumValue, float initialValue, bool refersToVE)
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

            initialValue = Mathf.Clamp(initialValue, minimumValue, maximumValue);
            slider.value = initialValue;

            // Input field.
            InputField input = CreateInputField(
                row.transform
            );

            input.contentType = InputField.ContentType.DecimalNumber;
            input.characterLimit = 6;

            LayoutElement inputLayout =
                input.gameObject.AddComponent<LayoutElement>();

            inputLayout.preferredWidth = 60f;
            inputLayout.minWidth = 60f;
            inputLayout.flexibleWidth = 0f;
            inputLayout.minHeight = 40f;
            inputLayout.preferredHeight = 40f;

            float initialTextValue = refersToVE ? initialValue : Mathf.Pow(10f,initialValue);

            input.text = initialTextValue
                .ToString("0.00", CultureInfo.InvariantCulture);

            slider.onValueChanged.AddListener(value =>
            {
                float relevantValue = refersToVE ? value : Mathf.Pow(10,value);
                if (refersToVE)
                {
                    VE = relevantValue;
                    VEChanged = true;                    
                }
                else
                {
                    speedFactor = relevantValue;    
                    SpeedChanged = true;                
                }

                input.SetTextWithoutNotify(
                    relevantValue.ToString("0.00", CultureInfo.InvariantCulture)
                );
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
                    value = Mathf.Clamp(value, refersToVE ? minimumValue : Mathf.Pow(10,minimumValue), refersToVE ? maxVE : Mathf.Pow(10,maximumValue));
                    if (refersToVE)
                    {
                        VE = value;
                        VEChanged = true;
                        slider.SetValueWithoutNotify(value);
                    }
                    else
                    {
                        speedFactor = value;
                        SpeedChanged = true;  
                        slider.SetValueWithoutNotify(Mathf.Log10(value));
                    }

                    input.SetTextWithoutNotify(
                        value.ToString("0.00", CultureInfo.InvariantCulture)
                    );          

                }
                else
                {
                    // Invalid entry: restore previous value.
                    input.SetTextWithoutNotify(
                        (refersToVE ? VE : speedFactor)
                        .ToString("0.00", CultureInfo.InvariantCulture)
                    );
                }
            });

            return slider;
            
        }

        private void CreateMaxVERedifine(Transform parent)
        {

            GameObject row = CreateUIObject(
                "ControlRow",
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

            Text text = CreateText("MaxVEText", row.transform, "Set maximum VE value:", 22, FontStyle.Bold, TextAnchor.MiddleLeft);
            
            LayoutElement textLayout =
                text.gameObject.AddComponent<LayoutElement>();

            textLayout.flexibleWidth = 1f;

            InputField inputField = CreateInputField(row.transform);
            
            inputField.contentType = InputField.ContentType.DecimalNumber;
            inputField.characterLimit = 6;

            LayoutElement inputLayout =
                inputField.gameObject.AddComponent<LayoutElement>();

            inputLayout.preferredWidth = 60f;
            inputLayout.minWidth = 60f;
            inputLayout.flexibleWidth = 0f;
            inputLayout.minHeight = 40f;
            inputLayout.preferredHeight = 40f;

            inputField.text = maxVE
                .ToString("0.00", CultureInfo.InvariantCulture);

            // Input updates slider and data.
            inputField.onEndEdit.AddListener(text =>
            {
                if (float.TryParse(
                    text,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out float value) &&
                    !float.IsNaN(value) &&
                    !float.IsInfinity(value) &&
                    value > 0f)
                {
                    maxVE = value;
                    VESlider.maxValue = maxVE;

                    if (VE > maxVE)
                    {
                        VE = maxVE;
                        VEChanged = true;
                    }

                    VESlider.SetValueWithoutNotify(VE);

                    inputField.SetTextWithoutNotify(
                        maxVE.ToString("0.00", CultureInfo.InvariantCulture)
                    );
                }
                else
                {
                    inputField.SetTextWithoutNotify(
                        maxVE.ToString("0.00", CultureInfo.InvariantCulture)
                    );
                }
            });
        }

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
                20,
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
		public GameObject CreateBranchInformingUI(int oldVersion, int newVersion)
		{
			// Create the Canvas GameObject
			GameObject canvasObject = new GameObject("UI_Canvas_Texture_Screenshot");

			// Add Canvas
			Canvas canvas = canvasObject.AddComponent<Canvas>();

			// Configure Canvas
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 10;

			// Add CanvasScaler
			CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();

			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1920, 1080);
			scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			scaler.matchWidthOrHeight = 0.5f;

			// Add GraphicRaycaster
			canvasObject.AddComponent<GraphicRaycaster>();

			SimplePanel infoPanel =
				canvasObject.AddComponent<SimplePanel>();

			// Initialize it with your project data
			infoPanel.Initialize("BranchingInfoPanel", $"Saving current status of project version {oldVersion}.\nFurther edits will be saved as new version {newVersion}.", new Vector2(0.95f,0.05f), 600f);

			return canvasObject;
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
    }
}