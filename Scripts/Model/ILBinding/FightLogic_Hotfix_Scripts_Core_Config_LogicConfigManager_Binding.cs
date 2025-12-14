using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

using ILRuntime.CLR.TypeSystem;
using ILRuntime.CLR.Method;
using ILRuntime.Runtime.Enviorment;
using ILRuntime.Runtime.Intepreter;
using ILRuntime.Runtime.Stack;
using ILRuntime.Reflection;
using ILRuntime.CLR.Utils;

namespace ILRuntime.Runtime.Generated
{
    unsafe class FightLogic_Hotfix_Scripts_Core_Config_LogicConfigManager_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager);
            Dictionary<string, List<MethodInfo>> genericMethods = new Dictionary<string, List<MethodInfo>>();
            List<MethodInfo> lst = null;                    
            foreach(var m in type.GetMethods())
            {
                if(m.IsGenericMethodDefinition)
                {
                    if (!genericMethods.TryGetValue(m.Name, out lst))
                    {
                        lst = new List<MethodInfo>();
                        genericMethods[m.Name] = lst;
                    }
                    lst.Add(m);
                }
            }
            args = new Type[]{typeof(Excel.FightMake)};
            if (genericMethods.TryGetValue("GetExcelData", out lst))
            {
                foreach(var m in lst)
                {
                    if(m.MatchGenericParameters(args, typeof(ExcelModelBase.MultiKeyDictionary<Excel.FightMake>)))
                    {
                        method = m.MakeGenericMethod(args);
                        app.RegisterCLRMethodRedirection(method, GetExcelData_0);

                        break;
                    }
                }
            }
            args = new Type[]{typeof(Excel.BattleSubTypeConfig)};
            if (genericMethods.TryGetValue("GetExcelData", out lst))
            {
                foreach(var m in lst)
                {
                    if(m.MatchGenericParameters(args, typeof(ExcelModelBase.MultiKeyDictionary<Excel.BattleSubTypeConfig>)))
                    {
                        method = m.MakeGenericMethod(args);
                        app.RegisterCLRMethodRedirection(method, GetExcelData_1);

                        break;
                    }
                }
            }
            args = new Type[]{};
            method = type.GetMethod("get_JsonLoader", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_JsonLoader_2);
            args = new Type[]{};
            method = type.GetMethod("get_GameConfig", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_GameConfig_3);
            args = new Type[]{};
            method = type.GetMethod("get_ExcelLoader", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_ExcelLoader_4);
            args = new Type[]{};
            method = type.GetMethod("get_CrossArenaCfg", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_CrossArenaCfg_5);
            args = new Type[]{};
            method = type.GetMethod("get_MatchArenaConfig", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_MatchArenaConfig_6);


        }


        static StackObject* GetExcelData_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager instance_of_this_method = (FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager)typeof(FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetExcelData<Excel.FightMake>();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetExcelData_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager instance_of_this_method = (FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager)typeof(FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetExcelData<Excel.BattleSubTypeConfig>();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_JsonLoader_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager instance_of_this_method = (FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager)typeof(FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.JsonLoader;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_GameConfig_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager instance_of_this_method = (FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager)typeof(FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GameConfig;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_ExcelLoader_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager instance_of_this_method = (FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager)typeof(FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.ExcelLoader;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_CrossArenaCfg_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager instance_of_this_method = (FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager)typeof(FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.CrossArenaCfg;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_MatchArenaConfig_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager instance_of_this_method = (FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager)typeof(FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.MatchArenaConfig;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }



    }
}
