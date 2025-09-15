using Core.Configs;
using UnityEngine;

namespace Core.View
{
    public abstract class BaseView<TModel> : MonoBehaviour where TModel : class
    {
        public TModel Model { get; private set; }

        protected virtual void OnDestroy()
        {
            Unsubscribe();
        }

        protected abstract void Subscribe();
        protected abstract void Unsubscribe();

        public virtual void SetModel(TModel model)
        {
            if (Model == model) return;
            Unsubscribe();
            Model = model;
            if (Model != null)
                Subscribe();
        }

        public virtual void InitializeSettings(CrazyPawnSettings settings)
        {
        }
    }
}