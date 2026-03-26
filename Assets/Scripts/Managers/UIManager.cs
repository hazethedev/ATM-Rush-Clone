using System.Collections;
using System.Collections.Generic;

using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : Singleton<UIManager>
{
    [Header("Start Screen")]
    [SerializeField] private RectTransform startScreen;
    [SerializeField] private TextMeshProUGUI startScreen_LevelText;
    [SerializeField] private TextMeshProUGUI startScreen_MoneyText;
    [SerializeField] private Transform tapToStartImage;


    [Space(5)]

    [Header("In-Game Screen")]
    [SerializeField] private RectTransform inGameScreen;
    [SerializeField] private TextMeshProUGUI inGameScreen_MoneyText;
    [SerializeField] private TextMeshProUGUI inGameScreen_LevelText;

    [Space(5)]

    [Header("Win Screen")]
    [SerializeField] private RectTransform winScreen;
    [SerializeField] private RectTransform winScreen_MoneyBG;
    [SerializeField] private TextMeshProUGUI winScreen_MoneyText;
    [SerializeField] private Image winScreen_LevelEndMoneyImage;
    [SerializeField] private TextMeshProUGUI winScreen_LevelEndMoneyText;
    [SerializeField] private RectTransform winScreen_MoneyImageRef;
    [SerializeField] private RectTransform winScreen_LightImage;
    [SerializeField] private RectTransform[] winScreen_moneyAnimImageRefPoints;
    [SerializeField] private RectTransform moneyAnimDestinationRefPoint;

    [Space(5)]

    [Header("Lose Screen")]
    [SerializeField] private RectTransform loseScreen;
    [SerializeField] private RectTransform loseScreen_LightImage;

    [Header("Stars")]
    [SerializeField] private RectTransform starPositionsRefPoint;
    [SerializeField] float starSlotBorder = 100f;
    List<Image> starSlotImages;

    [Space(5)]

    [Header("Buttons")]
    [SerializeField] private Button nextButton;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button inGameRetryButton;

    [Space(5)]

    [Header("Target Indicators")]
    [SerializeField] private RectTransform targetIndicatorsParent;
    //public List<TargetIndicator> targetIndicators = new List<TargetIndicator>();

    [Space(5)]

    [Header("Incrementals")]
    [Header("IncrementalExample")]
    [SerializeField] private GameObject incomeIncrementEnable;
    [SerializeField] private TextMeshProUGUI incomeIncrementEnable_LevelText;
    [SerializeField] private TextMeshProUGUI incomeIncrementEnable_MoneyText;

    [SerializeField] private GameObject incomeIncrementDisable;
    [SerializeField] private TextMeshProUGUI incomeIncrementDisable_LevelText;
    [SerializeField] private TextMeshProUGUI incomeIncrementDisable_MoneyText;

    [Space(5)]

    [Header("Event Channels")]
    [SerializeField] private InGameEventChannel inGameEventChannel;

    protected override void Awake()
    {
        base.Awake();

        inGameEventChannel.GameStartedEvent += OnGameStarted;
        inGameEventChannel.LevelStartedEvent += OnLevelStarted;
        inGameEventChannel.LevelAccomplishedEvent += OnLevelAccomplished;
        inGameEventChannel.LevelFailedEvent += OnLevelFailed;
        inGameEventChannel.MoneyUpdatedEvent += OnMoneyUpdated;
    }

    void OnDestroy()
    {
        inGameEventChannel.GameStartedEvent -= OnGameStarted;
        inGameEventChannel.LevelStartedEvent -= OnLevelStarted;
        inGameEventChannel.LevelAccomplishedEvent -= OnLevelAccomplished;
        inGameEventChannel.LevelFailedEvent -= OnLevelFailed;
        inGameEventChannel.MoneyUpdatedEvent -= OnMoneyUpdated;
    }

    Tween tapToStartTween;
    void Start()
    {
        System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
        DOTween.useSafeMode = false;
        tapToStartImage.transform.DORewind();
        tapToStartTween = tapToStartImage.transform.DOPunchScale(Vector3.one * .2f, 2f, elasticity: 0, vibrato: 1)
            .SetEase(Ease.Linear)
            .SetLoops(-1);
    }

    void Update()
    {
        //UpdateTargetIndicators();
    }

    void OnGameStarted()
    {
        startScreen_MoneyText.text = GameManager.Instance.currentMoney.ToString();
        startScreen_LevelText.text = "Level " + GameManager.Instance.level.ToString();

        HandleIncrementals();
    }

    void OnLevelStarted()
    {
        inGameScreen_MoneyText.text = Mathf.RoundToInt(GameManager.Instance.currentMoney).ToString();
        inGameScreen_LevelText.text = "Level " + GameManager.Instance.level.ToString();

        startScreen.gameObject.SetActive(false);
        inGameScreen.gameObject.SetActive(true);
    }

    void OnLevelAccomplished()
    {
        winScreen_MoneyText.text = GameManager.Instance.currentMoney.ToString();
        winScreen_LevelEndMoneyText.text = Mathf.RoundToInt(GameManager.Instance.moneyEarnedInLevel * .5f) + " x " + GameManager.Instance.multiplier;
        winScreen_LightImage.DORotate(new Vector3(0, 0, 360), 10f, RotateMode.FastBeyond360)
            .SetLoops(-1)
            .SetEase(Ease.Linear);

        inGameScreen.gameObject.SetActive(false);
        winScreen.gameObject.SetActive(true);
    }

    void OnLevelFailed()
    {
        loseScreen_LightImage.DORotate(new Vector3(0, 0, 360), 10f, RotateMode.FastBeyond360)
            .SetLoops(-1)
            .SetEase(Ease.Linear);

        inGameScreen.gameObject.SetActive(false);
        loseScreen.gameObject.SetActive(true);
    }

    Tween moneyNumeratorTween;
    void OnMoneyUpdated(int updatedAmount)
    {
        if (moneyNumeratorTween != null && moneyNumeratorTween.IsActive())
        {
            moneyNumeratorTween.Kill();
        }

        moneyNumeratorTween = DOVirtual.Int(int.Parse(inGameScreen_MoneyText.text), GameManager.Instance.currentMoney, .5f, intValue =>
        {
            inGameScreen_MoneyText.text = intValue.ToString();
            startScreen_MoneyText.text = intValue.ToString();
        }).OnComplete(() => moneyNumeratorTween = null);
    }


    #region TargetIndicators

    //public TargetIndicator AddTargetIndicator(GameObject target, Color color, Sprite inScreenImage, Sprite offScreenImage)
    //{
    //    Canvas canvas = GetComponent<Canvas>();
    //    //TargetIndicator indicator = Instantiate(targetIndicatorPrefab, canvas.transform);
    //    TargetIndicator indicator = ObjectPooler.Instance.SpawnFromPool("targetIndicator", transform.position, Quaternion.identity, false).GetComponent<TargetIndicator>();
    //    indicator.InitialiseTargetIndicator(target, CameraController.Instance.cam, canvas);
    //    indicator.SetImageAndColors(color, inScreenImage, offScreenImage);
    //    indicator.transform.SetParent(targetIndicatorsParent, false);
    //    indicator.rectTransform.localScale = Vector3.one * .45f;
    //    targetIndicators.Add(indicator);

    //    indicator.gameObject.SetActive(true);

    //    return indicator;
    //}

    //void UpdateTargetIndicators()
    //{
    //    if (targetIndicators.Count > 0)
    //    {
    //        targetIndicators.ForEach(targetIndicator => targetIndicator.UpdateTargetIndicator());
    //    }
    //}

    //public void ChangeIndicatorTarget(TargetIndicator indicator, GameObject target)
    //{
    //    indicator.InitialiseTargetIndicator(target, CameraController.Instance.cam, GetComponent<Canvas>());
    //}

    //public void RemoveTargetIndicator(TargetIndicator indicator)
    //{
    //    indicator.gameObject.SetActive(false);
    //    targetIndicators.Remove(indicator);

    //    ObjectPooler.Instance.PushToQueue("targetIndicator", indicator.gameObject, false);
    //}

    #endregion

    #region Button Clicks

    public void TapToStartButtonClick()
    {
        Taptic.Light();

        startScreen.gameObject.SetActive(false);
        inGameScreen.gameObject.SetActive(true);

        GameManager.Instance.StartLevel();

        tapToStartTween.Kill();
    }

    public void RetryButtonClick()
    {
        Taptic.Light();
        retryButton.interactable = false;
        GameManager.Instance.RestartLevel();
    }

    public void NextLevelButtonClick()
    {
        Taptic.Light();
        nextButton.interactable = false;
        GameManager.Instance.NextLevel();
    }

    public void RefreshButtonClick()
    {
        Taptic.Light();
        inGameRetryButton.interactable = false;
        GameManager.Instance.RestartLevel();
    }

    #endregion

    #region Incrementals

    private void HandleIncrementals()
    {
        //int currentGem = GameManager.Instance.currentGem;
        //Settings settings = GameManager.Instance.settings;

        //// income
        //int incomeLevel = GameManager.Instance.incomeLevel;
        //int incomeUpgradePrice = settings.GetIncomeUpgradePrice(incomeLevel);

        //if (incomeUpgradePrice <= currentGem)
        //{
        //    incomeIncrementDisable.SetActive(false);
        //    incomeIncrementEnable.SetActive(true);

        //    incomeIncrementEnable_LevelText.text = "LVL " + (incomeLevel);
        //    incomeIncrementEnable_MoneyText.text = incomeUpgradePrice.ToString();
        //}
        //else
        //{
        //    incomeIncrementEnable.SetActive(false);
        //    incomeIncrementDisable.SetActive(true);

        //    incomeIncrementDisable_LevelText.text = "LVL " + (incomeLevel);
        //    incomeIncrementDisable_MoneyText.text = incomeUpgradePrice.ToString();
        //}
    }

    public void IncomeIncrementalButtonClick()
    {
        //int currentGem = GameManager.Instance.currentGem;
        //Settings settings = GameManager.Instance.settings;

        //// income
        //int incomeLevel = GameManager.Instance.incomeLevel;
        //int incomeUpgradePrice = settings.GetIncomeUpgradePrice(incomeLevel);
        //int nextUpgradePrice = settings.GetIncomeUpgradePrice(incomeLevel + 1);

        //CheckSpawnLevelIncremental(currentGem - incomeUpgradePrice);

        //if (currentGem - incomeUpgradePrice >= nextUpgradePrice)
        //{
        //    incomeIncrementDisable.SetActive(false);
        //    incomeIncrementEnable.SetActive(true);

        //    incomeIncrementEnable_LevelText.text = "LVL " + (incomeLevel + 1);
        //    incomeIncrementEnable_MoneyText.text = nextUpgradePrice.ToString();
        //}
        //else
        //{
        //    incomeIncrementEnable.SetActive(false);
        //    incomeIncrementDisable.SetActive(true);

        //    incomeIncrementDisable_LevelText.text = "LVL " + (incomeLevel + 1);
        //    incomeIncrementDisable_MoneyText.text = nextUpgradePrice.ToString();
        //}

        //GameManager.Instance.UpdateGem(-incomeUpgradePrice);
        //GameManager.Instance.UpgradeIncomeLevel();
    }

    void CheckSpawnLevelIncremental(int moneyToCheckFor)
    {
        //Settings settings = GameManager.Instance.settings;
        //int spawnLevel = GameManager.Instance.spawnLevelLevel;
        //int spawnLevelUpgradePrice = settings.GetSpawnUpgradePrice(spawnLevel);

        //if (moneyToCheckFor >= spawnLevelUpgradePrice)
        //{
        //    spawnLevelIncrementDisable.SetActive(false);
        //    spawnLevelIncrementEnable.SetActive(true);

        //    spawnLevelIncrementEnable_LevelText.text = "LVL " + (spawnLevel);
        //    spawnLevelIncrementEnable_MoneyText.text = spawnLevelUpgradePrice.ToString();
        //}
        //else
        //{
        //    spawnLevelIncrementEnable.SetActive(false);
        //    spawnLevelIncrementDisable.SetActive(true);

        //    spawnLevelIncrementDisable_LevelText.text = "LVL " + (spawnLevel);
        //    spawnLevelIncrementDisable_MoneyText.text = spawnLevelUpgradePrice.ToString();
        //}
    }

    IEnumerator IncrementalsAnimationCoroutine(params Transform[] incrementals)
    {
        yield return new WaitForSeconds(2.0f);

        Sequence sequence = DOTween.Sequence();

        Ease ease = Ease.InOutBounce;
        Vector3 punchScale = Vector3.one * .1f;
        float duration = .5f;
        int vibrato = 1;


        foreach (Transform incremental in incrementals)
        {
            sequence.Join(incremental.DOPunchScale(punchScale, duration, vibrato).SetEase(ease));
        }

        sequence.SetLoops(-1, LoopType.Yoyo);
        sequence.SetDelay(1.5f);
    }

    #endregion
}