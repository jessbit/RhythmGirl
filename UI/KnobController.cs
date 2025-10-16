using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class KnobController : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    [Header("旋转设置")]
    public float minAngle = -180f;      // 最小角度（右转极限，音量100%）
    public float maxAngle = 0f;          // 最大角度（左转极限，音量0%）
    [Header("旋转灵敏度")]
    public float rotationSensitivity = 0.5f; 
    public Text volumeText;

    private Vector2 _initialMousePos;
    private float _initialRotation;
    private int _currentVolume;
    private RectTransform _knobTransform;

    void Start()
    {
        _knobTransform = GetComponent<RectTransform>();
        // 初始角度设为-180°（音量100%）
        _knobTransform.localEulerAngles = new Vector3(0, 0, minAngle);
        // 初始化音量显示
        UpdateVolumeFromAngle();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _initialMousePos = eventData.position;
        _initialRotation = NormalizeAngle(_knobTransform.localEulerAngles.z);
    }

    public void OnDrag(PointerEventData eventData)
    {
        // 1. 计算目标角度
        float deltaX = eventData.position.x - _initialMousePos.x;
        float targetAngle = Mathf.Clamp(
            _initialRotation + deltaX * rotationSensitivity, 
            minAngle, 
            maxAngle
        );
        
        // 2. 应用旋转
        _knobTransform.localEulerAngles = new Vector3(0, 0, targetAngle);
        
        // 3. 基于角度计算音量（核心改进）
        UpdateVolumeFromAngle();
    }

    // 核心：根据角度精确计算音量
    private void UpdateVolumeFromAngle()
    {
        float currentAngle = NormalizeAngle(_knobTransform.localEulerAngles.z);
        
        // 角度到音量的线性映射公式：
        // 当前角度在[minAngle, maxAngle]区间 → 音量范围[100, 0]
        float volumePercent = Mathf.InverseLerp(minAngle, maxAngle, currentAngle);
        _currentVolume = Mathf.RoundToInt(100 * (1 - volumePercent));
        
        // 更新UI文本
        volumeText.text = $"{_currentVolume}";
        ChangeVolume(_currentVolume);
    }

    private void ChangeVolume(float volume)
    {
        BeatManager.Instance.audioSource.volume = volume;
        GameManager.Instance.effect.volume = volume;
    }
    // 角度规范化
    private float NormalizeAngle(float angle)
    {
        angle = (angle + 180f) % 360f - 180f;
        return angle > 0 ? angle - 360f : angle;
    }
}