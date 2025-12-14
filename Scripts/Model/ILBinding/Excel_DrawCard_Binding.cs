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
    unsafe class Excel_DrawCard_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.DrawCard);

            field = type.GetField("frienddrawcardconsume", flag);
            app.RegisterCLRFieldGetter(field, get_frienddrawcardconsume_0);
            app.RegisterCLRFieldSetter(field, set_frienddrawcardconsume_0);
            field = type.GetField("commomdrawcardconsumeitem", flag);
            app.RegisterCLRFieldGetter(field, get_commomdrawcardconsumeitem_1);
            app.RegisterCLRFieldSetter(field, set_commomdrawcardconsumeitem_1);
            field = type.GetField("selectedeachpettypelimit", flag);
            app.RegisterCLRFieldGetter(field, get_selectedeachpettypelimit_2);
            app.RegisterCLRFieldSetter(field, set_selectedeachpettypelimit_2);
            field = type.GetField("showres", flag);
            app.RegisterCLRFieldGetter(field, get_showres_3);
            app.RegisterCLRFieldSetter(field, set_showres_3);
            field = type.GetField("superguideimgs", flag);
            app.RegisterCLRFieldGetter(field, get_superguideimgs_4);
            app.RegisterCLRFieldSetter(field, set_superguideimgs_4);
            field = type.GetField("commonmustdrawcount", flag);
            app.RegisterCLRFieldGetter(field, get_commonmustdrawcount_5);
            app.RegisterCLRFieldSetter(field, set_commonmustdrawcount_5);
            field = type.GetField("friendview", flag);
            app.RegisterCLRFieldGetter(field, get_friendview_6);
            app.RegisterCLRFieldSetter(field, set_friendview_6);
            field = type.GetField("commonview", flag);
            app.RegisterCLRFieldGetter(field, get_commonview_7);
            app.RegisterCLRFieldSetter(field, set_commonview_7);
            field = type.GetField("highview", flag);
            app.RegisterCLRFieldGetter(field, get_highview_8);
            app.RegisterCLRFieldSetter(field, set_highview_8);
            field = type.GetField("commondrawcarddiamond", flag);
            app.RegisterCLRFieldGetter(field, get_commondrawcarddiamond_9);
            app.RegisterCLRFieldSetter(field, set_commondrawcarddiamond_9);
            field = type.GetField("drawcommondiamonddiscount", flag);
            app.RegisterCLRFieldGetter(field, get_drawcommondiamonddiscount_10);
            app.RegisterCLRFieldSetter(field, set_drawcommondiamonddiscount_10);
            field = type.GetField("highbookcfgid", flag);
            app.RegisterCLRFieldGetter(field, get_highbookcfgid_11);
            app.RegisterCLRFieldSetter(field, set_highbookcfgid_11);
            field = type.GetField("drawhighcardconsume", flag);
            app.RegisterCLRFieldGetter(field, get_drawhighcardconsume_12);
            app.RegisterCLRFieldSetter(field, set_drawhighcardconsume_12);
            field = type.GetField("unfinishedresetfirst", flag);
            app.RegisterCLRFieldGetter(field, get_unfinishedresetfirst_13);
            app.RegisterCLRFieldSetter(field, set_unfinishedresetfirst_13);
            field = type.GetField("unfinishedresetseconed", flag);
            app.RegisterCLRFieldGetter(field, get_unfinishedresetseconed_14);
            app.RegisterCLRFieldSetter(field, set_unfinishedresetseconed_14);
            field = type.GetField("openhighcardneedexp", flag);
            app.RegisterCLRFieldGetter(field, get_openhighcardneedexp_15);
            app.RegisterCLRFieldSetter(field, set_openhighcardneedexp_15);


        }



        static object get_frienddrawcardconsume_0(ref object o)
        {
            return ((Excel.DrawCard)o).frienddrawcardconsume;
        }
        static void set_frienddrawcardconsume_0(ref object o, object v)
        {
            ((Excel.DrawCard)o).frienddrawcardconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_commomdrawcardconsumeitem_1(ref object o)
        {
            return ((Excel.DrawCard)o).commomdrawcardconsumeitem;
        }
        static void set_commomdrawcardconsumeitem_1(ref object o, object v)
        {
            ((Excel.DrawCard)o).commomdrawcardconsumeitem = (System.Int32)v;
        }
        static object get_selectedeachpettypelimit_2(ref object o)
        {
            return ((Excel.DrawCard)o).selectedeachpettypelimit;
        }
        static void set_selectedeachpettypelimit_2(ref object o, object v)
        {
            ((Excel.DrawCard)o).selectedeachpettypelimit = (System.Int32)v;
        }
        static object get_showres_3(ref object o)
        {
            return ((Excel.DrawCard)o).showres;
        }
        static void set_showres_3(ref object o, object v)
        {
            ((Excel.DrawCard)o).showres = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_superguideimgs_4(ref object o)
        {
            return ((Excel.DrawCard)o).superguideimgs;
        }
        static void set_superguideimgs_4(ref object o, object v)
        {
            ((Excel.DrawCard)o).superguideimgs = (System.Collections.Generic.List<System.String>)v;
        }
        static object get_commonmustdrawcount_5(ref object o)
        {
            return ((Excel.DrawCard)o).commonmustdrawcount;
        }
        static void set_commonmustdrawcount_5(ref object o, object v)
        {
            ((Excel.DrawCard)o).commonmustdrawcount = (System.Int32)v;
        }
        static object get_friendview_6(ref object o)
        {
            return ((Excel.DrawCard)o).friendview;
        }
        static void set_friendview_6(ref object o, object v)
        {
            ((Excel.DrawCard)o).friendview = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_commonview_7(ref object o)
        {
            return ((Excel.DrawCard)o).commonview;
        }
        static void set_commonview_7(ref object o, object v)
        {
            ((Excel.DrawCard)o).commonview = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_highview_8(ref object o)
        {
            return ((Excel.DrawCard)o).highview;
        }
        static void set_highview_8(ref object o, object v)
        {
            ((Excel.DrawCard)o).highview = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_commondrawcarddiamond_9(ref object o)
        {
            return ((Excel.DrawCard)o).commondrawcarddiamond;
        }
        static void set_commondrawcarddiamond_9(ref object o, object v)
        {
            ((Excel.DrawCard)o).commondrawcarddiamond = (System.Int32)v;
        }
        static object get_drawcommondiamonddiscount_10(ref object o)
        {
            return ((Excel.DrawCard)o).drawcommondiamonddiscount;
        }
        static void set_drawcommondiamonddiscount_10(ref object o, object v)
        {
            ((Excel.DrawCard)o).drawcommondiamonddiscount = (System.Int32)v;
        }
        static object get_highbookcfgid_11(ref object o)
        {
            return ((Excel.DrawCard)o).highbookcfgid;
        }
        static void set_highbookcfgid_11(ref object o, object v)
        {
            ((Excel.DrawCard)o).highbookcfgid = (System.Int32)v;
        }
        static object get_drawhighcardconsume_12(ref object o)
        {
            return ((Excel.DrawCard)o).drawhighcardconsume;
        }
        static void set_drawhighcardconsume_12(ref object o, object v)
        {
            ((Excel.DrawCard)o).drawhighcardconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_unfinishedresetfirst_13(ref object o)
        {
            return ((Excel.DrawCard)o).unfinishedresetfirst;
        }
        static void set_unfinishedresetfirst_13(ref object o, object v)
        {
            ((Excel.DrawCard)o).unfinishedresetfirst = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_unfinishedresetseconed_14(ref object o)
        {
            return ((Excel.DrawCard)o).unfinishedresetseconed;
        }
        static void set_unfinishedresetseconed_14(ref object o, object v)
        {
            ((Excel.DrawCard)o).unfinishedresetseconed = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_openhighcardneedexp_15(ref object o)
        {
            return ((Excel.DrawCard)o).openhighcardneedexp;
        }
        static void set_openhighcardneedexp_15(ref object o, object v)
        {
            ((Excel.DrawCard)o).openhighcardneedexp = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
