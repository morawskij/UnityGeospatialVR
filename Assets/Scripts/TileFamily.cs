using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace ProceduralMeshes {
    public class TileFamily
    {
        int deepestLevel;
		int numberOfLevels;
        int pyramidLevels;
        List<int4> tileRanges;
        int oldDeepestLevel;
		int oldNumberOfLevels;
        List<int4> oldTileRanges;
        List<Mesh> tileMeshes;
        List<Texture2D> tileTextures;
        List<int3> textureBands;
        List<int> textureOffsets;
        List<int> textureGains;
        List<int> textureDisplayModes;
        List<List<int2>> textureBandRangeValues;
		List<List<Color>> availablePseudocolorSteps;
		List<List<float>> availablePseudoColorStepPositions;
        List<int> texturePseudocolorIndexes;
		List<bool> texturePseudocolorContinuous;
        string projectName;
        ExternalElevationLoader elevationLoader;
        int numberOfTextures;
		List<int> textureOrder;
		List<float> textureOpacities;
        List<int> texturePyramidLevels;
        List<bool> textureVisibilityToggles;
		float midH;
		float hRange;
		float zScaleFactor;
        float verticalScaleFactor;
        float overallScaleFactor;
        public TileFamily(int deepestLevel, int numberOfLevels, List<int4> tileRanges, int oldDeepestLevel, int oldNumberOfLevels, List<int4> oldTileRanges, float midH, float hRange, float overallScaleFactor, float zScaleFactor, string projectName, ExternalElevationLoader elevationLoader, float verticalScaleFactor, int numberOfTextures, List<int> textureOrder, List<float> textureOpacities, int pyramidLevels, List<int> texturePyramidLevels, List<bool> textureVisibilityToggles, List<int3> textureBands, List<int> textureOffsets, List<int> textureGains, List<List<int2>> textureBandRangeValues, List<int> textureDisplayModes, List<List<Color>> availablePseudocolorSteps, List<List<float>> availablePseudocolorStepPositions, List<bool> texturePseudocolorContinuous, List<int> texturePseudocolorIndexes)
        {
            this.deepestLevel = deepestLevel;
            this.numberOfLevels = numberOfLevels;
            this.tileRanges = tileRanges;
            this.oldDeepestLevel = oldDeepestLevel;
            this.oldNumberOfLevels = oldNumberOfLevels;
            this.oldTileRanges = oldTileRanges;
            this.midH = midH;
            this.hRange = hRange;
            this.overallScaleFactor = overallScaleFactor;
            this.zScaleFactor = zScaleFactor;
            this.verticalScaleFactor = verticalScaleFactor;
            this.projectName = projectName;
            this.elevationLoader = elevationLoader;
            this.tileMeshes = new List<Mesh>();
            this.tileTextures = new List<Texture2D>();
            this.numberOfTextures = numberOfTextures;
            this.textureOrder = textureOrder;
            this.textureOpacities = textureOpacities;
            this.pyramidLevels = pyramidLevels;
            this.texturePyramidLevels = texturePyramidLevels;
            this.textureVisibilityToggles = textureVisibilityToggles;
            this.textureBands = textureBands;
            this.textureOffsets = textureOffsets;
            this.textureGains = textureGains;
            this.textureBandRangeValues = textureBandRangeValues;
            this.textureDisplayModes = textureDisplayModes;
            this.availablePseudocolorSteps = availablePseudocolorSteps;
            this.availablePseudoColorStepPositions = availablePseudocolorStepPositions;
            this.texturePseudocolorContinuous = texturePseudocolorContinuous;
            this.texturePseudocolorIndexes = texturePseudocolorIndexes;
        }

        public void ChangeTextures(List<int> textureOrder, List<float> textureOpacities, List<bool> textureVisibilityToggles)
        {
            this.textureOrder = textureOrder;
            this.textureOpacities = textureOpacities;
            this.textureVisibilityToggles = textureVisibilityToggles;
        }
        public void GetUnifiedRanges()
        {
            if (oldDeepestLevel > deepestLevel)
            {
                tileRanges.InsertRange(0,Enumerable.Repeat(new int4(0,0,0,0),oldDeepestLevel-deepestLevel));
            }
            else
            {
                oldTileRanges.InsertRange(0,Enumerable.Repeat(new int4(0,0,0,0),deepestLevel-oldDeepestLevel));
            }
            if(oldDeepestLevel-oldNumberOfLevels > deepestLevel - numberOfLevels)
            {
                oldTileRanges.AddRange(Enumerable.Repeat(new int4(0,0,0,0),oldDeepestLevel-deepestLevel-oldNumberOfLevels+numberOfLevels));
            }
            else
            {
                tileRanges.AddRange(Enumerable.Repeat(new int4(0,0,0,0),deepestLevel-oldDeepestLevel-numberOfLevels+oldNumberOfLevels));
            }
        }

        public List<string> GenerateTileMeshes()
        {
            GetUnifiedRanges();
            List<string> toBeRemoved = new List<string>();
            if (elevationLoader == null)
            {
                throw new InvalidOperationException("An ExternalElevationLoader is required.");
            }
            var work = new List<TileWork>();
            int4 innerRange = default;
            int4 oldInnerRange = default;
            for (int level = 0; level <tileRanges.Count; level++)
            {
                int4 newRange = tileRanges[level];
                int4 oldRange = oldTileRanges[level];
                int4 range = new int4((int)Math.Min(newRange.x,oldRange.x),(int)Math.Min(newRange.y,oldRange.y),(int)Math.Max(newRange.z,oldRange.z),(int)Math.Max(newRange.w,oldRange.w));
                int demLevel = (int)Math.Max(oldDeepestLevel,deepestLevel) - level;
                int levelExcess = (int)Math.Max(0,demLevel-pyramidLevels+1);
                int referencePower = (int)Math.Pow(2,levelExcess);
                List<int2> fortheLoop = new List<int2>();
                List<int> sharedElevationCounters = new List<int>();
                sharedElevationCounters.Add(0);
                int sharedElevationIterator = 0;
                int x = range.x;
                int z = range.y;
                int z0 = range.y;
                int2 limiters = default;
                while (x < range.z)
                {
                    while (z < range.w)
                    {
                        int2 currentCoords = new int2((int)Math.Floor((float)x/(float)referencePower), (int)Math.Floor((float)z/(float)referencePower));
                        limiters = new int2((int)Math.Min(referencePower*(currentCoords.x+1),range.z),(int)Math.Min(referencePower*(currentCoords.y+1),range.w));
                        sharedElevationIterator++;
                        sharedElevationCounters.Add(0);
                        for (int i=x; i<limiters.x; i++)
                        {
                            for (int j=z; j<limiters.y; j++)
                            {
                                fortheLoop.Add(new int2(i,j));
                                sharedElevationCounters[sharedElevationIterator]++;
                            }   
                        }
                        z=limiters.y;
                    }
                    x=limiters.x;
                    z=z0;
                }
                int tileCounterForShared = 0;
                sharedElevationIterator = 0;
                NativeArray<float> elevation = default;
                foreach (int2 tileCoords in fortheLoop){
                    x = tileCoords.x;
                    z = tileCoords.y;
                    bool isNew = BelongsToLevel(x, z, newRange, innerRange);
                    bool isOld = BelongsToLevel(x, z, oldRange, oldInnerRange);
                    int4 holesNew = new int4(GetFromBool(InnerIsInside(2*x, 2*z, innerRange)), GetFromBool(InnerIsInside(2*x+1, 2*z, innerRange)), GetFromBool(InnerIsInside(2*x, 2*z+1, innerRange)), GetFromBool(InnerIsInside(2*x+1, 2*z+1, innerRange)));
                    int4 holesOld = new int4(GetFromBool(InnerIsInside(2*x, 2*z, oldInnerRange)), GetFromBool(InnerIsInside(2*x+1, 2*z, oldInnerRange)), GetFromBool(InnerIsInside(2*x, 2*z+1, oldInnerRange)), GetFromBool(InnerIsInside(2*x+1, 2*z+1, oldInnerRange)));
                    bool holeMismatch = holesNew[0]!=holesOld[0] || holesNew[1]!=holesOld[1] || holesNew[2]!=holesOld[2] || holesNew[3]!=holesOld[3];
                    if (isOld && (!isNew || holeMismatch))
                    {
                        string[] forJoin = {demLevel.ToString(),x.ToString(),z.ToString(),holesOld[0].ToString(),holesOld[1].ToString(),holesOld[2].ToString(),holesOld[3].ToString()};
                        toBeRemoved.Add(String.Join("/",forJoin));
                    }
                    if ((!isOld || holeMismatch) && isNew)
                    {
                        if (tileCounterForShared >= sharedElevationCounters[sharedElevationIterator])
                        {
                            elevation = elevationLoader.LoadTile(projectName, demLevel-levelExcess, (int)Math.Floor((float)x/(float)referencePower), (int)Math.Floor((float)z/(float)referencePower), midH);
                            while (tileCounterForShared >= sharedElevationCounters[sharedElevationIterator])
                            {
                                tileCounterForShared-=sharedElevationCounters[sharedElevationIterator];
                                sharedElevationIterator++;   
                            }
                        }
                        work.Add(new TileWork
                        {
                            level = demLevel,
                            levelExcess = levelExcess,
                            x = x,
                            z = z,
                            holes = holesNew,
                            elevation = elevation
                        });                           
                    }
                    tileCounterForShared++;
                }
                innerRange = newRange;
                oldInnerRange = oldRange;
                }
                if (work.Count == 0)
                {
                    return toBeRemoved;
                }

                GenerateMeshes(work);
            return toBeRemoved;
        }

        int GetFromBool(bool b) => b ? 1 : 0;
        void GenerateMeshes(List<TileWork> work)
        {
            var meshes = new Mesh[work.Count];
            var textures = new Texture2D[work.Count];
            Mesh.MeshDataArray meshDataArray = default;
            bool meshDataApplied = false;
            bool resultsTransferred = false;
            JobHandle combinedHandle = default;
            try
            {
                meshDataArray = Mesh.AllocateWritableMeshData(work.Count);
                for (int i = 0; i < work.Count; i++)
                {
                    TileWork tile = work[i];
                    meshes[i] = new Mesh { name = $"{tile.level}/{tile.x}/{tile.z}/{tile.holes[0]}/{tile.holes[1]}/{tile.holes[2]}/{tile.holes[3]}" };
                    textures[i] = LoadTileTexture(tile);
                    combinedHandle = JobHandle.CombineDependencies(
                        combinedHandle,
                        MeshJobTiled<TerrainTile, SingleStream>.ScheduleParallel(
                            meshes[i], meshDataArray[i], tile.elevation, tile.level, tile.levelExcess, tile.x, tile.z,
                            midH, hRange, overallScaleFactor, zScaleFactor, verticalScaleFactor, tile.holes,
                            default
                        )
                    );
                }

                combinedHandle.Complete();
                Mesh.ApplyAndDisposeWritableMeshData(meshDataArray, meshes);
                meshDataApplied = true;
                tileMeshes.AddRange(meshes);
                tileTextures.AddRange(textures);
                resultsTransferred = true;
            }
            finally
            {
                combinedHandle.Complete();
                if (!meshDataApplied)
                {
                    meshDataArray.Dispose();
                }
                if (!resultsTransferred)
                {
                    foreach (Mesh mesh in meshes)
                    {
                        if (mesh != null)
                        {
                            UnityEngine.Object.Destroy(mesh);
                        }
                    }
                    foreach (Texture2D texture in textures)
                    {
                        if (texture != null)
                        {
                            UnityEngine.Object.Destroy(texture);
                        }
                    }
                }
            }
        }

        public IReadOnlyList<Mesh> TileMeshes => tileMeshes;
        public IReadOnlyList<Texture2D> TileTextures => tileTextures;

        public void ReleaseGeneratedAssets () {
            foreach (Mesh mesh in tileMeshes) {
                if (mesh != null) {
                    UnityEngine.Object.Destroy(mesh);
                }
            }
            tileMeshes.Clear();

            foreach (Texture2D texture in tileTextures) {
                if (texture != null) {
                    UnityEngine.Object.Destroy(texture);
                }
            }
            tileTextures.Clear();
        }

        Texture2D LoadTileTexture(TileWork tile)
        {
            return LoadTileTexture(tile.x,tile.z,tile.level);
        }

        public Texture2D LoadTileTexture(int tileX, int tileZ, int level)
        {
            var ultimateTexture = new Texture2D(256, 256, TextureFormat.RGBA32, false);
            var pixels = new Color[65536];
            var newPixels = new Color[65536];
            Array.Fill(pixels, Color.clear);
            for (var i=0; i<numberOfTextures; i++)
            {
                float2 valueRangeRed = new float2 (textureBandRangeValues[textureOrder[i]][textureBands[textureOrder[i]].x].x/255f, textureBandRangeValues[textureOrder[i]][textureBands[textureOrder[i]].x].y/255f);
                float2 valueRangeGreen = new float2 (textureBandRangeValues[textureOrder[i]][textureBands[textureOrder[i]].y].x/255f, textureBandRangeValues[textureOrder[i]][textureBands[textureOrder[i]].y].y/255f);
                float2 valueRangeBlue = new float2 (textureBandRangeValues[textureOrder[i]][textureBands[textureOrder[i]].z].x/255f, textureBandRangeValues[textureOrder[i]][textureBands[textureOrder[i]].z].y/255f);
                if (!textureVisibilityToggles[textureOrder[i]])
                {
                    continue;
                }
                int3 textureTileNumbers = LevelExcessTextureInfo(level, texturePyramidLevels[textureOrder[i]]-1, tileX, tileZ);
                if ((textureBands[textureOrder[i]].x%3 == 0 && textureBands[textureOrder[i]].y == textureBands[textureOrder[i]].x +1 && textureBands[textureOrder[i]].z == textureBands[textureOrder[i]].y + 1) || textureDisplayModes[textureOrder[i]]<2)
                {
                string bonusString = textureBands[textureOrder[i]].x > 2 ? $"_{(int)(textureBands[textureOrder[i]].x/3)}" : "";
                var texture = new Texture2D(256, 256, TextureFormat.RGBA32, false);                    
                    string path = Path.Combine(
                        "Projects",
                        projectName,
                        textureTileNumbers.z.ToString(),
                        $"{textureTileNumbers.x}_{textureTileNumbers.y}_{textureOrder[i]}{bonusString}.png"
                    );
                    if (File.Exists(path)){
                        ImageConversion.LoadImage(texture, File.ReadAllBytes(path), false);
                        if (level == textureTileNumbers.z)
                        {
                            newPixels = texture.GetPixels();                           
                        }
                        else
                        {
                            int4 coordinateRange = TextureLoaderCoordinateRange(tileX, tileZ, level-textureTileNumbers.z);
                            for (var j=0; j<256; j++)
                            {
                                for (var k=0; k<256; k++)
                                {
                                    int sourceX = (int)(coordinateRange.x + (float)k/(float)256*(coordinateRange.z-coordinateRange.x));
                                    int sourceY = (int)(coordinateRange.y + (float)j/(float)256*(coordinateRange.w-coordinateRange.y));
                                    newPixels[j*256+k] = texture.GetPixel(sourceX, sourceY);
                                }
                            }
                        }          
                    }
                    else {                  
                        Array.Fill(newPixels, Color.clear);
                    }                
                    UnityEngine.Object.Destroy(texture);      
                }
                else
                {
                    Texture2D texture = default;
                    string bonusStringRed = textureBands[textureOrder[i]].x >2 ? $"_{(int)(textureBands[textureOrder[i]].x/3)}" : "";
                    string bonusStringGreen = textureBands[textureOrder[i]].y >2 ? $"_{(int)(textureBands[textureOrder[i]].y/3)}" : "";
                    string bonusStringBlue = textureBands[textureOrder[i]].z >2 ? $"_{(int)(textureBands[textureOrder[i]].z/3)}" : "";                    
                    string pathRed = Path.Combine(
                        "Projects",
                        projectName,
                        textureTileNumbers.z.ToString(),
                        $"{textureTileNumbers.x}_{textureTileNumbers.y}_{textureOrder[i]}{bonusStringRed}.png"
                    );
                    string pathGreen = Path.Combine(
                        "Projects",
                        projectName,
                        textureTileNumbers.z.ToString(),
                        $"{textureTileNumbers.x}_{textureTileNumbers.y}_{textureOrder[i]}{bonusStringGreen}.png"
                    );
                    string pathBlue = Path.Combine(
                        "Projects",
                        projectName,
                        textureTileNumbers.z.ToString(),
                        $"{textureTileNumbers.x}_{textureTileNumbers.y}_{textureOrder[i]}{bonusStringBlue}.png"
                    );
                    var paths = new List<string> {pathRed,pathGreen,pathBlue};
                    var new_pixel_bank = new List<Color[]>();
                    for (int channel = 0; channel < paths.Count; channel++)
                    {
                        texture = new Texture2D(256, 256, TextureFormat.RGBA32, false);
                        Color[] new_pixels = new Color[65536];
                        if (File.Exists(paths[channel])){
                            ImageConversion.LoadImage(texture, File.ReadAllBytes(paths[channel]), false);
                            if (level == textureTileNumbers.z)
                            {
                                new_pixels = texture.GetPixels();                           
                            }
                            else
                            {
                                int4 coordinateRange = TextureLoaderCoordinateRange(tileX, tileZ, level-textureTileNumbers.z);
                                for (var j=0; j<256; j++)
                                {
                                    for (var k=0; k<256; k++)
                                    {
                                        int sourceX = (int)(coordinateRange.x + (float)k/(float)256*(coordinateRange.z-coordinateRange.x));
                                        int sourceY = (int)(coordinateRange.y + (float)j/(float)256*(coordinateRange.w-coordinateRange.y));
                                        new_pixels[j*256+k] = texture.GetPixel(sourceX, sourceY);
                                    }
                                }
                            }              
                        }
                        else {                  
                            Array.Fill(new_pixels, Color.clear); 
                        }                
                        new_pixel_bank.Add(new_pixels);
                    }
                    for (var j=0; j<pixels.Length; j++)
                    {
                        var red = GetPixelColorValue(new_pixel_bank[0][j],textureBands[textureOrder[i]].x);
                        var green = GetPixelColorValue(new_pixel_bank[1][j],textureBands[textureOrder[i]].y);
                        var blue = GetPixelColorValue(new_pixel_bank[2][j],textureBands[textureOrder[i]].z);
                        newPixels[j] = new Color(red,green,blue,Mathf.Min(new_pixel_bank[0][j].a,Mathf.Min(new_pixel_bank[1][j].a+new_pixel_bank[2][j].a)));
                    }
                    UnityEngine.Object.Destroy(texture);  
                }
                for (var j=0; j<pixels.Length; j++)
                {
                    Color source = newPixels[j];
                    if (textureDisplayModes[textureOrder[i]] == 0)
                    {
                        source.g = source.r;
                        source.b = source.r;
                        source.a *= textureOpacities[textureOrder[i]];
                        pixels[j] = Over(source, pixels[j],textureOffsets[textureOrder[i]],textureGains[textureOrder[i]],valueRangeRed,valueRangeGreen,valueRangeBlue);                           
                    }
                    else if (textureDisplayModes[textureOrder[i]]==1)
                    {
                        Color newSource = GetPseudocolor(ApplyGainOffset(source.r,textureOffsets[textureOrder[i]],textureGains[textureOrder[i]],valueRangeRed),availablePseudocolorSteps[texturePseudocolorIndexes[textureOrder[i]]],availablePseudoColorStepPositions[texturePseudocolorIndexes[textureOrder[i]]],texturePseudocolorContinuous[textureOrder[i]]);
                        if (source.a == 0f)
                        {
                            newSource.a = 0f;
                        }
                        newSource.a *= textureOpacities[textureOrder[i]];
                        pixels[j] = Over(newSource, pixels[j]);
                    }
                    else
                    {
                        source.a *= textureOpacities[textureOrder[i]];
                        pixels[j] = Over(source, pixels[j],textureOffsets[textureOrder[i]],textureGains[textureOrder[i]],valueRangeRed,valueRangeGreen,valueRangeBlue);            
                    }
                 } 
            }
            ultimateTexture.SetPixels(pixels);
            ultimateTexture.Apply();
            ultimateTexture.wrapMode = TextureWrapMode.Clamp;
            ultimateTexture.filterMode = FilterMode.Bilinear;
            return ultimateTexture;
        }

        float GetPixelColorValue(Color color, int bandNumber)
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

        struct TileWork
        {
            public int level;
            public int levelExcess;
            public int x;
            public int z;
            public int4 holes;
            public NativeArray<float> elevation;
        }

		static bool IsInside (int tileX, int tileZ, int4 innerRange) =>
            tileX >= innerRange.x && tileX+1 < innerRange.z &&
            tileZ >= innerRange.y && tileZ+1 < innerRange.w;

		static bool InnerIsInside (int tileX, int tileZ, int4 innerRange) =>
            tileX >= innerRange.x && tileX < innerRange.z &&
            tileZ >= innerRange.y && tileZ < innerRange.w;

        static bool BelongsToLevel (int x, int z, int4 range, int4 innerRange)
        {
            return InnerIsInside(x,z,range) && !IsInside(2*x,2*z,innerRange);
        }

        static int3 LevelExcessTextureInfo(int level, int maximumLevel, int tileX, int tileZ)
        {
            return new int3(TileNumberConverter(level-maximumLevel, tileX), TileNumberConverter(level-maximumLevel, tileZ),(int)Math.Min(level,maximumLevel));
        }

        static int TileNumberConverter(int levelExcess, int tileNumber)
        {
            return tileNumber / (int)Math.Pow(2, (int)Math.Max(0,levelExcess));
        }

        static int2 TileInnerCoordinates(int levelExcess, int tileNumber)
        {
            int referencePower = (int)Math.Pow(2,levelExcess);
            int baseCoordinate = (int)((tileNumber - TileNumberConverter(levelExcess, tileNumber)*referencePower)*Math.Pow(2,8-levelExcess));
            return new int2(baseCoordinate,baseCoordinate+(int)Math.Pow(2,8-levelExcess));
        }

        static int4 TextureLoaderCoordinateRange(int tileX, int tileZ, int levelExcess)
        {
            int referencePower = (int)Math.Pow(2,levelExcess);
            int2 xRange = TileInnerCoordinates(levelExcess, tileX);
            int2 zRange = TileInnerCoordinates(levelExcess, tileZ);
            return new int4(xRange.x, zRange.x, xRange.y, zRange.y);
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
        private static Color Over(Color source, Color destination, int Offset, int Gain, float2 valueRangeRed, float2 valueRangeGreen, float2 valueRangeBlue)
        {
            float outAlpha = source.a + destination.a * (1f - source.a);
            if (outAlpha <= 0f)
                return Color.clear;

            Color result;
            result.a = outAlpha;
            result.r = (ApplyGainOffset(source.r, Offset, Gain, valueRangeRed) * source.a +
                        destination.r * destination.a * (1f - source.a)) / outAlpha;
            result.g = (ApplyGainOffset(source.g, Offset, Gain, valueRangeGreen) * source.a +
                        destination.g * destination.a * (1f - source.a)) / outAlpha;
            result.b = (ApplyGainOffset(source.b, Offset, Gain, valueRangeBlue) * source.a +
                        destination.b * destination.a * (1f - source.a)) / outAlpha;
            return result;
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
    }
}