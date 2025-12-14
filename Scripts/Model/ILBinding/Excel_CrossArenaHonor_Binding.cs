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
    unsafe class Excel_CrossArenaHonor_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CrossArenaHonor);

            field = type.GetField("missiontype", flag);
            app.RegisterCLRFieldGetter(field, get_missiontype_0);
            app.RegisterCLRFieldSetter(field, set_missiontype_0);
            field = type.GetField("award", flag);
            app.RegisterCLRFieldGetter(field, get_award_1);
            app.RegisterCLRFieldSetter(field, set_award_1);
            field = type.GetField("parm", flag);
            app.RegisterCLRFieldGetter(field, get_parm_2);
            app.RegisterCLRFieldSetter(field, set_parm_2);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_3);
            app.RegisterCLRFieldSetter(field, set_desc_3);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_4);
            app.RegisterCLRFieldSetter(field, set_id_4);
            field = type.GetField("bigtype", flag);
            app.RegisterCLRFieldGetter(field, get_bigtype_5);
            app.RegisterCLRFieldSetter(field, set_bigtype_5);


        }



        static object get_missiontype_0(ref object o)
        {
            return ((Excel.CrossArenaHonor)o).missiontype;
        }
        static void set_missiontype_0(ref object o, object v)
        {
            ((Excel.CrossArenaHonor)o).missiontype = (System.Int32)v;
        }
        static object get_award_1(ref object o)
        {
            return ((Excel.CrossArenaHonor)o).award;
        }
        static void set_award_1(ref object o, object v)
        {
            ((Excel.CrossArenaHonor)o).award = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_parm_2(ref object o)
        {
            return ((Excel.CrossArenaHonor)o).parm;
        }
        static void set_parm_2(ref object o, object v)
        {
            ((Excel.CrossArenaHonor)o).parm = (System.Int32)v;
        }
        static object get_desc_3(ref object o)
        {
            return ((Excel.CrossArenaHonor)o).desc;
        }
        static void set_desc_3(ref object o, object v)
        {
            ((Excel.CrossArenaHonor)o).desc = (System.Int32)v;
        }
        static object get_id_4(ref object o)
        {
            return ((Excel.CrossArenaHonor)o).id;
        }
        static void set_id_4(ref object o, object v)
        {
            ((Excel.CrossArenaHonor)o).id = (System.Int32)v;
        }
        static object get_bigtype_5(ref object o)
        {
            return ((Excel.CrossArenaHonor)o).bigtype;
        }
        static void set_bigtype_5(ref object o, object v)
        {
            ((Excel.CrossArenaHonor)o).bigtype = (System.Int32)v;
        }


    }
}
