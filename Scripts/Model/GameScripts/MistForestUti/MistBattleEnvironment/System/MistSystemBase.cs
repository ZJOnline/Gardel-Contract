namespace GameClass
{
    public abstract class MistSystemBase
    {
        protected MistBattleEnvironment _env;

        public MistSystemBase(MistBattleEnvironment env)
        {
            _env = env;
        }

        public void Dispose()
        {
            OnDispose();
            _env = null;
        }

        protected abstract void OnDispose();
        public virtual void Reactive() { }
    }
}