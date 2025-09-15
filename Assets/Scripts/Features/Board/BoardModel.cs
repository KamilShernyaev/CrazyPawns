using Core.Configs;
using UnityEngine;

namespace Features.Board
{
    public class BoardModel
    {
        private const float CellSize = 1.5f;
        private readonly float _halfBoardLength;

        public BoardModel(CrazyPawnSettings settings)
        {
            var boardSize = settings.CheckerboardSize;
            _halfBoardLength = boardSize * CellSize / 2f;
        }

        public bool IsPositionInsideBoard(Vector3 position) =>
            position.x >= -_halfBoardLength && position.x <= _halfBoardLength &&
            position.z >= -_halfBoardLength && position.z <= _halfBoardLength;
    }
}