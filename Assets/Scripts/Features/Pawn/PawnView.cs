using System;
using Core.Configs;
using Core.View;
using R3;
using UnityEngine;

namespace Features.Pawn
{
    public class PawnView : BaseView<PawnModel>
    {
        private Renderer _bodyRenderer;
        private Material _normalMaterial;
        private Material _outOfBoundsMaterial;

        private IDisposable _positionSubscription;
        private IDisposable _stateSubscription;

        public override void InitializeSettings(CrazyPawnSettings settings)
        {
            _bodyRenderer = GetComponent<MeshRenderer>();
            _normalMaterial = settings.ActiveConnectorMaterial;
            _outOfBoundsMaterial = settings.DeleteMaterial;
        }

        protected override void Subscribe()
        {
            if (Model == null)
                return;

            _positionSubscription = Model.OnPositionChanged.Subscribe(UpdatePosition);
            _stateSubscription = Model.OnStateChanged.Subscribe(UpdateState);

            UpdatePosition(Model.Position);
            UpdateState(Model.State);
        }


        protected override void Unsubscribe()
        {
            if (Model == null)
                return;

            _positionSubscription?.Dispose();
            _stateSubscription?.Dispose();
        }

        private void UpdatePosition(Vector3 pos)
        {
            transform.position = pos;
        }

        private void UpdateState(PawnState state)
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