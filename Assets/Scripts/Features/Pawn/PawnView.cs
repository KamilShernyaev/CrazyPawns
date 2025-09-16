using Core.Configs;
using Core.View;
using UnityEngine;

namespace Features.Pawn
{
    public class PawnView : BaseView
    {
        private Renderer _bodyRenderer;
        private Material _normalMaterial;
        private Material _outOfBoundsMaterial;

        public override void InitializeSettings(CrazyPawnSettings settings)
        {
            _bodyRenderer = GetComponent<MeshRenderer>();
            _normalMaterial = settings.ActiveConnectorMaterial;
            _outOfBoundsMaterial = settings.DeleteMaterial;
        }

        public void UpdatePosition(Vector3 pos)
        {
            transform.position = pos;
        }

        public void UpdateState(PawnState state)
        {
            if (_bodyRenderer == null)
                return;

            switch (state)
            {
                case PawnState.Normal:
                    _bodyRenderer.material = _normalMaterial;
                    break;
                case PawnState.OutOfBounds:
                    _bodyRenderer.material = _outOfBoundsMaterial;
                    break;
            }
        }
    }
}