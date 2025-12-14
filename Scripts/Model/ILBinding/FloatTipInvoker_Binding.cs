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
    unsafe class FloatTipInvoker_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::FloatTipInvoker);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("set_CommonType", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_CommonType_0);

            field = type.GetField("FloatTipUIShow", flag);
            app.RegisterCLRFieldGetter(field, get_FloatTipUIShow_0);
            app.RegisterCLRFieldSetter(field, set_FloatTipUIShow_0);
            field = type.GetField("TreasureChestPopAction", flag);
            app.RegisterCLRFieldGetter(field, get_TreasureChestPopAction_1);
            app.RegisterCLRFieldSetter(field, set_TreasureChestPopAction_1);
            field = type.GetField("SkillPopAction", flag);
            app.RegisterCLRFieldGetter(field, get_SkillPopAction_2);
            app.RegisterCLRFieldSetter(field, set_SkillPopAction_2);
            field = type.GetField("ParameterId", flag);
            app.RegisterCLRFieldGetter(field, get_ParameterId_3);
            app.RegisterCLRFieldSetter(field, set_ParameterId_3);
            field = type.GetField("ParameterId2", flag);
            app.RegisterCLRFieldGetter(field, get_ParameterId2_4);
            app.RegisterCLRFieldSetter(field, set_ParameterId2_4);
            field = type.GetField("ParameterId3", flag);
            app.RegisterCLRFieldGetter(field, get_ParameterId3_5);
            app.RegisterCLRFieldSetter(field, set_ParameterId3_5);
            field = type.GetField("TitleStrID", flag);
            app.RegisterCLRFieldGetter(field, get_TitleStrID_6);
            app.RegisterCLRFieldSetter(field, set_TitleStrID_6);
            field = type.GetField("ContentStrID", flag);
            app.RegisterCLRFieldGetter(field, get_ContentStrID_7);
            app.RegisterCLRFieldSetter(field, set_ContentStrID_7);
            field = type.GetField("floatTipType", flag);
            app.RegisterCLRFieldGetter(field, get_floatTipType_8);
            app.RegisterCLRFieldSetter(field, set_floatTipType_8);
            field = type.GetField("Parameters", flag);
            app.RegisterCLRFieldGetter(field, get_Parameters_9);
            app.RegisterCLRFieldSetter(field, set_Parameters_9);


        }


        static StackObject* set_CommonType_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @value = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::FloatTipInvoker instance_of_this_method = (global::FloatTipInvoker)typeof(global::FloatTipInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.CommonType = value;

            return __ret;
        }


        static object get_FloatTipUIShow_0(ref object o)
        {
            return global::FloatTipInvoker.FloatTipUIShow;
        }
        static void set_FloatTipUIShow_0(ref object o, object v)
        {
            global::FloatTipInvoker.FloatTipUIShow = (System.Action<UnityEngine.Vector3, UnityEngine.TextAnchor, UnityEngine.Vector2, System.Int32, System.Int32>)v;
        }
        static object get_TreasureChestPopAction_1(ref object o)
        {
            return global::FloatTipInvoker.TreasureChestPopAction;
        }
        static void set_TreasureChestPopAction_1(ref object o, object v)
        {
            global::FloatTipInvoker.TreasureChestPopAction = (System.Action<UnityEngine.Vector3, UnityEngine.TextAnchor, UnityEngine.Vector2, System.Int32>)v;
        }
        static object get_SkillPopAction_2(ref object o)
        {
            return global::FloatTipInvoker.SkillPopAction;
        }
        static void set_SkillPopAction_2(ref object o, object v)
        {
            global::FloatTipInvoker.SkillPopAction = (System.Action<UnityEngine.Vector3, UnityEngine.TextAnchor, UnityEngine.Vector2, System.Int32, System.Int32, System.Int32>)v;
        }
        static object get_ParameterId_3(ref object o)
        {
            return ((global::FloatTipInvoker)o).ParameterId;
        }
        static void set_ParameterId_3(ref object o, object v)
        {
            ((global::FloatTipInvoker)o).ParameterId = (System.Int32)v;
        }
        static object get_ParameterId2_4(ref object o)
        {
            return ((global::FloatTipInvoker)o).ParameterId2;
        }
        static void set_ParameterId2_4(ref object o, object v)
        {
            ((global::FloatTipInvoker)o).ParameterId2 = (System.Int32)v;
        }
        static object get_ParameterId3_5(ref object o)
        {
            return ((global::FloatTipInvoker)o).ParameterId3;
        }
        static void set_ParameterId3_5(ref object o, object v)
        {
            ((global::FloatTipInvoker)o).ParameterId3 = (System.Int32)v;
        }
        static object get_TitleStrID_6(ref object o)
        {
            return ((global::FloatTipInvoker)o).TitleStrID;
        }
        static void set_TitleStrID_6(ref object o, object v)
        {
            ((global::FloatTipInvoker)o).TitleStrID = (System.Int32)v;
        }
        static object get_ContentStrID_7(ref object o)
        {
            return ((global::FloatTipInvoker)o).ContentStrID;
        }
        static void set_ContentStrID_7(ref object o, object v)
        {
            ((global::FloatTipInvoker)o).ContentStrID = (System.Int32)v;
        }
        static object get_floatTipType_8(ref object o)
        {
            return ((global::FloatTipInvoker)o).floatTipType;
        }
        static void set_floatTipType_8(ref object o, object v)
        {
            ((global::FloatTipInvoker)o).floatTipType = (global::FloatTipInvoker.FloatTipType)v;
        }
        static object get_Parameters_9(ref object o)
        {
            return ((global::FloatTipInvoker)o).Parameters;
        }
        static void set_Parameters_9(ref object o, object v)
        {
            ((global::FloatTipInvoker)o).Parameters = (System.Collections.Generic.List<System.Object>)v;
        }


    }
}
