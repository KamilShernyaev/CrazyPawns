namespace Core.View.Pool
{
    public interface IViewPool<TView, TModel>
        where TView : BaseView<TModel>
        where TModel : class
    {
        TView Get(TModel model);
        void Return(TView view);
    }
}