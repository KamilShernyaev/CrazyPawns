using System.Collections.Generic;
using System.Linq;
using Features.Camera;
using Features.Connection;
using Features.Input.Features.Input;
using UnityEngine;
using UnityEngine.EventSystems;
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
        private const float HoldThreshold = 0.02f;

        [Inject]
        public InputController(UnityEngine.Camera mainCamera, ConnectionController connectionController,
            LayerMask connectorLayerMask,
            LayerMask pawnLayerMask,
            CameraController cameraController)
        {
            _cameraController = cameraController;

            _inputHandlers.Add(new ConnectorInputHandler(mainCamera, connectorLayerMask, connectionController));
            _inputHandlers.Add(new PawnInputHandler(mainCamera, pawnLayerMask));
        }

        public void Tick()
        {
            if (UnityEngine.Input.GetMouseButtonDown(0))
            {
                OnPointerDown(UnityEngine.Input.mousePosition);
            }
            else if (UnityEngine.Input.GetMouseButton(0))
            {
                switch (_isHolding)
                {
                    case false when Time.time - _pointerDownTime >= HoldThreshold:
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
                OnPointerUp(UnityEngine.Input.mousePosition);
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

        private void OnPointerUp(Vector3 screenPosition)
        {
            if (!_isHolding)
            {
                if (_activeHandler is ConnectorInputHandler connectorHandler)
                {
                    connectorHandler.OnClick(screenPosition);
                }
                else if (_activeHandler != null)
                {
                    _activeHandler.OnPointerUp(screenPosition);
                }
                else
                {
                    _cameraController.EndDrag();
                }
            }
            else
            {
                if (_activeHandler != null)
                {
                    _activeHandler.OnPointerUp(screenPosition);
                }
                else
                {
                    _cameraController.EndDrag();
                }
            }

            _activeHandler?.Reset();
            _activeHandler = null;
            _isHolding = false;
        }

        private bool IsPointerOutsideBoard()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }
    }
}