using UnityEngine;

namespace Core.Configs
{
    [CreateAssetMenu(fileName = "CameraSettings", menuName = "Settings/CameraSettings")]
    public class CameraSettings : ScriptableObject
    {
        [Header("Zoom Settings")]
        [Tooltip("Минимальный уровень зума (ближе к камере)")]
        public float minZoom = 5f;

        [Tooltip("Максимальный уровень зума (дальше от камеры)")]
        public float maxZoom = 50f;

        [Tooltip("Скорость зума")]
        public float zoomSpeed = 10f;

        [Header("Drag Settings")]
        [Tooltip("Скорость перетаскивания камеры")]
        public float dragSpeed = 1f;

        [Tooltip("Чувствительность перетаскивания")]
        public float dragSensitivity = 1f;
    }
}