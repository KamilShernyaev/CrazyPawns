using UnityEngine;

namespace Core.Configs
{
    [CreateAssetMenu(fileName = "CameraSettings", menuName = "Settings/CameraSettings")]
    public class CameraSettings : ScriptableObject
    {
        [Header("Zoom Settings")]
        public float minZoom = 5f;
        public float maxZoom = 50f;
        public float zoomSpeed = 10f;

        [Header("Drag Settings")]
        public float dragSpeed = 1f;
        public float dragSensitivity = 1f;
    }
}