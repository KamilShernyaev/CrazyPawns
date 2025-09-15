using Features.Input.Features.Input;
using Features.Pawn;
using UnityEngine;
using Camera = UnityEngine.Camera;

namespace Features.Input
{
    public class PawnInputHandler : IInputHandler
    {
        private readonly UnityEngine.Camera _camera;
        private readonly LayerMask _pawnLayerMask;
        private PawnController _draggedPawn;

        public PawnInputHandler(UnityEngine.Camera camera, LayerMask pawnLayerMask)
        {
            _camera = camera;
            _pawnLayerMask = pawnLayerMask;
        }

        public bool OnPointerDown(Vector3 screenPosition)
        {
            var ray = _camera.ScreenPointToRay(screenPosition);
            if (Physics.Raycast(ray, out var hit, 1000f, _pawnLayerMask))
            {
                var pawn = hit.collider.GetComponent<PawnController>();
                if (pawn != null)
                {
                    var mouseWorldPos = GetMouseWorldPosition(screenPosition);
                    pawn.StartDrag(mouseWorldPos);
                    _draggedPawn = pawn;
                    return true;
                }
            }
            return false;
        }

        public void OnPointerDrag(Vector3 screenPosition)
        {
            if (_draggedPawn == null) return;
            var mouseWorldPos = GetMouseWorldPosition(screenPosition);
            _draggedPawn.Drag(mouseWorldPos);
        }

        public void OnPointerUp(Vector3 screenPosition)
        {
            _draggedPawn?.EndDrag();
            _draggedPawn = null;
        }

        public void Reset()
        {
            _draggedPawn = null;
        }

        private Vector3 GetMouseWorldPosition(Vector3 screenPosition)
        {
            var ray = _camera.ScreenPointToRay(screenPosition);
            var plane = new Plane(Vector3.up, Vector3.zero);
            return plane.Raycast(ray, out var enter) ? ray.GetPoint(enter) : Vector3.zero;
        }
    }
}