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
    unsafe class Excel_MainLineNode_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MainLineNode);

            field = type.GetField("showname", flag);
            app.RegisterCLRFieldGetter(field, get_showname_0);
            app.RegisterCLRFieldSetter(field, set_showname_0);
            field = type.GetField("onhookrandompool", flag);
            app.RegisterCLRFieldGetter(field, get_onhookrandompool_1);
            app.RegisterCLRFieldSetter(field, set_onhookrandompool_1);
            field = type.GetField("onhookresourceoutput", flag);
            app.RegisterCLRFieldGetter(field, get_onhookresourceoutput_2);
            app.RegisterCLRFieldSetter(field, set_onhookresourceoutput_2);
            field = type.GetField("nodeoperatres", flag);
            app.RegisterCLRFieldGetter(field, get_nodeoperatres_3);
            app.RegisterCLRFieldSetter(field, set_nodeoperatres_3);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_4);
            app.RegisterCLRFieldSetter(field, set_id_4);
            field = type.GetField("nodetype", flag);
            app.RegisterCLRFieldGetter(field, get_nodetype_5);
            app.RegisterCLRFieldSetter(field, set_nodetype_5);
            field = type.GetField("noderes", flag);
            app.RegisterCLRFieldGetter(field, get_noderes_6);
            app.RegisterCLRFieldSetter(field, set_noderes_6);
            field = type.GetField("afternodeid", flag);
            app.RegisterCLRFieldGetter(field, get_afternodeid_7);
            app.RegisterCLRFieldSetter(field, set_afternodeid_7);
            field = type.GetField("prevnodeid", flag);
            app.RegisterCLRFieldGetter(field, get_prevnodeid_8);
            app.RegisterCLRFieldSetter(field, set_prevnodeid_8);
            field = type.GetField("fightmakeid", flag);
            app.RegisterCLRFieldGetter(field, get_fightmakeid_9);
            app.RegisterCLRFieldSetter(field, set_fightmakeid_9);
            field = type.GetField("beforeplot", flag);
            app.RegisterCLRFieldGetter(field, get_beforeplot_10);
            app.RegisterCLRFieldSetter(field, set_beforeplot_10);
            field = type.GetField("laterplot", flag);
            app.RegisterCLRFieldGetter(field, get_laterplot_11);
            app.RegisterCLRFieldSetter(field, set_laterplot_11);
            field = type.GetField("nodedesc", flag);
            app.RegisterCLRFieldGetter(field, get_nodedesc_12);
            app.RegisterCLRFieldSetter(field, set_nodedesc_12);
            field = type.GetField("nameargs", flag);
            app.RegisterCLRFieldGetter(field, get_nameargs_13);
            app.RegisterCLRFieldSetter(field, set_nameargs_13);


        }



        static object get_showname_0(ref object o)
        {
            return ((Excel.MainLineNode)o).showname;
        }
        static void set_showname_0(ref object o, object v)
        {
            ((Excel.MainLineNode)o).showname = (System.Int32)v;
        }
        static object get_onhookrandompool_1(ref object o)
        {
            return ((Excel.MainLineNode)o).onhookrandompool;
        }
        static void set_onhookrandompool_1(ref object o, object v)
        {
            ((Excel.MainLineNode)o).onhookrandompool = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_onhookresourceoutput_2(ref object o)
        {
            return ((Excel.MainLineNode)o).onhookresourceoutput;
        }
        static void set_onhookresourceoutput_2(ref object o, object v)
        {
            ((Excel.MainLineNode)o).onhookresourceoutput = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_nodeoperatres_3(ref object o)
        {
            return ((Excel.MainLineNode)o).nodeoperatres;
        }
        static void set_nodeoperatres_3(ref object o, object v)
        {
            ((Excel.MainLineNode)o).nodeoperatres = (System.Int32)v;
        }
        static object get_id_4(ref object o)
        {
            return ((Excel.MainLineNode)o).id;
        }
        static void set_id_4(ref object o, object v)
        {
            ((Excel.MainLineNode)o).id = (System.Int32)v;
        }
        static object get_nodetype_5(ref object o)
        {
            return ((Excel.MainLineNode)o).nodetype;
        }
        static void set_nodetype_5(ref object o, object v)
        {
            ((Excel.MainLineNode)o).nodetype = (System.Int32)v;
        }
        static object get_noderes_6(ref object o)
        {
            return ((Excel.MainLineNode)o).noderes;
        }
        static void set_noderes_6(ref object o, object v)
        {
            ((Excel.MainLineNode)o).noderes = (System.Int32)v;
        }
        static object get_afternodeid_7(ref object o)
        {
            return ((Excel.MainLineNode)o).afternodeid;
        }
        static void set_afternodeid_7(ref object o, object v)
        {
            ((Excel.MainLineNode)o).afternodeid = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_prevnodeid_8(ref object o)
        {
            return ((Excel.MainLineNode)o).prevnodeid;
        }
        static void set_prevnodeid_8(ref object o, object v)
        {
            ((Excel.MainLineNode)o).prevnodeid = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_fightmakeid_9(ref object o)
        {
            return ((Excel.MainLineNode)o).fightmakeid;
        }
        static void set_fightmakeid_9(ref object o, object v)
        {
            ((Excel.MainLineNode)o).fightmakeid = (System.Int32)v;
        }
        static object get_beforeplot_10(ref object o)
        {
            return ((Excel.MainLineNode)o).beforeplot;
        }
        static void set_beforeplot_10(ref object o, object v)
        {
            ((Excel.MainLineNode)o).beforeplot = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_laterplot_11(ref object o)
        {
            return ((Excel.MainLineNode)o).laterplot;
        }
        static void set_laterplot_11(ref object o, object v)
        {
            ((Excel.MainLineNode)o).laterplot = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_nodedesc_12(ref object o)
        {
            return ((Excel.MainLineNode)o).nodedesc;
        }
        static void set_nodedesc_12(ref object o, object v)
        {
            ((Excel.MainLineNode)o).nodedesc = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_nameargs_13(ref object o)
        {
            return ((Excel.MainLineNode)o).nameargs;
        }
        static void set_nameargs_13(ref object o, object v)
        {
            ((Excel.MainLineNode)o).nameargs = (System.Collections.Generic.List<System.String>)v;
        }


    }
}
