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
    unsafe class Excel_CpTeamRewardCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CpTeamRewardCfg);

            field = type.GetField("rewards", flag);
            app.RegisterCLRFieldGetter(field, get_rewards_0);
            app.RegisterCLRFieldSetter(field, set_rewards_0);
            field = type.GetField("needscore", flag);
            app.RegisterCLRFieldGetter(field, get_needscore_1);
            app.RegisterCLRFieldSetter(field, set_needscore_1);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_2);
            app.RegisterCLRFieldSetter(field, set_id_2);
            field = type.GetField("scenceid", flag);
            app.RegisterCLRFieldGetter(field, get_scenceid_3);
            app.RegisterCLRFieldSetter(field, set_scenceid_3);


        }



        static object get_rewards_0(ref object o)
        {
            return ((Excel.CpTeamRewardCfg)o).rewards;
        }
        static void set_rewards_0(ref object o, object v)
        {
            ((Excel.CpTeamRewardCfg)o).rewards = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_needscore_1(ref object o)
        {
            return ((Excel.CpTeamRewardCfg)o).needscore;
        }
        static void set_needscore_1(ref object o, object v)
        {
            ((Excel.CpTeamRewardCfg)o).needscore = (System.Int32)v;
        }
        static object get_id_2(ref object o)
        {
            return ((Excel.CpTeamRewardCfg)o).id;
        }
        static void set_id_2(ref object o, object v)
        {
            ((Excel.CpTeamRewardCfg)o).id = (System.Int32)v;
        }
        static object get_scenceid_3(ref object o)
        {
            return ((Excel.CpTeamRewardCfg)o).scenceid;
        }
        static void set_scenceid_3(ref object o, object v)
        {
            ((Excel.CpTeamRewardCfg)o).scenceid = (System.Int32)v;
        }


    }
}
