using Core.View.Pool;
using Features.Board;
using Features.Connection;
using Features.Connector;
using UnityEngine;

namespace Features.Pawn
{
    public class PawnController : MonoBehaviour
    {
        private PawnModel _model;
        private BoardModel _boardModel;
        private ViewPool<PawnView, PawnModel> _pawnPool;
        private ConnectionController _connectionController;
        private Vector3 _dragOffset;

        public void Initialize(PawnModel model, BoardModel boardModel, ConnectionController connectionController)
        {
            _model = model;
            _boardModel = boardModel;
            _connectionController = connectionController;
        }

        public void SetPool(ViewPool<PawnView, PawnModel> pool) => _pawnPool = pool;

        public void StartDrag(Vector3 mouseWorldPos) => _dragOffset = _model.Position - mouseWorldPos;

        public void Drag(Vector3 mouseWorldPos)
        {
            var newPos = mouseWorldPos + _dragOffset;
            newPos.y = 0f;

            _model.Position = newPos;

            foreach (var connector in GetComponentsInChildren<ConnectorView>())
            {
                connector.Model.UpdateWorldPosition();
            }

            _model.State = _boardModel.IsPositionInsideBoard(newPos) ? PawnState.Normal : PawnState.OutOfBounds;
        }

        private void RemoveConnections()
        {
            var connectors = GetComponentsInChildren<ConnectorView>();
            foreach (var connectorView in connectors)
            {
                var connections = connectorView.Model.Connections.ToArray();
                foreach (var connection in connections)
                {
                    _connectionController.RemoveConnectionByModel(connection);
                }

                connectorView.Model.Dispose();
            }

            _connectionController.RemoveConnectorsOfPawn(_model);
        }


        public void EndDrag()
        {
            if (_boardModel.IsPositionInsideBoard(_model.Position))
                return;

            RemoveConnections();

            if (_pawnPool != null)
            {
                var pawnView = GetComponent<PawnView>();
                _pawnPool.Return(pawnView);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}