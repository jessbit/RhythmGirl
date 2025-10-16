using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AudioSystem.Data;
using AudioSystem.function;

namespace AudioSystem.Manager
{
    /// <summary>
    /// 音频管理器 - 负责音频数据管理和播放控制
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Header("音频数据")]
        public List<AudioBgmData> musicList = new List<AudioBgmData>();

        [Header("播放控制")]
        public KeyCode playKey = KeyCode.K;
        public KeyCode speedKey = KeyCode.Space;
        public KeyCode switchKey = KeyCode.M;

        [Header("设置")]
        public bool autoInit = true;
        public bool showDebugInfo = false;

        // 数据管理
        private Dictionary<int, AudioBgmData> musicDatas = new Dictionary<int, AudioBgmData>();
        private List<int> musicIds = new List<int>();
        private int currentTrackId = 0;

        // 组件引用
        private AudioFunction audioFunction;

        // 属性
        public bool IsPlaying => audioFunction != null && audioFunction.IsPlaying();

        void Start()
        {
            InitializeComponents();
            if (autoInit)
                StartCoroutine(InitializeMusicData());
        }

        void Update()
        {
            HandleInput();
        }

        /// <summary>
        /// 初始化组件
        /// </summary>
        private void InitializeComponents()
        {
            audioFunction = GetComponent<AudioFunction>();
            if (audioFunction == null)
                audioFunction = gameObject.AddComponent<AudioFunction>();
        }

        /// <summary>
        /// 初始化音频数据
        /// </summary>
        private IEnumerator InitializeMusicData()
        {
            musicDatas.Clear();
            musicIds.Clear();

            foreach (var musicData in musicList)
            {
                if (musicData?.audioClip != null && musicData.intialBpm > 0)
                {
                    musicData.length = musicData.audioClip.length;
                    musicData.isInit = true;
                    musicDatas[musicData.id] = musicData;
                    musicIds.Add(musicData.id);
                }
                yield return null;
            }

            if (musicIds.Count > 0)
                currentTrackId = musicIds[0];

            Debug.Log($"音频管理器初始化完成，共{musicDatas.Count}个音频");
        }

        /// <summary>
        /// 处理输入
        /// </summary>
        private void HandleInput()
        {
            if (Input.GetKeyDown(playKey))
            {
                if (IsPlaying)
                    StopPlayback();
                else
                    StartPlayback();
            }

            if (Input.GetKeyDown(speedKey) && IsPlaying)
            {
                audioFunction.SwitchToNextSpeed();
            }

            if (Input.GetKeyDown(switchKey) && IsPlaying)
            {
                SwitchToNextTrack();
            }
        }

        /// <summary>
        /// 开始播放
        /// </summary>
        public void StartPlayback()
        {
            if (musicDatas.Count == 0)
            {
                Debug.LogWarning("没有可播放的音频数据");
                return;
            }

            if (!musicDatas.ContainsKey(currentTrackId) && musicIds.Count > 0)
                currentTrackId = musicIds[0];

            if (musicDatas.ContainsKey(currentTrackId))
            {
                audioFunction.StartPlayback(musicDatas[currentTrackId]);
            }
        }

        /// <summary>
        /// 停止播放
        /// </summary>
        public void StopPlayback()
        {
            audioFunction?.StopPlayback();
        }

        /// <summary>
        /// 切换到下一首
        /// </summary>
        public void SwitchToNextTrack()
        {
            if (musicIds.Count <= 1) return;

            int currentIndex = musicIds.IndexOf(currentTrackId);
            int nextIndex = (currentIndex + 1) % musicIds.Count;
            currentTrackId = musicIds[nextIndex];

            if (IsPlaying)
            {
                audioFunction.StopPlayback();
                StartPlayback();
            }
        }

        /// <summary>
        /// 根据ID获取音频数据
        /// </summary>
        public AudioBgmData GetMusicDataById(int id)
        {
            return musicDatas.ContainsKey(id) ? musicDatas[id] : null;
        }

        /*void OnGUI()
        {
            if (!showDebugInfo) return;

            GUILayout.BeginArea(new Rect(10, 10, 300, 150));
            GUILayout.Label("音频管理器调试", GUI.skin.box);

            if (musicDatas.Count > 0 && musicDatas.ContainsKey(currentTrackId))
            {
                var currentTrack = musicDatas[currentTrackId];
                GUILayout.Label($"当前音频ID: {currentTrackId}");
                GUILayout.Label($"音频名称: {currentTrack.audioClip?.name ?? "无"}");
                GUILayout.Label($"BPM: {currentTrack.intialBpm}");
                GUILayout.Label($"是否播放: {IsPlaying}");
            }

            GUILayout.Label($"总音频数: {musicDatas.Count}");
            GUILayout.EndArea();
        }*/
    }
}