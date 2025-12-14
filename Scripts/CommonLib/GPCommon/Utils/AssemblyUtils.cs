using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace GPCommon
{
    public class AssemblyUtils
    {
        public static bool CheckClassExist(string className, string nameSpace = null)
        {
            var type = (from assembly in AppDomain.CurrentDomain.GetAssemblies()
                from t in assembly.GetTypes()
                where t.Name == className && t.Namespace == nameSpace
                select t).FirstOrDefault();

            return type != null;
        }

        public static List<Type> FindTypesInAssemblies(Func<Assembly, bool> assembliesCondition, Func<Type, bool> typeCondition)
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies().Where(assembliesCondition);

            var type = (from assembly in assemblies
                from t in assembly.GetTypes()
                where typeCondition(t)
                select t);

            return type.ToList();
        }

        public static object GetNewInstanceOfInterface(Type interfaceType, params Type[] typesToExclude)
        {
            var currentAssembly = typeof(AssemblyUtils).Assembly;
            var allTypesInAssembly = currentAssembly.GetTypes();

            Type interfaceInheritor = null;
            foreach (var currentType in allTypesInAssembly)
            {
                var isInheritor = interfaceType.IsAssignableFrom(currentType);
                var isNotTheSameType = interfaceType != currentType;
                var isNotToExclude = !typesToExclude.Contains(currentType);

                if (isInheritor && isNotTheSameType && isNotToExclude)
                {
                    interfaceInheritor = currentType;
                    break;
                }
            }

            return interfaceInheritor == null ? null : Activator.CreateInstance(interfaceInheritor);
        }

        public static List<T> GetChildTypeObjectList<T>()
        {
            var typeResult = Assembly.GetExecutingAssembly().GetTypes().Where(type => type.IsSubclassOf(typeof(T)))
                .ToList();

            var objResult = typeResult.Select(Activator.CreateInstance).Cast<T>().ToList();

            return objResult;
        }

        #region AOT-Compiler Hints

        public static void CompilerHints<TStateMachine>() where TStateMachine : IAsyncStateMachine
        {
            if (!Application.unityVersion.IsNullOrEmpty())
                return;

            AsyncAwaitHintBuilder(new TaskAwaiter(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<GameObject>(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<Sprite>(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<AudioClip>(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<Texture>(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<Texture2D>(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<TextAsset>(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<ScriptableObject>(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<Shader>(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<int>(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<float>(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<string>(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<bool>(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<long>(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<object>(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<Timer.State>(), default(TStateMachine));
            AsyncAwaitHintBuilder(new TaskAwaiter<byte[]>(), default(TStateMachine));

            IEnumerable<int> t1 = null;
            t1.ToList();

            IEnumerable<long> t2 = null;
            t2.ToList();

            IEnumerable<float> t3 = null;
            t3.ToList();

            IEnumerable<double> t4 = null;
            t4.ToList();

            IEnumerable<string> t5 = null;
            t5.ToList();

            IEnumerable<bool> t6 = null;
            t6.ToList();

            IEnumerable<object> t7 = null;
            t7.ToList();

            IEnumerable<GameObject> t8 = null;
            t8.ToList();

            var d1 = new Dictionary<short, string>();
            d1.ToList();
            var d2 = new Dictionary<string, short>();
            d2.ToList();
        }


        public static void AsyncAwaitHintBuilder<TAwaiter, TStateMachine>(TAwaiter awaiter, TStateMachine stateMachine)
            where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
        {
            var builder1 = new AsyncVoidMethodBuilder();
            builder1.Start(ref stateMachine);
            builder1.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
            builder1.AwaitOnCompleted(ref awaiter, ref stateMachine);

            var builder2 = new AsyncTaskMethodBuilder();
            builder2.Start(ref stateMachine);
            builder2.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
            builder2.AwaitOnCompleted(ref awaiter, ref stateMachine);

            var builder3 = new AsyncTaskMethodBuilder<object>();
            builder3.Start(ref stateMachine);
            builder3.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
            builder3.AwaitOnCompleted(ref awaiter, ref stateMachine);

            var builder4 = new AsyncTaskMethodBuilder<bool>();
            builder4.Start(ref stateMachine);
            builder4.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
            builder4.AwaitOnCompleted(ref awaiter, ref stateMachine);

            var builder5 = new AsyncTaskMethodBuilder<int>();
            builder5.Start(ref stateMachine);
            builder5.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
            builder5.AwaitOnCompleted(ref awaiter, ref stateMachine);

            var builder6 = new AsyncTaskMethodBuilder<float>();
            builder6.Start(ref stateMachine);
            builder6.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
            builder6.AwaitOnCompleted(ref awaiter, ref stateMachine);

            var builder7 = new AsyncTaskMethodBuilder<string>();
            builder7.Start(ref stateMachine);
            builder7.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
            builder7.AwaitOnCompleted(ref awaiter, ref stateMachine);

            var builder8 = new AsyncTaskMethodBuilder<GameObject>();
            builder8.Start(ref stateMachine);
            builder8.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
            builder8.AwaitOnCompleted(ref awaiter, ref stateMachine);

            var builder9 = new AsyncTaskMethodBuilder<long>();
            builder9.Start(ref stateMachine);
            builder9.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
            builder9.AwaitOnCompleted(ref awaiter, ref stateMachine);

            var builder10 = new AsyncTaskMethodBuilder<byte[]>();
            builder10.Start(ref stateMachine);
            builder10.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
            builder10.AwaitOnCompleted(ref awaiter, ref stateMachine);
        }

        #endregion

    }
}