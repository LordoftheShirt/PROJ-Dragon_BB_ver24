using StarterAssets;
using System;
using UnityEngine;

public class ReferenceManager : Singleton<ReferenceManager>
{
    public MiniMapManager mapManager;
    public DayNightManager dayNightManager;
    //public TerrainGenerator terrainGenerator;
    public TerrainManager terrainManager;
    public SeedManager seedManager;
    public LoadingScreen loadingScreen;

    public GameObject player;
    public PlayerMeter playerMeter;
    public Transform playerCameraRoot;
    public SleepNewWorld sleepNewWorld;

    public GameManager gameManager;
    public GameObject cabbin;

    public ResourceCluster resourceClusterPrefab;
    public ResourceNode[] resourceNodePrefabs;


}

