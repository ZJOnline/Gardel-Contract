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
    unsafe class GameClass_UIViewModelInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.UIViewModelInfo);

            field = type.GetField("IsDisNavigatePage", flag);
            app.RegisterCLRFieldGetter(field, get_IsDisNavigatePage_0);
            app.RegisterCLRFieldSetter(field, set_IsDisNavigatePage_0);
            field = type.GetField("ViewAssetName", flag);
            app.RegisterCLRFieldGetter(field, get_ViewAssetName_1);
            app.RegisterCLRFieldSetter(field, set_ViewAssetName_1);
            field = type.GetField("ViewModelClassName", flag);
            app.RegisterCLRFieldGetter(field, get_ViewModelClassName_2);
            app.RegisterCLRFieldSetter(field, set_ViewModelClassName_2);
            field = type.GetField("ViewAssetBundleName", flag);
            app.RegisterCLRFieldGetter(field, get_ViewAssetBundleName_3);
            app.RegisterCLRFieldSetter(field, set_ViewAssetBundleName_3);
            field = type.GetField("ViewType", flag);
            app.RegisterCLRFieldGetter(field, get_ViewType_4);
            app.RegisterCLRFieldSetter(field, set_ViewType_4);


        }



        static object get_IsDisNavigatePage_0(ref object o)
        {
            return ((GameClass.UIViewModelInfo)o).IsDisNavigatePage;
        }
        static void set_IsDisNavigatePage_0(ref object o, object v)
        {
            ((GameClass.UIViewModelInfo)o).IsDisNavigatePage = (System.Boolean)v;
        }
        static object get_ViewAssetName_1(ref object o)
        {
            return ((GameClass.UIViewModelInfo)o).ViewAssetName;
        }
        static void set_ViewAssetName_1(ref object o, object v)
        {
            ((GameClass.UIViewModelInfo)o).ViewAssetName = (System.String)v;
        }
        static object get_ViewModelClassName_2(ref object o)
        {
            return ((GameClass.UIViewModelInfo)o).ViewModelClassName;
        }
        static void set_ViewModelClassName_2(ref object o, object v)
        {
            ((GameClass.UIViewModelInfo)o).ViewModelClassName = (System.String)v;
        }
        static object get_ViewAssetBundleName_3(ref object o)
        {
            return ((GameClass.UIViewModelInfo)o).ViewAssetBundleName;
        }
        static void set_ViewAssetBundleName_3(ref object o, object v)
        {
            ((GameClass.UIViewModelInfo)o).ViewAssetBundleName = (System.String)v;
        }
        static object get_ViewType_4(ref object o)
        {
            return ((GameClass.UIViewModelInfo)o).ViewType;
        }
        static void set_ViewType_4(ref object o, object v)
        {
            ((GameClass.UIViewModelInfo)o).ViewType = (GameClass.EnumUIType)v;
        }


    }
}
