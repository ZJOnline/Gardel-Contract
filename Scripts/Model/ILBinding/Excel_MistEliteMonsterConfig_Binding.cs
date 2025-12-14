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
    unsafe class Excel_MistEliteMonsterConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistEliteMonsterConfig);

            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_0);
            app.RegisterCLRFieldSetter(field, set_desc_0);
            field = type.GetField("radnombattlereward", flag);
            app.RegisterCLRFieldGetter(field, get_radnombattlereward_1);
            app.RegisterCLRFieldSetter(field, set_radnombattlereward_1);
            field = type.GetField("miniicon", flag);
            app.RegisterCLRFieldGetter(field, get_miniicon_2);
            app.RegisterCLRFieldSetter(field, set_miniicon_2);


        }



        static object get_desc_0(ref object o)
        {
            return ((Excel.MistEliteMonsterConfig)o).desc;
        }
        static void set_desc_0(ref object o, object v)
        {
            ((Excel.MistEliteMonsterConfig)o).desc = (System.Int32)v;
        }
        static object get_radnombattlereward_1(ref object o)
        {
            return ((Excel.MistEliteMonsterConfig)o).radnombattlereward;
        }
        static void set_radnombattlereward_1(ref object o, object v)
        {
            ((Excel.MistEliteMonsterConfig)o).radnombattlereward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_miniicon_2(ref object o)
        {
            return ((Excel.MistEliteMonsterConfig)o).miniicon;
        }
        static void set_miniicon_2(ref object o, object v)
        {
            ((Excel.MistEliteMonsterConfig)o).miniicon = (System.String)v;
        }


    }
}
