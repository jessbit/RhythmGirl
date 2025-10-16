using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;


[RequireComponent(typeof(BeatManager))]
[RequireComponent(typeof(SystemManager))]
public class GameManager : MonoSingleton<GameManager>
{
    [CanBeNull] public List<GameLevel> levels;
    public float m_gridSize;
    //public List<BaseGameSystem> GameSystems;
    [Header("GameSet")]
    //public SkillManager skillManager;
    public bool isPlaying;
    public int initialRetries = 3;
    public int maxRetries;
	public int InitMissCards=3;
    protected int m_retries;
    protected int m_dataIndex;
    [CanBeNull] protected DateTime m_creationTime;
    [CanBeNull] protected DateTime m_updateTime;
    [SerializeField] public SkillManager skills;
    [CanBeNull] public SerializableDictionary<string,bool> skillsManager;
    public int m_baseInputScore =20;
    public int initSuperTimeSkillScale;
    public  AudioSource effect;
    public  List<AudioClip> effects;
    #region Loading

    [Header("Loading Minimum Time")]
    protected bool hasInitSystem;
    public float startDelay = 1f;
    public float finishDelay = 1f;
    public bool isLoading { get;protected set; }
    public float loadingProgress { get;protected set; }
    public string currentScene => SceneManager.GetActiveScene().name;
    [CanBeNull] public UnityEvent OnLoadStart;
    [CanBeNull] public UnityEvent OnLoadFinish;
    [CanBeNull] public UnityEvent OnSavingRequested;
    #endregion
    [SerializeField] public GameSaver gameSaver;
    public int LevelIndex;
    private void Awake() {
        DontDestroyOnLoad (gameObject);
        OnAwake();
        maxRetries = 5;
        //var data = gameSaver.Load(0);
        //LoadData(data);
    }

    public void LoadData(GameData data)
    {
        if (data == null) return;
        initialRetries = data.initHearts;
        for (int i = 0; i < levels.Count; i++)
        {
            levels[i].LoadState(data.levels[i]);
        }

        skillsManager = data.skillsManager;
    }
    private void Start() {
        // 在Start中初始化，确保所有Awake都已执行
        Init();
        SystemManager.Instance.GetSystem<ScoreSystem>().OnLevelChange += OnLevelChange;
    }
    public void Init(){
        RegistSystems();
        if (SceneManager.GetActiveScene().buildIndex >= LevelIndex)
        {
            SystemManager.Instance.InitializeAllSystems();
            isPlaying = true;
            SystemManager.Instance.GetSystem<LevelManager>().LoadLevel(); 
            hasInitSystem = true;
        }
        skills.InitSkillManager();
    }

    public void PauseGame()
    {
        if (isPlaying)
        {
            SystemManager.Instance.PauseSystems();
            isPlaying=false;
            HUD.Instance.PauseMenu.SetActive(true);
        }
        else
        {
            SystemManager.Instance.ResumeSystems();
            isPlaying = true;
            HUD.Instance.PauseMenu.SetActive(false);
        }
    }

    #region Load Func

    public void LoadState(int index, GameData data)
    {
        m_dataIndex = index;
        m_retries = data.initHearts;
        m_creationTime = DateTime.Parse(data.createdAt);
        m_updateTime = DateTime.Parse(data.updatedAt);
        skillsManager = data.skillsManager;
        for (int i = 0; i < data.levels.Length; i++)
        {
            levels[i].LoadState(data.levels[i]);
        }
    }
    public void Reload()
    {
        StartCoroutine(LoadRoutine(currentScene));
    }
    public void Load(string scene)
    {
        if (!isLoading && (currentScene != scene))
        {
            StartCoroutine(LoadRoutine(scene));
        }
    }

    protected int FindSceneIndex(string scene)
    {
        Scene s = SceneManager.GetSceneByName(scene);
        return s.buildIndex;
    }
    protected IEnumerator LoadRoutine(string scene)
    {
        OnLoadStart?.Invoke();
        isLoading = true;
        isPlaying = false;
        //yield return new WaitForSeconds(startDelay);
        var operation = SceneManager.LoadSceneAsync(scene);
        while (!operation.isDone)
        {
            loadingProgress = operation.progress;
            yield return null;
        }
        loadingProgress = 1f;
        if (!hasInitSystem)
        {
            SystemManager.Instance.InitializeAllSystems();
            hasInitSystem = true;
        }
        if (SceneManager.GetActiveScene().buildIndex > 1)
        {
            Debug.Log("Loading Level");
            isPlaying=true;
            SystemManager.Instance.GetSystem<LevelManager>().LoadLevel();
        }
        else
        {
            SystemManager.Instance.ResetAllSystems();
        }
        ChangeGameTimeScale();
        //yield return new WaitForSeconds(finishDelay);
        isLoading = false;
        //EndSet
        OnLoadFinish?.Invoke();
    }
    
    public virtual LevelData[] LevelsData()
    {
        return levels.Select(level => level.ToData()).ToArray();
    }

    public virtual GameLevel GetCurrentLevel()
    {
        var scene = currentScene;
        return levels.Find((level)=>level.scene == scene);
    }
    public virtual void OnLevelChange(LevelMuti level)
    {
        switch (level)
        {
            case LevelMuti.S:
                ChangeGameTimeScale(1.25f);
                break;
            case LevelMuti.A:
                ChangeGameTimeScale(1.15f);
                break;
            default:
                ChangeGameTimeScale();
                break;
        }
    }
    public virtual void ChangeGameTimeScale(float scale = 1)
    {
        Time.timeScale = scale;
        SystemManager.Instance.GetSystem<RythmSystem>().beatManager.ChangeAudioSpeed(scale);
    }
    public virtual int GetCurrentLevelIndex()
    {
        return levels.FindIndex((level) => level.scene == currentScene);
    }
    public virtual void UnlockLevelBySceneName(string sceneName)
    {
        var level = levels.Find((level) => level.scene == sceneName);

        if (level != null)
        {
            level.locked = false;
        }
    }
    public virtual void UnlockNextLevel()
    {
        var index = GetCurrentLevelIndex() + 1;
        if (index >= 0 && index < levels.Count)
        {
            levels[index].locked = false;
        }
    }
    public virtual void RequestSaving()
    {
        gameSaver.Save(ToData(), m_dataIndex);
        OnSavingRequested?.Invoke();
    }
    public virtual GameData ToData()
    {
        return new GameData()
        {
            initHearts = m_retries,
            levels = LevelsData(),
            createdAt = m_creationTime.ToString(),
            updatedAt = DateTime.UtcNow.ToString()
        };
    }
    #endregion

    public  void PlayEffect(int index)
    {
        effect.clip = effects[index];
        effect.Play();
    }
    public void RegistSystems(){
        // 确保SystemManager已初始化
        if (SystemManager.Instance == null) {
            Debug.LogError("SystemManager.Instance is null! Cannot register systems.");
            return;
        } 
        EnemyFactory.Initialize(m_gridSize);
        SystemManager.Instance.RegistSystem<LevelManager>();
        SystemManager.Instance.RegistSystem<RythmSystem>();
        SystemManager.Instance.RegistSystem<InputSystem>();
        SystemManager.Instance.RegistSystem<ScoreSystem>();
    }
    /*private void OnGUI() {
        SystemManager.Instance.GetSystem<InputSystem>().OnGUI();
    }*/
}

