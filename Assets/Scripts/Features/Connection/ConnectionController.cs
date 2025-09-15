using System.Collections.Generic;
using Core.View.Pool;
using Features.Connector;
using Features.Pawn;
using UnityEngine;

namespace Features.Connection
{
    public class ConnectionController
    {
        private enum State
        {
            Idle,
            Connecting
        }

        private State _state = State.Idle;
        private ConnectorModel _startConnector;

        private readonly Transform _connectionsParent;
        private readonly ConnectionView _tempConnectionLine;
        private readonly HashSet<ConnectorPair> _existingConnections = new();
        private readonly Dictionary<ConnectionModel, ConnectionView> _connectionViews = new();
        private readonly ViewPool<ConnectionView, ConnectionModel> _connectionPool;

        private List<ConnectorView> _allConnectors;

        public ConnectionController(Transform connectionsParent, ConnectionView tempConnectionLine,
            ViewPool<ConnectionView, ConnectionModel> connectionPool)
        {
            _connectionsParent = connectionsParent;
            _tempConnectionLine = tempConnectionLine;
            _connectionPool = connectionPool;
        }

        public void Initialize(List<ConnectorView> allConnectors)
        {
            _allConnectors = allConnectors;
            ClearTempLine();
        }

        public void OnConnectorClicked(ConnectorModel connector)
        {
            switch (_state)
            {
                case State.Idle:
                    StartConnection(connector);
                    break;
                case State.Connecting:
                    TryCreateConnection(connector);
                    break;
            }
        }

        public void OnPointerDown(ConnectorModel connector)
        {
            if (connector != null)
            {
                StartConnection(connector);
            }
            else
            {
                CancelConnection();
            }
        }

        public void OnPointerDrag(Vector3 mouseWorldPos)
        {
            if (_state == State.Connecting)
            {
                UpdateTempLine(mouseWorldPos);
            }
        }

        public void OnPointerUp(ConnectorModel endConnector)
        {
            if (_state == State.Connecting)
            {
                TryCreateConnection(endConnector);
            }
        }

        private void StartConnection(ConnectorModel connector)
        {
            _startConnector = connector;
            _state = State.Connecting;
            HighlightAvailableConnectors(true, _startConnector);
            var startPos = _startConnector.GetWorldPosition();
            UpdateTempLine(startPos);
        }

        private void TryCreateConnection(ConnectorModel endConnector)
        {
            if (endConnector != null && _startConnector != null && IsValidConnection(_startConnector, endConnector))
            {
                CreateConnection(_startConnector, endConnector);
            }

            CancelConnection();
        }

        private void CancelConnection()
        {
            _state = State.Idle;
            _startConnector = null;
            ClearTempLine();
            HighlightAvailableConnectors(false);
        }

        private void UpdateTempLine(Vector3 endPos)
        {
            if (_tempConnectionLine == null || _startConnector == null)
                return;

            var startPos = _startConnector.GetWorldPosition();
            var lineRenderer = _tempConnectionLine.GetComponent<LineRenderer>();
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, startPos);
            lineRenderer.SetPosition(1, endPos);
        }

        private void ClearTempLine()
        {
            if (_tempConnectionLine == null)
                return;

            var lineRenderer = _tempConnectionLine.GetComponent<LineRenderer>();
            lineRenderer.positionCount = 0;
        }

        private void HighlightAvailableConnectors(bool highlight, ConnectorModel excludeConnector = null)
        {
            foreach (var connector in _allConnectors)
            {
                if (connector == null) continue;

                var canHighlight = highlight && connector.Model != excludeConnector &&
                                   IsValidConnection(excludeConnector, connector.Model);
                connector.SetHighlight(canHighlight);
            }
        }

        private bool IsValidConnection(ConnectorModel from, ConnectorModel to)
        {
            if (from == null || to == null) return false;
            if (from == to) return false;
            return from.PawnModel != to.PawnModel;
        }

        private void CreateConnection(ConnectorModel from, ConnectorModel to)
        {
            var pair = new ConnectorPair(from, to);
            if (_existingConnections.Contains(pair))
                return;

            var connectionModel = new ConnectionModel(from, to);

            var connectionView = _connectionPool.Get(connectionModel);
            connectionView.transform.SetParent(_connectionsParent, false);
            connectionView.SetModel(connectionModel);

            _connectionViews.Add(connectionModel, connectionView);
            _existingConnections.Add(pair);

            from.Connections.Add(connectionModel);
            to.Connections.Add(connectionModel);
        }


        private void RemoveConnection(ConnectionView connectionView)
        {
            var model = connectionView.Model;
            var pair = new ConnectorPair(model.From, model.To);

            model.From.Connections.Remove(model);
            model.To.Connections.Remove(model);

            _connectionViews.Remove(model);
            _existingConnections.Remove(pair);
            _connectionPool.Return(connectionView);
        }

        public void RemoveConnectorsOfPawn(PawnModel pawnModel)
        {
            _allConnectors.RemoveAll(connector => connector != null && connector.Model.PawnModel == pawnModel);
        }

        public void RemoveConnectionByModel(ConnectionModel model)
        {
            if (_connectionViews.TryGetValue(model, out var connectionView))
            {
                RemoveConnection(connectionView);
            }
        }
    }
}