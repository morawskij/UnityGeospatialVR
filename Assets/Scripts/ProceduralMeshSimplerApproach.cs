using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json.Linq;

namespace ProceduralMeshes {

	[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
	public sealed class ProceduralMeshSimplerApproach : MonoBehaviour {

		public Camera mainCamera;
		public int deepestLevel;
		public int numberOfLevels;
		public List<int4> tileRanges;

		public string projectName = "Antarctica";
		public int projectNumberOfVersions;
		public string versionName = "Unnamed";
		public string versionPath = null;
		public float VE;

        public float speedFactor;
        public float verticalShift = 0f;
        public bool withRespectToZero = false;
        public float maxVE;
        public int maxZoomLevel;
		public int maxMaxZoomLevel;

		public List<int> textureOrder;
		public List<float> textureOpacities = new List<float>();
		[SerializeField] ExternalElevationLoader elevationLoader;

		NativeArray<float> roughTopography;
		ElevationMetadata elevationInfo;
		AllTexturesMetadata texturesInfo;
		CameraPositionBasedTiling meshTilingScheme;
		GameObject uiController;
		GameObject settingsUiController;
		GameObject textureGenerationWarningUI;
		GameObject welcomePanelUI;

		public Texture2D resizeCursor;
		public Texture2D resizeCursor90;
		public Texture2D grabCursor;
		public Texture2D dragCursor;
		public Texture2D binIcon;
		public Texture2D confirmChoiceTexture;
		public Texture2D denyChoiceTexture;
		int oldDeepestLevel = 0;
		int oldNumberOfLevels = 1;
		public List<bool> coverageMatrix;
		public List<int4> levelRanges;
		public List<int4> oldTileRanges = new List<int4>();		

		bool metadataLoaded = false;

		int DEMwidth;
		int DEMheight;
		float verticalScaleFactor;
		float zScaleFactor;
		public float overallScaleFactor;
		float midH;
		float hRange;
        int pyramidLevels;
		Mesh mesh;
		bool regenerationRequested;
		bool generationInProgress;
        List<int> texturePyramidLevels;
	    List<bool> textureVisibilityToggles = new List<bool>();
	    List<bool> trueVisibilityToggles = new List<bool>();
        List<string> textureNames;
		List<float4> textureScopes;
		List<float3> textureCenters;
        List<int> textureNumberOfBands;
		List<int> textureDisplayModes = new List<int>();
        public List<int3> textureBands;
		public List<int> textureOffsets = new List<int>();
		public List<int> textureGains = new List<int>();	
		public List<string> availablePseudocolorNames = new List<string> {"Greyscale", "Viridis", "Plasma", "Inferno", "Blue-White-Red"};
		public List<List<Color>> availablePseudocolorSteps =  new List<List<Color>>  {
				new List<Color> { new Color(0f,0f,0f,1f), new Color(1f,1f,1f,1f)},
				new List<Color> { new Color(0.266667f,0.003922f,0.329412f,1f), new Color(0.231373f,0.321569f,0.545098f,1f), new Color(0.129412f,0.568627f,0.549020f,1f), new Color(0.368627f,0.788235f,0.384314f,1f), new Color(0.992157f,0.905882f,0.145098f,1f) },
				new List<Color> { new Color(0.050980f,0.031373f,0.529412f,1f), new Color(0.494118f,0.011765f,0.658824f,1f), new Color(0.800000f,0.278431f,0.470588f,1f), new Color(0.972549f,0.584314f,0.250980f,1f), new Color(0.941176f,0.976471f,0.129412f,1f) },
				new List<Color> { new Color(0.000000f,0.000000f,0.015686f,1f), new Color(0.341176f,0.062745f,0.431373f,1f), new Color(0.737255f,0.215686f,0.329412f,1f), new Color(0.976471f,0.556863f,0.035294f,1f), new Color(0.988235f,1.000000f,0.643137f,1f) },
				new List<Color> { new Color(0.172549f,0.482353f,0.713725f,1f), new Color(0.670588f,0.850980f,0.913725f,1f), new Color(1.000000f,1.000000f,0.749020f,1f), new Color(0.992157f,0.682353f,0.380392f,1f), new Color(0.843137f,0.098039f,0.109804f,1f) }
			};

		public List<List<float>> availablePseudoColorStepPositions = new List<List<float>> { new List<float> {0f, 1f}, new List<float> {0f,0.25f,0.5f,0.75f, 1f}, new List<float> {0f,0.25f,0.5f,0.75f, 1f}, new List<float> {0f,0.25f,0.5f,0.75f, 1f}, new List<float> {0f,0.25f,0.5f,0.75f, 1f}};

		public List<bool> texturePseudocolorContinuous = new List<bool>();
		public List<List<int2>> textureBandRangeValues = new List<List<int2>>(); 
		public List<List<string>> textureBandNames = new List<List<string>>();
        public List<int> texturePseudocolorIndexes = new List<int>();
		int numberOfTextures;
		int maximumDescentLevel;
		Vector3 cameraPosition;
		Quaternion cameraRotation;
		TileFamily tileFamily;
		List<string> toBeRemoved = default;
		bool texturesMoreDetailedThanTopography;
		Dictionary<TileID,GameObject> tileObjects = new Dictionary<TileID,GameObject>();
		public GameObject nameVersionUICanvasObject;
		public GameObject warningMessageUICanvasObject;
		public List<Texture2D> iconTextures;

		public bool saveWhenClosing = true;

		void Start()
		{
			oldTileRanges.Add(new int4(0,0,0,0));
			elevationInfo = new ElevationMetadata();
			texturesInfo = new AllTexturesMetadata();		
			welcomePanelUI = CreateWelcomePanelUI();	
		}

		public GameObject CreateLayerUI(
			string projectName,
			List<int> textureOrder,
			List<bool> visibilityToggles,
			List<float> textureOpacities,
			List<string> textureNames,
			List<bool> coverageMatrix,
			int numberOfTextures,
			Camera mainCamera
			)
		{
			// Create the Canvas GameObject
			GameObject canvasObject = new GameObject("UI_Canvas");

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

			// Add LayerControllerUI
			LayerControllerUI layerUI =
				canvasObject.AddComponent<LayerControllerUI>();

			// Initialize it with your project data
			layerUI.Initialize(
				projectName,
				textureOrder,
				visibilityToggles,
				trueVisibilityToggles,
				textureOpacities,
				textureNames,
				textureScopes,
				textureCenters,
				coverageMatrix,
				numberOfTextures,
				VE,
				overallScaleFactor,
				mainCamera,
				resizeCursor,
				resizeCursor90,
				grabCursor,
				dragCursor,
				iconTextures, 
				textureBands,
				textureNumberOfBands,
				textureDisplayModes,
				textureOffsets,
				textureGains,
				textureBandRangeValues,
				availablePseudocolorNames,
				availablePseudocolorSteps,
				availablePseudoColorStepPositions,
				texturePseudocolorContinuous,
				texturePseudocolorIndexes,
				textureBandNames
			);

			return canvasObject;
		}

		#if UNITY_EDITOR
		private void OnEditorQuitting()
		{
			if (saveWhenClosing){
				SaveProjectMetadata();
			}

		}
		#endif

		private void OnApplicationQuit()
		{
			if (saveWhenClosing){
				SaveProjectMetadata();
			}
		}

		public void DefineNewProjectPath()
		{
			if (versionPath == null)
			{
				int versionInternalNumber = 1;
				while (File.Exists(Path.Combine("Projects", projectName, $"project_metadata_{versionInternalNumber:D3}.json"))){
					versionInternalNumber++;
				}
				versionPath = Path.Combine(
							"Projects",
							projectName,
							$"project_metadata_{versionInternalNumber:D3}.json"
						);				
			}
		}

		public void SaveProjectMetadata()
		{
			
			var textureNamesJson = new JArray();
			var textureOrderJson = new JArray();
			var textureOpacitiesJson = new JArray();
			var textureVisibilityTogglesJson = new JArray();
			var trueVisibilityTogglesJson = new JArray();
			var textureDisplayModesJson = new JArray();
			var textureBandsJson = new JArray();
			var textureOffsetsJson = new JArray();
			var textureGainsJson = new JArray();
			var texturePseudocolorContinuousJson = new JArray();
			var texturePseudocolorIndexesJson = new JArray();		
			var textureBandRangeValuesJson = new JArray();
			var textureBandNamesJson = new JArray();	

			for (int i = 0; i < numberOfTextures; i++)
			{
				textureNamesJson.Add(textureNames[i]);
				textureOrderJson.Add(textureOrder[i]);
				textureOpacitiesJson.Add(textureOpacities[i]);
				textureVisibilityTogglesJson.Add(textureVisibilityToggles[i]);
				trueVisibilityTogglesJson.Add(trueVisibilityToggles[i]);
				textureDisplayModesJson.Add(textureDisplayModes[i]);
				textureBandsJson.Add(textureBands[i].x);
				textureBandsJson.Add(textureBands[i].y);
				textureBandsJson.Add(textureBands[i].z);
				textureOffsetsJson.Add(textureOffsets[i]);
				textureGainsJson.Add(textureGains[i]);
				texturePseudocolorContinuousJson.Add(texturePseudocolorContinuous[i]);
				texturePseudocolorIndexesJson.Add(texturePseudocolorIndexes[i]);
				for (int j = 0; j < textureNumberOfBands[i]; j++)
				{
					textureBandNamesJson.Add(textureBandNames[i][j]);
					textureBandRangeValuesJson.Add(textureBandRangeValues[i][j].x);
					textureBandRangeValuesJson.Add(textureBandRangeValues[i][j].y);
				}
			}

			int numberOfPseudocolors = availablePseudocolorNames.Count;
			var numberOfPseudocolorStepsJson = new JArray();
			var availablePseudocolorNamesJson = new JArray();
			var availablePseudocolorStepsJson = new JArray();
			var availablePseudocolorStepPositionsJson = new JArray();
			int numberOfStops = default;

			for (int k = 0; k < numberOfPseudocolors; k++)
			{
				numberOfStops = availablePseudocolorSteps[k].Count;
				numberOfPseudocolorStepsJson.Add(numberOfStops);
				availablePseudocolorNamesJson.Add(availablePseudocolorNames[k]);
				for (int l = 0; l < numberOfStops; l++)
				{
					availablePseudocolorStepsJson.Add(new JObject{["r"] = availablePseudocolorSteps[k][l].r,["g"] = availablePseudocolorSteps[k][l].g,["b"] = availablePseudocolorSteps[k][l].b,["a"] = availablePseudocolorSteps[k][l].a});
					availablePseudocolorStepPositionsJson.Add(availablePseudoColorStepPositions[k][l]);
				}
			}

			var fileJson = new JObject
			{
				["versionName"] = versionName,
				["cameraPosition"] = new JArray(
					cameraPosition.x,
					cameraPosition.y,
					cameraPosition.z
				),
				["cameraRotation"] = new JArray(
					cameraRotation.x,
					cameraRotation.y,
					cameraRotation.z,
					cameraRotation.w
				),
				["speedFactor"] = speedFactor,
				["VE"] = VE,
				["verticalShift"] = verticalShift,
				["withRespectToZero"] = withRespectToZero,
				["maxVE"] = maxVE,
				["maxZoomLevel"] = maxZoomLevel,
				["textureNames"] = textureNamesJson,
				["textureOrder"] = textureOrderJson,
				["textureOpacities"] = textureOpacitiesJson,
				["textureVisibilityToggles"] = textureVisibilityTogglesJson,
				["trueVisibilityToggles"] = trueVisibilityTogglesJson,
				["textureDisplayModes"] = textureDisplayModesJson,
				["textureBands"] = textureBandsJson,
				["textureOffsets"] = textureOffsetsJson,
				["textureGains"] = textureGainsJson,
				["texturePseudocolorContinuous"] = texturePseudocolorContinuousJson,
				["texturePseudocolorIndexes"] = texturePseudocolorIndexesJson,
				["textureBandNames"] = textureBandNamesJson,
				["textureBandRangeValues"] = textureBandRangeValuesJson,
				["numberOfPseudocolors"] = numberOfPseudocolors,
				["numberOfPseudocolorSteps"] = numberOfPseudocolorStepsJson,
				["availablePseudocolorNames"] = availablePseudocolorNamesJson,
				["availablePseudocolorSteps"] = availablePseudocolorStepsJson,
				["availablePseudoColorStepPositions"] = availablePseudocolorStepPositionsJson
			};

			try
			{
				File.WriteAllText(versionPath, fileJson.ToString());
			}
			catch (Exception exception)
			{
				Debug.LogError($"Could not save project to '{versionPath}': {exception}");
			}			
		}

		public void LoadProjectMetadata(string path, int numberOfVersions)
		{
			Destroy(welcomePanelUI);
			projectNumberOfVersions = numberOfVersions;
			versionPath = path;
			elevationInfo.LoadMetadata(Path.Combine("Projects", projectName,"dem_metadata.json"));
			texturesInfo.LoadMetadataFolder(projectName);
			DEMwidth = elevationInfo.width;
			DEMheight = elevationInfo.height;
			midH = elevationInfo.mid_h;
			elevationLoader = new ExternalElevationLoader();
			roughTopography = elevationLoader.LoadTile(projectName,0,0,0,midH);
			hRange = elevationInfo.h_range;
			pyramidLevels = elevationInfo.pyramid_levels;
			texturePyramidLevels = texturesInfo.pyramidLevels;
			textureScopes = texturesInfo.textureScopes;
			textureNumberOfBands = texturesInfo.numberOfBands;
			numberOfTextures = texturesInfo.numberOfTextures;
			levelRanges = texturesInfo.levelRanges;
			coverageMatrix = texturesInfo.coverageMatrix;

			maxMaxZoomLevel = pyramidLevels-1;
			if (texturePyramidLevels != null) {
				foreach (int textureLevel in texturePyramidLevels) {
					maxMaxZoomLevel = Math.Max(maxMaxZoomLevel, textureLevel-1);
				}
			}

			/*string path = Path.Combine(
                        "Projects",
                        projectName,
                        $"project_metadata_{versionNumber}.json"
                    );*/			

			bool fileReadFailure = false;
			JObject fileJson = default;

			try
			{
				fileJson = JObject.Parse(File.ReadAllText(path));
			}
			catch
			{
				fileJson = null;
				fileReadFailure = true;		
			}

			if (fileReadFailure || !TryReadFiniteFloat(fileJson["speedFactor"], out float sF))
			{
				speedFactor = 1f;	
			}
			else
			{
				speedFactor = sF;
			}
			if (fileReadFailure || !TryReadFiniteFloat(fileJson["VE"], out float JVE))
			{
				VE = 1f;	
			}
			else
			{
				VE = JVE;
			}
			if (fileReadFailure || fileJson["withRespectToZero"]?.Type != JTokenType.Boolean)
			{
				withRespectToZero = false;
			}
			else
			{
				withRespectToZero = fileJson["withRespectToZero"].Value<bool>();
			}
			if (fileReadFailure || withRespectToZero || !TryReadFiniteFloat(fileJson["verticalShift"], out float JvS))
			{
				verticalShift = 0f;
			}
			else
			{
				verticalShift = JvS;		
			}
			if (fileReadFailure || !TryReadFiniteFloat(fileJson["maxVE"], out float JmVE))
			{
				maxVE = 100f;	
			}
			else
			{
				maxVE = JmVE;
			}
			if (fileReadFailure || fileJson["maxZoomLevel"]?.Type != JTokenType.Integer)
			{
				maxZoomLevel = maxMaxZoomLevel;
			}
			else
			{
				maxZoomLevel = fileJson["maxZoomLevel"].Value<int>();
			}

			maximumDescentLevel = maxZoomLevel + 1;
			texturesMoreDetailedThanTopography = maximumDescentLevel > pyramidLevels;
			overallScaleFactor = Mathf.Pow(2,maximumDescentLevel-5);
			verticalScaleFactor = overallScaleFactor / (Mathf.Pow(2,pyramidLevels+7)*elevationInfo.dem_resolution_x);
			zScaleFactor = elevationInfo.dem_resolution_y / elevationInfo.dem_resolution_x;
			mainCamera.GetComponent<SimpleMovement>().moveSensibility*=overallScaleFactor;

			textureOrder = Enumerable.Range(0, numberOfTextures).ToList();

			if (!fileReadFailure &&
				fileJson?["textureOrder"] is JArray textureOrderArray &&
				textureOrderArray.Count == numberOfTextures)
			{
				var parsedOrder = new List<int>(numberOfTextures);
				bool valid = true;

				foreach (JToken token in textureOrderArray)
				{
					if (token.Type != JTokenType.Integer ||
						!int.TryParse(token.ToString(), out int value) ||
						value < 0 ||
						value >= numberOfTextures)
					{
						valid = false;
						break;
					}

					parsedOrder.Add(value);
				}

				if (valid && parsedOrder.Distinct().Count() == numberOfTextures)
				{
					textureOrder = parsedOrder;
				}
			}

			if (fileReadFailure ||	fileJson?["textureNames"] is not JArray textureNamesArray)
			{
				textureNames = texturesInfo.textureNames;
			}
			else
			{
				textureNames = new List<string>();
				for (int i = 0; i < Math.Min(textureNamesArray.Count, numberOfTextures); i++)
				{
					textureNames.Add(textureNamesArray[i].Value<string>());
				}
				for (int i = 0; i < numberOfTextures-textureNamesArray.Count; i++)
				{
					textureNames.Add(texturesInfo.textureNames[i+textureNamesArray.Count]);
				}				
			}

			if (fileReadFailure ||	fileJson?["textureOpacities"] is not JArray textureOpacitiesArray)
			{
				textureOpacities.AddRange(Enumerable.Repeat(1f, numberOfTextures));
			}
			else
			{
				for (int i = 0; i < Math.Min(textureOpacitiesArray.Count, numberOfTextures); i++)
				{
					textureOpacities.Add(textureOpacitiesArray[i].Value<float>());
				}
				for (int i = 0; i < numberOfTextures-textureOpacitiesArray.Count; i++)
				{
					textureOpacities.Add(1f);
				}				
			}

			if (fileReadFailure ||	fileJson?["textureVisibilityToggles"] is not JArray textureVisibilityTogglesArray)
			{
				textureVisibilityToggles.AddRange(Enumerable.Repeat(true, numberOfTextures));
			}
			else
			{
				for (int i = 0; i < Math.Min(textureVisibilityTogglesArray.Count, numberOfTextures); i++)
				{
					textureVisibilityToggles.Add(textureVisibilityTogglesArray[i].Value<bool>());
				}
				for (int i = 0; i < numberOfTextures-textureVisibilityTogglesArray.Count; i++)
				{
					textureVisibilityToggles.Add(true);
				}				
			}

			if (fileReadFailure ||	fileJson?["trueVisibilityToggles"] is not JArray trueVisibilityTogglesArray)
			{
				trueVisibilityToggles.AddRange(Enumerable.Repeat(true, numberOfTextures));
			}
			else
			{
				for (int i = 0; i < Math.Min(trueVisibilityTogglesArray.Count, numberOfTextures); i++)
				{
					trueVisibilityToggles.Add(trueVisibilityTogglesArray[i].Value<bool>());
				}
				for (int i = 0; i < numberOfTextures-trueVisibilityTogglesArray.Count; i++)
				{
					trueVisibilityToggles.Add(true);
				}				
			}

			if (fileReadFailure ||	fileJson?["textureDisplayModes"] is not JArray textureDisplayModesArray)
			{
				for (int i = 0; i < numberOfTextures; i++)
				{
					textureDisplayModes.Add(textureNumberOfBands[i] > 2 ? 2 : 0);
				}	
			}
			else
			{
				for (int i = 0; i < Math.Min(textureDisplayModesArray.Count, numberOfTextures); i++)
				{
					textureDisplayModes.Add(textureDisplayModesArray[i].Value<int>());
				}
				for (int i = 0; i < numberOfTextures-textureDisplayModesArray.Count; i++)
				{
					textureDisplayModes.Add(0);
				}				
			}

			if (fileReadFailure ||	fileJson?["textureBands"] is not JArray textureBandsArray)
			{
				for (int i = 0; i < numberOfTextures; i++)
				{
					textureBands.Add(textureNumberOfBands[i] > 2 ? new int3(0,1,2) : new int3(0,0,0));
				}	
			}
			else
			{
				int texturesTakenCareOf = (int)(textureBandsArray.Count/3);
				for (int i = 0; i < Math.Min(texturesTakenCareOf, numberOfTextures); i++)
				{
					textureBands.Add(new int3(textureBandsArray[3*i].Value<int>(),textureBandsArray[3*i+1].Value<int>(),textureBandsArray[3*i+2].Value<int>()));
				}
				for (int i = 0; i < numberOfTextures-texturesTakenCareOf; i++)
				{
					textureBands.Add(textureNumberOfBands[i+texturesTakenCareOf] > 2 ? new int3(0,1,2) : new int3(0,0,0));
				}				
			}

			if (fileReadFailure ||	fileJson?["textureOffsets"] is not JArray textureOffsetsArray)
			{
				textureOffsets.AddRange(Enumerable.Repeat(0, numberOfTextures));
			}
			else
			{
				for (int i = 0; i < Math.Min(textureOffsetsArray.Count, numberOfTextures); i++)
				{
					textureOffsets.Add(textureOffsetsArray[i].Value<int>());
				}
				for (int i = 0; i < numberOfTextures-textureOffsetsArray.Count; i++)
				{
					textureOffsets.Add(0);
				}				
			}

			if (fileReadFailure ||	fileJson?["textureGains"] is not JArray textureGainsArray)
			{
				textureGains.AddRange(Enumerable.Repeat(0, numberOfTextures));
			}
			else
			{
				for (int i = 0; i < Math.Min(textureGainsArray.Count, numberOfTextures); i++)
				{
					textureGains.Add(textureGainsArray[i].Value<int>());
				}
				for (int i = 0; i < numberOfTextures-textureGainsArray.Count; i++)
				{
					textureGains.Add(0);
				}				
			}

			if (fileReadFailure ||	fileJson?["texturePseudocolorContinuous"] is not JArray texturePseudocolorContinuousArray)
			{
				texturePseudocolorContinuous.AddRange(Enumerable.Repeat(true, numberOfTextures));
			}
			else
			{
				for (int i = 0; i < Math.Min(texturePseudocolorContinuousArray.Count, numberOfTextures); i++)
				{
					texturePseudocolorContinuous.Add(texturePseudocolorContinuousArray[i].Value<bool>());
				}
				for (int i = 0; i < numberOfTextures-texturePseudocolorContinuousArray.Count; i++)
				{
					texturePseudocolorContinuous.Add(true);
				}				
			}

			if (fileReadFailure ||	fileJson?["texturePseudocolorIndexes"] is not JArray texturePseudocolorIndexesArray)
			{
				texturePseudocolorIndexes.AddRange(Enumerable.Repeat(0, numberOfTextures));
			}
			else
			{
				for (int i = 0; i < Math.Min(texturePseudocolorIndexesArray.Count, numberOfTextures); i++)
				{
					texturePseudocolorIndexes.Add(texturePseudocolorIndexesArray[i].Value<int>());
				}
				for (int i = 0; i < numberOfTextures-texturePseudocolorIndexesArray.Count; i++)
				{
					texturePseudocolorIndexes.Add(0);
				}				
			}

			if (fileReadFailure ||	fileJson?["textureBandNames"] is not JArray textureBandNamesArray)
			{
				for (int i = 0; i < numberOfTextures; i++)
				{
					textureBandNames.Add(new List<string>());
					for (int j = 1; j<=textureNumberOfBands[i]; j++)
					{
						textureBandNames[i].Add($"Band {j}");
					}					
				}
			}
			else
			{
				int i = -1;
				int j = 0;
				while (j + textureNumberOfBands[i + 1] <= textureBandNamesArray.Count)
				{
					i++;
					textureBandNames.Add(new List<string>());
					for (int k = 0; k<textureNumberOfBands[i]; k++)
					{
						textureBandNames[i].Add(textureBandNamesArray[j+k].Value<string>());
					}	
					j+=textureNumberOfBands[i];
					if (i == numberOfTextures - 1)
					{
						break;
					}
				}
				int casesHandled = textureBandNames.Count;
				for (int l = 0; l < numberOfTextures - casesHandled; l++)
				{
					textureBandNames.Add(new List<string>());
					for (int m = 1; m<=textureNumberOfBands[l+casesHandled]; m++)
					{
						textureBandNames[l+casesHandled].Add($"Band {m}");
					}	
				}				
			}

			if (fileReadFailure ||	fileJson?["textureBandRangeValues"] is not JArray textureBandRangeValuesArray)
			{
				for (int i = 0; i < numberOfTextures; i++)
				{
					textureBandRangeValues.Add(new List<int2>());
					for (int j = 1; j<=textureNumberOfBands[i]; j++)
					{
						textureBandRangeValues[i].Add(new int2(0,255));
					}					
				}
			}
			else
			{
				int i = -1;
				int j = 0;
				while (j + textureNumberOfBands[i + 1]*2 <= textureBandRangeValuesArray.Count)
				{
					i++;
					textureBandRangeValues.Add(new List<int2>());
					for (int k = 0; k < textureNumberOfBands[i]; k++)
					{
						textureBandRangeValues[i].Add(new int2(textureBandRangeValuesArray[j+2*k].Value<int>(),textureBandRangeValuesArray[j+2*k+1].Value<int>()));
					}
					j+=2*textureNumberOfBands[i];
					if (i == numberOfTextures - 1)
					{
						break;
					}
				}
				int casesHandled = textureBandRangeValues.Count;
				for (int l = 0; l < numberOfTextures - casesHandled; l++)
				{
					textureBandRangeValues.Add(new List<int2>());
					for (int m = 1; m<=textureNumberOfBands[l+casesHandled]; m++)
					{
						textureBandRangeValues[l+casesHandled].Add(new int2(0,255));
					}	
				}				
			}

			int numberOfPseudocolors = default;

			if (!fileReadFailure && fileJson["numberOfPseudocolors"]?.Type == JTokenType.Integer && fileJson?["numberOfPseudocolorSteps"] is JArray numberOfPseudocolorStepsArray && fileJson?["availablePseudocolorSteps"] is JArray availablePseudocolorStepsArray && fileJson?["availablePseudoColorStepPositions"] is JArray availablePseudocolorStepPositionsArray)
			{
				numberOfPseudocolors = fileJson["numberOfPseudocolors"].Value<int>();
				if (numberOfPseudocolorStepsArray.Count == numberOfPseudocolors)
				{
					int totalStepCount = 0;
					for (int i = 0; i < numberOfPseudocolors; i++)
					{
						totalStepCount += numberOfPseudocolorStepsArray[i].Value<int>();
					}
					if (availablePseudocolorStepsArray.Count == totalStepCount && availablePseudocolorStepPositionsArray.Count == totalStepCount)
					{
						List<List<Color>> tentativeNewPseudocolorSteps = new List<List<Color>>();
						List<List<float>> tentativeNewPseudocolorStepPositions = new List<List<float>>();
						int stepIterator = 0;
						bool successfulPseudocolorInformationRetrieval = true;
						for (int j = 0; j < numberOfPseudocolors; j++)
						{
							tentativeNewPseudocolorSteps.Add(new List<Color>());
							tentativeNewPseudocolorStepPositions.Add(new List<float>());
							for (int k = 0; k < numberOfPseudocolorStepsArray[j].Value<int>(); k++)
							{
								if (availablePseudocolorStepsArray[stepIterator] is not JObject colorJson ||
									!TryReadFiniteFloat(colorJson["r"], out float r) ||
									!TryReadFiniteFloat(colorJson["g"], out float g) ||
									!TryReadFiniteFloat(colorJson["b"], out float b) ||
									!TryReadFiniteFloat(colorJson["a"], out float a))
								{
									successfulPseudocolorInformationRetrieval = false;
									break;
								}
								else
								{
									tentativeNewPseudocolorSteps[j].Add(new Color(r,g,b,a));									
								}
								tentativeNewPseudocolorStepPositions[j].Add(availablePseudocolorStepPositionsArray[stepIterator].Value<float>());
								stepIterator++;
								}
							if (!successfulPseudocolorInformationRetrieval)
							{
								break;
							}
						}
						if (successfulPseudocolorInformationRetrieval)
						{
							availablePseudocolorSteps = tentativeNewPseudocolorSteps;
							availablePseudoColorStepPositions = tentativeNewPseudocolorStepPositions;											
						}
					}
				}
			}

			if (fileReadFailure || fileJson["cameraPosition"] is not JArray cameraPositionArray)
			{
				mainCamera.transform.position = new Vector3(5f,20f,-18f)*overallScaleFactor/128f;		
			}
			else
			{
				mainCamera.transform.position = new Vector3(cameraPositionArray[0].Value<float>(),cameraPositionArray[1].Value<float>(),cameraPositionArray[2].Value<float>());
			}
			if (fileReadFailure || fileJson["cameraRotation"] is not JArray cameraRotationArray)
			{
				mainCamera.transform.rotation = mainCamera.transform.rotation = Quaternion.Euler(30f, 13f, 0f);			
			}
			else
			{
				mainCamera.transform.rotation = new Quaternion(cameraRotationArray[0].Value<float>(),cameraRotationArray[1].Value<float>(),cameraRotationArray[2].Value<float>(),cameraRotationArray[3].Value<float>());
			}

			cameraPosition = mainCamera.transform.position;
			cameraRotation = mainCamera.transform.rotation;

			textureCenters = DetermineTextureCenters();
			uiController = CreateLayerUI(projectName, textureOrder, textureVisibilityToggles, textureOpacities, textureNames, coverageMatrix, numberOfTextures, mainCamera);
			settingsUiController = CreateSettingsUI();
			metadataLoaded = true;
			regenerationRequested = true;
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

		public GameObject CreateWelcomePanelUI()
		{
			// Create the Canvas GameObject
			GameObject canvasObject = new GameObject("UI_Canvas_Welcome");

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

			WelcomePanelUI welcomeUI =
				canvasObject.AddComponent<WelcomePanelUI>();

			// Initialize it with your project data
			welcomeUI.Initialize(this);

			return canvasObject;
		}
		public void CreateVersionManagerUI(VerticalExaggerationUI verticalExaggerationUI)
		{
			// Create the Canvas GameObject
			GameObject versionManagerUICanvasObject = new GameObject("UI_Canvas_Version_manager");

			// Add Canvas
			Canvas canvas = versionManagerUICanvasObject.AddComponent<Canvas>();

			// Configure Canvas
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 15;

			// Add CanvasScaler
			CanvasScaler scaler = versionManagerUICanvasObject.AddComponent<CanvasScaler>();

			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1920, 1080);
			scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			scaler.matchWidthOrHeight = 0.5f;

			// Add GraphicRaycaster
			versionManagerUICanvasObject.AddComponent<GraphicRaycaster>();

			VersionManagerUI versionManagerUI =
				versionManagerUICanvasObject.AddComponent<VersionManagerUI>();

			// Initialize it with your project data
			versionManagerUI.Initialize(versionPath, binIcon, verticalExaggerationUI, this);
		}

		public void CreateWarningPanelUI(string warningMessage, bool possibleToMoveOn, Action<bool> onClose)
		{
			// Create the Canvas GameObject
			warningMessageUICanvasObject = new GameObject("UI_Canvas_Warning_Message");

			// Add Canvas
			Canvas canvas = warningMessageUICanvasObject.AddComponent<Canvas>();

			// Configure Canvas
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 20;

			// Add CanvasScaler
			CanvasScaler scaler = warningMessageUICanvasObject.AddComponent<CanvasScaler>();

			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1920, 1080);
			scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			scaler.matchWidthOrHeight = 0.5f;

			// Add GraphicRaycaster
			warningMessageUICanvasObject.AddComponent<GraphicRaycaster>();

			WarningPanelUI warningMessageUI =
				warningMessageUICanvasObject.AddComponent<WarningPanelUI>();

			// Initialize it with your project data
			warningMessageUI.Initialize(warningMessage, possibleToMoveOn, this, confirmChoiceTexture, denyChoiceTexture, onClose);
		}

		public void CreateNameVersionUI(bool branching)
		{
			// Create the Canvas GameObject
			nameVersionUICanvasObject = new GameObject("UI_Canvas_Name_Version");

			// Add Canvas
			Canvas canvas = nameVersionUICanvasObject.AddComponent<Canvas>();

			// Configure Canvas
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 15;

			// Add CanvasScaler
			CanvasScaler scaler = nameVersionUICanvasObject.AddComponent<CanvasScaler>();

			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1920, 1080);
			scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			scaler.matchWidthOrHeight = 0.5f;

			// Add GraphicRaycaster
			nameVersionUICanvasObject.AddComponent<GraphicRaycaster>();

			NameVersionUI versionNameUI =
				nameVersionUICanvasObject.AddComponent<NameVersionUI>();

			// Initialize it with your project data
			versionNameUI.Initialize(versionName, branching, settingsUiController, this);
		}

		public GameObject CreateSettingsUI()
		{
			// Create the Canvas GameObject
			GameObject canvasObject = new GameObject("UI_Canvas_Right");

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

			VerticalExaggerationUI settingsUI =
				canvasObject.AddComponent<VerticalExaggerationUI>();

			// Initialize it with your project data
			settingsUI.Initialize(VE, speedFactor, withRespectToZero, maxVE, maxZoomLevel, maximumDescentLevel, versionName, projectNumberOfVersions, this);

			return canvasObject;
		}

		public GameObject CreateTextureGenerationWarningUI()
		{
			// Create the Canvas GameObject
			GameObject canvasObject = new GameObject("UI_Canvas_Texture_Warning");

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

			SimplePanel warningPanel =
				canvasObject.AddComponent<SimplePanel>();

			// Initialize it with your project data
			warningPanel.Initialize("TextureWarningPanel","Texture update in progress, camera movement may lag.", new Vector2(0.95f,0.05f), 350f);

			return canvasObject;
		}


		void Update () {
			if (!metadataLoaded)
				return;
			if (settingsUiController.GetComponent<VerticalExaggerationUI>().ReportVEChanged())
			{
				VE = settingsUiController.GetComponent<VerticalExaggerationUI>().GetVEValue();
				withRespectToZero = settingsUiController.GetComponent<VerticalExaggerationUI>().GetWithRespectToZeroValue();
				verticalShift = GetVerticalShift();
				foreach (TileID key in tileObjects.Keys)
				{
					tileObjects[key].transform.localScale = new Vector3(1f, VE, 1f);
					tileObjects[key].transform.position = new Vector3(0f, verticalShift, 0f);
				}				
			}
			if (settingsUiController.GetComponent<VerticalExaggerationUI>().ReportSpeedFactorChanged())
			{
				speedFactor = settingsUiController.GetComponent<VerticalExaggerationUI>().GetSpeedFactorValue();
				mainCamera.GetComponent<SimpleMovement>().UpdateSpeedFactor(speedFactor);
			}
			if (settingsUiController.GetComponent<VerticalExaggerationUI>().ReportMaxZoomLevelChanged())
			{
				maxZoomLevel = settingsUiController.GetComponent<VerticalExaggerationUI>().GetMaxZoomLevelValue();
				regenerationRequested = true;
			}
			if (uiController.GetComponent<LayerControllerUI>().ReportTextureInfoChanged())
			{
				if (uiController.GetComponent<LayerControllerUI>().ReportTextureToggleChanged())
				{
					regenerationRequested = true;
				}	
				List<TileID> currentlyAvailableKeys = new List<TileID>(tileObjects.Keys);
				StartCoroutine(TextureUpdate(currentlyAvailableKeys));		
			}
			else
			{
				if (!regenerationRequested || generationInProgress) {
					if (mainCamera.transform.position != cameraPosition)
					{
						cameraPosition = mainCamera.transform.position;
						regenerationRequested = true;
					}
					else if (mainCamera.transform.rotation != cameraRotation)
					{
						cameraRotation = mainCamera.transform.rotation;
						regenerationRequested = true;
					}
					return;
				}
				regenerationRequested = false;
				

				generationInProgress = true;
				StartCoroutine(GenerateMeshWhenTilesAreLoaded());				
			}			
		}

		float GetVerticalShift()
		{
			if (withRespectToZero)
			{
				return 0f;
			}
			else
			{
				float roughMidPointX = ((float)tileRanges[0].z+(float)tileRanges[0].x)/Mathf.Pow(2,deepestLevel+1);
				float roughMidPointZ = zScaleFactor*((float)tileRanges[0].w+(float)tileRanges[0].y)/Mathf.Pow(2,deepestLevel+1);
				float roughMidPointY = GetHeightAt(roughMidPointX,roughMidPointZ);
				return roughMidPointY*(1f-VE);				
			}
		}

		IEnumerator TextureUpdate(List<TileID> currentlyAvailableKeys)
		{
			if (textureGenerationWarningUI == null)
				textureGenerationWarningUI = CreateTextureGenerationWarningUI();
			tileFamily.ChangeTextures(textureOrder,textureOpacities,textureVisibilityToggles);

			foreach (TileID key in currentlyAvailableKeys)
			{
				if (tileObjects.ContainsKey(key))
				{
					Material sourceMaterial = GetComponent<MeshRenderer>().sharedMaterial;
					MeshRenderer tileRenderer = tileObjects[key].GetComponent<MeshRenderer>();
					Material tileMaterial = new Material(sourceMaterial);
					tileMaterial.mainTexture = tileFamily.LoadTileTexture(key.x, key.z, key.level);
					tileRenderer.sharedMaterial = tileMaterial;					
				}
				yield return null;
			}				
			Destroy(textureGenerationWarningUI);
		}
		IEnumerator GenerateMeshWhenTilesAreLoaded () {
			List<int4> levelRangesToBePassed = DetermineLevelRanges();
			meshTilingScheme = new CameraPositionBasedTiling(mainCamera, zScaleFactor, maximumDescentLevel, midH, hRange, roughTopography, overallScaleFactor, verticalScaleFactor*VE, levelRangesToBePassed, verticalShift);
			meshTilingScheme.DetermineTileRanges();
			numberOfLevels = meshTilingScheme.numberOfLevels;
			deepestLevel = meshTilingScheme.deepestLevel;
			tileRanges = new List<int4>(meshTilingScheme.tileRanges.GetRange(0,numberOfLevels));
			var nextTileFamily = new TileFamily(deepestLevel, numberOfLevels, new List<int4>(tileRanges.GetRange(0,numberOfLevels)), oldDeepestLevel, oldNumberOfLevels, new List<int4>(oldTileRanges.GetRange(0,oldNumberOfLevels)), midH, hRange, overallScaleFactor, zScaleFactor, projectName, elevationLoader, verticalScaleFactor, numberOfTextures, textureOrder, textureOpacities, pyramidLevels, texturePyramidLevels, textureVisibilityToggles, textureBands, textureOffsets, textureGains, textureBandRangeValues, textureDisplayModes, availablePseudocolorSteps, availablePseudoColorStepPositions, texturePseudocolorContinuous, texturePseudocolorIndexes);
			toBeRemoved = nextTileFamily.GenerateTileMeshes();
			tileFamily = nextTileFamily;
			Material sourceMaterial = GetComponent<MeshRenderer>().sharedMaterial;
			foreach (int i in Enumerable.Range(0, tileFamily.TileMeshes.Count))
			{
				GameObject tileObject = new GameObject(tileFamily.TileMeshes[i].name);
				TileID key = new TileID(tileFamily.TileMeshes[i].name);
				tileObjects.Add(key,tileObject);
				tileObject.transform.SetParent(transform, false);
				tileObject.AddComponent<MeshFilter>().sharedMesh = tileFamily.TileMeshes[i];
				MeshRenderer tileRenderer = tileObject.AddComponent<MeshRenderer>();
				if (sourceMaterial != null) {
					Material tileMaterial = new Material(sourceMaterial);
					tileMaterial.mainTexture = tileFamily.TileTextures[i];
					tileRenderer.sharedMaterial = tileMaterial;
				}			
				tileObjects[key].transform.localScale = new Vector3(1f, VE, 1f);	
				tileObjects[key].transform.position = new Vector3(0f, verticalShift, 0f);
				yield return null;
			}
			ReleaseCurrentTileAssets();		
			generationInProgress = false;	
			oldDeepestLevel = deepestLevel;
			oldNumberOfLevels = numberOfLevels;
			oldTileRanges = new List<int4>(tileRanges.GetRange(0,numberOfLevels));
		}

		List<float3> DetermineTextureCenters()
		{
			List<float3> toReturn = new List<float3>();
			for (int i=0; i<numberOfTextures; i++)
			{
				float x = (textureScopes[i].x+textureScopes[i].z)/2;
				float z = zScaleFactor*(textureScopes[i].y+textureScopes[i].w)/2;
				float y = GetHeightAt(x,z);
				toReturn.Add(new float3 (x,y,z));
			} 
			return toReturn;
		}

        public float GetHeightAt(float x, float z)
        {
            if (x<0f || x>1f || z<0f || z > zScaleFactor)
            {
                return 0f;
            }
            else
            {
                return verticalScaleFactor*(roughTopography[257*(int)(256*z/zScaleFactor)+(int)(256*x)]-midH);
            }
        }		

		List<int4> DetermineLevelRanges()
		{
			if (maxZoomLevel < pyramidLevels - 1)
			{
				maximumDescentLevel = maxZoomLevel + 1;
				return new List<int4>(levelRanges.GetRange(0,maximumDescentLevel));
			}
			else if (!texturesMoreDetailedThanTopography)
			{
				maximumDescentLevel = pyramidLevels;
				return levelRanges;
			}
			else
			{
				bool revisionRequested = false;
				maximumDescentLevel = pyramidLevels;
				for (int i=0; i<numberOfTextures; i++)
				{
					if (!textureVisibilityToggles[i])
					{
						revisionRequested = true;
					}
					else
					{
						maximumDescentLevel = (int)Math.Max(maximumDescentLevel,texturePyramidLevels[i]);
					}
				}
				maximumDescentLevel = (int)Math.Min(maximumDescentLevel,maxZoomLevel+1);
				if (revisionRequested)
				{
					List<int4> relevantRanges = new List<int4>(levelRanges.GetRange(0,pyramidLevels));
					for(int j=pyramidLevels; j<maximumDescentLevel; j++)
					{
						int relevantPower = (int)Math.Pow(2,j);
						for(int k=0; k<numberOfTextures; k++)
						{
							if (textureVisibilityToggles[k])
							{
								
								int4 myScope = new int4((int)(textureScopes[k].x*relevantPower),(int)(textureScopes[k].y*relevantPower),(int)Math.Ceiling(textureScopes[k].z*relevantPower),(int)Math.Ceiling(textureScopes[k].w*relevantPower));
								if (relevantRanges.Count< j + 1)
								{
									relevantRanges.Add(myScope);
								}
								else
								{
									relevantRanges[j] = new int4((int)Math.Min(relevantRanges[j].x,myScope.x),(int)Math.Min(relevantRanges[j].y,myScope.y),(int)Math.Max(relevantRanges[j].z,myScope.z),(int)Math.Max(relevantRanges[j].w,myScope.w));
								}
							}
						}
					}
					return relevantRanges;
				}
				else
				{
					return levelRanges;
				}				
			}
		}
		void ReleaseCurrentTileAssets () {
			foreach (string fakeKey in toBeRemoved) {
				TileID key = new TileID(fakeKey);
				RemoveTile(key);
			}
		}

		void OnDestroy () {
			ReleaseCurrentTileAssets();
			if (roughTopography.IsCreated) {
				roughTopography.Dispose();
			}
		}
		public struct TileID {
		    public int level;
			public int x;
			public int z;

			public int hole0;
			public int hole1;
			public int hole2;
			public int hole3;
			public TileID(string levelxz)
			{
				string[] separateLevelXZ = levelxz.Split("/"); 
				this.level = int.Parse(separateLevelXZ[0]);
				this.x = int.Parse(separateLevelXZ[1]);
				this.z = int.Parse(separateLevelXZ[2]);
				this.hole0 = int.Parse(separateLevelXZ[3]);
				this.hole1 = int.Parse(separateLevelXZ[4]);
				this.hole2 = int.Parse(separateLevelXZ[5]);
				this.hole3 = int.Parse(separateLevelXZ[6]);
			}
		}

		public void RemoveTile(TileID id)
		{
			if (tileObjects.TryGetValue(id, out GameObject tile))
			{
				tileObjects.Remove(id);
				MeshRenderer tileRenderer = default;
				if (tile != null)
					tileRenderer = tile.GetComponent<MeshRenderer>();
					if (tileRenderer != null && tileRenderer.sharedMaterial != null) {
						Destroy(tileRenderer.sharedMaterial);
					}
					Destroy(tile);
			}
		}
	}
}