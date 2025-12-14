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
    unsafe class Excel_PetMissionLevel_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetMissionLevel);

            field = type.GetField("uptarget", flag);
            app.RegisterCLRFieldGetter(field, get_uptarget_0);
            app.RegisterCLRFieldSetter(field, set_uptarget_0);
            field = type.GetField("missinratio", flag);
            app.RegisterCLRFieldGetter(field, get_missinratio_1);
            app.RegisterCLRFieldSetter(field, set_missinratio_1);
            field = type.GetField("missionlv", flag);
            app.RegisterCLRFieldGetter(field, get_missionlv_2);
            app.RegisterCLRFieldSetter(field, set_missionlv_2);


        }



        static object get_uptarget_0(ref object o)
        {
            return ((Excel.PetMissionLevel)o).uptarget;
        }
        static void set_uptarget_0(ref object o, object v)
        {
            ((Excel.PetMissionLevel)o).uptarget = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_missinratio_1(ref object o)
        {
            return ((Excel.PetMissionLevel)o).missinratio;
        }
        static void set_missinratio_1(ref object o, object v)
        {
            ((Excel.PetMissionLevel)o).missinratio = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_missionlv_2(ref object o)
        {
            return ((Excel.PetMissionLevel)o).missionlv;
        }
        static void set_missionlv_2(ref object o, object v)
        {
            ((Excel.PetMissionLevel)o).missionlv = (System.Int32)v;
        }


    }
}
