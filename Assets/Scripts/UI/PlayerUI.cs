using DG.Tweening;
using FMOD.Studio;
using FMODUnity;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(10)]
public class PlayerUI : Singleton<PlayerUI>
{
    public const string STORM_TIME_FORMAT = "mm':'ss";

    public static readonly int TIME_PROP = Shader.PropertyToID("_T");
    /*
    public static readonly int MSDF_A_PROP = Shader.PropertyToID("_MSDF_A");
    public static readonly int MSDF_B_PROP = Shader.PropertyToID("_MSDF_B");
    */

    [Header("Top bar")]
    [SerializeField] private TMP_Text worldTempText;
    private string _worldTempFormat;

    [Space]
    [SerializeField] private Slider hpBar;
    [SerializeField] private TMP_Text hpText;
    private string _hpFormat;

    [Space]
    [SerializeField] private Slider warmthBar;
    //[SerializeField] private Image warmthBarImg;
    [SerializeField] private UIGradient warmthBarGradient;
    [SerializeField] private Color warmthBarWarmColor;
    [SerializeField] private Color warmthBarColdColor;
    public Color WarmthBarWarmColor => warmthBarWarmColor;
    public Color WarmthBarColdColor => warmthBarColdColor;
    /*
    [SerializeField] private TMP_Text warmthText;
    private string _warmthFormat;
    */
    [SerializeField] private Slider warmthArmorBar;
    [Space]
    [SerializeField] private Image warmthIcon;
    //[SerializeField] private Color[] warmthIconColors;
    /*
    [SerializeField] private Texture2D warmthIconWarmTex;
    [SerializeField] private Texture2D warmthIconColdTex;
    [SerializeField] private Texture2D warmthIconShieldTex;
    */
    private Material _warmthIconMaterial;
    private bool _warmthState;
    private bool _warmthAboveMax;
    private PlayerMeter _meter;

    [Space]
    [SerializeField] private Image stormTimeIcon;
    [SerializeField] private Image stormTimeIconClockHand;
    //[SerializeField] private float stormTimerIconClockHandRotation;
    [SerializeField] private TMP_Text stormTimeText;
    private string _stormTimeFormat;
    [SerializeField] private Gradient stormTimeGradient;
    private bool _stormTimerOutOfTime;
    private Coroutine _stormTimerOutOfTimeAnim;

    [Space]
    [SerializeField] private ResourceUISlot resourceUISlotTemplate;
    private ResourceUISlot[] _resourceUISlots;

    public ResourceUISlot[] ResourceUISlots => _resourceUISlots;

    [Header("Compass")]
    [SerializeField] private Item compassItem;
    [SerializeField] private GameObject compass;
    [SerializeField] private RectTransform compassNeedle;
    private Transform _playerTransform;

    [Header("RangeFinder")]
    [SerializeField] private Item distanceMeterItem;
    [SerializeField] private Item directionIconItem;
    [SerializeField] private GameObject distanceMeter;
    [SerializeField] private GameObject directionIcon;
    [SerializeField] private GameObject directionIconImage;
    private float iconRotationOffset;

    [Header("Day Counter")]
    [SerializeField] private TMP_Text dayCounter;
    private string _dayCounterFormat;
    private DayNightManager _dayNightManager;

    [Header("Sfx")]
    [SerializeField] private EventReference tickingSfx;
    private EventInstance _tickingSfxInstance;

    private bool _isSleeping;

    private void Start()
    {
        ReferenceManager refManager = ReferenceManager.Instance;
        GameObject player = refManager.player;
        _dayNightManager = refManager.dayNightManager;

        _playerTransform = player.transform;
        _meter = player.GetComponent<PlayerMeter>();

        _worldTempFormat = worldTempText.text;
        _hpFormat = hpText.text;
        //_warmthFormat = warmthText.text;
        _stormTimeFormat = stormTimeText.text;

        warmthIcon.material = _warmthIconMaterial = new(warmthIcon.material);
        //warmthIcon.color = warmthIconColors[1];
        _warmthIconMaterial.SetFloat(TIME_PROP, 1);
        /*
        _warmthIconMaterial.SetTexture(MSDF_A_PROP, warmthIconWarmTex);
        _warmthIconMaterial.SetTexture(MSDF_B_PROP, warmthIconColdTex);
        */
        warmthBarGradient.m_color1 = warmthBarWarmColor;
        warmthBarGradient.m_color2 = warmthBarColdColor;

        ResourceType[] allResourceTypes = ResourceTypeUtil.GetAllResourceTypes();
        int length = allResourceTypes.Length;
        _resourceUISlots = new ResourceUISlot[length];

        for (int i = 0; i < length; i++)
        {
            var newSlot = Instantiate(resourceUISlotTemplate, resourceUISlotTemplate.transform.parent);
            newSlot.Type = allResourceTypes[i];

            _resourceUISlots[i] = newSlot;
        }
        resourceUISlotTemplate.gameObject.SetActive(false);

        hpBar.maxValue = _meter.GetMaxHealth();

        UpdateHP();
        UpdateWarmth();

        compass.SetActive(Inventory.Instance.HasItem(compassItem));

        Inventory.OnItemChanged += OnItemChanged;

        _dayCounterFormat = dayCounter.text;

        UpdateDayCounter();
        StartCoroutine(SetReserchStationIconPosition());
        GameManager.OnChangeDay += OnResetWorld;
        SleepAnimation.OnSleep += OnSleep;
        SleepAnimation.OnAwaken += OnAwaken;
    }

    private void OnDestroy()
    {
        Inventory.OnItemChanged -= OnItemChanged;
        GameManager.OnChangeDay -= OnResetWorld;
        SleepAnimation.OnSleep -= OnSleep;
        SleepAnimation.OnAwaken -= OnAwaken;
    }

    private void OnSleep() => _isSleeping = true;
    private void OnAwaken() => _isSleeping = false;

    private void OnItemChanged(Item item, int count, int change)
    {
        if (item == compassItem)
        {
            compass.SetActive(true);
        }
        else if(item == distanceMeterItem)
        {
            distanceMeter.SetActive(true);
        }
        else if(item == directionIconItem)
        {
            directionIcon.SetActive(true);
        }
    }

    private void LateUpdate()
    {
        UpdateCompass();
        UpdateDistanceToStation();
        UpdateStationIconPosition();
        UpdateWorldTemp();
        UpdateHP();
        UpdateWarmth();
        UpdateStormTime();
    }

    void UpdateCompass()
    {
        Vector3 playerForward = _playerTransform.forward;
        playerForward.y = 0;
        float angleToNorth = Vector3.SignedAngle(Vector3.forward, playerForward, Vector3.up);
        compassNeedle.localRotation = Quaternion.Euler(0, 0, -angleToNorth);
    }


    private void UpdateStationIconPosition()
    {
        //Is not obsolete
        //but we should still be using activeSelf
        if (!directionIcon.activeSelf)
            return;

        Vector3 stationPos = ReferenceManager.Instance.reserchStation.transform.position; 
        Vector3 playerPos = ReferenceManager.Instance.player.transform.position;
        Vector3 stationAndPlayerDiffrence = stationPos - playerPos;
        iconRotationOffset = 0;
        stationAndPlayerDiffrence.y = 0;

        //float a = Vector3.Angle(ReferenceManager.Instance.player.transform.position.normalized, stationPos);
        //Vector3 needlezRotation = new Vector3(0,0,compassNeedle.localRotation.z);//ReferenceManager.Instance.player.transform.position;
        //Vector3 playerForward = _playerTransform.forward;
        //playerForward.y = 0;
        //float angleToNorth = Vector3.SignedAngle(Vector3.forward, playerForward, Vector3.up);

        iconRotationOffset = Vector3.Angle(Vector3.back, stationAndPlayerDiffrence.normalized);
        //Debug.Log("ofset: " + iconRotationOffset);
        if (playerPos.x > stationPos.x)
        {
            //Debug.Log("X");
            directionIcon.transform.rotation = Quaternion.Euler(0, 0, -iconRotationOffset + 180);
        }
        else if (playerPos.z > stationPos.z)
        {
            //Debug.Log("Z");
            directionIcon.transform.rotation = Quaternion.Euler(0, 0, iconRotationOffset + 180);
        }
        else
            directionIcon.transform.rotation = Quaternion.Euler(0, 0, iconRotationOffset - 180);


        directionIconImage.transform.rotation = Quaternion.Euler(0, 0, 0);


    }

    private void UpdateDistanceToStation()
    {
        //Is not obsolete
        //but we should still be using activeSelf
        if (distanceMeter.activeSelf)
            distanceMeter.GetComponent<TMP_Text>().text = CalculateDistanceToRecherchStation() + "00m";
    }

    private int CalculateDistanceToRecherchStation()
    {
        float realDistance = Vector3.Distance(ReferenceManager.Instance.reserchStation.transform.position, ReferenceManager.Instance.player.transform.position);
        return (int)realDistance/100;
    }

    private void UpdateWorldTemp()
    {
        worldTempText.text = string.Format(_worldTempFormat, _dayNightManager.GetCurrentTemrpature());
    }

    private void UpdateHP()
    {
        float hp = _meter.GetCurrentHealth();
        hpBar.value = hp;
        hpText.text = string.Format(_hpFormat, hp);
    }

    private void UpdateWarmth()
    {
        float max = _meter.GetMaxWarmth();
        float value = _meter.GetCurrentWarmth();

        float value01 = Mathf.Clamp01(value / max);

        bool state = value01 < 0.5f;

        /*
        if (state)
        {
            warmthBar.normalizedValue = (0.5f - Mathf.Min(value01, 0.5f)) * 2f;
        }
        else
        {
            warmthBar.normalizedValue = Mathf.Max(value01 - 0.5f, 0) * 2f;
        }
        */

        warmthBar.normalizedValue = value01;
        warmthBarGradient.m_color1 = Color.Lerp(warmthBarColdColor, warmthBarWarmColor, value01);

        //warmthText.text = string.Format(_warmthFormat, warmth);

        int? warmthIconNewState = null;

        if (_warmthState != state)
        {
            _warmthState = state;

            //warmthBarImg.color = state ? warmthBarColdColor : warmthBarWarmColor;

            warmthIconNewState = state ? 0 : 1;
        }

        bool aboveMax = value > max;

        if (_warmthAboveMax != aboveMax)
        {
            _warmthAboveMax = aboveMax;
            warmthIconNewState = aboveMax ? 2 : 1;
        }

        if (warmthIconNewState.HasValue)
        {
            _warmthIconMaterial.DOKill();
            _warmthIconMaterial.DOFloat(warmthIconNewState.Value, TIME_PROP, 0.25f);

            /*
            warmthIcon.DOKill();
            warmthIcon.DOColor(warmthIconColors[warmthIconNewState.Value], 0.25f);
            */
        }

        warmthArmorBar.value = (value - max) / max;
    }

    private void UpdateStormTime()
    {
        float time = Mathf.Max(_dayNightManager.DayTimer, 0);
        TimeSpan span = TimeSpan.FromSeconds(time);
        stormTimeText.text = string.Format(_stormTimeFormat, span.ToString(STORM_TIME_FORMAT));

        Color color = stormTimeGradient.Evaluate(1 - (time / _dayNightManager.DayDuration));
        stormTimeText.color = color;
        stormTimeIcon.color = color;
        stormTimeIconClockHand.color = color;

        if (time <= 0)
        {
            stormTimeIconClockHand.transform.localRotation = Quaternion.identity;
        }
        else
        {
            stormTimeIconClockHand.transform.localRotation = Quaternion.Euler(0, 0, time / _dayNightManager.DayDuration * 360f);

            /* Realized what I was doing here doesn't really make any sense
            float mod = _dayNightManager.DayDuration / stormTimerIconClockHandRotation;
            stormTimeIconClockHand.transform.localRotation = Quaternion.Euler(0, 0, ((time % mod) / mod) * 360f);
            */
        }

        RuntimeManager.StudioSystem.setParameterByName("IsNight", time <= 0 ? 1 : 0);

        if (time > 0 && time <= 60 && !_isSleeping)
        {
            if (!_tickingSfxInstance.isValid())
            {
                _tickingSfxInstance = RuntimeManager.CreateInstance(tickingSfx);
                _tickingSfxInstance.start();
            }

            _tickingSfxInstance.setParameterByName("TimeLeft", time / 60f);
        }
        else
        {
            if (_tickingSfxInstance.isValid())
            {
                _tickingSfxInstance.setParameterByName("TimeLeft", 0);
                _tickingSfxInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
                _tickingSfxInstance.release();
                _tickingSfxInstance.clearHandle();
            }
        }

        if (time <= 0 && !_stormTimerOutOfTime)
        {
            _stormTimerOutOfTime = true;
            _stormTimerOutOfTimeAnim = StartCoroutine(StormTimerOutOfTimeAnim());
        }
        else if (time > 0 && _stormTimerOutOfTime)
        {
            _stormTimerOutOfTime = false;

            stormTimeText.gameObject.SetActive(true);
            stormTimeIcon.gameObject.SetActive(true);
            stormTimeIconClockHand.gameObject.SetActive(true);

            if (_stormTimerOutOfTimeAnim != null) StopCoroutine(_stormTimerOutOfTimeAnim);
        }
    }

    private IEnumerator StormTimerOutOfTimeAnim()
    {
        void Set(bool enable)
        {
            stormTimeText.gameObject.SetActive(enable);
            stormTimeIcon.gameObject.SetActive(enable);
            stormTimeIconClockHand.gameObject.SetActive(enable);
        }

        WaitForSeconds sec1 = new WaitForSeconds(0.5f);
        WaitForSeconds sec2 = new WaitForSeconds(0.375f);

        while (true)
        {
            Set(true);
            yield return sec1;
            Set(false);
            yield return sec2;
        }
    }

    private void OnResetWorld()
    {
        UpdateDayCounter();
        StartCoroutine(SetReserchStationIconPosition());
    }

    IEnumerator SetReserchStationIconPosition()
    {
        yield return new WaitForSeconds(0.2f); 
        Vector3 stationPos = ReferenceManager.Instance.reserchStation.transform.position;
        iconRotationOffset = 0;
        iconRotationOffset = Vector3.Angle(ReferenceManager.Instance.player.transform.forward, stationPos);

        if (stationPos.magnitude < 0)
            directionIcon.transform.localRotation = Quaternion.Euler(0, 0, iconRotationOffset);
        else
            directionIcon.transform.localRotation = Quaternion.Euler(0, 0, -iconRotationOffset);

        directionIconImage.transform.rotation = Quaternion.Euler(0, 0, 0);
    }


    private void UpdateDayCounter()
    {
        dayCounter.text = string.Format(_dayCounterFormat, GameManager.DayNumber);
    }
}
