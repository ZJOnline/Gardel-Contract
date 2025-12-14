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
    unsafe class GPCommon_BuildConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPCommon.BuildConfig);

            field = type.GetField("VersionFlowConfig", flag);
            app.RegisterCLRFieldGetter(field, get_VersionFlowConfig_0);
            app.RegisterCLRFieldSetter(field, set_VersionFlowConfig_0);
            field = type.GetField("ProductName", flag);
            app.RegisterCLRFieldGetter(field, get_ProductName_1);
            app.RegisterCLRFieldSetter(field, set_ProductName_1);
            field = type.GetField("AdType", flag);
            app.RegisterCLRFieldGetter(field, get_AdType_2);
            app.RegisterCLRFieldSetter(field, set_AdType_2);


        }



        static object get_VersionFlowConfig_0(ref object o)
        {
            return ((GPCommon.BuildConfig)o).VersionFlowConfig;
        }
        static void set_VersionFlowConfig_0(ref object o, object v)
        {
            ((GPCommon.BuildConfig)o).VersionFlowConfig = (System.String)v;
        }
        static object get_ProductName_1(ref object o)
        {
            return ((GPCommon.BuildConfig)o).ProductName;
        }
        static void set_ProductName_1(ref object o, object v)
        {
            ((GPCommon.BuildConfig)o).ProductName = (System.String)v;
        }
        static object get_AdType_2(ref object o)
        {
            return ((GPCommon.BuildConfig)o).AdType;
        }
        static void set_AdType_2(ref object o, object v)
        {
            ((GPCommon.BuildConfig)o).AdType = (System.String)v;
        }


    }
}
