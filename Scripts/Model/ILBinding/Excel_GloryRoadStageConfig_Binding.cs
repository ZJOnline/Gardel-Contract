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
    unsafe class Excel_GloryRoadStageConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.GloryRoadStageConfig);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("range", flag);
            app.RegisterCLRFieldGetter(field, get_range_1);
            app.RegisterCLRFieldSetter(field, set_range_1);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_2);
            app.RegisterCLRFieldSetter(field, set_id_2);
            field = type.GetField("failtipsid", flag);
            app.RegisterCLRFieldGetter(field, get_failtipsid_3);
            app.RegisterCLRFieldSetter(field, set_failtipsid_3);
            field = type.GetField("tipsid", flag);
            app.RegisterCLRFieldGetter(field, get_tipsid_4);
            app.RegisterCLRFieldSetter(field, set_tipsid_4);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.GloryRoadStageConfig)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.GloryRoadStageConfig)o).name = (System.Int32)v;
        }
        static object get_range_1(ref object o)
        {
            return ((Excel.GloryRoadStageConfig)o).range;
        }
        static void set_range_1(ref object o, object v)
        {
            ((Excel.GloryRoadStageConfig)o).range = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_id_2(ref object o)
        {
            return ((Excel.GloryRoadStageConfig)o).id;
        }
        static void set_id_2(ref object o, object v)
        {
            ((Excel.GloryRoadStageConfig)o).id = (System.Int32)v;
        }
        static object get_failtipsid_3(ref object o)
        {
            return ((Excel.GloryRoadStageConfig)o).failtipsid;
        }
        static void set_failtipsid_3(ref object o, object v)
        {
            ((Excel.GloryRoadStageConfig)o).failtipsid = (System.Int32)v;
        }
        static object get_tipsid_4(ref object o)
        {
            return ((Excel.GloryRoadStageConfig)o).tipsid;
        }
        static void set_tipsid_4(ref object o, object v)
        {
            ((Excel.GloryRoadStageConfig)o).tipsid = (System.Int32)v;
        }


    }
}
