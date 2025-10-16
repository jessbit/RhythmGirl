using System.Collections;
using UnityEngine;

namespace GamePlay.Rythm
{
    /// <summary>
    /// 代表一个独立的节拍音符UI元素。
    /// 负责自身的移动、重置和状态管理。
    /// </summary>
    public class NoteUI : MonoBehaviour
    {
        public Vector3 Direction { get; private set; }
        [SerializeField] private Vector3 _startPosition;
        [SerializeField] private Vector3 resetPos;

        [SerializeField] private float _speed;

        //private DualSidedBeatUIManager _manager;
        [SerializeField] protected float _audioDeltaTime;
        protected float beatInterval;
        [SerializeField]protected double elapsedTime;
        [SerializeField]protected double lastRecordTime;
        protected float startTime;
        protected float moveDistance;
        public bool isPlaying;
        /// <summary>
        /// 初始化音符
        /// </summary>
        /// <param name="startPos">起始位置（本地坐标）</param>
        /// <param name="speed">移动速度</param>
        /// <param name="direction">移动方向</param>
        /// <param name="resetPos">重置位置（本地坐标）</param>
        public void Initialize(Vector3 startPos, float speed, Vector3 direction,float moveDistance, Vector3 resetPos, float beatInterval)
        {
            _startPosition = startPos;
            // 使用本地坐标设置位置，避免层级嵌套问题
            transform.localPosition = _startPosition;
            _speed = speed;
            this.moveDistance = moveDistance;
            Direction = direction;
            gameObject.SetActive(true);
            this.resetPos = resetPos;
            this.beatInterval = beatInterval;
            lastRecordTime = startTime;
            startTime = Time.time;
            isPlaying = true;
            //BeatManager.Instance.OnBeatIndexChanged += NoteMoveTo;
        }

        /// <summary>()
        /// 每帧更新位置 - 使用本地坐标平滑移动
        /// </summary>
        void Update()
        {
            if(!isPlaying) return;
            NoteMove();
        }

        protected void NoteMoveTo(int index)
        {
            Vector3 newLocalPos = transform.localPosition + Direction * moveDistance;
            if (newLocalPos.x * resetPos.x <0) newLocalPos.x = resetPos.x;
            transform.localPosition = newLocalPos;
        }
        protected void NoteMove()
        {
            /*if (Mathf.Abs(transform.localPosition.x) <= 0.001f)
            {
                ResetNote();
            }*/
            var currentLocalPos = transform.localPosition;
            // 使用localPosition进行平滑移动，朝向中心点(x=0)
            // 如果距离中心点很近，直接移动到中心
            //elapsedTime = GlobalTimer.GetNowTimer() - lastRecordTime;
            //elapsedTime = GlobalTimer.GetTime()-lastRecordTime;
            elapsedTime = GlobalTimer.GetGameTime()-lastRecordTime;
            //elapsedTime+=Time.deltaTime;
            float progress = Mathf.Clamp01((float)elapsedTime / beatInterval);
            if ((_startPosition + Direction*moveDistance).x * resetPos.x <0) _startPosition.x = resetPos.x;
            Vector3 newLocalPos = Vector3.Lerp(currentLocalPos, _startPosition + Direction*moveDistance, progress);
            if (progress >= 1)
            {
                _startPosition = newLocalPos;
                lastRecordTime +=beatInterval;
                elapsedTime = 0;
            }
            transform.localPosition = newLocalPos;
        }
        /// <summary>
        /// 更新移动速度（例如BPM变化时）
        /// </summary>
        public void UpdateAudioDeltaTime(float newSpeed)
        {
            _audioDeltaTime = newSpeed;

        }

        public void UpdateSpeed(float newSpeed)
        {
            _speed = newSpeed;
        }

        /// <summary>
        /// 重置音符到其初始位置
        /// </summary>
        /// ///
        private void ResetNote()
        {
            // 通知管理器音符到达中心
            //_manager.OnNoteReachedCenter(this);
            // 使用本地坐标重置到重置位置，避免层级嵌套问题
            transform.localPosition = resetPos;
            _startPosition = resetPos;
            //StartCoroutine(ResetNoteCoroutine());
            Debug.Log($"ResetTime{GlobalTimer.GetTime()}");
        }

        public void ResetNotePosition(Vector3 resetPos)
        {
            transform.localPosition = resetPos;
            _startPosition = resetPos;
        }
    }
}