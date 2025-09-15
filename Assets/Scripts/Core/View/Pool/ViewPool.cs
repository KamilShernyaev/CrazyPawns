using System.Collections.Generic;
using Core.Configs;
using Core.View.Factory;

namespace Core.View.Pool
{
    public class ViewPool<TView, TModel> : IViewPool<TView, TModel>
        where TView : BaseView<TModel>
        where TModel : class
    {
        private readonly IViewFactory<TView, TModel> _factory;
        private readonly Stack<TView> _available = new();
        private readonly CrazyPawnSettings _settings;

        public ViewPool(IViewFactory<TView, TModel> factory, CrazyPawnSettings settings = null, int initialSize = 10)
        {
            _factory = factory;
            _settings = settings;

            for (var i = 0; i < initialSize; i++)
            {
                var view = _factory.Create(null, _settings);
                Return(view);
            }
        }

        public TView Get(TModel model)
        {
            TView view;
            if (_available.Count > 0)
            {
                view = _available.Pop();
                view.gameObject.SetActive(true);
                view.SetModel(model);
            }
            else
            {
                view = _factory.Create(model, _settings);
            }

            return view;
        }

        public void Return(TView view)
        {
            view.SetModel(null);
            view.gameObject.SetActive(false);
            _available.Push(view);
        }
    }
}