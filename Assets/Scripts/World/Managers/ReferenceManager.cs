using StarterAssets;
using System;
using UnityEngine;

public class ReferenceManager : Singleton<ReferenceManager>
{
    [Header("General Managers")]
    public GameManager gameManager;
    public MiniMapManager mapManager;
    public Material mapBiomeMaterial;
    public DayNightManager dayNightManager;
    public TerrainManager terrainManager;
    public BiomeHandler biomeHandler;
    public SeedManager seedManager;
    public LoadingScreen loadingScreen;

    [Header("Player References")]
    public GameObject player;
    public PlayerMeter playerMeter;
    public PlayerCameraModifier playerCameraModifier;
    public Transform playerCameraRoot;
    public SleepAnimation sleepAnimation;


    [Header("Prefabs References")] 
    public ResourceCluster resourceClusterPrefab;
    public ResourceNode[] resourceNodePrefabs;
    public GameObject[] decorationPrefabs;
    public Item[] items;

    [Header("Map Referenses")]
    public ObjectPooler objectPooler;
    public GameObject cabbin;
    public GameObject reserchStation;

}

