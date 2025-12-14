using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
#if !ILRuntime
using System.Reflection;
#endif
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ETModel
{
    public sealed class Hotfix : Object
    {
#if ILRuntime
        private ILRuntime.Runtime.Enviorment.AppDomain appDomain;
        private MemoryStream dllStream;
        private MemoryStream pdbStream;
#else
        private Assembly assembly;
#endif

        private IStaticMethod start;
        private List<Type> hotfixTypes;

        public Action Update;
        public Action LateUpdate;
        public Action OnApplicationQuit;
        public Action<bool> OnApplicationPause;

        private const string CodeAbName = "code_unity3d";

        public void GotoHotfix()
        {
#if ILRuntime
#if DEBUG && (UNITY_EDITOR || UNITY_ANDROID || UNITY_IPHONE)
            this.appDomain.UnityMainThreadID = System.Threading.Thread.CurrentThread.ManagedThreadId;
#endif
            ILHelper.InitILRuntime(this.appDomain);
#endif
            this.start.Run();
        }

        public List<Type> GetHotfixTypes()
        {
            return this.hotfixTypes;
        }

        public object CreateHotfixInstance(Type hotfixType)
        {
#if ILRuntime
            return this.appDomain.Instantiate(hotfixType.FullName);
#else
            return Activator.CreateInstance(hotfixType);
#endif
        }

        public Type GetHoftixRelType(string typeName)
        {
#if ILRuntime
            if (appDomain.LoadedTypes.TryGetValue(typeName, out ILRuntime.CLR.TypeSystem.IType iType))
            {
                return iType.ReflectionType;
            }
            else
            {
                return null;
            }
#else
            return Type.GetType(typeName);
#endif
        }

        public void LoadHotfixAssembly()
        {
            Game.Scene.GetComponent<ResourcesComponent>().LoadBundle(CodeAbName);
            GameObject code = (GameObject)Game.Scene.GetComponent<ResourcesComponent>().GetAsset(CodeAbName, "Code");

            byte[] assBytes = code.Get<TextAsset>("Hotfix.dll").bytes;
            byte[] pdbBytes = null;
#if UNITY_EDITOR
            GameObject codePdb = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Bundles/Independent/CodePdb.prefab");
            pdbBytes = codePdb.Get<TextAsset>("Hotfix.pdb").bytes;
#endif


#if ILRuntime
            Log.Debug($"当前使用的是ILRuntime模式");
            this.appDomain = new ILRuntime.Runtime.Enviorment.AppDomain();
            this.dllStream = new MemoryStream(assBytes);
#if UNITY_EDITOR && LOAD_ASSET_IN_EDITOR
            this.appDomain.DebugService.StartDebugService(56000);
            this.pdbStream = new MemoryStream(pdbBytes);
            this.appDomain.LoadAssembly(this.dllStream, this.pdbStream, new Mono.Cecil.Pdb.PdbReaderProvider());
#else
            this.appDomain.LoadAssembly(this.dllStream, null, null);
#endif

            this.start = new ILStaticMethod(this.appDomain, "ETHotfix.Init", "Start", 0);
            this.hotfixTypes = this.appDomain.LoadedTypes.Values.Select(x => x.ReflectionType).ToList();
#else
            Log.Debug($"当前使用的是Mono模式");

            this.assembly = Assembly.Load(assBytes, pdbBytes);

            Type hotfixInit = this.assembly.GetType("ETHotfix.Init");
            this.start = new MonoStaticMethod(hotfixInit, "Start");

            this.hotfixTypes = this.assembly.GetTypes().ToList();
#endif

            Game.Scene.GetComponent<ResourcesComponent>().UnloadBundle(CodeAbName);
        }
    }
}