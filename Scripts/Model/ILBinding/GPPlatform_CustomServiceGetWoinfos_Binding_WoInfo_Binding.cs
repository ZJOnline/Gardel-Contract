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
    unsafe class GPPlatform_CustomServiceGetWoinfos_Binding_WoInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.CustomServiceGetWoinfos.WoInfo);

            field = type.GetField("woId", flag);
            app.RegisterCLRFieldGetter(field, get_woId_0);
            app.RegisterCLRFieldSetter(field, set_woId_0);
            field = type.GetField("quTitle", flag);
            app.RegisterCLRFieldGetter(field, get_quTitle_1);
            app.RegisterCLRFieldSetter(field, set_quTitle_1);
            field = type.GetField("qu_time", flag);
            app.RegisterCLRFieldGetter(field, get_qu_time_2);
            app.RegisterCLRFieldSetter(field, set_qu_time_2);


        }



        static object get_woId_0(ref object o)
        {
            return ((GPPlatform.CustomServiceGetWoinfos.WoInfo)o).woId;
        }
        static void set_woId_0(ref object o, object v)
        {
            ((GPPlatform.CustomServiceGetWoinfos.WoInfo)o).woId = (System.String)v;
        }
        static object get_quTitle_1(ref object o)
        {
            return ((GPPlatform.CustomServiceGetWoinfos.WoInfo)o).quTitle;
        }
        static void set_quTitle_1(ref object o, object v)
        {
            ((GPPlatform.CustomServiceGetWoinfos.WoInfo)o).quTitle = (System.String)v;
        }
        static object get_qu_time_2(ref object o)
        {
            return ((GPPlatform.CustomServiceGetWoinfos.WoInfo)o).qu_time;
        }
        static void set_qu_time_2(ref object o, object v)
        {
            ((GPPlatform.CustomServiceGetWoinfos.WoInfo)o).qu_time = (System.Int64)v;
        }


    }
}
