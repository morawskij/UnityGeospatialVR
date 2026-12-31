using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using Unity.Mathematics;

using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace ProceduralMeshes {
    public class BandRenameUI : MonoBehaviour
    {
        public int textureIndex;
        public List<string> textureNames;
        public List<List<string>> textureBandNames;
        public int numberOfBands;
        public Texture2D resizeCursor;
        public Texture2D resizeCursor90;
        private const float ResizeHandleWidth = 10f;  
        public int titleHeight = 60;        
        public float minimumPanelWidth = 400f;
        public float minimumPanelHeight = 200f;
        public float panelWidth;
        public float panelHeight;
        private ScrollRect bandNameScrollRect;
        public Color panelColour = new Color(0.85f, 0.85f, 0.85f, 0.85f);
        public Color headerColour = new Color(0.75f, 0.75f, 0.75f, 1f);
        public Color textColour = Color.black;
        private RectTransform contentRect;
        private RectTransform panelRect;
        private ScrollRect layerScrollRect;
        public Text headerName;
        LayerConfigurerUI layerConfigurerUI; 

        public void Initialize(int textureIndex, List<string> textureNames, List<List<string>> textureBandNames, int numberOfBands, Texture2D resizeCursor, Texture2D resizeCursor90, LayerConfigurerUI layerConfigurerUI)
        {
            this.textureIndex = textureIndex;
            this.textureNames = textureNames;
            this.textureBandNames = textureBandNames;
            this.numberOfBands = numberOfBands;
            this.resizeCursor = resizeCursor;
            this.resizeCursor90 = resizeCursor90;
            this.layerConfigurerUI = layerConfigurerUI;
            GenerateUI();
        }

        public void GenerateUI()
        {
            // Remove any previously generated UI.
            Transform oldPanel = transform.Find("LayerConfigurePanel");

            if (oldPanel != null)
                Destroy(oldPanel.gameObject);

            // Create the main panel.
            GameObject panel = CreateUIObject(
                "LayerConfigurePanel",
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
            outerSizeFitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

            CreateUIPanelWithoutVerticalResizeHandle(panel.transform);
            CreateVerticalResizeHandle(panel.transform, resizeCursor);

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(contentRect);

            Canvas rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
            RectTransform canvasRect = rootCanvas.transform as RectTransform;

            float rowsRequiredHeight = LayoutUtility.GetPreferredHeight(contentRect);
            float allRowsPanelHeight = titleHeight + rowsRequiredHeight + ResizeHandleWidth;
            float availableHeight = Mathf.Max(0f, canvasRect.rect.height - 40f);
            float maximumInitialHeight = Mathf.Min(allRowsPanelHeight, availableHeight);
            float minimumInitialHeight = Mathf.Min(minimumPanelHeight, maximumInitialHeight);
            float desiredInitialHeight = panelHeight > 0f
                ? panelHeight
                : availableHeight * 0.65f;

            float initialHeight = Mathf.Clamp(
                desiredInitialHeight,
                minimumInitialHeight,
                maximumInitialHeight
            );

            panelRect.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical,
                initialHeight
            );
            panelHeight = initialHeight;

            Canvas.ForceUpdateCanvases();
        }

        public void CreateUIPanelWithoutVerticalResizeHandle(Transform parent)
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
            panelSizeFitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

            CreateMainPanel(panel.transform);
            CreateHorizontalResizeHandle(panel.transform, resizeCursor90);
        }

        public void CreateMainPanel(Transform parent)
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

            for (int i = 0; i<numberOfBands; i++)
            {
                CreateBandNameRow(contentRect, i);
            }
        }

        public void CreateBandNameRow(Transform parent, int bandIndex)
        {
            GameObject row = CreateUIObject(
                $"Band{bandIndex}Row",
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

            Text bandNumber = CreateText($"Band{bandIndex}Text", row.transform, $"Band {bandIndex+1}", 24, FontStyle.Bold, TextAnchor.MiddleLeft, 112f);

            InputField input = CreateInputField(
                row.transform
            );

            LayoutElement inputLayout =
                input.gameObject.AddComponent<LayoutElement>();

            inputLayout.flexibleWidth = 1f;
            inputLayout.minHeight = 40f;
            inputLayout.preferredHeight = 40f;

            input.contentType = InputField.ContentType.Standard;
            input.text = textureBandNames[textureIndex][bandIndex];

            input.onEndEdit.AddListener(text =>
            {
                textureBandNames[textureIndex][bandIndex] = text;
                layerConfigurerUI.RefreshBandDropdownOptions();
            });
        }

        public void UpdateHeaderName(string newName)
        {
            headerName.text = "Customize band names for Layer " + newName;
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
                "Customize band names for Layer " + textureNames[textureIndex],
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


        private void CreateVerticalResizeHandle(Transform parent, Texture2D resizeCursor)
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

            handle.AddComponent<VerticalResizeHandle>().Initialise(this, panelRect, resizeCursor);
        }    

        private void CreateHorizontalResizeHandle(Transform parent, Texture2D resizeCursor90)
        {
            GameObject handle = CreateUIObject("HorizontalResizeHandle", parent);
            LayoutElement handleLayout = handle.AddComponent<LayoutElement>();
            handleLayout.minHeight = ResizeHandleWidth;
            handleLayout.preferredHeight = ResizeHandleWidth;
            handleLayout.flexibleHeight = 0f;


            RectTransform handleRect = handle.GetComponent<RectTransform>();
            handleRect.anchorMin = new Vector2(0f, 0f);
            handleRect.anchorMax = new Vector2(1f, 0f);
            handleRect.pivot = new Vector2(0.5f, 0f);
            handleRect.sizeDelta = new Vector2(0f,ResizeHandleWidth);

            Image hitArea = handle.AddComponent<Image>();
            hitArea.color = new Color(1f, 1f, 1f, 0.01f);

            handle.AddComponent<HorizontalResizeHandle>().Initialise(this, panelRect, resizeCursor90);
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

        private Text CreateText(
            string objectName,
            Transform parent,
            string text,
            int fontSize,
            FontStyle fontStyle,
            TextAnchor alignment,
            float width)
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

            LayoutElement textLayout = textObject.AddComponent<LayoutElement>();

            textLayout.minWidth = width;
            textLayout.preferredWidth = width;
            textLayout.flexibleWidth = 0f;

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

        private sealed class VerticalResizeHandle : MonoBehaviour,
            IPointerEnterHandler, IPointerExitHandler,
            IBeginDragHandler, IDragHandler, IEndDragHandler
        {
            Texture2D resizeCursor;
            private BandRenameUI owner;
            private RectTransform targetPanel;
            private bool dragging;
            private Vector2 dragStartPointer;
            private Vector2 dragStartPanelPosition;
            private float dragStartWidth;
            private RectTransform parentRect;
            public void Initialise(BandRenameUI owner, RectTransform targetPanel, Texture2D resizeCursor)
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

        private sealed class HorizontalResizeHandle : MonoBehaviour,
            IPointerEnterHandler, IPointerExitHandler,
            IBeginDragHandler, IDragHandler, IEndDragHandler
        {
            Texture2D resizeCursor;
            private BandRenameUI owner;
            private RectTransform targetPanel;
            private bool dragging;
            private Vector2 dragStartPointer;
            private Vector2 dragStartPanelPosition;
            private float dragStartHeight;
            private RectTransform parentRect;
            public void Initialise(BandRenameUI owner, RectTransform targetPanel, Texture2D resizeCursor)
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
                dragStartHeight = targetPanel.rect.height;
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

                float newHeight = Mathf.Max(
                    owner.minimumPanelHeight,
                    dragStartHeight - currentPointer.y + dragStartPointer.y
                );
                float heightChange = newHeight - dragStartHeight;

                targetPanel.SetSizeWithCurrentAnchors(
                    RectTransform.Axis.Vertical,
                    newHeight
                );

                targetPanel.anchoredPosition =
                    dragStartPanelPosition - new Vector2(0f,heightChange * 0.5f);

                owner.panelHeight = Mathf.RoundToInt(newHeight);
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate(targetPanel);
            }

            public void OnEndDrag(PointerEventData eventData)
            {
                dragging = false;
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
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
                    if (current.GetComponent<InputField>() != null )
                        return true;
                }

                return false;
            }

        }

    }
}