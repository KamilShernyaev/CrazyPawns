using System.Collections.Generic;
using Core.Configs;
using Core.View.Pool;
using Features.Board;
using Features.Connection;
using Features.Connector;
using Features.Pawn;
using UnityEngine;

public class BoardInitializer
{
    private readonly BoardView _boardViewPrefab;
    private readonly CrazyPawnSettings _settings;
    private readonly ViewPool<PawnView, PawnModel> _pawnPool;
    private readonly ConnectionController _connectionController;
    private readonly BoardModel _boardModel;
    private readonly Transform _pawnsParent;

    private readonly List<PawnView> _allPawns = new();

    public BoardInitializer(BoardView boardViewPrefab, Transform pawnsParent, CrazyPawnSettings settings,
        ViewPool<PawnView, PawnModel> pawnPool, ConnectionController connectionController, BoardModel boardModel)
    {
        _boardViewPrefab = boardViewPrefab;
        _pawnsParent = pawnsParent;
        _settings = settings;
        _pawnPool = pawnPool;
        _connectionController = connectionController;
        _boardModel = boardModel;
    }

    public void Initialize()
    {
        var boardInstance = Object.Instantiate(_boardViewPrefab.gameObject).GetComponent<BoardView>();
        boardInstance.Initialize(_settings);

        _allPawns.Clear();

        for (var i = 0; i < _settings.InitialPawnCount; i++)
        {
            var position = GenerateRandomPositionInCircle(_settings.InitialZoneRadius);

            var pawnModel = new PawnModel { Position = position };
            var pawnView = _pawnPool.Get(pawnModel);
            pawnView.transform.SetParent(_pawnsParent, false);

            var pawnController = pawnView.GetComponent<PawnController>();
            if (pawnController != null)
            {
                pawnController.Initialize(pawnModel, _boardModel, _connectionController);
                pawnController.SetPool(_pawnPool);
            }

            var connectorViews = pawnView.GetComponentsInChildren<ConnectorView>();
            foreach (var connectorView in connectorViews)
            {
                var connectorModel = new ConnectorModel(pawnView.transform, connectorView.transform.localPosition, pawnModel);
                connectorView.SetModel(connectorModel);
                connectorView.InitializeSettings(_settings);
            }

            _allPawns.Add(pawnView);
        }

        var allConnectors = new List<ConnectorView>();
        foreach (var pawnView in _allPawns)
        {
            allConnectors.AddRange(pawnView.GetComponentsInChildren<ConnectorView>());
        }

        _connectionController.Initialize(allConnectors);
    }

    private Vector3 GenerateRandomPositionInCircle(float radius)
    {
        var randomPos = Random.insideUnitCircle * radius;
        return new Vector3(randomPos.x, 0f, randomPos.y);
    }
}
