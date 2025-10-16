using AudioSystem.Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AudioSystem.Data
{
    [System.Serializable]
    public struct BPMChangeEvent
    {
        public float time;   // 时间点（秒）
        public int bpm;      // 该时间点的BPM值
    }
    [CreateAssetMenu(menuName = "Audio/BGM Data")]
    public class AudioBgmData : AudioDataBase
    {
        public int intialBpm = 60;// 初始BPM
        public float length;
        public bool isInit; // 是否初始化

        //// 预留的变频接口
        public List<BPMChangeEvent> bpmChangeEvents; 
        [System.NonSerialized] public Dictionary<int, float> bpmTime;
        // 编辑器使用的计算后字典
        private void OnEnable()
        {
            bpmTime ??= new Dictionary<int, float>();
            isInit = false;
            isLoop = false; 
        }
    }

}