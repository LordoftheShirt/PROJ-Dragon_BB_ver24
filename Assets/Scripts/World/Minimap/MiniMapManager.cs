using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MiniMapManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cabbin;
    [SerializeField] private Transform playerMap;
    [Header("Prefabs")]
    [SerializeField] private GameObject cabbinTokenPrefab;
    [SerializeField] private GameObject[] mapObjectTokenPrefabs;
    [Header("Settings")]
    [Tooltip("The scale factor for the minimap. If its a larger value, the minimap will be more zoomed out. Ex: 5 means a map in 1:5 scale")]
    [SerializeField] private float scale = 110;
    [SerializeField] private Item mapItem;
    [SerializeField] private GameObject mapPrompt;
    public bool IsUnlocked => Inventory.Instance.HasItem(mapItem);

    private float size = 0.9f;
    private float degreesForTriggeringLookAtMap = 15;

    private float xRotationWhenlooking = -70;
    private float yPositionWhenLooking = 0.9f;
    private float xRotastionWhenNotLooking = -50;
    private float yPositionWhenNotLooking = 0.2f;

    private float lerpDuration = 0.5f;
    private float lerpTimer = 0f;
    private bool inLerp;

    private bool isOpen, lookingAtMap;
    private Transform playerCamera;
    private List<GameObject> mapObjects = new List<GameObject>();

    private void OnEnable()
    {
        Inventory.OnItemChanged += OnItemChanged;
    }

    private void OnDisable()
    {
        Inventory.OnItemChanged -= OnItemChanged;
    }

    private void Start()
    {
        if(ReferenceManager.Instance.playerCameraRoot)
            playerCamera = ReferenceManager.Instance.playerCameraRoot;
        else
            Debug.LogWarning("Player camera root is not assigned in ReferenceManager.");
    }

    private void OnItemChanged(Item item, int count, int change)
    {
        if (item == mapItem && change > 0)
        {
            mapPrompt.SetActive(true);
        }
    }

    private void FixedUpdate()
    {
        if (!IsUnlocked || !isOpen || !playerCamera) return;

        if(inLerp)
        {
            lerpTimer += Time.fixedDeltaTime / lerpDuration;
            if (lookingAtMap)
                LerpMapPositionAndRotation(xRotationWhenlooking, yPositionWhenLooking, lerpTimer);
            else
                LerpMapPositionAndRotation(xRotastionWhenNotLooking, yPositionWhenNotLooking, lerpTimer);

            return;
        }

        if (playerCamera.transform.localRotation.eulerAngles.x < degreesForTriggeringLookAtMap || playerCamera.transform.localRotation.eulerAngles.x > 270)
        {
            if(lookingAtMap)
            {
                lookingAtMap = false;
                StartlerpingOfMapPositionAndRotation();
            }
        }
        else if (!lookingAtMap)
        {
            lookingAtMap = true;
            StartlerpingOfMapPositionAndRotation();
        }
    }

    private void StartlerpingOfMapPositionAndRotation()
    {
        inLerp = true;
        lerpTimer = 0;
    }

    private void LerpMapPositionAndRotation(float xRotation, float yPosition, float timer)
    {
        playerMap.localRotation = Quaternion.Lerp(playerMap.localRotation, Quaternion.Euler(xRotation, playerMap.localRotation.y, playerMap.localRotation.z), timer);
        playerMap.localPosition = Vector3.Lerp(playerMap.localPosition, new Vector3(playerMap.localPosition.x, yPosition, playerMap.localPosition.z), timer);
        if(timer >= 1)
            inLerp = false;
    }

    public void CreateMap()
    {
        ViewMap(false);

        ClearMapOfObjects();
        Instantiate(cabbinTokenPrefab, playerMap.position, playerMap.rotation, playerMap);

        foreach (GameObject mapObject in mapObjects)
        {
            Vector3 mapObjectPosition = new Vector3(CalculateObjectCordinate(playerMap.position.x, cabbin.position.x, mapObject.transform.position.x), playerMap.position.y + 0.1f, CalculateObjectCordinate(playerMap.position.z, cabbin.position.z, mapObject.transform.position.z));
            //Later implement instantiation for POIs.
            ResourceNode node = mapObject.GetComponent<ResourceNode>();
            //Debug.Log((int)node.GetResourceType());
            if (Vector3.Distance(playerMap.position, mapObjectPosition) < size)
                Instantiate(mapObjectTokenPrefabs[(int)node.GetResourceType()], mapObjectPosition, playerMap.rotation, playerMap);
        }

        ViewMap(false);
        mapObjects.Clear();
    }

    public void ActiveteOrDeactivateMap(InputAction.CallbackContext context)
    {
        if (!IsUnlocked) return;

        mapPrompt.SetActive(false);

        if (isOpen)
        {
            isOpen = false;
            ViewMap(isOpen);
        }
        else
        {
            isOpen = true;
            ViewMap(isOpen);
        }
    }

    private void ViewMap(bool showMap)
    {
        if (showMap)
        {
            playerMap.localRotation = Quaternion.Euler(xRotationWhenlooking, playerMap.rotation.y, playerMap.rotation.z);
            playerMap.gameObject.SetActive(showMap);
        }
        else
        {
            playerMap.gameObject.SetActive(showMap);
            playerMap.localRotation = Quaternion.Euler(0, 0, playerMap.rotation.z);
        }
    }

    public void AddMapObject(GameObject mapObject) {if (!mapObjects.Contains(mapObject)) mapObjects.Add(mapObject); }

    public void RemoveMapObject(GameObject mapObject)
    {
        if (mapObjects.Contains(mapObject)) { mapObjects.Remove(mapObject); }

        foreach (Transform child in playerMap)
        {
            if (child.gameObject == mapObject)
            {
                Destroy(child.gameObject);
                break;
            }
        }
    }

    private void ClearMapOfObjects() { foreach (Transform child in playerMap) Destroy(child.gameObject); }

    private float CalculateObjectCordinate(float mapCordinate, float cabbinCordinate, float objectCordinate) { return mapCordinate - ((cabbinCordinate - objectCordinate) / scale); }

    public void SetMapScale(float newScale) { scale = newScale; }
}
