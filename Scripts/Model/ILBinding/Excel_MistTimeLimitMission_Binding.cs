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
    unsafe class Excel_MistTimeLimitMission_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistTimeLimitMission);

            field = type.GetField("openlevel", flag);
            app.RegisterCLRFieldGetter(field, get_openlevel_0);
            app.RegisterCLRFieldSetter(field, set_openlevel_0);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_1);
            app.RegisterCLRFieldSetter(field, set_id_1);
            field = type.GetField("activityname", flag);
            app.RegisterCLRFieldGetter(field, get_activityname_2);
            app.RegisterCLRFieldSetter(field, set_activityname_2);
            field = type.GetField("activitydes", flag);
            app.RegisterCLRFieldGetter(field, get_activitydes_3);
            app.RegisterCLRFieldSetter(field, set_activitydes_3);
            field = type.GetField("endmin", flag);
            app.RegisterCLRFieldGetter(field, get_endmin_4);
            app.RegisterCLRFieldSetter(field, set_endmin_4);
            field = type.GetField("startmin", flag);
            app.RegisterCLRFieldGetter(field, get_startmin_5);
            app.RegisterCLRFieldSetter(field, set_startmin_5);
            field = type.GetField("missionlist", flag);
            app.RegisterCLRFieldGetter(field, get_missionlist_6);
            app.RegisterCLRFieldSetter(field, set_missionlist_6);
            field = type.GetField("displayrewards", flag);
            app.RegisterCLRFieldGetter(field, get_displayrewards_7);
            app.RegisterCLRFieldSetter(field, set_displayrewards_7);


        }



        static object get_openlevel_0(ref object o)
        {
            return ((Excel.MistTimeLimitMission)o).openlevel;
        }
        static void set_openlevel_0(ref object o, object v)
        {
            ((Excel.MistTimeLimitMission)o).openlevel = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_id_1(ref object o)
        {
            return ((Excel.MistTimeLimitMission)o).id;
        }
        static void set_id_1(ref object o, object v)
        {
            ((Excel.MistTimeLimitMission)o).id = (System.Int32)v;
        }
        static object get_activityname_2(ref object o)
        {
            return ((Excel.MistTimeLimitMission)o).activityname;
        }
        static void set_activityname_2(ref object o, object v)
        {
            ((Excel.MistTimeLimitMission)o).activityname = (System.Int32)v;
        }
        static object get_activitydes_3(ref object o)
        {
            return ((Excel.MistTimeLimitMission)o).activitydes;
        }
        static void set_activitydes_3(ref object o, object v)
        {
            ((Excel.MistTimeLimitMission)o).activitydes = (System.Int32)v;
        }
        static object get_endmin_4(ref object o)
        {
            return ((Excel.MistTimeLimitMission)o).endmin;
        }
        static void set_endmin_4(ref object o, object v)
        {
            ((Excel.MistTimeLimitMission)o).endmin = (System.Int32)v;
        }
        static object get_startmin_5(ref object o)
        {
            return ((Excel.MistTimeLimitMission)o).startmin;
        }
        static void set_startmin_5(ref object o, object v)
        {
            ((Excel.MistTimeLimitMission)o).startmin = (System.Int32)v;
        }
        static object get_missionlist_6(ref object o)
        {
            return ((Excel.MistTimeLimitMission)o).missionlist;
        }
        static void set_missionlist_6(ref object o, object v)
        {
            ((Excel.MistTimeLimitMission)o).missionlist = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_displayrewards_7(ref object o)
        {
            return ((Excel.MistTimeLimitMission)o).displayrewards;
        }
        static void set_displayrewards_7(ref object o, object v)
        {
            ((Excel.MistTimeLimitMission)o).displayrewards = (System.Int32)v;
        }


    }
}
