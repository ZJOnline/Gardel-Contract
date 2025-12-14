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
    unsafe class GPPlatform_CustomServiceGetWoinfos_Binding_Output_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.CustomServiceGetWoinfos.Output);

            field = type.GetField("woInfos", flag);
            app.RegisterCLRFieldGetter(field, get_woInfos_0);
            app.RegisterCLRFieldSetter(field, set_woInfos_0);


        }



        static object get_woInfos_0(ref object o)
        {
            return ((GPPlatform.CustomServiceGetWoinfos.Output)o).woInfos;
        }
        static void set_woInfos_0(ref object o, object v)
        {
            ((GPPlatform.CustomServiceGetWoinfos.Output)o).woInfos = (GPPlatform.CustomServiceGetWoinfos.WoInfo[])v;
        }


    }
}
