using System.Collections.Generic;

namespace ETModel
{
    [ObjectSystem]
    public class SessionComponentAwakeSystem : AwakeSystem<SessionComponent>
    {
        public override void Awake(SessionComponent self)
        {
            self.Awake();
        }
    }

    public class SessionComponent : Component
    {
        public static SessionComponent Instance;

        private Dictionary<int, Session> _sessionDic = new Dictionary<int, Session>();

        public void Awake()
        {
            Instance = this;
        }

        public void AddSession(int sessionType, Session session)
        {
            if (_sessionDic.ContainsKey(sessionType))
            {
                if (_sessionDic[sessionType] != session)
                {
                    _sessionDic[sessionType].Dispose();
                    _sessionDic[sessionType] = session;
                }
            }
            else
            {
                _sessionDic.Add(sessionType, session);
            }
        }

        public void RemoveSession(int sessionType)
        {
            if (_sessionDic.TryGetValue(sessionType, out Session session))
            {
                session.Dispose();
                _sessionDic.Remove(sessionType);
            }
        }

        public Session GetSession(int sessionType)
        {
            if (_sessionDic.TryGetValue(sessionType, out Session session))
            {
                return session;
            }
            return null;
        }

        public override void Dispose()
        {
            if (this.IsDisposed)
            {
                return;
            }

            foreach (var kv in _sessionDic)
            {
                kv.Value.Dispose();
            }
            _sessionDic.Clear();

            Instance = null;

            base.Dispose();
        }
    }
}
