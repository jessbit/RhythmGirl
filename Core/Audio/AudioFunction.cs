using System.Collections;
using UnityEngine;
using AudioSystem.Data;

namespace AudioSystem.function
{
    /// <summary>
    /// 音频功能类 - 负责音频播放控制和速度切换
    /// </summary>
    public class AudioFunction : MonoBehaviour
    {
        [Header("音频配置")]
        public AudioSource audioSource;

        [Header("播放倍数设置")]
        public float[] playbackSpeeds = { 1f, 1.5f, 2f };

        [Header("淡入淡出设置")]
        public float fadeTime = 0.5f;

        [Header("调试")]
        public bool showDebugInfo = false;

        // 播放状态
        private AudioBgmData currentTrack;
        private bool isPlaying = false;
        private bool isSpeedChanging = false;
        private int currentSpeedIndex = 0;

        // 节拍计算
        private float playStartTime;
        private float currentBeat;
        private float beatInterval;

        // 协程
        private Coroutine speedChangeCoroutine;

        void Start()
        {
            InitializeAudioSource();
        }

        void Update()
        {
            if (isPlaying)
            {
                UpdateBeatCounter();
            }
        }

        /// <summary>
        /// 初始化音频源
        /// </summary>
        private void InitializeAudioSource()
        {
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
            audioSource.playOnAwake = false;
            audioSource.loop = true;
        }

        /// <summary>
        /// 开始播放
        /// </summary>
        public void StartPlayback(AudioBgmData musicData)
        {
            if (musicData?.audioClip == null) return;

            currentTrack = musicData;
            currentSpeedIndex = 0;

            audioSource.clip = musicData.audioClip;
            audioSource.volume = musicData.volume;
            audioSource.pitch = playbackSpeeds[currentSpeedIndex];
            audioSource.Play();

            isPlaying = true;
            playStartTime = Time.time;
            beatInterval = 60f / (musicData.intialBpm * playbackSpeeds[currentSpeedIndex]);

            if (showDebugInfo)
                Debug.Log($"开始播放: {musicData.audioClip.name}, 速度: {playbackSpeeds[currentSpeedIndex]}x");
        }

        /// <summary>
        /// 停止播放
        /// </summary>
        public void StopPlayback()
        {
            if (speedChangeCoroutine != null)
            {
                StopCoroutine(speedChangeCoroutine);
                speedChangeCoroutine = null;
            }

            audioSource.Stop();
            isPlaying = false;
            isSpeedChanging = false;
            currentBeat = 0f;
        }

        /// <summary>
        /// 切换到下一个速度
        /// </summary>
        public void SwitchToNextSpeed()
        {
            if (!isPlaying || isSpeedChanging) return;

            int nextSpeedIndex = (currentSpeedIndex + 1) % playbackSpeeds.Length;
            SwitchToSpeed(nextSpeedIndex);
        }

        /// <summary>
        /// 切换到指定速度
        /// </summary>
        public void SwitchToSpeed(int speedIndex)
        {
            if (speedIndex < 0 || speedIndex >= playbackSpeeds.Length || speedIndex == currentSpeedIndex)
                return;

            if (speedChangeCoroutine != null)
                StopCoroutine(speedChangeCoroutine);

            speedChangeCoroutine = StartCoroutine(PerformSpeedChange(speedIndex));
        }

        /// <summary>
        /// 执行速度切换
        /// </summary>
        private IEnumerator PerformSpeedChange(int targetSpeedIndex)
        {
            isSpeedChanging = true;
            float originalVolume = audioSource.volume;
            float targetSpeed = playbackSpeeds[targetSpeedIndex];

            // 淡出
            yield return StartCoroutine(FadeVolume(originalVolume, 0f, fadeTime * 0.5f));

            // 切换速度
            audioSource.pitch = targetSpeed;
            currentSpeedIndex = targetSpeedIndex;
            beatInterval = 60f / (currentTrack.intialBpm * targetSpeed);

            // 淡入
            yield return StartCoroutine(FadeVolume(0f, originalVolume, fadeTime * 0.5f));

            isSpeedChanging = false;

            if (showDebugInfo)
                Debug.Log($"速度切换完成: {targetSpeed}x");
        }

        /// <summary>
        /// 音量淡入淡出
        /// </summary>
        private IEnumerator FadeVolume(float startVolume, float endVolume, float duration)
        {
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                float progress = elapsedTime / duration;
                audioSource.volume = Mathf.Lerp(startVolume, endVolume, progress);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            audioSource.volume = endVolume;
        }

        /// <summary>
        /// 更新节拍计算
        /// </summary>
        private void UpdateBeatCounter()
        {
            if (currentTrack == null || beatInterval <= 0) return;

            float playTime = Time.time - playStartTime;
            currentBeat = playTime / beatInterval;
        }

        // 公共属性
        public bool IsPlaying() => isPlaying;
        public float GetCurrentSpeed() => playbackSpeeds[currentSpeedIndex];
        public float GetCurrentBeat() => currentBeat;
        public bool IsSpeedChanging() => isSpeedChanging;
        public float GetPlayTime() => isPlaying ? (Time.time - playStartTime) : 0f;
        
    }
}