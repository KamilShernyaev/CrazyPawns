using System;
using Core.Configs;
using Core.View.Factory;
using UnityEngine.Pool;

namespace Core.View.Pool
{
    public class ViewPool<TView, TModel>
        where TView : BaseView<TModel>
        where TModel : class
    {
        private readonly IViewFactory<TView, TModel> _factory;
        private readonly CrazyPawnSettings _settings;
        private readonly ObjectPool<TView> _pool;

        public ViewPool(IViewFactory<TView, TModel> factory, CrazyPawnSettings settings = null, int initialSize = 10)
        {
            _factory = factory;
            _settings = settings;

            _pool = new ObjectPool<TView>(
                createFunc: CreateView,
                actionOnGet: ActivateView,
                actionOnRelease: DeactivateView,
                actionOnDestroy: DestroyView,
                collectionCheck: false,
                defaultCapacity: initialSize,
                maxSize: 1000);

            Prewarm(initialSize);
        }

        public TView Get(TModel model)
        {
            var view = _pool.Get();
            view.SetModel(model);
            return view;
        }

        public void Return(TView view)
        {
            if (view == null) throw new ArgumentNullException(nameof(view));
            _pool.Release(view);
        }

        private TView CreateView()
        {
            var view = _factory.Create(null, _settings);
            view.gameObject.SetActive(false);
            return view;
        }

        private void ActivateView(TView view)
        {
            view.gameObject.SetActive(true);
        }

        private void DeactivateView(TView view)
        {
            view.SetModel(null);
            view.gameObject.SetActive(false);
        }

        private void DestroyView(TView view)
        {
            if (view != null)
            {
                UnityEngine.Object.Destroy(view.gameObject);
            }
        }

        private void Prewarm(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var view = _pool.Get();
                _pool.Release(view);
            }
        }
    }
}
