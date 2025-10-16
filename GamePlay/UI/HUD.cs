using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoSingleton<HUD>
{

    public Text Combo;
    public Animator ComboAnim;
    public Image ComboBackground;
    public static readonly Color ComboColor1 = new Color32(55, 24, 50,255);
    public static readonly Color ComboColor2 = new Color32(16, 44, 41,255);
    public static readonly Color ComboColor3= new Color32(100, 34, 24,255);
    public Text Score;
    public Text PauseScore;
    public Text StarDeley;
    public Image LevelStage;
    public Sprite[] LevelStageSprites;
    public GameObject HPList;
    public GameObject _HeartPrefab;
    public List<Animator> hearts  = new ();
    protected int initHearts;
    public Button pauseButton;
	public Text MissDefend;
    public RectTransform progressLine;
    public float progressLineWidth;
    public RectTransform progressPoint;
    public GameObject PauseMenu;
    public GameManager gameManager;
    public Image SkillBackground;
    private void Awake()
    {
        gameManager =GameManager.Instance;
        pauseButton.onClick.AddListener(PauseGame);
        initHearts = gameManager.initialRetries;
        progressLineWidth = progressLine.rect.width;
        SkillBackground.color = Color.clear;
    }

    private void Start()
    {
        InitHeart();
    }

    public void PauseGame()
    {
        StartCoroutine(PauseGameCoroutine());
        //gameManager.PauseGame();
    }

    protected IEnumerator PauseGameCoroutine()
    {
        if (!gameManager.isPlaying) yield return new WaitForSecondsRealtime(0.1f);
        gameManager.PauseGame();
    }

    public void StarDelayChange(int index)
    {
        StarDeley.text = index.ToString();
        if (index == 0)
        {
            StarDeley.color = Color.clear;
        }
        else
        {
            StarDeley.color = Color.yellow;
        }
    }
    public void ReLoadGame()
    {
        StartCoroutine(ReloadGameCoroutine());
    }
    protected IEnumerator ReloadGameCoroutine()
    {
        yield return new WaitForSecondsRealtime(0.1f);
        PauseMenu.SetActive(false);
        gameManager.Reload();
    }
    public void ReSelectGame(string sceneName)
    {
        StartCoroutine(ReSelectGameCoroutine(sceneName));
    }
    protected IEnumerator ReSelectGameCoroutine(string sceneName)
    {
        yield return new WaitForSecondsRealtime(0.1f);
        PauseMenu.SetActive(false);
        gameManager.Load(sceneName);
    }
    public void OnGameStart()
    {
        BeatManager.Instance.OnBeatIndexChanged += BeatHearts;
        QuickEvent.SubscribeListener<PlayerHPChangeEvent>(HPChangeEvent);
        SystemManager.Instance.GetSystem<ScoreSystem>().OnComboChange += UpdateCombo;
        SystemManager.Instance.GetSystem<ScoreSystem>().OnScoreChange += UpdateScore;
        SystemManager.Instance.GetSystem<ScoreSystem>().OnMissCardChange += UpdateMissCard;
        SystemManager.Instance.GetSystem<ScoreSystem>().OnLevelChange += UpdateLevelStage;
        SystemManager.Instance.GetSystem<RythmSystem>().beatManager.OnProgressMove += UpdateProgress;
        SystemManager.Instance.GetSystem<InputSystem>().StartRecord += SillEffectEnable;
        SystemManager.Instance.GetSystem<InputSystem>().EndRecord += SillEffectDisable;
    }
    private void OnDestroy()
    {
        BeatManager.Instance.OnBeatIndexChanged -= BeatHearts;
        QuickEvent.UnsubscribeListener<PlayerHPChangeEvent>(HPChangeEvent);
        SystemManager.Instance.GetSystem<ScoreSystem>().OnComboChange -= UpdateCombo;
        SystemManager.Instance.GetSystem<ScoreSystem>().OnScoreChange -= UpdateScore;
        SystemManager.Instance.GetSystem<ScoreSystem>().OnMissCardChange -= UpdateMissCard;
        SystemManager.Instance.GetSystem<ScoreSystem>().OnLevelChange -= UpdateLevelStage;
        SystemManager.Instance.GetSystem<RythmSystem>().beatManager.OnProgressMove -= UpdateProgress;
        SystemManager.Instance.GetSystem<InputSystem>().StartRecord -= SillEffectEnable;
        SystemManager.Instance.GetSystem<InputSystem>().EndRecord -= SillEffectDisable;
    }
    
    public void SillEffectEnable()
    {
            SkillBackground.color = Color.white;
    }
    public void SillEffectDisable()
    {
        SkillBackground.color = Color.clear;
    }
    protected void UpdateCombo(int combo)
    {
        if (combo == 0)
        {
           LevelStage.color= Color.clear;
           ComboBackground.color= Color.clear;
           Combo.color=Color.clear;
        }
        else
        {
            LevelStage.color = Color.white;
            ComboBackground.color= Color.white;
            if (combo< 10)
            {
                Combo.color = ComboColor1;
            }
            else if (combo is > 10 and < 100)
            {
                Combo.color = ComboColor2;
            }else if (combo >= 100)
            {
                Combo.color = ComboColor3;
            }
        }
        Combo.text = combo.ToString();
        ComboAnim.SetInteger("Combo",combo);
    }
    protected void UpdateLevelStage(LevelMuti level)
    {
        switch (level)
        {
            case LevelMuti.S:
                LevelStage.sprite = LevelStageSprites[LevelStageSprites.Length - 1];
                break;
            case LevelMuti.A:
                LevelStage.sprite = LevelStageSprites[LevelStageSprites.Length - 2];
                break;
            default:
                LevelStage.sprite = LevelStageSprites[0];
                break;
        }
    }
    protected void UpdateMissCard(int misscard)
    {
        MissDefend.text = misscard.ToString();
    }
    protected void UpdateScore(int score)
    {
       Score.text = score.ToString();
       PauseScore.text = score.ToString();
    }
    protected void HPChangeEvent(PlayerHPChangeEvent e)
    {
        if (e.damage > 0)
        {
            KillHeart();
        }
        else
        {
            RecoverHeart();
        }
    }

    protected void UpdateProgress(float progress)
    {
        var moveLocation = progress * progressLineWidth;
        progressPoint.anchoredPosition = new Vector2(moveLocation, 0);
    }
    protected void InitHeart()
    {
        for (int i = 0; i < initHearts; i++)
        {
            AddHeart();
        }
    }

    protected void AddHeart()
    {
        var heart = Instantiate(_HeartPrefab,HPList.transform);
        var heartAnim = heart.transform.gameObject.GetComponent<Animator>();
        hearts.Add(heartAnim);
        heartAnim.SetTrigger("Recover");
    }
    protected void BeatHearts(int index)
    {
        /*foreach (var anim in hearts)
        {
            anim.SetTrigger("Beat");
        }*/
        StartCoroutine(BeatHeartsDelay());
    }

    IEnumerator BeatHeartsDelay()
    {
        int index = 0;
        while (index<hearts.Count)
        {
            hearts[index].SetTrigger("Beat");
            yield return new WaitForSeconds(0.01f);
            index++;
        }
    }
    public int FindHeart(bool active)
    {
        var index = hearts.Count-1;
        while (index >= 0)
        {
            var heart = hearts[index];
            if (heart.gameObject.activeSelf == active)
            {
                return index;
            }

            index--;
        }
        return -1;
    }
    protected void KillHeart()
    {
        var index = FindHeart(true);
        if (index == -1) return;
        var heart = hearts[index];
        heart.SetTrigger("Hurted");
        StartCoroutine(WaitForActive(heart,false));
    }
    
    protected void RecoverHeart()
    {
        var index = FindHeart(false);
        if (index == -1)
        {
			if(hearts.Count < GameManager.Instance.maxRetries)	AddHeart();
            return;
        }
        var heart = hearts[index];
        heart.gameObject.SetActive(true);
        heart.SetTrigger("Recover");
    }

    protected IEnumerator WaitForActive(Animator heart,bool active)
    {
        yield return new WaitForSeconds(0.08f);
        heart.gameObject.SetActive(active);
    }
}
