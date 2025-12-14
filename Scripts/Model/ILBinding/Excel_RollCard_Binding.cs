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
    unsafe class Excel_RollCard_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.RollCard);

            field = type.GetField("othercost1", flag);
            app.RegisterCLRFieldGetter(field, get_othercost1_0);
            app.RegisterCLRFieldSetter(field, set_othercost1_0);
            field = type.GetField("othercost10", flag);
            app.RegisterCLRFieldGetter(field, get_othercost10_1);
            app.RegisterCLRFieldSetter(field, set_othercost10_1);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_2);
            app.RegisterCLRFieldSetter(field, set_id_2);
            field = type.GetField("enumcardpool", flag);
            app.RegisterCLRFieldGetter(field, get_enumcardpool_3);
            app.RegisterCLRFieldSetter(field, set_enumcardpool_3);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_4);
            app.RegisterCLRFieldSetter(field, set_name_4);
            field = type.GetField("showmodel", flag);
            app.RegisterCLRFieldGetter(field, get_showmodel_5);
            app.RegisterCLRFieldSetter(field, set_showmodel_5);
            field = type.GetField("modelposition", flag);
            app.RegisterCLRFieldGetter(field, get_modelposition_6);
            app.RegisterCLRFieldSetter(field, set_modelposition_6);
            field = type.GetField("probabilitydesc", flag);
            app.RegisterCLRFieldGetter(field, get_probabilitydesc_7);
            app.RegisterCLRFieldSetter(field, set_probabilitydesc_7);
            field = type.GetField("cost1", flag);
            app.RegisterCLRFieldGetter(field, get_cost1_8);
            app.RegisterCLRFieldSetter(field, set_cost1_8);
            field = type.GetField("cost10", flag);
            app.RegisterCLRFieldGetter(field, get_cost10_9);
            app.RegisterCLRFieldSetter(field, set_cost10_9);
            field = type.GetField("luckpool", flag);
            app.RegisterCLRFieldGetter(field, get_luckpool_10);
            app.RegisterCLRFieldSetter(field, set_luckpool_10);
            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_11);
            app.RegisterCLRFieldSetter(field, set_type_11);


        }



        static object get_othercost1_0(ref object o)
        {
            return ((Excel.RollCard)o).othercost1;
        }
        static void set_othercost1_0(ref object o, object v)
        {
            ((Excel.RollCard)o).othercost1 = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_othercost10_1(ref object o)
        {
            return ((Excel.RollCard)o).othercost10;
        }
        static void set_othercost10_1(ref object o, object v)
        {
            ((Excel.RollCard)o).othercost10 = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_id_2(ref object o)
        {
            return ((Excel.RollCard)o).id;
        }
        static void set_id_2(ref object o, object v)
        {
            ((Excel.RollCard)o).id = (System.Int32)v;
        }
        static object get_enumcardpool_3(ref object o)
        {
            return ((Excel.RollCard)o).enumcardpool;
        }
        static void set_enumcardpool_3(ref object o, object v)
        {
            ((Excel.RollCard)o).enumcardpool = (System.Int32)v;
        }
        static object get_name_4(ref object o)
        {
            return ((Excel.RollCard)o).name;
        }
        static void set_name_4(ref object o, object v)
        {
            ((Excel.RollCard)o).name = (System.Int32)v;
        }
        static object get_showmodel_5(ref object o)
        {
            return ((Excel.RollCard)o).showmodel;
        }
        static void set_showmodel_5(ref object o, object v)
        {
            ((Excel.RollCard)o).showmodel = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_modelposition_6(ref object o)
        {
            return ((Excel.RollCard)o).modelposition;
        }
        static void set_modelposition_6(ref object o, object v)
        {
            ((Excel.RollCard)o).modelposition = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_probabilitydesc_7(ref object o)
        {
            return ((Excel.RollCard)o).probabilitydesc;
        }
        static void set_probabilitydesc_7(ref object o, object v)
        {
            ((Excel.RollCard)o).probabilitydesc = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_cost1_8(ref object o)
        {
            return ((Excel.RollCard)o).cost1;
        }
        static void set_cost1_8(ref object o, object v)
        {
            ((Excel.RollCard)o).cost1 = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_cost10_9(ref object o)
        {
            return ((Excel.RollCard)o).cost10;
        }
        static void set_cost10_9(ref object o, object v)
        {
            ((Excel.RollCard)o).cost10 = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_luckpool_10(ref object o)
        {
            return ((Excel.RollCard)o).luckpool;
        }
        static void set_luckpool_10(ref object o, object v)
        {
            ((Excel.RollCard)o).luckpool = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_type_11(ref object o)
        {
            return ((Excel.RollCard)o).type;
        }
        static void set_type_11(ref object o, object v)
        {
            ((Excel.RollCard)o).type = (System.Int32)v;
        }


    }
}
