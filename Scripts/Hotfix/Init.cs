using ETModel;
using System;

namespace ETHotfix
{
    public static class Init
    {
        public static void Start()
        {
#if ILRuntime
			if (!Define.IsILRuntime)
			{
				Log.Error("mono层是mono模式, 但是Hotfix层是ILRuntime模式");
			}
#else
            if (Define.IsILRuntime)
            {
                Log.Error("mono层是ILRuntime模式, Hotfix层是mono模式");
            }
#endif

            try
            {
                CustomStopWatch.PairStart("ETHotfix.Init.Start");
                // 注册热更层回调
                ETModel.Game.Hotfix.Update = () => { Update(); };
                //ETModel.Game.Hotfix.LateUpdate = () => { LateUpdate(); };
                ETModel.Game.Hotfix.OnApplicationQuit = () => { OnApplicationQuit(); };
                ETModel.Game.Hotfix.OnApplicationPause = (bol) => { OnApplicationPause(bol); };

                Game.Scene.AddComponent<OpcodeTypeComponent>();
                Game.Scene.AddComponent<SessionComponent>();
                CustomStopWatch.PairStop("ETHotfix.Init.Start");

                GameDocument.InitGame();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }

        public static void Update()
        {
            try
            {
                GameDocument.Instance?.Update();
                //Game.EventSystem.Run(EventIdType.GameUpdate);
                //Game.EventSystem.Update();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }

        //public static void LateUpdate()
        //{
        //    try
        //    {
        //        Game.EventSystem.LateUpdate();
        //    }
        //    catch (Exception e)
        //    {
        //        Log.Error(e);
        //    }
        //}

        public static void OnApplicationQuit()
        {
            GameDocument.Instance?.GameExit();
            Game.Close();
        }

        public static void OnApplicationPause(bool bol)
        {
            GameDocument.Instance?.GamePause(bol);
        }
    }
}