using UnityEngine;

namespace Core.Configs
{
    [CreateAssetMenu(fileName = "InputSettings", menuName = "Settings/InputSettings")]
    public class InputSettings : ScriptableObject
    {
        public LayerMask connectorLayerMask;
        public LayerMask pawnLayerMask;

        public float holdThreshold = 0.1f;
        public float maxClickDistance = 5f;
    }
}