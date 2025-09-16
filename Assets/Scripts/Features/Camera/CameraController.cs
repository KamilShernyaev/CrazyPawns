using UnityEngine;
using Core.Configs;

namespace Features.Camera
{
    public class CameraController
    {
        private readonly UnityEngine.Camera _camera;
        private readonly CameraSettings _settings;

        private Vector3 _lastMousePosition;
        private bool _isDragging;

        public CameraController(UnityEngine.Camera camera, CameraSettings settings)
        {
            _camera = camera;
            _settings = settings;
        }

        public void BeginDrag(Vector3 mousePosition)
        {
            _lastMousePosition = mousePosition;
            _isDragging = true;
        }

        public void Drag(Vector3 mousePosition)
        {
            if (!_isDragging) return;

            var mouseDelta = mousePosition - _lastMousePosition;

            var right = _camera.transform.right;
            var forward = Vector3.Cross(right, Vector3.up);

            var move = (-right * mouseDelta.x + -forward * mouseDelta.y) * _settings.dragSpeed *
                       _settings.dragSensitivity * Time.deltaTime;

            var newPosition = _camera.transform.position + move;
            newPosition.y = _camera.transform.position.y;

            _camera.transform.position = newPosition;

            _lastMousePosition = mousePosition;
        }

        public void EndDrag()
        {
            _isDragging = false;
        }

        public void Zoom(float scrollDelta, Vector3 mousePosition)
        {
            if (Mathf.Abs(scrollDelta) < 0.01f) return;

            var ray = _camera.ScreenPointToRay(mousePosition);
            var groundPlane = new Plane(Vector3.up, Vector3.zero);

            if (!groundPlane.Raycast(ray, out var enter)) return;

            var hitPoint = ray.GetPoint(enter);

            var direction = (_camera.transform.position - hitPoint).normalized;

            var distance = Vector3.Distance(_camera.transform.position, hitPoint);

            var newDistance = Mathf.Clamp(distance - scrollDelta * _settings.zoomSpeed, _settings.minZoom,
                _settings.maxZoom);

            _camera.transform.position = hitPoint + direction * newDistance;
        }
    }
}