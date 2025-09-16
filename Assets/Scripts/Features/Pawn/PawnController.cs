using Core.View.Pool;
using Features.Board;
using Features.Connection;
using Features.Connector;
using R3;
using UnityEngine;

namespace Features.Pawn
{
    public class PawnController : MonoBehaviour
    {
        public PawnModel _model;
        private PawnView _view;
        private BoardModel _boardModel;
        private ConnectionController _connectionController;
        private ViewPool<PawnView> _pawnPool;
        private Vector3 _dragOffset;

        public void Initialize(PawnModel model, PawnView view, BoardModel boardModel, ConnectionController connectionController)
        {
            _model = model;
            _view = view;
            _boardModel = boardModel;
            _connectionController = connectionController;

            _model.OnPositionChanged.Subscribe(pos => _view.UpdatePosition(pos));
            _model.OnStateChanged.Subscribe(state => _view.UpdateState(state));
        }

        public void SetPool(ViewPool<PawnView> pool) => _pawnPool = pool;

        public void StartDrag(Vector3 mouseWorldPos) => _dragOffset = _model.Position - mouseWorldPos;

        public void Drag(Vector3 mouseWorldPos)
        {
            var newPos = mouseWorldPos + _dragOffset;
            newPos.y = 0f;

            _model.Position = newPos;

            _model.State = _boardModel.IsPositionInsideBoard(newPos) ? PawnState.Normal : PawnState.OutOfBounds;
        }

        private void RemoveConnections()
        {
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
