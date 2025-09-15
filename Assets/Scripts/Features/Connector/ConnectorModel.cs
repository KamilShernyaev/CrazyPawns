using System;
using System.Collections.Generic;
using Features.Connection;
using Features.Pawn;
using R3;
using UnityEngine;

namespace Features.Connector
{
    public class ConnectorModel : IDisposable
    {
        public readonly ReactiveProperty<Vector3> OnPositionChanged = new();

        public PawnModel PawnModel { get; }
        public List<ConnectionModel> Connections { get; } = new();

        private readonly Vector3 _localPosition;
        private readonly Transform _pawnTransform;
        private readonly IDisposable _pawnPositionSubscription;

        public ConnectorModel(Transform pawnTransform, Vector3 localPosition, PawnModel pawnModel)
        {
            _pawnTransform = pawnTransform;
            _localPosition = localPosition;
            PawnModel = pawnModel;

            _pawnPositionSubscription = pawnModel.OnPositionChanged.Subscribe(_ => UpdateWorldPosition());

            UpdateWorldPosition();
        }

        public void UpdateWorldPosition()
        {
            var worldPos = _pawnTransform.TransformPoint(_localPosition);
            OnPositionChanged.OnNext(worldPos);
        }

        public Vector3 GetWorldPosition() => _pawnTransform.TransformPoint(_localPosition);

        public void Dispose()
        {
            _pawnPositionSubscription?.Dispose();
        }
    }
}