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
    unsafe class Excel_StoneRiftAchievement_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.StoneRiftAchievement);

            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_0);
            app.RegisterCLRFieldSetter(field, set_reward_0);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_1);
            app.RegisterCLRFieldSetter(field, set_id_1);
            field = type.GetField("missionid", flag);
            app.RegisterCLRFieldGetter(field, get_missionid_2);
            app.RegisterCLRFieldSetter(field, set_missionid_2);


        }



        static object get_reward_0(ref object o)
        {
            return ((Excel.StoneRiftAchievement)o).reward;
        }
        static void set_reward_0(ref object o, object v)
        {
            ((Excel.StoneRiftAchievement)o).reward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_id_1(ref object o)
        {
            return ((Excel.StoneRiftAchievement)o).id;
        }
        static void set_id_1(ref object o, object v)
        {
            ((Excel.StoneRiftAchievement)o).id = (System.Int32)v;
        }
        static object get_missionid_2(ref object o)
        {
            return ((Excel.StoneRiftAchievement)o).missionid;
        }
        static void set_missionid_2(ref object o, object v)
        {
            ((Excel.StoneRiftAchievement)o).missionid = (System.Int32)v;
        }


    }
}
