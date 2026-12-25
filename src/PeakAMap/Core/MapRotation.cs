using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zorro.Core;
using PeakAMap.Utilities;

namespace PeakAMap.Core;
[Serializable]
public class MapRotation
{
    public string BuildVersion;

    public List<BiomeInfo>?[] MapBiomes;

    private static char s_separator1 = '|';

    private static char s_separator2 = ',';

    public List<BiomeInfo>? this[int i]
    {
        get => MapBiomes[i];
        private set => MapBiomes[i] = value;
    }

    public int Length => MapBiomes.Length;

    internal MapRotation()
    {
        BuildVersion = new BuildVersion(Application.version).ToString();
        MapBiomes = new List<BiomeInfo>[MapBaker.Instance.ScenePaths.Length];
    }

    public List<MapBaker.BiomeResult> biomeResults
    {
        get
        {
            List<MapBaker.BiomeResult> biomeResults = new();
            List<Biome.BiomeType> biomeTypes = new();
            foreach (List<BiomeInfo> map in MapBiomes)
            {
                biomeTypes.Clear();

                foreach (BiomeInfo biomeInfo in map)
                {
                    biomeTypes.Add(biomeInfo.biomeType);
                }

                biomeResults.Add(new MapBaker.BiomeResult(biomeTypes));
            }

            return biomeResults;
        }
    }

    public static MapRotation FromShortened(string text)
    {
        string[] separators = ["\r\n", "\r", "\n"];
        string[] mapsText = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

        MapRotation mapRotation = new();
        mapRotation.MapBiomes = new List<BiomeInfo>[mapsText.Length];

        for (int i = 0; i < mapsText.Length; i++)
        {
            if (mapsText[i] == "null")
            {
                mapRotation.MapBiomes[i] = null;
                continue;
            }

            List<BiomeInfo> mapInfo = new();
            string[] biomesAndVariants = mapsText[i].Split(s_separator1);

            Biome.BiomeType[] biomeTypes = ParseBiomeTypes(biomesAndVariants[0]);
            string[] variants = ParseVariants(biomesAndVariants[1]);
            bool[] openTomb = ParseOpenTomb(biomesAndVariants[2]);

            if (biomeTypes.Length != variants.Length)
            {
                Plugin.Log.LogWarning("Differing number of biomes and variants found.");
            }

            for (int j = 0; j < biomeTypes.Length; j++)
            {
                mapInfo.Add(new BiomeInfo(biomeTypes[j], variants[j], openTomb[j]));
            }

            mapRotation.MapBiomes[i] = mapInfo;
        }

        return mapRotation;
    }

    public static string ToShortened(MapRotation mapRotation)
    {
        string text = "";
        for (int i = 0; i < mapRotation.Length; i++)
        {
            if (mapRotation[i] == null)
            {
                text += "null\n";
                continue;
            }

            string biomes = "";
            string variants = "";
            string openTombs = "";

            for (int j = 0; j < mapRotation[i].Count; j++)
            {
                if (j > 0)
                {
                    biomes += s_separator2;
                    variants += s_separator2;
                    openTombs += s_separator2;
                }

                biomes += (int)(mapRotation[i][j].biomeType);
                variants += mapRotation[i][j].Variant;
                openTombs += mapRotation[i][j].OpenTomb;
            }

            text += $"{biomes}{s_separator1}{variants}{s_separator1}{openTombs}\n";
        }

        return text;
    }

    private static Biome.BiomeType[] ParseBiomeTypes(string text)
    {
        string[] biomesStr = text.Split(s_separator2);
        Biome.BiomeType[] biomeTypes = new Biome.BiomeType[biomesStr.Length];
        for (int i = 0; i < biomesStr.Length; i++)
        {
            biomeTypes[i] = (Biome.BiomeType)int.Parse(biomesStr[i]);
        }

        return biomeTypes;
    }

    private static string[] ParseVariants(string text)
    {
        return text.Split(s_separator2);
    }

    private static bool[] ParseOpenTomb(string text)
    {
        string[] openTombStr = text.Split(s_separator2);
        bool[] openTombs = new bool[openTombStr.Length];
        for (int i = 0; i < openTombStr.Length; i++)
        {
            openTombs[i] = bool.Parse(openTombStr[i]);
        }

        return openTombs;
    }

    internal List<BiomeInfo>? FillBiomesInfoFromMapBaker(int index)
    {
        List<BiomeInfo> biomesInfo = [];
        MapBaker.BiomeResult biomeResult = MapBaker.Instance.selectedBiomes[index];

        for (int i = 0; i < biomeResult.biomeTypes.Count; i++)
        {
            Biome.BiomeType biomeType = biomeResult.biomeTypes[i];
            string variant = biomeResult.variantNames[i];

            // Skip for maps with Mesa to indicate loading needed to find full info
            if (biomeType == Biome.BiomeType.Mesa)
            {
                return null;
            }

            biomesInfo.Add(new BiomeInfo(biomeType, variant, null));
        }

        MapBiomes[index] = biomesInfo;
        return biomesInfo;
    }

    internal List<BiomeInfo>? FillBiomesInfo(int index, out GameObject? mapObject)
    {
        Scene scene = SceneManager.GetSceneByPath(MapBaker.Instance.ScenePaths[index]);
        mapObject = null;

        if (!scene.isLoaded)
        {
            Plugin.Log.LogWarning("Cannot get biomes info. Scene is not loaded.");
            return MapBiomes[index];
        }

        List<BiomeInfo> biomesInfo = [];
        GameObject[] rootObjects = scene.GetRootGameObjects();
        for (int i = 0; i < scene.rootCount; i++)
        {
            if (rootObjects[i].name != "Map")
            {
                continue;
            }
            mapObject = rootObjects[i];

            // Iterate through each possible Biome. (Similar to MapHandler.DetectBiomes().)
            for (int j = 0; j < mapObject.transform.childCount; j++)
            {
                Transform child = mapObject.transform.GetChild(j);
                for (int k = 0; k < child.childCount; k++)
                {
                    if (child.GetChild(k).gameObject.activeInHierarchy &&
                        child.GetChild(k).TryGetComponent(out Biome biome))
                    {
                        biomesInfo.Add(new BiomeInfo(biome, FindVariant(biome), CheckOpenTomb(biome)));
                    }
                }
            }

            break;
        }
        MapBiomes[index] = biomesInfo;
        return biomesInfo;
    }

    private bool? CheckOpenTomb(Biome biome)
    {
        if (biome.biomeType != Biome.BiomeType.Mesa)
        {
            return null;
        }

        Transform? entrance = biome.transform.QueryChildren("Desert_Segment/Platteau/Rocks/Timple/Enterences/2")?.GetChild(0);
        return entrance?.childCount == 2;
    }

    private Component? FindVariant(Biome biome)
    {
        return (biome.biomeType) switch
        {
            Biome.BiomeType.Mesa or
            Biome.BiomeType.Roots
                => biome.gameObject.GetComponentInChildrenActiveSelf<VariantObject>(),

            Biome.BiomeType.Shore or
            Biome.BiomeType.Tropics or
            Biome.BiomeType.Alpine
                => biome.gameObject.GetComponentInChildrenActiveSelf<BiomeVariant>(),

            Biome.BiomeType.Volcano or
            Biome.BiomeType.Swamp or
            Biome.BiomeType.Peak
                => null,

            _ => biome.gameObject.GetComponentInChildrenActiveSelf<VariantObject>()
                ?? biome.gameObject.GetComponentInChildrenActiveSelf<BiomeVariant>()
        };
    }
}
