using Core.Configs;
using UnityEngine;

namespace Core.View.Factory
{
    public class ViewFactory<TView, TModel> : IViewFactory<TView, TModel>
        where TView : BaseView<TModel>
        where TModel : class
    {
        private readonly TView _prefab;
        private readonly Transform _parent;

        public ViewFactory(TView prefab, Transform parent = null)
        {
            _prefab = prefab;
            _parent = parent;
        }

        public TView Create(TModel model, CrazyPawnSettings settings)
        {
            var instance = Object.Instantiate(_prefab.gameObject, _parent).GetComponent<TView>();
            instance.InitializeSettings(settings);
            instance.SetModel(model);
            return instance;
        }
    }
}