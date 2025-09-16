using Features.Connection;
using Features.Connector;
using Features.Input.Features.Input;
using UnityEngine;

namespace Features.Input
{
    public class ConnectorInputHandler : IInputHandler
    {
        private readonly UnityEngine.Camera _camera;
        private readonly LayerMask _connectorLayerMask;
        private readonly ConnectionController _connectionController;

        private ConnectorModel _startConnector;
        private bool _isDragging;

        public ConnectorInputHandler(UnityEngine.Camera camera, LayerMask connectorLayerMask, ConnectionController connectionController)
        {
            _camera = camera;
            _connectorLayerMask = connectorLayerMask;
            _connectionController = connectionController;
        }

        public bool OnPointerDown(Vector3 screenPosition)
        {
            var connector = GetConnectorUnderPointer(screenPosition);
            if (connector != null)
            {
                _startConnector = connector;
                return true;
            }

            return false;
        }

        public void OnClick(Vector3 screenPosition)
        {
            var connector = GetConnectorUnderPointer(screenPosition);
            if (connector != null && connector == _startConnector)
            {
                _connectionController.OnConnectorClicked(connector);
            }
            else
            {
                _connectionController.OnPointerDown(null);
            }
        }

        public void OnPointerDrag(Vector3 screenPosition)
        {
            var mouseWorldPos = GetMouseWorldPosition(screenPosition);

            if (!_isDragging)
            {
                if (_startConnector != null)
                {
                    _connectionController.OnPointerDown(_startConnector);
                    _isDragging = true;
                }
                else
                {
                    return;
                }
            }

            _connectionController.OnPointerDrag(mouseWorldPos);
        }

        public void OnPointerUp(Vector3 screenPosition)
        {
            if (!_isDragging) return;

            var endConnector = GetConnectorUnderPointer(screenPosition);
            _connectionController.OnPointerUp(endConnector);
            Reset();
        }

        public void Reset()
        {
            _isDragging = false;
            _startConnector = null;
        }

        private Vector3 GetMouseWorldPosition(Vector3 screenPosition)
        {
            var ray = _camera.ScreenPointToRay(screenPosition);
            var plane = new Plane(Vector3.up, Vector3.zero);
            return plane.Raycast(ray, out var enter) ? ray.GetPoint(enter) : Vector3.zero;
        }

        private ConnectorModel GetConnectorUnderPointer(Vector3 screenPosition)
        {
            var ray = _camera.ScreenPointToRay(screenPosition);
            if (!Physics.Raycast(ray, out var hit, 100f, _connectorLayerMask)) return null;
            var connectorView = hit.collider.GetComponent<ConnectorView>();
            return connectorView == null ? null : _connectionController.GetModelByView(connectorView);
        }
    }
}
