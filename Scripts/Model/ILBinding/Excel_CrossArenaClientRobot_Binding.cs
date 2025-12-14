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
    unsafe class Excel_CrossArenaClientRobot_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CrossArenaClientRobot);

            field = type.GetField("leave_num", flag);
            app.RegisterCLRFieldGetter(field, get_leave_num_0);
            app.RegisterCLRFieldSetter(field, set_leave_num_0);
            field = type.GetField("enter_num", flag);
            app.RegisterCLRFieldGetter(field, get_enter_num_1);
            app.RegisterCLRFieldSetter(field, set_enter_num_1);
            field = type.GetField("enter_to_leave_time", flag);
            app.RegisterCLRFieldGetter(field, get_enter_to_leave_time_2);
            app.RegisterCLRFieldSetter(field, set_enter_to_leave_time_2);
            field = type.GetField("chat_random_id", flag);
            app.RegisterCLRFieldGetter(field, get_chat_random_id_3);
            app.RegisterCLRFieldSetter(field, set_chat_random_id_3);
            field = type.GetField("chat_interval", flag);
            app.RegisterCLRFieldGetter(field, get_chat_interval_4);
            app.RegisterCLRFieldSetter(field, set_chat_interval_4);
            field = type.GetField("chat_duration", flag);
            app.RegisterCLRFieldGetter(field, get_chat_duration_5);
            app.RegisterCLRFieldSetter(field, set_chat_duration_5);


        }



        static object get_leave_num_0(ref object o)
        {
            return ((Excel.CrossArenaClientRobot)o).leave_num;
        }
        static void set_leave_num_0(ref object o, object v)
        {
            ((Excel.CrossArenaClientRobot)o).leave_num = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_enter_num_1(ref object o)
        {
            return ((Excel.CrossArenaClientRobot)o).enter_num;
        }
        static void set_enter_num_1(ref object o, object v)
        {
            ((Excel.CrossArenaClientRobot)o).enter_num = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_enter_to_leave_time_2(ref object o)
        {
            return ((Excel.CrossArenaClientRobot)o).enter_to_leave_time;
        }
        static void set_enter_to_leave_time_2(ref object o, object v)
        {
            ((Excel.CrossArenaClientRobot)o).enter_to_leave_time = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_chat_random_id_3(ref object o)
        {
            return ((Excel.CrossArenaClientRobot)o).chat_random_id;
        }
        static void set_chat_random_id_3(ref object o, object v)
        {
            ((Excel.CrossArenaClientRobot)o).chat_random_id = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_chat_interval_4(ref object o)
        {
            return ((Excel.CrossArenaClientRobot)o).chat_interval;
        }
        static void set_chat_interval_4(ref object o, object v)
        {
            ((Excel.CrossArenaClientRobot)o).chat_interval = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_chat_duration_5(ref object o)
        {
            return ((Excel.CrossArenaClientRobot)o).chat_duration;
        }
        static void set_chat_duration_5(ref object o, object v)
        {
            ((Excel.CrossArenaClientRobot)o).chat_duration = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
