using System.Collections.Generic;
using System.Linq;
using Core.Configs;
using Features.Camera;
using Features.Connection;
using Features.Input.Features.Input;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Features.Input
{
    public class InputController : ITickable
    {
        private readonly CameraController _cameraController;
        private readonly List<IInputHandler> _inputHandlers = new();
        private IInputHandler _activeHandler;
        private float _pointerDownTime;
        private bool _isHolding;
        private Vector3 _pointerDownPosition;
        private readonly InputSettings _inputSettings;

        [Inject]
        public InputController(UnityEngine.Camera mainCamera, ConnectionController connectionController,
            InputSettings inputSettings,
            CameraController cameraController)
        {
            _cameraController = cameraController;
            _inputSettings = inputSettings;
            _inputHandlers.Add(new ConnectorInputHandler(mainCamera, inputSettings.connectorLayerMask,
                connectionController));
            _inputHandlers.Add(new PawnInputHandler(mainCamera, inputSettings.pawnLayerMask));
        }

        public void Tick()
        {
            if (UnityEngine.Input.GetMouseButtonDown(0))
            {
                _pointerDownPosition = UnityEngine.Input.mousePosition;
                OnPointerDown(_pointerDownPosition);
            }
            else if (UnityEngine.Input.GetMouseButton(0))
            {
                switch (_isHolding)
                {
                    case false when Time.time - _pointerDownTime >= _inputSettings.holdThreshold:
                    {
                        if (_activeHandler != null)
                        {
                            _activeHandler.OnPointerDrag(UnityEngine.Input.mousePosition);
                        }
                        else
                        {
                            _cameraController.Drag(UnityEngine.Input.mousePosition);
                        }

                        _isHolding = true;
                        break;
                    }
                    case true when _activeHandler != null:
                        _activeHandler.OnPointerDrag(UnityEngine.Input.mousePosition);
                        break;
                    case true:
                        _cameraController.Drag(UnityEngine.Input.mousePosition);
                        break;
                }
            }
            else if (UnityEngine.Input.GetMouseButtonUp(0))
            {
                var pointerUpPosition = UnityEngine.Input.mousePosition;
                var distance = Vector3.Distance(pointerUpPosition, _pointerDownPosition);

                if (!_isHolding && distance <= _inputSettings.maxClickDistance)
                {
                    if (_activeHandler is ConnectorInputHandler connectorHandler)
                    {
                        connectorHandler.OnClick(pointerUpPosition);
                    }
                    else if (_activeHandler != null)
                    {
                        _activeHandler.OnPointerUp(pointerUpPosition);
                    }
                    else
                    {
                        _cameraController.EndDrag();
                    }
                }
                else
                {
                    if (_activeHandler != null)
                        _activeHandler.OnPointerUp(pointerUpPosition);
                    else
                        _cameraController.EndDrag();
                }

                _activeHandler?.Reset();
                _activeHandler = null;
                _isHolding = false;
            }

            var scrollDelta = UnityEngine.Input.mouseScrollDelta.y;
            if (Mathf.Abs(scrollDelta) > 0.01f)
            {
                _cameraController.Zoom(scrollDelta, UnityEngine.Input.mousePosition);
            }

        }

        private void OnPointerDown(Vector3 screenPosition)
        {
            if (IsPointerOutsideBoard())
                return;

            _pointerDownTime = Time.time;
            _isHolding = false;

            foreach (var handler in _inputHandlers.Where(handler => handler.OnPointerDown(screenPosition)))
            {
                _activeHandler = handler;
                return;
            }

            _activeHandler = null;
            _cameraController.BeginDrag(screenPosition);
        }

        private bool IsPointerOutsideBoard()
        {
            return UnityEngine.EventSystems.EventSystem.current != null &&
                   UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();
        }
    }
}