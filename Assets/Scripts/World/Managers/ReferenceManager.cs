using StarterAssets;
using System;
using UnityEngine;

public class ReferenceManager : Singleton<ReferenceManager>
{
    public MiniMapManager mapManager;
    public Material mapBiomeMaterial;
    public DayNightManager dayNightManager;
    public TerrainManager terrainManager;
    public BiomeHandler biomeHandler        ;
    public SeedManager seedManager;
    public LoadingScreen loadingScreen;

    public GameObject player;
    public PlayerMeter playerMeter;
    public Transform playerCameraRoot;
    public SleepAnimation sleepAnimation;

    public GameManager gameManager;
    public GameObject cabbin;

    public ResourceCluster resourceClusterPrefab;
    public ResourceNode[] resourceNodePrefabs;

    public ObjectPooler objectPooler;

    public GameObject[] decorationPrefabs;
}

