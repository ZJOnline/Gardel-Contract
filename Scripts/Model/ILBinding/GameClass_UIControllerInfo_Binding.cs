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
    unsafe class GameClass_UIControllerInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.UIControllerInfo);

            field = type.GetField("UIControllerAssetBundleName", flag);
            app.RegisterCLRFieldGetter(field, get_UIControllerAssetBundleName_0);
            app.RegisterCLRFieldSetter(field, set_UIControllerAssetBundleName_0);
            field = type.GetField("UIControllerAssetName", flag);
            app.RegisterCLRFieldGetter(field, get_UIControllerAssetName_1);
            app.RegisterCLRFieldSetter(field, set_UIControllerAssetName_1);
            field = type.GetField("UIControllerClassName", flag);
            app.RegisterCLRFieldGetter(field, get_UIControllerClassName_2);
            app.RegisterCLRFieldSetter(field, set_UIControllerClassName_2);


        }



        static object get_UIControllerAssetBundleName_0(ref object o)
        {
            return ((GameClass.UIControllerInfo)o).UIControllerAssetBundleName;
        }
        static void set_UIControllerAssetBundleName_0(ref object o, object v)
        {
            ((GameClass.UIControllerInfo)o).UIControllerAssetBundleName = (System.String)v;
        }
        static object get_UIControllerAssetName_1(ref object o)
        {
            return ((GameClass.UIControllerInfo)o).UIControllerAssetName;
        }
        static void set_UIControllerAssetName_1(ref object o, object v)
        {
            ((GameClass.UIControllerInfo)o).UIControllerAssetName = (System.String)v;
        }
        static object get_UIControllerClassName_2(ref object o)
        {
            return ((GameClass.UIControllerInfo)o).UIControllerClassName;
        }
        static void set_UIControllerClassName_2(ref object o, object v)
        {
            ((GameClass.UIControllerInfo)o).UIControllerClassName = (System.String)v;
        }


    }
}
