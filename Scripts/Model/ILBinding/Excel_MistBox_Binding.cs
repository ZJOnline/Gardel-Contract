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
    unsafe class Excel_MistBox_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistBox);

            field = type.GetField("miniicon", flag);
            app.RegisterCLRFieldGetter(field, get_miniicon_0);
            app.RegisterCLRFieldSetter(field, set_miniicon_0);
            field = type.GetField("boxname", flag);
            app.RegisterCLRFieldGetter(field, get_boxname_1);
            app.RegisterCLRFieldSetter(field, set_boxname_1);
            field = type.GetField("qualitylevel", flag);
            app.RegisterCLRFieldGetter(field, get_qualitylevel_2);
            app.RegisterCLRFieldSetter(field, set_qualitylevel_2);


        }



        static object get_miniicon_0(ref object o)
        {
            return ((Excel.MistBox)o).miniicon;
        }
        static void set_miniicon_0(ref object o, object v)
        {
            ((Excel.MistBox)o).miniicon = (System.String)v;
        }
        static object get_boxname_1(ref object o)
        {
            return ((Excel.MistBox)o).boxname;
        }
        static void set_boxname_1(ref object o, object v)
        {
            ((Excel.MistBox)o).boxname = (System.Int32)v;
        }
        static object get_qualitylevel_2(ref object o)
        {
            return ((Excel.MistBox)o).qualitylevel;
        }
        static void set_qualitylevel_2(ref object o, object v)
        {
            ((Excel.MistBox)o).qualitylevel = (System.Int32)v;
        }


    }
}
