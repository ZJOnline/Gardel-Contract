using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.Model.GameScripts
{
    public class ObjectPool<T, P> where T : IPoolableObject<P>
    {
        Queue<T> m_pool = new Queue<T>();
        Func<P, T> m_createFunction;

        public ObjectPool(Func<P, T> createImplFunc)
        {
            m_createFunction = createImplFunc;
        }

        public void PreLoad(int cout, P param)
        {
            for (int i = 0; i < cout; i++)
                m_pool.Enqueue(m_createFunction.Invoke(param));
        }

        public T Get(P param)
        {
            if (m_pool.Count == 0)
                return m_createFunction.Invoke(param);
            else
            {
                var obj = m_pool.Dequeue();
                obj.Reactive(param);
                return obj;
            }
        }

        public void Dismiss(T obj)
        {
            obj.Dismiss();
            m_pool.Enqueue(obj);
        }

        public void Release()
        {
            m_pool.Clear();
        }
    }

    public interface IPoolableObject<P>
    {
        void Dismiss();
        void Reactive(P param);
    }
}
