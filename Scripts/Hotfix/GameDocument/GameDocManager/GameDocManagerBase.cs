using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace ETHotfix
{
    public abstract class GameDocManagerBase
    {
        private bool m_isInited;
        protected GameDocument GameDoc { get; private set; }
        protected Type m_type;

        public string ClassName => m_type.Name;

        public GameDocManagerBase()
        {
            m_type = GetType();
        }

        public void Init(GameDocument gameDoc)
        {
            if (m_isInited) return;

            GameDoc = gameDoc;
            _initMessageDispatcher();
            OnInit();

            m_isInited = true;
        }

        private void _initMessageDispatcher()
        {
            var handlerAttType = typeof(MessageHandlerAttribute);
            foreach (var method in m_type.GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
            {
                foreach (var att in method.GetCustomAttributes(handlerAttType, true))
                {
                    if (att is MessageHandlerAttribute msgHandlerAtt)
                    {
                        Action<object> action = (msgObj) =>
                        {
                            method.Invoke(this, new object[] { msgObj });
                        };

                        MessageDispatcher.AddListener(msgHandlerAtt.MsgId, action);
                    }
                }
            }
        }


        /// <summary>
        /// 返回登陆时调用
        /// </summary>
        public abstract void Reset();

        protected virtual void OnInit() { }

    }
}
