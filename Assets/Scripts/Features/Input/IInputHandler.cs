namespace Features.Input
{
    namespace Features.Input
    {
        public interface IInputHandler
        {
            bool OnPointerDown(UnityEngine.Vector3 screenPosition);
            void OnPointerDrag(UnityEngine.Vector3 screenPosition);
            void OnPointerUp(UnityEngine.Vector3 screenPosition);
            void Reset();
        }
    }
}