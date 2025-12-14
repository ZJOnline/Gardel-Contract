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
    unsafe class Excel_CrossArenaCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CrossArenaCfg);

            field = type.GetField("weekboxgetnum", flag);
            app.RegisterCLRFieldGetter(field, get_weekboxgetnum_0);
            app.RegisterCLRFieldSetter(field, set_weekboxgetnum_0);
            field = type.GetField("awardgrade", flag);
            app.RegisterCLRFieldGetter(field, get_awardgrade_1);
            app.RegisterCLRFieldSetter(field, set_awardgrade_1);
            field = type.GetField("mission", flag);
            app.RegisterCLRFieldGetter(field, get_mission_2);
            app.RegisterCLRFieldSetter(field, set_mission_2);


        }



        static object get_weekboxgetnum_0(ref object o)
        {
            return ((Excel.CrossArenaCfg)o).weekboxgetnum;
        }
        static void set_weekboxgetnum_0(ref object o, object v)
        {
            ((Excel.CrossArenaCfg)o).weekboxgetnum = (System.Int32)v;
        }
        static object get_awardgrade_1(ref object o)
        {
            return ((Excel.CrossArenaCfg)o).awardgrade;
        }
        static void set_awardgrade_1(ref object o, object v)
        {
            ((Excel.CrossArenaCfg)o).awardgrade = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_mission_2(ref object o)
        {
            return ((Excel.CrossArenaCfg)o).mission;
        }
        static void set_mission_2(ref object o, object v)
        {
            ((Excel.CrossArenaCfg)o).mission = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
