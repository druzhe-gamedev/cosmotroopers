using CodeBase.Application.Battle.Player.Camera;
using CodeBase.Application.Battle.Player.Movement;
using CodeBase.Application.Common.UI;
using CodeBase.Application.Factory.Config;
using CodeBase.Application.Factory.EntryPoints;
using CodeBase.Application.Factory.Infrastructure;
using CodeBase.Application.Grid.Interaction;
using CodeBase.Core.Factory.Grid;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace CodeBase.Application.Scopes
{
    public class BattleScope : LifetimeScope
    {
        [SerializeField] private UIConfig _uiConfig;
        [SerializeField] private FactoryAssets _factoryAssets;
        [SerializeField] private Building _building;
        
        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);
            builder.UseEntryPoints(entryPoints =>
            {
                entryPoints.Add<FactoryPresenter>();
                entryPoints.Add<FactoryUI>();
            });

            builder.Register(_ =>
            {
                CameraProvider cameraProvider = new(FindFirstObjectByType<Camera>());

                return cameraProvider;
            }, Lifetime.Singleton);
            builder.Register<GridMap>(Lifetime.Singleton);
            builder.Register<UIFactory>(Lifetime.Singleton);
            builder.Register<NodesFactory>(Lifetime.Singleton);
            builder.RegisterComponent(_uiConfig);
            builder.RegisterComponent(_factoryAssets);
            
            builder.RegisterComponentInNewPrefab(_building, Lifetime.Singleton);
            builder.RegisterComponentInNewPrefab(_uiConfig.HUD, Lifetime.Singleton);

            builder.Register<InputService>(Lifetime.Singleton);
        }
    }
}