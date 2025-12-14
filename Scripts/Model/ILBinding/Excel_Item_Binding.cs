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
    unsafe class Excel_Item_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.Item);

            field = type.GetField("useneedlv", flag);
            app.RegisterCLRFieldGetter(field, get_useneedlv_0);
            app.RegisterCLRFieldSetter(field, set_useneedlv_0);
            field = type.GetField("isshowtreasurechest", flag);
            app.RegisterCLRFieldGetter(field, get_isshowtreasurechest_1);
            app.RegisterCLRFieldSetter(field, set_isshowtreasurechest_1);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_2);
            app.RegisterCLRFieldSetter(field, set_id_2);
            field = type.GetField("specialtype", flag);
            app.RegisterCLRFieldGetter(field, get_specialtype_3);
            app.RegisterCLRFieldSetter(field, set_specialtype_3);
            field = type.GetField("usable", flag);
            app.RegisterCLRFieldGetter(field, get_usable_4);
            app.RegisterCLRFieldSetter(field, set_usable_4);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_5);
            app.RegisterCLRFieldSetter(field, set_name_5);
            field = type.GetField("quality", flag);
            app.RegisterCLRFieldGetter(field, get_quality_6);
            app.RegisterCLRFieldSetter(field, set_quality_6);
            field = type.GetField("desc_tips", flag);
            app.RegisterCLRFieldGetter(field, get_desc_tips_7);
            app.RegisterCLRFieldSetter(field, set_desc_tips_7);
            field = type.GetField("usecostitem", flag);
            app.RegisterCLRFieldGetter(field, get_usecostitem_8);
            app.RegisterCLRFieldSetter(field, set_usecostitem_8);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_9);
            app.RegisterCLRFieldSetter(field, set_icon_9);
            field = type.GetField("salable", flag);
            app.RegisterCLRFieldGetter(field, get_salable_10);
            app.RegisterCLRFieldSetter(field, set_salable_10);
            field = type.GetField("blindtitleimg", flag);
            app.RegisterCLRFieldGetter(field, get_blindtitleimg_11);
            app.RegisterCLRFieldSetter(field, set_blindtitleimg_11);
            field = type.GetField("paramname", flag);
            app.RegisterCLRFieldGetter(field, get_paramname_12);
            app.RegisterCLRFieldSetter(field, set_paramname_12);
            field = type.GetField("paramstr", flag);
            app.RegisterCLRFieldGetter(field, get_paramstr_13);
            app.RegisterCLRFieldSetter(field, set_paramstr_13);
            field = type.GetField("tips", flag);
            app.RegisterCLRFieldGetter(field, get_tips_14);
            app.RegisterCLRFieldSetter(field, set_tips_14);
            field = type.GetField("isusecorner", flag);
            app.RegisterCLRFieldGetter(field, get_isusecorner_15);
            app.RegisterCLRFieldSetter(field, set_isusecorner_15);
            field = type.GetField("desc_time", flag);
            app.RegisterCLRFieldGetter(field, get_desc_time_16);
            app.RegisterCLRFieldSetter(field, set_desc_time_16);
            field = type.GetField("layer", flag);
            app.RegisterCLRFieldGetter(field, get_layer_17);
            app.RegisterCLRFieldSetter(field, set_layer_17);
            field = type.GetField("dailyusetimeslimit", flag);
            app.RegisterCLRFieldGetter(field, get_dailyusetimeslimit_18);
            app.RegisterCLRFieldSetter(field, set_dailyusetimeslimit_18);
            field = type.GetField("mustreward", flag);
            app.RegisterCLRFieldGetter(field, get_mustreward_19);
            app.RegisterCLRFieldSetter(field, set_mustreward_19);
            field = type.GetField("randomrewards", flag);
            app.RegisterCLRFieldGetter(field, get_randomrewards_20);
            app.RegisterCLRFieldSetter(field, set_randomrewards_20);


        }



        static object get_useneedlv_0(ref object o)
        {
            return ((Excel.Item)o).useneedlv;
        }
        static void set_useneedlv_0(ref object o, object v)
        {
            ((Excel.Item)o).useneedlv = (System.Int32)v;
        }
        static object get_isshowtreasurechest_1(ref object o)
        {
            return ((Excel.Item)o).isshowtreasurechest;
        }
        static void set_isshowtreasurechest_1(ref object o, object v)
        {
            ((Excel.Item)o).isshowtreasurechest = (System.Boolean)v;
        }
        static object get_id_2(ref object o)
        {
            return ((Excel.Item)o).id;
        }
        static void set_id_2(ref object o, object v)
        {
            ((Excel.Item)o).id = (System.Int32)v;
        }
        static object get_specialtype_3(ref object o)
        {
            return ((Excel.Item)o).specialtype;
        }
        static void set_specialtype_3(ref object o, object v)
        {
            ((Excel.Item)o).specialtype = (System.Int32)v;
        }
        static object get_usable_4(ref object o)
        {
            return ((Excel.Item)o).usable;
        }
        static void set_usable_4(ref object o, object v)
        {
            ((Excel.Item)o).usable = (System.Boolean)v;
        }
        static object get_name_5(ref object o)
        {
            return ((Excel.Item)o).name;
        }
        static void set_name_5(ref object o, object v)
        {
            ((Excel.Item)o).name = (System.Int32)v;
        }
        static object get_quality_6(ref object o)
        {
            return ((Excel.Item)o).quality;
        }
        static void set_quality_6(ref object o, object v)
        {
            ((Excel.Item)o).quality = (System.Int32)v;
        }
        static object get_desc_tips_7(ref object o)
        {
            return ((Excel.Item)o).desc_tips;
        }
        static void set_desc_tips_7(ref object o, object v)
        {
            ((Excel.Item)o).desc_tips = (System.Int32)v;
        }
        static object get_usecostitem_8(ref object o)
        {
            return ((Excel.Item)o).usecostitem;
        }
        static void set_usecostitem_8(ref object o, object v)
        {
            ((Excel.Item)o).usecostitem = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_icon_9(ref object o)
        {
            return ((Excel.Item)o).icon;
        }
        static void set_icon_9(ref object o, object v)
        {
            ((Excel.Item)o).icon = (System.String)v;
        }
        static object get_salable_10(ref object o)
        {
            return ((Excel.Item)o).salable;
        }
        static void set_salable_10(ref object o, object v)
        {
            ((Excel.Item)o).salable = (System.Boolean)v;
        }
        static object get_blindtitleimg_11(ref object o)
        {
            return ((Excel.Item)o).blindtitleimg;
        }
        static void set_blindtitleimg_11(ref object o, object v)
        {
            ((Excel.Item)o).blindtitleimg = (System.String)v;
        }
        static object get_paramname_12(ref object o)
        {
            return ((Excel.Item)o).paramname;
        }
        static void set_paramname_12(ref object o, object v)
        {
            ((Excel.Item)o).paramname = (System.String)v;
        }
        static object get_paramstr_13(ref object o)
        {
            return ((Excel.Item)o).paramstr;
        }
        static void set_paramstr_13(ref object o, object v)
        {
            ((Excel.Item)o).paramstr = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_tips_14(ref object o)
        {
            return ((Excel.Item)o).tips;
        }
        static void set_tips_14(ref object o, object v)
        {
            ((Excel.Item)o).tips = (System.Int32)v;
        }
        static object get_isusecorner_15(ref object o)
        {
            return ((Excel.Item)o).isusecorner;
        }
        static void set_isusecorner_15(ref object o, object v)
        {
            ((Excel.Item)o).isusecorner = (System.Boolean)v;
        }
        static object get_desc_time_16(ref object o)
        {
            return ((Excel.Item)o).desc_time;
        }
        static void set_desc_time_16(ref object o, object v)
        {
            ((Excel.Item)o).desc_time = (System.Int32)v;
        }
        static object get_layer_17(ref object o)
        {
            return ((Excel.Item)o).layer;
        }
        static void set_layer_17(ref object o, object v)
        {
            ((Excel.Item)o).layer = (System.Int32)v;
        }
        static object get_dailyusetimeslimit_18(ref object o)
        {
            return ((Excel.Item)o).dailyusetimeslimit;
        }
        static void set_dailyusetimeslimit_18(ref object o, object v)
        {
            ((Excel.Item)o).dailyusetimeslimit = (System.Int32)v;
        }
        static object get_mustreward_19(ref object o)
        {
            return ((Excel.Item)o).mustreward;
        }
        static void set_mustreward_19(ref object o, object v)
        {
            ((Excel.Item)o).mustreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_randomrewards_20(ref object o)
        {
            return ((Excel.Item)o).randomrewards;
        }
        static void set_randomrewards_20(ref object o, object v)
        {
            ((Excel.Item)o).randomrewards = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
