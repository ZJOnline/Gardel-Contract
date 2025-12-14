using System;
using System.Collections.Generic;
using System.Text;

namespace FightLogic_Hotfix.Scripts.Core.Singleton
{
    public class Singleton<T> where T : new()
    {
        private static readonly object _lock = new object();

        protected static T instance;

        public static bool Exists
        {
            get
            {
                return instance != null;
            }
        }

        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (instance == null)
                        {
                            instance = ((default(T) == null) ? Activator.CreateInstance<T>() : default(T));
                        }
                    }
                }
                return instance;
            }
        }

        protected Singleton()
        {
        }
    }
}
