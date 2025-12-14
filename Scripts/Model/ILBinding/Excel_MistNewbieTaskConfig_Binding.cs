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
    unsafe class Excel_MistNewbieTaskConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistNewbieTaskConfig);

            field = type.GetField("missionid", flag);
            app.RegisterCLRFieldGetter(field, get_missionid_0);
            app.RegisterCLRFieldSetter(field, set_missionid_0);
            field = type.GetField("isshowguidebtn", flag);
            app.RegisterCLRFieldGetter(field, get_isshowguidebtn_1);
            app.RegisterCLRFieldSetter(field, set_isshowguidebtn_1);
            field = type.GetField("isshowdynamicbtn", flag);
            app.RegisterCLRFieldGetter(field, get_isshowdynamicbtn_2);
            app.RegisterCLRFieldSetter(field, set_isshowdynamicbtn_2);


        }



        static object get_missionid_0(ref object o)
        {
            return ((Excel.MistNewbieTaskConfig)o).missionid;
        }
        static void set_missionid_0(ref object o, object v)
        {
            ((Excel.MistNewbieTaskConfig)o).missionid = (System.Int32)v;
        }
        static object get_isshowguidebtn_1(ref object o)
        {
            return ((Excel.MistNewbieTaskConfig)o).isshowguidebtn;
        }
        static void set_isshowguidebtn_1(ref object o, object v)
        {
            ((Excel.MistNewbieTaskConfig)o).isshowguidebtn = (System.Boolean)v;
        }
        static object get_isshowdynamicbtn_2(ref object o)
        {
            return ((Excel.MistNewbieTaskConfig)o).isshowdynamicbtn;
        }
        static void set_isshowdynamicbtn_2(ref object o, object v)
        {
            ((Excel.MistNewbieTaskConfig)o).isshowdynamicbtn = (System.Boolean)v;
        }


    }
}
