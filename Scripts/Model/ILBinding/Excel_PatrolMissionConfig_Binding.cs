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
    unsafe class Excel_PatrolMissionConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PatrolMissionConfig);

            field = type.GetField("missionid", flag);
            app.RegisterCLRFieldGetter(field, get_missionid_0);
            app.RegisterCLRFieldSetter(field, set_missionid_0);
            field = type.GetField("introduce", flag);
            app.RegisterCLRFieldGetter(field, get_introduce_1);
            app.RegisterCLRFieldSetter(field, set_introduce_1);
            field = type.GetField("rewarduprate", flag);
            app.RegisterCLRFieldGetter(field, get_rewarduprate_2);
            app.RegisterCLRFieldSetter(field, set_rewarduprate_2);


        }



        static object get_missionid_0(ref object o)
        {
            return ((Excel.PatrolMissionConfig)o).missionid;
        }
        static void set_missionid_0(ref object o, object v)
        {
            ((Excel.PatrolMissionConfig)o).missionid = (System.Int32)v;
        }
        static object get_introduce_1(ref object o)
        {
            return ((Excel.PatrolMissionConfig)o).introduce;
        }
        static void set_introduce_1(ref object o, object v)
        {
            ((Excel.PatrolMissionConfig)o).introduce = (System.Int32)v;
        }
        static object get_rewarduprate_2(ref object o)
        {
            return ((Excel.PatrolMissionConfig)o).rewarduprate;
        }
        static void set_rewarduprate_2(ref object o, object v)
        {
            ((Excel.PatrolMissionConfig)o).rewarduprate = (System.Int32)v;
        }


    }
}
