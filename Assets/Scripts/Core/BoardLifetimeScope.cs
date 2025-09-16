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
            RegisterBoardInitializer(builder);
        }

        private void RegisterSettings(IContainerBuilder builder)
        {
            builder.RegisterInstance(settings);
            builder.RegisterInstance(cameraSettings);
        }

        private void RegisterFactoriesAndPools(IContainerBuilder builder)
        {
            builder.RegisterInstance(new ViewFactory<PawnView, PawnModel>(pawnViewPrefab, pawnsParent, settings))
                .As<IViewFactory<PawnView, PawnModel>>();

            builder.Register<ViewPool<PawnView, PawnModel>>(Lifetime.Singleton)
                .WithParameter(typeof(IViewFactory<PawnView, PawnModel>),
                    container => container.Resolve<IViewFactory<PawnView, PawnModel>>())
                .WithParameter(settings)
                .WithParameter(settings.InitialPawnCount);

            builder.RegisterInstance(new ViewFactory<ConnectionView, ConnectionModel>(connectionViewPrefab, connectionsParent, settings))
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

        private void RegisterBoardInitializer(IContainerBuilder builder)
        {
            builder.Register<BoardInitializer>(Lifetime.Singleton)
                .WithParameter(boardView)
                .WithParameter(pawnsParent)
                .WithParameter(settings)
                .WithParameter(container => container.Resolve<ViewPool<PawnView, PawnModel>>())
                .WithParameter(container => container.Resolve<ConnectionController>())
                .WithParameter(container => container.Resolve<BoardModel>());

            builder.RegisterBuildCallback(container =>
            {
                var initializer = container.Resolve<BoardInitializer>();
                initializer.Initialize();
            });
        }
    }
}