// 基类: 通用音频数据
using UnityEngine;

namespace AudioSystem.Data
{

    [System.Serializable]
    public class AudioDataBase : ScriptableObject
    {
        public int id;
        public AudioClip audioClip;
        [Range(0f, 1f)] public float volume = 1f;
        public bool isLoop = false; // 默认音效不循环，BGM可覆盖
    }
}