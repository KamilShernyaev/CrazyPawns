using Core.Configs;
using UnityEngine;

namespace Core.View.Factory
{
    public class ViewFactory<TView> : IViewFactory<TView> where TView : BaseView
    {
        private readonly TView _prefab;
        private readonly Transform _parent;
        private readonly CrazyPawnSettings _settings;

        public ViewFactory(TView prefab, Transform parent = null, CrazyPawnSettings settings = null)
        {
            _prefab = prefab;
            _parent = parent;
            _settings = settings;
        }

        public TView Create(CrazyPawnSettings settings = null)
        {
            var instance = Object.Instantiate(_prefab.gameObject, _parent).GetComponent<TView>();
            instance.InitializeSettings(settings ?? _settings);
            return instance;
        }
    }
}