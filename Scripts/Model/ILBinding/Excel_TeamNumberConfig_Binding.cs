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
    unsafe class Excel_TeamNumberConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TeamNumberConfig);

            field = type.GetField("teamtypenum", flag);
            app.RegisterCLRFieldGetter(field, get_teamtypenum_0);
            app.RegisterCLRFieldSetter(field, set_teamtypenum_0);
            field = type.GetField("teamnum", flag);
            app.RegisterCLRFieldGetter(field, get_teamnum_1);
            app.RegisterCLRFieldSetter(field, set_teamnum_1);
            field = type.GetField("battlesubtypeenum", flag);
            app.RegisterCLRFieldGetter(field, get_battlesubtypeenum_2);
            app.RegisterCLRFieldSetter(field, set_battlesubtypeenum_2);
            field = type.GetField("teamname", flag);
            app.RegisterCLRFieldGetter(field, get_teamname_3);
            app.RegisterCLRFieldSetter(field, set_teamname_3);


        }



        static object get_teamtypenum_0(ref object o)
        {
            return ((Excel.TeamNumberConfig)o).teamtypenum;
        }
        static void set_teamtypenum_0(ref object o, object v)
        {
            ((Excel.TeamNumberConfig)o).teamtypenum = (System.Int32)v;
        }
        static object get_teamnum_1(ref object o)
        {
            return ((Excel.TeamNumberConfig)o).teamnum;
        }
        static void set_teamnum_1(ref object o, object v)
        {
            ((Excel.TeamNumberConfig)o).teamnum = (System.Int32)v;
        }
        static object get_battlesubtypeenum_2(ref object o)
        {
            return ((Excel.TeamNumberConfig)o).battlesubtypeenum;
        }
        static void set_battlesubtypeenum_2(ref object o, object v)
        {
            ((Excel.TeamNumberConfig)o).battlesubtypeenum = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_teamname_3(ref object o)
        {
            return ((Excel.TeamNumberConfig)o).teamname;
        }
        static void set_teamname_3(ref object o, object v)
        {
            ((Excel.TeamNumberConfig)o).teamname = (System.Int32)v;
        }


    }
}
