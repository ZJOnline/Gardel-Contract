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
    unsafe class Excel_TheWarGroupConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TheWarGroupConfig);

            field = type.GetField("groupoccbg", flag);
            app.RegisterCLRFieldGetter(field, get_groupoccbg_0);
            app.RegisterCLRFieldSetter(field, set_groupoccbg_0);
            field = type.GetField("groupicon", flag);
            app.RegisterCLRFieldGetter(field, get_groupicon_1);
            app.RegisterCLRFieldSetter(field, set_groupicon_1);
            field = type.GetField("groupname", flag);
            app.RegisterCLRFieldGetter(field, get_groupname_2);
            app.RegisterCLRFieldSetter(field, set_groupname_2);
            field = type.GetField("groupocccolor", flag);
            app.RegisterCLRFieldGetter(field, get_groupocccolor_3);
            app.RegisterCLRFieldSetter(field, set_groupocccolor_3);


        }



        static object get_groupoccbg_0(ref object o)
        {
            return ((Excel.TheWarGroupConfig)o).groupoccbg;
        }
        static void set_groupoccbg_0(ref object o, object v)
        {
            ((Excel.TheWarGroupConfig)o).groupoccbg = (System.String)v;
        }
        static object get_groupicon_1(ref object o)
        {
            return ((Excel.TheWarGroupConfig)o).groupicon;
        }
        static void set_groupicon_1(ref object o, object v)
        {
            ((Excel.TheWarGroupConfig)o).groupicon = (System.String)v;
        }
        static object get_groupname_2(ref object o)
        {
            return ((Excel.TheWarGroupConfig)o).groupname;
        }
        static void set_groupname_2(ref object o, object v)
        {
            ((Excel.TheWarGroupConfig)o).groupname = (System.Int32)v;
        }
        static object get_groupocccolor_3(ref object o)
        {
            return ((Excel.TheWarGroupConfig)o).groupocccolor;
        }
        static void set_groupocccolor_3(ref object o, object v)
        {
            ((Excel.TheWarGroupConfig)o).groupocccolor = (System.String)v;
        }


    }
}
