using Core.Configs;

namespace Core.View.Factory
{
    public interface IViewFactory<out TView> where TView : BaseView
    {
        TView Create(CrazyPawnSettings settings = null);
    }
}