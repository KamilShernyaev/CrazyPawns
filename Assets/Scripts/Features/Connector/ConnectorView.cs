using System;
using Core.Configs;
using Core.View;
using R3;
using UnityEngine;

namespace Features.Connector
{
    public class ConnectorView : BaseView<ConnectorModel>
    {
        private Renderer _connectorRender;
        private Material _normalMaterial;
        private Material _highlightMaterial;

        private IDisposable _positionSubscription;

        public override void InitializeSettings(CrazyPawnSettings settings)
        {
            _connectorRender = GetComponent<MeshRenderer>();
            _normalMaterial = settings.ActiveConnectorMaterial;
            _highlightMaterial = settings.DeleteMaterial;
        }

        protected override void Subscribe()
        {
            if (Model == null)
                return;

            _positionSubscription = Model.OnPositionChanged.Subscribe(UpdatePosition);
            UpdatePosition(Model.GetWorldPosition());
        }

        protected override void Unsubscribe()
        {
            _positionSubscription?.Dispose();
        }

        private void UpdatePosition(Vector3 worldPos) => transform.position = worldPos;

        public void SetHighlight(bool highlight) =>
            _connectorRender.material = highlight ? _highlightMaterial : _normalMaterial;
    }
}