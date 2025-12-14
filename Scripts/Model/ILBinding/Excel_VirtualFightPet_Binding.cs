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
    unsafe class Excel_VirtualFightPet_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.VirtualFightPet);

            field = type.GetField("triggerparam", flag);
            app.RegisterCLRFieldGetter(field, get_triggerparam_0);
            app.RegisterCLRFieldSetter(field, set_triggerparam_0);
            field = type.GetField("petcfgid", flag);
            app.RegisterCLRFieldGetter(field, get_petcfgid_1);
            app.RegisterCLRFieldSetter(field, set_petcfgid_1);


        }



        static object get_triggerparam_0(ref object o)
        {
            return ((Excel.VirtualFightPet)o).triggerparam;
        }
        static void set_triggerparam_0(ref object o, object v)
        {
            ((Excel.VirtualFightPet)o).triggerparam = (System.Collections.Generic.List<System.Single>)v;
        }
        static object get_petcfgid_1(ref object o)
        {
            return ((Excel.VirtualFightPet)o).petcfgid;
        }
        static void set_petcfgid_1(ref object o, object v)
        {
            ((Excel.VirtualFightPet)o).petcfgid = (System.Int32)v;
        }


    }
}
