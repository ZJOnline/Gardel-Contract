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
    unsafe class GPPlatform_PlatformServerInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.PlatformServerInfo);

            field = type.GetField("Url", flag);
            app.RegisterCLRFieldGetter(field, get_Url_0);
            app.RegisterCLRFieldSetter(field, set_Url_0);
            field = type.GetField("Version", flag);
            app.RegisterCLRFieldGetter(field, get_Version_1);
            app.RegisterCLRFieldSetter(field, set_Version_1);


        }



        static object get_Url_0(ref object o)
        {
            return ((GPPlatform.PlatformServerInfo)o).Url;
        }
        static void set_Url_0(ref object o, object v)
        {
            ((GPPlatform.PlatformServerInfo)o).Url = (System.String)v;
        }
        static object get_Version_1(ref object o)
        {
            return ((GPPlatform.PlatformServerInfo)o).Version;
        }
        static void set_Version_1(ref object o, object v)
        {
            ((GPPlatform.PlatformServerInfo)o).Version = (System.String)v;
        }


    }
}
