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
    unsafe class Excel_MonsterDifficulty_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MonsterDifficulty);

            field = type.GetField("patrolfixedbossreward", flag);
            app.RegisterCLRFieldGetter(field, get_patrolfixedbossreward_0);
            app.RegisterCLRFieldSetter(field, set_patrolfixedbossreward_0);
            field = type.GetField("patrolfixedbastardreward", flag);
            app.RegisterCLRFieldGetter(field, get_patrolfixedbastardreward_1);
            app.RegisterCLRFieldSetter(field, set_patrolfixedbastardreward_1);
            field = type.GetField("patrolsweepreward", flag);
            app.RegisterCLRFieldGetter(field, get_patrolsweepreward_2);
            app.RegisterCLRFieldSetter(field, set_patrolsweepreward_2);


        }



        static object get_patrolfixedbossreward_0(ref object o)
        {
            return ((Excel.MonsterDifficulty)o).patrolfixedbossreward;
        }
        static void set_patrolfixedbossreward_0(ref object o, object v)
        {
            ((Excel.MonsterDifficulty)o).patrolfixedbossreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_patrolfixedbastardreward_1(ref object o)
        {
            return ((Excel.MonsterDifficulty)o).patrolfixedbastardreward;
        }
        static void set_patrolfixedbastardreward_1(ref object o, object v)
        {
            ((Excel.MonsterDifficulty)o).patrolfixedbastardreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_patrolsweepreward_2(ref object o)
        {
            return ((Excel.MonsterDifficulty)o).patrolsweepreward;
        }
        static void set_patrolsweepreward_2(ref object o, object v)
        {
            ((Excel.MonsterDifficulty)o).patrolsweepreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
