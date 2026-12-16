using DebugTools;
using System;
using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

// menial comment to modify file and possibly get it pushable to main
public class GameManager : MonoBehaviour
{
    public static int DayNumber { get; private set; } = 1;
    public static Action OnChangeDay { get; set; }

    private void Awake()
    {
        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = 90;
    }

    private IEnumerator Start()
    {
        yield return null;
        ReferenceManager.Instance.loadingScreen.LodingScreeneFadeInOrOut(false);
        ResetWorld();
    }

    public void ResetPlayer()
    {
        GameObject cab = ReferenceManager.Instance.cabbin;
        ReferenceManager.Instance.playerMeter.ResetMeter();
        ReferenceManager.Instance.player.GetComponent<CharacterController>().enabled = false;
        ReferenceManager.Instance.player.gameObject.transform.position = new Vector3(cab.transform.position.x, cab.transform.position.y + cab.transform.lossyScale.y, cab.transform.position.z);
        ReferenceManager.Instance.player.GetComponent<CharacterController>().enabled = true;

        BuildingPlacer.Instance?.ResetBuildings();
    }

    public void ResetTemporaryResources()
    {
        Inventory.Instance.RemoveAllTemporaryResources();
    }

    [DebugCommand("Increases the day counter by 1")]
    public static void IncreaseDay()
    {
        DayNumber++;
        OnChangeDay?.Invoke();
    }

    [DebugCommand("Sets the day counter to what it starts at (being 1)")]
    public static void ResetDay() => SetDay(1);

    [DebugCommand("Sets the day counter to the given value")]
    public static void SetDay(int day)
    {
        DayNumber = day;
        OnChangeDay?.Invoke();
    }

    public void ResetWorld()
    {
        // Reset PCGeneration from here.
        ReferenceManager.Instance.seedManager.NewSeed();
        ReferenceManager.Instance.terrainManager.GenerateTerrain();
        ReferenceManager.Instance.dayNightManager.Newday();

        StartCoroutine(CreateMapLate());
        //RESET PLAYER
        ReferenceManager.Instance.gameManager.ResetPlayer();
    }

    IEnumerator CreateMapLate()
    {
        yield return new WaitForSeconds(15.5f);
        ReferenceManager.Instance.mapManager.CreateMap();
    }

}