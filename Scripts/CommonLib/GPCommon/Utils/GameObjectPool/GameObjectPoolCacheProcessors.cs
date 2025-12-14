using UnityEngine;

namespace GPCommon
{
    public interface ICacheProcessor
    {
        void OnPop(GameObject instance);
        void OnCached(GameObject instance, GameObjectPool pool);
    }

    public class SetActiveProcessor : ICacheProcessor
    {
        public void OnPop(GameObject instance)
        {
            instance.SetActive(true);
        }

        public void OnCached(GameObject instance, GameObjectPool pool)
        {
            instance.SetActive(false);
        }
    }

    public class SetScaleProcessor : ICacheProcessor
    {
        public void OnPop(GameObject instance)
        {
            instance.transform.localScale = Vector3.one;
        }

        public void OnCached(GameObject instance, GameObjectPool pool)
        {
            instance.transform.localScale = Vector3.zero;
        }
    }
}