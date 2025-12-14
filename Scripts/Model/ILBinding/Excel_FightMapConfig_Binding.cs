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
    unsafe class Excel_FightMapConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.FightMapConfig);

            field = type.GetField("selfbasementid", flag);
            app.RegisterCLRFieldGetter(field, get_selfbasementid_0);
            app.RegisterCLRFieldSetter(field, set_selfbasementid_0);
            field = type.GetField("enemybasementid", flag);
            app.RegisterCLRFieldGetter(field, get_enemybasementid_1);
            app.RegisterCLRFieldSetter(field, set_enemybasementid_1);
            field = type.GetField("audioid", flag);
            app.RegisterCLRFieldGetter(field, get_audioid_2);
            app.RegisterCLRFieldSetter(field, set_audioid_2);


        }



        static object get_selfbasementid_0(ref object o)
        {
            return ((Excel.FightMapConfig)o).selfbasementid;
        }
        static void set_selfbasementid_0(ref object o, object v)
        {
            ((Excel.FightMapConfig)o).selfbasementid = (System.Int32)v;
        }
        static object get_enemybasementid_1(ref object o)
        {
            return ((Excel.FightMapConfig)o).enemybasementid;
        }
        static void set_enemybasementid_1(ref object o, object v)
        {
            ((Excel.FightMapConfig)o).enemybasementid = (System.Int32)v;
        }
        static object get_audioid_2(ref object o)
        {
            return ((Excel.FightMapConfig)o).audioid;
        }
        static void set_audioid_2(ref object o, object v)
        {
            ((Excel.FightMapConfig)o).audioid = (System.Int32)v;
        }


    }
}
