using System.Collections.Generic;
using Core.Configs;
using Core.View.Factory;
using Core.View.Pool;
using Features.Board;
using Features.Camera;
using Features.Connection;
using Features.Connector;
using Features.Input;
using Features.Pawn;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Core
{
    public class BoardLifetimeScope : LifetimeScope
    {
        [Header("Prefabs and Scene References")] [SerializeField]
        private PawnView pawnViewPrefab;

        [SerializeField] private ConnectionView connectionViewPrefab;
        [SerializeField] private Transform pawnsParent;
        [SerializeField] private Transform connectionsParent;
        [SerializeField] private BoardView boardView;
        [SerializeField] private Camera mainCamera;

        [Header("Settings")] [SerializeField] private CrazyPawnSettings settings;
        [SerializeField] private CameraSettings cameraSettings;

        [Header("Layer Masks")] [SerializeField]
        private LayerMask connectorLayerMask;

        [SerializeField] private LayerMask pawnLayerMask;

        private readonly List<PawnView> _allPawns = new();

        protected override void Configure(IContainerBuilder builder)
        {
            RegisterSettings(builder);
            RegisterFactoriesAndPools(builder);
            RegisterControllers(builder);
            RegisterInput(builder);
            RegisterBuildCallback(builder);
        }

        private void RegisterSettings(IContainerBuilder builder)
        {
            builder.RegisterInstance(settings);
            builder.RegisterInstance(cameraSettings);
        }

        private void RegisterFactoriesAndPools(IContainerBuilder builder)
        {
            builder.RegisterInstance(new ViewFactory<PawnView, PawnModel>(pawnViewPrefab, pawnsParent))
                .As<IViewFactory<PawnView, PawnModel>>();

            builder.Register<ViewPool<PawnView, PawnModel>>(Lifetime.Singleton)
                .WithParameter(typeof(IViewFactory<PawnView, PawnModel>),
                    container => container.Resolve<IViewFactory<PawnView, PawnModel>>())
                .WithParameter(settings)
                .WithParameter(settings.InitialPawnCount);

            builder.RegisterInstance(
                    new ViewFactory<ConnectionView, ConnectionModel>(connectionViewPrefab, connectionsParent))
                .As<IViewFactory<ConnectionView, ConnectionModel>>();

            builder.Register<ViewPool<ConnectionView, ConnectionModel>>(Lifetime.Singleton)
                .WithParameter(typeof(IViewFactory<ConnectionView, ConnectionModel>),
                    container => container.Resolve<IViewFactory<ConnectionView, ConnectionModel>>())
                .WithParameter(settings)
                .WithParameter(10);
        }

        private void RegisterControllers(IContainerBuilder builder)
        {
            builder.RegisterInstance(new CameraController(mainCamera, cameraSettings))
                .AsSelf();

            var tempConnectionLine = Instantiate(connectionViewPrefab.gameObject, connectionsParent)
                .GetComponent<ConnectionView>();
            tempConnectionLine.SetModel(null);
            builder.RegisterInstance(tempConnectionLine);

            builder.Register<BoardModel>(Lifetime.Singleton)
                .WithParameter(settings.InitialPawnCount);

            builder.Register<ConnectionController>(Lifetime.Singleton)
                .WithParameter(connectionsParent)
                .WithParameter(tempConnectionLine)
                .WithParameter(container => container.Resolve<ViewPool<ConnectionView, ConnectionModel>>());
        }

        private void RegisterInput(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<InputController>()
                .WithParameter(mainCamera)
                .WithParameter(container => container.Resolve<ConnectionController>())
                .WithParameter("connectorLayerMask", connectorLayerMask)
                .WithParameter("pawnLayerMask", pawnLayerMask)
                .WithParameter(container => container.Resolve<CameraController>());
        }

        private void RegisterBuildCallback(IContainerBuilder builder)
        {
            builder.RegisterBuildCallback(InitializeBoard);
        }
        
        private void InitializeBoard(IObjectResolver container)
        {
            var boardInstance = Instantiate(boardView.gameObject).GetComponent<BoardView>();
            boardInstance.Initialize(settings);

            var boardModel = container.Resolve<BoardModel>();
            var connectionController = container.Resolve<ConnectionController>();
            var pawnPool = container.Resolve<ViewPool<PawnView, PawnModel>>();

            _allPawns.Clear();

            for (var i = 0; i < settings.InitialPawnCount; i++)
            {
                var position = GenerateRandomPositionInCircle(settings.InitialZoneRadius);

                var pawnModel = new PawnModel
                {
                    Position = position
                };

                var pawnView = pawnPool.Get(pawnModel);

                var pawnController = pawnView.GetComponent<PawnController>();
                if (pawnController != null)
                {
                    pawnController.Initialize(pawnModel, boardModel, connectionController);
                    pawnController.SetPool(pawnPool);
                }

                var connectorViews = pawnView.GetComponentsInChildren<ConnectorView>();
                foreach (var connectorView in connectorViews)
                {
                    var connectorModel = new ConnectorModel(pawnView.transform,
                        connectorView.transform.localPosition, pawnModel);
                    connectorView.SetModel(connectorModel);
                    connectorView.InitializeSettings(settings);
                }

                _allPawns.Add(pawnView);
            }

            var allConnectors = new List<ConnectorView>();
            foreach (var pawnView in _allPawns)
            {
                allConnectors.AddRange(pawnView.GetComponentsInChildren<ConnectorView>());
            }

            connectionController.Initialize(allConnectors);
        }
        
        private Vector3 GenerateRandomPositionInCircle(float radius)
        {
            var randomPos = Random.insideUnitCircle * radius;
            return new Vector3(randomPos.x, 0f, randomPos.y);
        }
    }
}