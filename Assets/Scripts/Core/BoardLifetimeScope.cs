using Core.Configs;
using Core.View.Factory;
using Core.View.Pool;
using Features.Board;
using Features.Camera;
using Features.Connection;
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
        [SerializeField] private InputSettings inputSettings;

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
            builder.RegisterInstance(inputSettings);
        }

        private void RegisterFactoriesAndPools(IContainerBuilder builder)
        {
            builder.RegisterInstance(new ViewFactory<PawnView>(pawnViewPrefab, pawnsParent, settings))
                .AsImplementedInterfaces();

            builder.Register<ViewPool<PawnView>>(Lifetime.Singleton)
                .WithParameter(settings)
                .WithParameter(settings.InitialPawnCount);

            builder.RegisterInstance(new ViewFactory<ConnectionView>(connectionViewPrefab, connectionsParent, settings))
                .AsImplementedInterfaces();

            builder.Register<ViewPool<ConnectionView>>(Lifetime.Singleton)
                .WithParameter(settings)
                .WithParameter(10);
        }

        private void RegisterControllers(IContainerBuilder builder)
        {
            builder.RegisterInstance(new CameraController(mainCamera, cameraSettings))
                .AsSelf();

            var tempConnectionLine = Instantiate(connectionViewPrefab.gameObject, connectionsParent)
                .GetComponent<ConnectionView>();
            
            builder.RegisterInstance(tempConnectionLine);

            builder.Register<BoardModel>(Lifetime.Singleton)
                .WithParameter(settings.InitialPawnCount);

            builder.Register<ConnectionController>(Lifetime.Singleton)
                .WithParameter(connectionsParent)
                .WithParameter(tempConnectionLine);
        }

        private void RegisterInput(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<InputController>()
                .WithParameter(mainCamera);
        }

        private void RegisterBoardInitializer(IContainerBuilder builder)
        {
            builder.Register<BoardInitializer>(Lifetime.Singleton)
                .WithParameter(boardView)
                .WithParameter(pawnsParent)
                .WithParameter(settings);

            builder.RegisterBuildCallback(container =>
            {
                var initializer = container.Resolve<BoardInitializer>();
                initializer.Initialize();
            });
        }
    }
}