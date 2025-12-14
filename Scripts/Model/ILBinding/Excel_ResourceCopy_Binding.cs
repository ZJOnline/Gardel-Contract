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
    unsafe class Excel_ResourceCopy_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ResourceCopy);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("typepassindex", flag);
            app.RegisterCLRFieldGetter(field, get_typepassindex_1);
            app.RegisterCLRFieldSetter(field, set_typepassindex_1);
            field = type.GetField("fightmakeid", flag);
            app.RegisterCLRFieldGetter(field, get_fightmakeid_2);
            app.RegisterCLRFieldSetter(field, set_fightmakeid_2);
            field = type.GetField("unlocklv", flag);
            app.RegisterCLRFieldGetter(field, get_unlocklv_3);
            app.RegisterCLRFieldSetter(field, set_unlocklv_3);
            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_4);
            app.RegisterCLRFieldSetter(field, set_type_4);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.ResourceCopy)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.ResourceCopy)o).id = (System.Int32)v;
        }
        static object get_typepassindex_1(ref object o)
        {
            return ((Excel.ResourceCopy)o).typepassindex;
        }
        static void set_typepassindex_1(ref object o, object v)
        {
            ((Excel.ResourceCopy)o).typepassindex = (System.Int32)v;
        }
        static object get_fightmakeid_2(ref object o)
        {
            return ((Excel.ResourceCopy)o).fightmakeid;
        }
        static void set_fightmakeid_2(ref object o, object v)
        {
            ((Excel.ResourceCopy)o).fightmakeid = (System.Int32)v;
        }
        static object get_unlocklv_3(ref object o)
        {
            return ((Excel.ResourceCopy)o).unlocklv;
        }
        static void set_unlocklv_3(ref object o, object v)
        {
            ((Excel.ResourceCopy)o).unlocklv = (System.Int32)v;
        }
        static object get_type_4(ref object o)
        {
            return ((Excel.ResourceCopy)o).type;
        }
        static void set_type_4(ref object o, object v)
        {
            ((Excel.ResourceCopy)o).type = (System.Int32)v;
        }


    }
}
