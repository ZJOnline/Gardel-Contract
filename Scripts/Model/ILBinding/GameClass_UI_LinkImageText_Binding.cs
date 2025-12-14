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
    unsafe class GameClass_UI_LinkImageText_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.UI.LinkImageText);
            args = new Type[]{typeof(System.Action<UnityEngine.UI.Image, System.String, System.Boolean>)};
            method = type.GetMethod("set_funLoadSprite", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_funLoadSprite_0);

            field = type.GetField("CommonImageRegex", flag);
            app.RegisterCLRFieldGetter(field, get_CommonImageRegex_0);
            field = type.GetField("OnClickHref", flag);
            app.RegisterCLRFieldGetter(field, get_OnClickHref_1);
            app.RegisterCLRFieldSetter(field, set_OnClickHref_1);
            field = type.GetField("OnPopulateMeshCallback", flag);
            app.RegisterCLRFieldGetter(field, get_OnPopulateMeshCallback_2);
            app.RegisterCLRFieldSetter(field, set_OnPopulateMeshCallback_2);
            field = type.GetField("OnUpdateQuadImageCallback", flag);
            app.RegisterCLRFieldGetter(field, get_OnUpdateQuadImageCallback_3);
            app.RegisterCLRFieldSetter(field, set_OnUpdateQuadImageCallback_3);


        }


        static StackObject* set_funLoadSprite_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<UnityEngine.UI.Image, System.String, System.Boolean> @value = (System.Action<UnityEngine.UI.Image, System.String, System.Boolean>)typeof(System.Action<UnityEngine.UI.Image, System.String, System.Boolean>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            GameClass.UI.LinkImageText.funLoadSprite = value;

            return __ret;
        }


        static object get_CommonImageRegex_0(ref object o)
        {
            return GameClass.UI.LinkImageText.CommonImageRegex;
        }
        static object get_OnClickHref_1(ref object o)
        {
            return ((GameClass.UI.LinkImageText)o).OnClickHref;
        }
        static void set_OnClickHref_1(ref object o, object v)
        {
            ((GameClass.UI.LinkImageText)o).OnClickHref = (System.Action<GameClass.UI.LinkImageText.HrefInfo>)v;
        }
        static object get_OnPopulateMeshCallback_2(ref object o)
        {
            return ((GameClass.UI.LinkImageText)o).OnPopulateMeshCallback;
        }
        static void set_OnPopulateMeshCallback_2(ref object o, object v)
        {
            ((GameClass.UI.LinkImageText)o).OnPopulateMeshCallback = (System.Action)v;
        }
        static object get_OnUpdateQuadImageCallback_3(ref object o)
        {
            return ((GameClass.UI.LinkImageText)o).OnUpdateQuadImageCallback;
        }
        static void set_OnUpdateQuadImageCallback_3(ref object o, object v)
        {
            ((GameClass.UI.LinkImageText)o).OnUpdateQuadImageCallback = (System.Action)v;
        }


    }
}
