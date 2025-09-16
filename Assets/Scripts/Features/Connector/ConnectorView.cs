using Core.Configs;
using Core.View;
using UnityEngine;

namespace Features.Connector
{
    public class ConnectorView : BaseView
    {
        private Renderer _connectorRender;
        private Material _normalMaterial;
        private Material _highlightMaterial;

        public override void InitializeSettings(CrazyPawnSettings settings)
        {
            _connectorRender = GetComponent<MeshRenderer>();
            _normalMaterial = settings.ActiveConnectorMaterial;
            _highlightMaterial = settings.DeleteMaterial;
        }

        public void SetHighlight(bool highlight)
        {
            _connectorRender.material = highlight ? _highlightMaterial : _normalMaterial;
        }
    }
}