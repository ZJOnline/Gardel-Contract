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
    unsafe class Excel_GloryRoadConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.GloryRoadConfig);

            field = type.GetField("redbagdropduration", flag);
            app.RegisterCLRFieldGetter(field, get_redbagdropduration_0);
            app.RegisterCLRFieldSetter(field, set_redbagdropduration_0);
            field = type.GetField("redbagmaxcount", flag);
            app.RegisterCLRFieldGetter(field, get_redbagmaxcount_1);
            app.RegisterCLRFieldSetter(field, set_redbagmaxcount_1);
            field = type.GetField("betflymsgmaxweight", flag);
            app.RegisterCLRFieldGetter(field, get_betflymsgmaxweight_2);
            app.RegisterCLRFieldSetter(field, set_betflymsgmaxweight_2);
            field = type.GetField("commentsendinterval", flag);
            app.RegisterCLRFieldGetter(field, get_commentsendinterval_3);
            app.RegisterCLRFieldSetter(field, set_commentsendinterval_3);


        }



        static object get_redbagdropduration_0(ref object o)
        {
            return ((Excel.GloryRoadConfig)o).redbagdropduration;
        }
        static void set_redbagdropduration_0(ref object o, object v)
        {
            ((Excel.GloryRoadConfig)o).redbagdropduration = (System.Int32)v;
        }
        static object get_redbagmaxcount_1(ref object o)
        {
            return ((Excel.GloryRoadConfig)o).redbagmaxcount;
        }
        static void set_redbagmaxcount_1(ref object o, object v)
        {
            ((Excel.GloryRoadConfig)o).redbagmaxcount = (System.Int32)v;
        }
        static object get_betflymsgmaxweight_2(ref object o)
        {
            return ((Excel.GloryRoadConfig)o).betflymsgmaxweight;
        }
        static void set_betflymsgmaxweight_2(ref object o, object v)
        {
            ((Excel.GloryRoadConfig)o).betflymsgmaxweight = (System.Int32)v;
        }
        static object get_commentsendinterval_3(ref object o)
        {
            return ((Excel.GloryRoadConfig)o).commentsendinterval;
        }
        static void set_commentsendinterval_3(ref object o, object v)
        {
            ((Excel.GloryRoadConfig)o).commentsendinterval = (System.Int32)v;
        }


    }
}
