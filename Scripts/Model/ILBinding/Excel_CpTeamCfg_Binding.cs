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
    unsafe class Excel_CpTeamCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CpTeamCfg);

            field = type.GetField("buygameplayconsume", flag);
            app.RegisterCLRFieldGetter(field, get_buygameplayconsume_0);
            app.RegisterCLRFieldSetter(field, set_buygameplayconsume_0);
            field = type.GetField("freetimes", flag);
            app.RegisterCLRFieldGetter(field, get_freetimes_1);
            app.RegisterCLRFieldSetter(field, set_freetimes_1);
            field = type.GetField("diffcultscore", flag);
            app.RegisterCLRFieldGetter(field, get_diffcultscore_2);
            app.RegisterCLRFieldSetter(field, set_diffcultscore_2);
            field = type.GetField("buyreviceconsume", flag);
            app.RegisterCLRFieldGetter(field, get_buyreviceconsume_3);
            app.RegisterCLRFieldSetter(field, set_buyreviceconsume_3);


        }



        static object get_buygameplayconsume_0(ref object o)
        {
            return ((Excel.CpTeamCfg)o).buygameplayconsume;
        }
        static void set_buygameplayconsume_0(ref object o, object v)
        {
            ((Excel.CpTeamCfg)o).buygameplayconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_freetimes_1(ref object o)
        {
            return ((Excel.CpTeamCfg)o).freetimes;
        }
        static void set_freetimes_1(ref object o, object v)
        {
            ((Excel.CpTeamCfg)o).freetimes = (System.Int32)v;
        }
        static object get_diffcultscore_2(ref object o)
        {
            return ((Excel.CpTeamCfg)o).diffcultscore;
        }
        static void set_diffcultscore_2(ref object o, object v)
        {
            ((Excel.CpTeamCfg)o).diffcultscore = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_buyreviceconsume_3(ref object o)
        {
            return ((Excel.CpTeamCfg)o).buyreviceconsume;
        }
        static void set_buyreviceconsume_3(ref object o, object v)
        {
            ((Excel.CpTeamCfg)o).buyreviceconsume = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
