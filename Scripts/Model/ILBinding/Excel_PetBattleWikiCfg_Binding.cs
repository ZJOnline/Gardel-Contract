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
    unsafe class Excel_PetBattleWikiCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetBattleWikiCfg);

            field = type.GetField("showlevelname", flag);
            app.RegisterCLRFieldGetter(field, get_showlevelname_0);
            app.RegisterCLRFieldSetter(field, set_showlevelname_0);
            field = type.GetField("tip", flag);
            app.RegisterCLRFieldGetter(field, get_tip_1);
            app.RegisterCLRFieldSetter(field, set_tip_1);
            field = type.GetField("needpet", flag);
            app.RegisterCLRFieldGetter(field, get_needpet_2);
            app.RegisterCLRFieldSetter(field, set_needpet_2);


        }



        static object get_showlevelname_0(ref object o)
        {
            return ((Excel.PetBattleWikiCfg)o).showlevelname;
        }
        static void set_showlevelname_0(ref object o, object v)
        {
            ((Excel.PetBattleWikiCfg)o).showlevelname = (System.Int32)v;
        }
        static object get_tip_1(ref object o)
        {
            return ((Excel.PetBattleWikiCfg)o).tip;
        }
        static void set_tip_1(ref object o, object v)
        {
            ((Excel.PetBattleWikiCfg)o).tip = (System.Int32)v;
        }
        static object get_needpet_2(ref object o)
        {
            return ((Excel.PetBattleWikiCfg)o).needpet;
        }
        static void set_needpet_2(ref object o, object v)
        {
            ((Excel.PetBattleWikiCfg)o).needpet = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
