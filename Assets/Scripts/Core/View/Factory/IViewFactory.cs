using Core.Configs;

namespace Core.View.Factory
{
    public interface IViewFactory<TView, TModel>
        where TView : BaseView<TModel>
        where TModel : class
    {
        TView Create(TModel model, CrazyPawnSettings settings = null);
    }
}