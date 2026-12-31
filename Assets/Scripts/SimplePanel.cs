using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


namespace ProceduralMeshes {
    public class SimplePanel : MonoBehaviour
    {

        private Vector2 referencePosition;
        public Color panelColour = new Color(0.15f, 0.15f, 0.15f, 0.5f);
        public Color textColour = Color.white;
        public float panelWidth;
        public void Initialize(string objectName, string message, Vector2 referencePosition, float panelWidth)
        {
            this.referencePosition = referencePosition;
            this.panelWidth = panelWidth;
            GenerateUI(objectName,message);
        }

        private void GenerateUI(string objectName, string message)
        {

            Transform oldPanel = transform.Find(objectName);

            if (oldPanel != null)
                Destroy(oldPanel.gameObject);

            GameObject panelObject = CreateUIObject(
                objectName,
                transform
            );

            RectTransform panelRect = panelObject.GetComponent<RectTransform>();

            panelRect.anchorMin = referencePosition;
            panelRect.anchorMax = referencePosition;
            panelRect.pivot = referencePosition;
            panelRect.anchoredPosition = referencePosition;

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

            ContentSizeFitter fitter = panelObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;  
            CreateText("WarningMessage", panelObject.transform, message,25,FontStyle.Bold,TextAnchor.MiddleCenter);   

        }


        private void CreateText(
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

            LayoutElement textLayoutElement = textObject.AddComponent<LayoutElement>();
            textLayoutElement.minWidth = panelWidth;
            textLayoutElement.preferredWidth = panelWidth;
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
