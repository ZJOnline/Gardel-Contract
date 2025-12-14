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
    unsafe class Excel_GrowthTrack_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.GrowthTrack);

            field = type.GetField("bigrewardicon", flag);
            app.RegisterCLRFieldGetter(field, get_bigrewardicon_0);
            app.RegisterCLRFieldSetter(field, set_bigrewardicon_0);
            field = type.GetField("groupnum", flag);
            app.RegisterCLRFieldGetter(field, get_groupnum_1);
            app.RegisterCLRFieldSetter(field, set_groupnum_1);
            field = type.GetField("missionlist", flag);
            app.RegisterCLRFieldGetter(field, get_missionlist_2);
            app.RegisterCLRFieldSetter(field, set_missionlist_2);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_3);
            app.RegisterCLRFieldSetter(field, set_id_3);
            field = type.GetField("growthtracktype", flag);
            app.RegisterCLRFieldGetter(field, get_growthtracktype_4);
            app.RegisterCLRFieldSetter(field, set_growthtracktype_4);


        }



        static object get_bigrewardicon_0(ref object o)
        {
            return ((Excel.GrowthTrack)o).bigrewardicon;
        }
        static void set_bigrewardicon_0(ref object o, object v)
        {
            ((Excel.GrowthTrack)o).bigrewardicon = (System.String)v;
        }
        static object get_groupnum_1(ref object o)
        {
            return ((Excel.GrowthTrack)o).groupnum;
        }
        static void set_groupnum_1(ref object o, object v)
        {
            ((Excel.GrowthTrack)o).groupnum = (System.Int32)v;
        }
        static object get_missionlist_2(ref object o)
        {
            return ((Excel.GrowthTrack)o).missionlist;
        }
        static void set_missionlist_2(ref object o, object v)
        {
            ((Excel.GrowthTrack)o).missionlist = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_id_3(ref object o)
        {
            return ((Excel.GrowthTrack)o).id;
        }
        static void set_id_3(ref object o, object v)
        {
            ((Excel.GrowthTrack)o).id = (System.Int32)v;
        }
        static object get_growthtracktype_4(ref object o)
        {
            return ((Excel.GrowthTrack)o).growthtracktype;
        }
        static void set_growthtracktype_4(ref object o, object v)
        {
            ((Excel.GrowthTrack)o).growthtracktype = (System.Int32)v;
        }


    }
}
