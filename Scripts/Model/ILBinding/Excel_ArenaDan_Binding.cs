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
    unsafe class Excel_ArenaDan_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ArenaDan);

            field = type.GetField("upgradedirectcount", flag);
            app.RegisterCLRFieldGetter(field, get_upgradedirectcount_0);
            app.RegisterCLRFieldSetter(field, set_upgradedirectcount_0);
            field = type.GetField("needsettledan", flag);
            app.RegisterCLRFieldGetter(field, get_needsettledan_1);
            app.RegisterCLRFieldSetter(field, set_needsettledan_1);
            field = type.GetField("danreachreward", flag);
            app.RegisterCLRFieldGetter(field, get_danreachreward_2);
            app.RegisterCLRFieldSetter(field, set_danreachreward_2);
            field = type.GetField("namebgimg", flag);
            app.RegisterCLRFieldGetter(field, get_namebgimg_3);
            app.RegisterCLRFieldSetter(field, set_namebgimg_3);
            field = type.GetField("nameimg", flag);
            app.RegisterCLRFieldGetter(field, get_nameimg_4);
            app.RegisterCLRFieldSetter(field, set_nameimg_4);
            field = type.GetField("upgradescore", flag);
            app.RegisterCLRFieldGetter(field, get_upgradescore_5);
            app.RegisterCLRFieldSetter(field, set_upgradescore_5);
            field = type.GetField("upgraderanking", flag);
            app.RegisterCLRFieldGetter(field, get_upgraderanking_6);
            app.RegisterCLRFieldSetter(field, set_upgraderanking_6);
            field = type.GetField("arenaname", flag);
            app.RegisterCLRFieldGetter(field, get_arenaname_7);
            app.RegisterCLRFieldSetter(field, set_arenaname_7);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_8);
            app.RegisterCLRFieldSetter(field, set_name_8);


        }



        static object get_upgradedirectcount_0(ref object o)
        {
            return ((Excel.ArenaDan)o).upgradedirectcount;
        }
        static void set_upgradedirectcount_0(ref object o, object v)
        {
            ((Excel.ArenaDan)o).upgradedirectcount = (System.Int32)v;
        }
        static object get_needsettledan_1(ref object o)
        {
            return ((Excel.ArenaDan)o).needsettledan;
        }
        static void set_needsettledan_1(ref object o, object v)
        {
            ((Excel.ArenaDan)o).needsettledan = (System.Boolean)v;
        }
        static object get_danreachreward_2(ref object o)
        {
            return ((Excel.ArenaDan)o).danreachreward;
        }
        static void set_danreachreward_2(ref object o, object v)
        {
            ((Excel.ArenaDan)o).danreachreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_namebgimg_3(ref object o)
        {
            return ((Excel.ArenaDan)o).namebgimg;
        }
        static void set_namebgimg_3(ref object o, object v)
        {
            ((Excel.ArenaDan)o).namebgimg = (System.String)v;
        }
        static object get_nameimg_4(ref object o)
        {
            return ((Excel.ArenaDan)o).nameimg;
        }
        static void set_nameimg_4(ref object o, object v)
        {
            ((Excel.ArenaDan)o).nameimg = (System.String)v;
        }
        static object get_upgradescore_5(ref object o)
        {
            return ((Excel.ArenaDan)o).upgradescore;
        }
        static void set_upgradescore_5(ref object o, object v)
        {
            ((Excel.ArenaDan)o).upgradescore = (System.Int32)v;
        }
        static object get_upgraderanking_6(ref object o)
        {
            return ((Excel.ArenaDan)o).upgraderanking;
        }
        static void set_upgraderanking_6(ref object o, object v)
        {
            ((Excel.ArenaDan)o).upgraderanking = (System.Int32)v;
        }
        static object get_arenaname_7(ref object o)
        {
            return ((Excel.ArenaDan)o).arenaname;
        }
        static void set_arenaname_7(ref object o, object v)
        {
            ((Excel.ArenaDan)o).arenaname = (System.Int32)v;
        }
        static object get_name_8(ref object o)
        {
            return ((Excel.ArenaDan)o).name;
        }
        static void set_name_8(ref object o, object v)
        {
            ((Excel.ArenaDan)o).name = (System.Int32)v;
        }


    }
}
