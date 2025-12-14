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
    unsafe class Excel_ForInvBossCloneCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ForInvBossCloneCfg);

            field = type.GetField("integraladdition", flag);
            app.RegisterCLRFieldGetter(field, get_integraladdition_0);
            app.RegisterCLRFieldSetter(field, set_integraladdition_0);
            field = type.GetField("res", flag);
            app.RegisterCLRFieldGetter(field, get_res_1);
            app.RegisterCLRFieldSetter(field, set_res_1);
            field = type.GetField("showname", flag);
            app.RegisterCLRFieldGetter(field, get_showname_2);
            app.RegisterCLRFieldSetter(field, set_showname_2);


        }



        static object get_integraladdition_0(ref object o)
        {
            return ((Excel.ForInvBossCloneCfg)o).integraladdition;
        }
        static void set_integraladdition_0(ref object o, object v)
        {
            ((Excel.ForInvBossCloneCfg)o).integraladdition = (System.Int32)v;
        }
        static object get_res_1(ref object o)
        {
            return ((Excel.ForInvBossCloneCfg)o).res;
        }
        static void set_res_1(ref object o, object v)
        {
            ((Excel.ForInvBossCloneCfg)o).res = (System.String)v;
        }
        static object get_showname_2(ref object o)
        {
            return ((Excel.ForInvBossCloneCfg)o).showname;
        }
        static void set_showname_2(ref object o, object v)
        {
            ((Excel.ForInvBossCloneCfg)o).showname = (System.Int32)v;
        }


    }
}
