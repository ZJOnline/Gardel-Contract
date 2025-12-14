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
    unsafe class Excel_TrainingPoint_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TrainingPoint);

            field = type.GetField("pointlevel", flag);
            app.RegisterCLRFieldGetter(field, get_pointlevel_0);
            app.RegisterCLRFieldSetter(field, set_pointlevel_0);
            field = type.GetField("childnode", flag);
            app.RegisterCLRFieldGetter(field, get_childnode_1);
            app.RegisterCLRFieldSetter(field, set_childnode_1);
            field = type.GetField("pointid", flag);
            app.RegisterCLRFieldGetter(field, get_pointid_2);
            app.RegisterCLRFieldSetter(field, set_pointid_2);
            field = type.GetField("position", flag);
            app.RegisterCLRFieldGetter(field, get_position_3);
            app.RegisterCLRFieldSetter(field, set_position_3);
            field = type.GetField("pointgroup", flag);
            app.RegisterCLRFieldGetter(field, get_pointgroup_4);
            app.RegisterCLRFieldSetter(field, set_pointgroup_4);
            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_5);
            app.RegisterCLRFieldSetter(field, set_type_5);
            field = type.GetField("mapid", flag);
            app.RegisterCLRFieldGetter(field, get_mapid_6);
            app.RegisterCLRFieldSetter(field, set_mapid_6);
            field = type.GetField("awards", flag);
            app.RegisterCLRFieldGetter(field, get_awards_7);
            app.RegisterCLRFieldSetter(field, set_awards_7);
            field = type.GetField("fightmakeid", flag);
            app.RegisterCLRFieldGetter(field, get_fightmakeid_8);
            app.RegisterCLRFieldSetter(field, set_fightmakeid_8);
            field = type.GetField("bloodmonster", flag);
            app.RegisterCLRFieldGetter(field, get_bloodmonster_9);
            app.RegisterCLRFieldSetter(field, set_bloodmonster_9);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_10);
            app.RegisterCLRFieldSetter(field, set_name_10);
            field = type.GetField("changepoint", flag);
            app.RegisterCLRFieldGetter(field, get_changepoint_11);
            app.RegisterCLRFieldSetter(field, set_changepoint_11);
            field = type.GetField("saycondition", flag);
            app.RegisterCLRFieldGetter(field, get_saycondition_12);
            app.RegisterCLRFieldSetter(field, set_saycondition_12);
            field = type.GetField("prepoint", flag);
            app.RegisterCLRFieldGetter(field, get_prepoint_13);
            app.RegisterCLRFieldSetter(field, set_prepoint_13);
            field = type.GetField("jifen", flag);
            app.RegisterCLRFieldGetter(field, get_jifen_14);
            app.RegisterCLRFieldSetter(field, set_jifen_14);


        }



        static object get_pointlevel_0(ref object o)
        {
            return ((Excel.TrainingPoint)o).pointlevel;
        }
        static void set_pointlevel_0(ref object o, object v)
        {
            ((Excel.TrainingPoint)o).pointlevel = (System.Int32)v;
        }
        static object get_childnode_1(ref object o)
        {
            return ((Excel.TrainingPoint)o).childnode;
        }
        static void set_childnode_1(ref object o, object v)
        {
            ((Excel.TrainingPoint)o).childnode = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_pointid_2(ref object o)
        {
            return ((Excel.TrainingPoint)o).pointid;
        }
        static void set_pointid_2(ref object o, object v)
        {
            ((Excel.TrainingPoint)o).pointid = (System.Int32)v;
        }
        static object get_position_3(ref object o)
        {
            return ((Excel.TrainingPoint)o).position;
        }
        static void set_position_3(ref object o, object v)
        {
            ((Excel.TrainingPoint)o).position = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_pointgroup_4(ref object o)
        {
            return ((Excel.TrainingPoint)o).pointgroup;
        }
        static void set_pointgroup_4(ref object o, object v)
        {
            ((Excel.TrainingPoint)o).pointgroup = (System.Int32)v;
        }
        static object get_type_5(ref object o)
        {
            return ((Excel.TrainingPoint)o).type;
        }
        static void set_type_5(ref object o, object v)
        {
            ((Excel.TrainingPoint)o).type = (System.Int32)v;
        }
        static object get_mapid_6(ref object o)
        {
            return ((Excel.TrainingPoint)o).mapid;
        }
        static void set_mapid_6(ref object o, object v)
        {
            ((Excel.TrainingPoint)o).mapid = (System.Int32)v;
        }
        static object get_awards_7(ref object o)
        {
            return ((Excel.TrainingPoint)o).awards;
        }
        static void set_awards_7(ref object o, object v)
        {
            ((Excel.TrainingPoint)o).awards = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_fightmakeid_8(ref object o)
        {
            return ((Excel.TrainingPoint)o).fightmakeid;
        }
        static void set_fightmakeid_8(ref object o, object v)
        {
            ((Excel.TrainingPoint)o).fightmakeid = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_bloodmonster_9(ref object o)
        {
            return ((Excel.TrainingPoint)o).bloodmonster;
        }
        static void set_bloodmonster_9(ref object o, object v)
        {
            ((Excel.TrainingPoint)o).bloodmonster = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_name_10(ref object o)
        {
            return ((Excel.TrainingPoint)o).name;
        }
        static void set_name_10(ref object o, object v)
        {
            ((Excel.TrainingPoint)o).name = (System.Int32)v;
        }
        static object get_changepoint_11(ref object o)
        {
            return ((Excel.TrainingPoint)o).changepoint;
        }
        static void set_changepoint_11(ref object o, object v)
        {
            ((Excel.TrainingPoint)o).changepoint = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_saycondition_12(ref object o)
        {
            return ((Excel.TrainingPoint)o).saycondition;
        }
        static void set_saycondition_12(ref object o, object v)
        {
            ((Excel.TrainingPoint)o).saycondition = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_prepoint_13(ref object o)
        {
            return ((Excel.TrainingPoint)o).prepoint;
        }
        static void set_prepoint_13(ref object o, object v)
        {
            ((Excel.TrainingPoint)o).prepoint = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_jifen_14(ref object o)
        {
            return ((Excel.TrainingPoint)o).jifen;
        }
        static void set_jifen_14(ref object o, object v)
        {
            ((Excel.TrainingPoint)o).jifen = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
