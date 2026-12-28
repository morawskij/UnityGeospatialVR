using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;


namespace ProceduralMeshes {
    public class SimpleMovement : MonoBehaviour
    {

        public float moveSensibility = 0.04f;
        public float rotationSensibility = 0.1f;
        public float speedFactor;
        public InputAction moveAction;
        public InputAction rotateYAction;
        public InputAction rotateXAction;
        public InputAction screenshotAction;
        public ProceduralMeshSimplerApproach terrain;
        private Vector3 moveInput;
        private float rotateY;
        private float rotateX;
        private float pitch;
        private float yaw;
        private bool movementSpeedCorrected = false;
        private UnityEngine.UI.Image screenshotFlash;
        private Coroutine screenshotFlashRoutine;
        private GameObject screenshotInfoUI;
        private int remainingScreenshotInfoLifetime;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            pitch = transform.eulerAngles.x;
            yaw = transform.eulerAngles.y;
        }

        void OnEnable()
        {
            moveAction.Enable();
            rotateXAction.Enable();
            rotateYAction.Enable();
            screenshotAction.Enable();
        }

        // Update is called once per frame
        void Update()
        {
            pitch = transform.eulerAngles.x;
            yaw = transform.eulerAngles.y;
            EventSystem eventSystem = EventSystem.current;
            GameObject selectedObject = eventSystem != null
                ? eventSystem.currentSelectedGameObject
                : null;

            if (selectedObject != null &&
                selectedObject.GetComponentInParent<InputField>() != null)
            {
                return;
            }            
            moveInput = moveAction.ReadValue<Vector3>();
            transform.Translate(moveInput * (moveSensibility*speedFactor/Mathf.Pow(2,terrain.deepestLevel)), Space.Self);
            rotateX = rotateXAction.ReadValue<float>();
            rotateY = rotateYAction.ReadValue<float>();

            pitch = Mathf.Repeat(pitch + rotateX * rotationSensibility, 360f);
            yaw = Mathf.Repeat(yaw + rotateY * rotationSensibility, 360f);

            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

            if (screenshotAction.WasPressedThisFrame())
            {
                TakeScreenshot();
            }

            if (screenshotInfoUI != null)
            {
                remainingScreenshotInfoLifetime--;
                if (remainingScreenshotInfoLifetime <= 0)
                {
                    Destroy(screenshotInfoUI);
                }
            }
        }

        public void UpdateSpeedFactor(float newSpeedFactor)
        {
            speedFactor = newSpeedFactor;
        }

        private void TakeScreenshot()
        {
            string directory = "Screenshots";
            Directory.CreateDirectory(directory);

            string filename = $"Screenshot_{DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}.png";
            string path = Path.Combine(directory, filename);

            if (screenshotFlash == null)
                CreateScreenshotFlash();

            ScreenCapture.CaptureScreenshot(path);
            Debug.Log($"Screenshot saved to: {path}");

            if (screenshotFlashRoutine != null)
                StopCoroutine(screenshotFlashRoutine);

            screenshotFlashRoutine = StartCoroutine(ShowScreenshotFlash());
            screenshotInfoUI = CreateScreenshotInformingUI(path);
            remainingScreenshotInfoLifetime = 700;
        }

        private void CreateScreenshotFlash()
        {
            GameObject canvasObject = new GameObject("ScreenshotFlashCanvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32767;

            GameObject flashObject = new GameObject(
                "ScreenshotFlash",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(UnityEngine.UI.Image)
            );
            flashObject.transform.SetParent(canvas.transform, false);

            RectTransform rect = flashObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            screenshotFlash = flashObject.GetComponent<UnityEngine.UI.Image>();
            screenshotFlash.color = Color.clear;
            screenshotFlash.raycastTarget = false;
        }

        private IEnumerator ShowScreenshotFlash()
        {
            yield return new WaitForEndOfFrame();
            yield return null;

            const float fadeInDuration = 0.04f;
            const float totalDuration = 0.22f;
            const float peakAlpha = 0.8f;

            float elapsed = 0f;

            while (elapsed < totalDuration)
            {
                elapsed += Time.unscaledDeltaTime;

                float alpha = elapsed < fadeInDuration
                    ? Mathf.Lerp(0f, peakAlpha, elapsed / fadeInDuration)
                    : Mathf.Lerp(
                        peakAlpha,
                        0f,
                        (elapsed - fadeInDuration) / (totalDuration - fadeInDuration)
                    );

                screenshotFlash.color = new Color(1f, 1f, 1f, alpha);
                yield return null;
            }

            screenshotFlash.color = Color.clear;
            screenshotFlashRoutine = null;
        }

		public GameObject CreateScreenshotInformingUI(string path)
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
			infoPanel.Initialize("ScreenshotInfoPanel", $"Screenshot saved to {path}", new Vector2(0.95f,0.05f), 900f);

			return canvasObject;
		}

    }
}