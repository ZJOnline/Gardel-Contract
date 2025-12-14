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
    unsafe class Excel_FightMakeBuff_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.FightMakeBuff);

            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_0);
            app.RegisterCLRFieldSetter(field, set_desc_0);
            field = type.GetField("enemybuffs", flag);
            app.RegisterCLRFieldGetter(field, get_enemybuffs_1);
            app.RegisterCLRFieldSetter(field, set_enemybuffs_1);
            field = type.GetField("selfbuffs", flag);
            app.RegisterCLRFieldGetter(field, get_selfbuffs_2);
            app.RegisterCLRFieldSetter(field, set_selfbuffs_2);


        }



        static object get_desc_0(ref object o)
        {
            return ((Excel.FightMakeBuff)o).desc;
        }
        static void set_desc_0(ref object o, object v)
        {
            ((Excel.FightMakeBuff)o).desc = (System.Int32)v;
        }
        static object get_enemybuffs_1(ref object o)
        {
            return ((Excel.FightMakeBuff)o).enemybuffs;
        }
        static void set_enemybuffs_1(ref object o, object v)
        {
            ((Excel.FightMakeBuff)o).enemybuffs = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_selfbuffs_2(ref object o)
        {
            return ((Excel.FightMakeBuff)o).selfbuffs;
        }
        static void set_selfbuffs_2(ref object o, object v)
        {
            ((Excel.FightMakeBuff)o).selfbuffs = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
