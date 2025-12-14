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
    unsafe class Excel_CrossArenaLvTask_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CrossArenaLvTask);

            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_0);
            app.RegisterCLRFieldSetter(field, set_desc_0);
            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_1);
            app.RegisterCLRFieldSetter(field, set_reward_1);


        }



        static object get_desc_0(ref object o)
        {
            return ((Excel.CrossArenaLvTask)o).desc;
        }
        static void set_desc_0(ref object o, object v)
        {
            ((Excel.CrossArenaLvTask)o).desc = (System.Int32)v;
        }
        static object get_reward_1(ref object o)
        {
            return ((Excel.CrossArenaLvTask)o).reward;
        }
        static void set_reward_1(ref object o, object v)
        {
            ((Excel.CrossArenaLvTask)o).reward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
