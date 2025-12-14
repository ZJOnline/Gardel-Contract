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
    unsafe class Excel_CrossArenaWinTask_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CrossArenaWinTask);

            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_0);
            app.RegisterCLRFieldSetter(field, set_reward_0);
            field = type.GetField("deftenvfx1", flag);
            app.RegisterCLRFieldGetter(field, get_deftenvfx1_1);
            app.RegisterCLRFieldSetter(field, set_deftenvfx1_1);
            field = type.GetField("deftenvfx2", flag);
            app.RegisterCLRFieldGetter(field, get_deftenvfx2_2);
            app.RegisterCLRFieldSetter(field, set_deftenvfx2_2);


        }



        static object get_reward_0(ref object o)
        {
            return ((Excel.CrossArenaWinTask)o).reward;
        }
        static void set_reward_0(ref object o, object v)
        {
            ((Excel.CrossArenaWinTask)o).reward = (System.Int32)v;
        }
        static object get_deftenvfx1_1(ref object o)
        {
            return ((Excel.CrossArenaWinTask)o).deftenvfx1;
        }
        static void set_deftenvfx1_1(ref object o, object v)
        {
            ((Excel.CrossArenaWinTask)o).deftenvfx1 = (System.String)v;
        }
        static object get_deftenvfx2_2(ref object o)
        {
            return ((Excel.CrossArenaWinTask)o).deftenvfx2;
        }
        static void set_deftenvfx2_2(ref object o, object v)
        {
            ((Excel.CrossArenaWinTask)o).deftenvfx2 = (System.String)v;
        }


    }
}
