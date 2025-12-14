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
    unsafe class ETModel_TheWarItem_Binding_MergeTask_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(ETModel.TheWarItem.MergeTask);

            field = type.GetField("CostItemList", flag);
            app.RegisterCLRFieldGetter(field, get_CostItemList_0);
            field = type.GetField("CostGold", flag);
            app.RegisterCLRFieldGetter(field, get_CostGold_1);
            field = type.GetField("UseGold", flag);
            app.RegisterCLRFieldGetter(field, get_UseGold_2);
            app.RegisterCLRFieldSetter(field, set_UseGold_2);
            field = type.GetField("RequestMergeCfgId", flag);
            app.RegisterCLRFieldGetter(field, get_RequestMergeCfgId_3);
            field = type.GetField("RequestCount", flag);
            app.RegisterCLRFieldGetter(field, get_RequestCount_4);

            args = new Type[]{typeof(System.Int32), typeof(System.Int32), typeof(System.Collections.Generic.List<ETModel.TheWarItem.MergeStuffData>), typeof(System.Int32)};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }



        static object get_CostItemList_0(ref object o)
        {
            return ((ETModel.TheWarItem.MergeTask)o).CostItemList;
        }
        static object get_CostGold_1(ref object o)
        {
            return ((ETModel.TheWarItem.MergeTask)o).CostGold;
        }
        static object get_UseGold_2(ref object o)
        {
            return ((ETModel.TheWarItem.MergeTask)o).UseGold;
        }
        static void set_UseGold_2(ref object o, object v)
        {
            ((ETModel.TheWarItem.MergeTask)o).UseGold = (System.Boolean)v;
        }
        static object get_RequestMergeCfgId_3(ref object o)
        {
            return ((ETModel.TheWarItem.MergeTask)o).RequestMergeCfgId;
        }
        static object get_RequestCount_4(ref object o)
        {
            return ((ETModel.TheWarItem.MergeTask)o).RequestCount;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 4);
            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @requestCount = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Collections.Generic.List<ETModel.TheWarItem.MergeStuffData> @costItem = (System.Collections.Generic.List<ETModel.TheWarItem.MergeStuffData>)typeof(System.Collections.Generic.List<ETModel.TheWarItem.MergeStuffData>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Int32 @costGold = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            System.Int32 @cfgId = ptr_of_this_method->Value;


            var result_of_this_method = new ETModel.TheWarItem.MergeTask(@cfgId, @costGold, @costItem, @requestCount);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
