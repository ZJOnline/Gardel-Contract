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
    unsafe class ETModel_TheWarItem_Binding_MergeStuffForUI_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(ETModel.TheWarItem.MergeStuffForUI);

            field = type.GetField("UseGold", flag);
            app.RegisterCLRFieldGetter(field, get_UseGold_0);
            app.RegisterCLRFieldSetter(field, set_UseGold_0);
            field = type.GetField("NeedCount", flag);
            app.RegisterCLRFieldGetter(field, get_NeedCount_1);
            app.RegisterCLRFieldSetter(field, set_NeedCount_1);
            field = type.GetField("CfgId", flag);
            app.RegisterCLRFieldGetter(field, get_CfgId_2);
            app.RegisterCLRFieldSetter(field, set_CfgId_2);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }



        static object get_UseGold_0(ref object o)
        {
            return ((ETModel.TheWarItem.MergeStuffForUI)o).UseGold;
        }
        static void set_UseGold_0(ref object o, object v)
        {
            ((ETModel.TheWarItem.MergeStuffForUI)o).UseGold = (System.Boolean)v;
        }
        static object get_NeedCount_1(ref object o)
        {
            return ((ETModel.TheWarItem.MergeStuffForUI)o).NeedCount;
        }
        static void set_NeedCount_1(ref object o, object v)
        {
            ((ETModel.TheWarItem.MergeStuffForUI)o).NeedCount = (System.Int32)v;
        }
        static object get_CfgId_2(ref object o)
        {
            return ((ETModel.TheWarItem.MergeStuffForUI)o).CfgId;
        }
        static void set_CfgId_2(ref object o, object v)
        {
            ((ETModel.TheWarItem.MergeStuffForUI)o).CfgId = (System.Int32)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new ETModel.TheWarItem.MergeStuffForUI();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
