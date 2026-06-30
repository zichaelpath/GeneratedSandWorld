using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace AwenAwakening.Environment
{
    public class ProceduralAreaGenerator : MonoBehaviour
    {
        [Header("Node References")]
        [SerializeField] private Tilemap terrainLayer;
        [SerializeField] private Camera camera2D;
        [SerializeField] private Transform assetsContainer;

        [Header("Generation Settings")]
        [SerializeField] private int mapWidth = 128;
        [SerializeField] private int mapHeight = 128;
        [SerializeField] private int tileSize = 32;
        [SerializeField] private Color colorStart = Color.green;
        [SerializeField] private Color colorEnd = Color.yellow;

        [Header("Noise Settings")]
        [SerializeField] private int noiseSeed = 12345;
        [SerializeField] private float noiseFreq = 0.05f;

        [Header("Asset Spawning Settings")]
        [SerializeField] private List<GameObject> assetPrefabs;
        [SerializeField] private float spawnChance = 0.01f;
        [SerializeField] private float minAssetScale = 0.8f;
        [SerializeField] private float maxAssetScale = 1.2f;

        private Tile[] generatedTiles = new Tile[5]; 
        private enum TerrainType { Grass = 0, Water = 1, Stone = 2, Sand = 3, DryRiver = 4 }

        private void Start()
        {
            UnityEngine.Random.InitState(noiseSeed);
            SetupDynamicTileset();
            GenerateWorld();
            SpawnAssets();
        }

        private void SetupDynamicTileset()
        {
            Texture2D tex = new Texture2D(tileSize * 5, tileSize);
            tex.filterMode = FilterMode.Point;

            for (int i = 0; i < 5; i++)
            {
                int offset = i * tileSize;
                for (int x = 0; x < tileSize; x++)
                {
                    for (int y = 0; y < tileSize; y++)
                    {
                        float weight = UnityEngine.Random.Range(0.0f, 0.6f);
                        Color pixelColor = Color.Lerp(colorStart, colorEnd, weight);
                        tex.SetPixel(offset + x, y, pixelColor);
                    }
                }
            }
            tex.Apply();

            for (int i = 0; i < 5; i++)
            {
                Rect rect = new Rect(i * tileSize, 0, tileSize, tileSize);
                Sprite sprite = Sprite.Create(tex, rect, new Vector2(0.5f, 0.5f));
                
                Tile tile = ScriptableObject.CreateInstance<Tile>();
                tile.sprite = sprite;
                generatedTiles[i] = tile;
            }
        }

        private void GenerateWorld()
        {
            if (terrainLayer == null) return;

            for (int x = 0; x < mapWidth; x++)
            {
                for (int y = 0; y < mapHeight; y++)
                {
                    float v = GetNoiseValue(x, y);
                    TerrainType type = DetermineTerrain(v);
                    int tileIndex = (int)type;

                    if (tileIndex >= 0 && tileIndex < generatedTiles.Length)
                    {
                        terrainLayer.SetTile(new Vector3Int(x, y, 0), generatedTiles[tileIndex]);
                    }
                }
            }
        }

        private float GetNoiseValue(int x, int y)
        {
            return Mathf.PerlinNoise(x * noiseFreq, y * noiseFreq);
        }

        private TerrainType DetermineTerrain(float v)
        {
            if (v < 0.3f) return TerrainType.Water;
            if (v < 0.45f) return TerrainType.Sand;
            if (v < 0.55f) return TerrainType.DryRiver;
            if (v > 0.75f) return TerrainType.Stone;
            return TerrainType.Grass;
        }

        private void SpawnAssets()
        {
            if (assetPrefabs == null || assetPrefabs.Count == 0) return;

            for (int x = 0; x < mapWidth; x++)
            {
                for (int y = 0; y < mapHeight; y++)
                {
                    if (UnityEngine.Random.value < spawnChance)
                    {
                        Vector3 spawnPos = new Vector3(x, y, 0);
                        GameObject prefab = assetPrefabs[UnityEngine.Random.Range(0, assetPrefabs.Count)];
                        GameObject instance = Instantiate(prefab, spawnPos, Quaternion.identity, assetsContainer);

                        float scale = UnityEngine.Random.Range(minAssetScale, maxAssetScale);
                        instance.transform.localScale = new Vector3(scale, scale, 1f);
                    }
                }
            }
        }
    }
}