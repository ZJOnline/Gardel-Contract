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
    unsafe class Excel_CrossArenaEvent_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CrossArenaEvent);

            field = type.GetField("award", flag);
            app.RegisterCLRFieldGetter(field, get_award_0);
            app.RegisterCLRFieldSetter(field, set_award_0);
            field = type.GetField("fightmakeid", flag);
            app.RegisterCLRFieldGetter(field, get_fightmakeid_1);
            app.RegisterCLRFieldSetter(field, set_fightmakeid_1);
            field = type.GetField("award2", flag);
            app.RegisterCLRFieldGetter(field, get_award2_2);
            app.RegisterCLRFieldSetter(field, set_award2_2);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_3);
            app.RegisterCLRFieldSetter(field, set_desc_3);
            field = type.GetField("exetype", flag);
            app.RegisterCLRFieldGetter(field, get_exetype_4);
            app.RegisterCLRFieldSetter(field, set_exetype_4);
            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_5);
            app.RegisterCLRFieldSetter(field, set_type_5);


        }



        static object get_award_0(ref object o)
        {
            return ((Excel.CrossArenaEvent)o).award;
        }
        static void set_award_0(ref object o, object v)
        {
            ((Excel.CrossArenaEvent)o).award = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_fightmakeid_1(ref object o)
        {
            return ((Excel.CrossArenaEvent)o).fightmakeid;
        }
        static void set_fightmakeid_1(ref object o, object v)
        {
            ((Excel.CrossArenaEvent)o).fightmakeid = (System.Int32)v;
        }
        static object get_award2_2(ref object o)
        {
            return ((Excel.CrossArenaEvent)o).award2;
        }
        static void set_award2_2(ref object o, object v)
        {
            ((Excel.CrossArenaEvent)o).award2 = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_desc_3(ref object o)
        {
            return ((Excel.CrossArenaEvent)o).desc;
        }
        static void set_desc_3(ref object o, object v)
        {
            ((Excel.CrossArenaEvent)o).desc = (System.Int32)v;
        }
        static object get_exetype_4(ref object o)
        {
            return ((Excel.CrossArenaEvent)o).exetype;
        }
        static void set_exetype_4(ref object o, object v)
        {
            ((Excel.CrossArenaEvent)o).exetype = (System.Int32)v;
        }
        static object get_type_5(ref object o)
        {
            return ((Excel.CrossArenaEvent)o).type;
        }
        static void set_type_5(ref object o, object v)
        {
            ((Excel.CrossArenaEvent)o).type = (System.Int32)v;
        }


    }
}
