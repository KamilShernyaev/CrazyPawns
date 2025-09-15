using R3;
using UnityEngine;

namespace Features.Pawn
{
    public enum PawnState
    {
        Normal,
        OutOfBounds
    }

    public class PawnModel
    {
        public readonly ReactiveProperty<Vector3> OnPositionChanged = new();
        public readonly ReactiveProperty<PawnState> OnStateChanged = new();

        private Vector3 _position;
        private PawnState _state = PawnState.Normal;

        public Vector3 Position
        {
            get => _position;
            set
            {
                if (_position == value) return;
                _position = value;
                OnPositionChanged.OnNext(_position);
            }
        }

        public PawnState State
        {
            get => _state;
            set
            {
                if (_state == value) return;
                _state = value;
                OnStateChanged.OnNext(_state);
            }
        }
    }
}