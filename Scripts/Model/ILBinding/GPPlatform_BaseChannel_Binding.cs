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
    unsafe class GPPlatform_BaseChannel_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.BaseChannel);

            field = type.GetField("WaitUserChoose", flag);
            app.RegisterCLRFieldGetter(field, get_WaitUserChoose_0);
            app.RegisterCLRFieldSetter(field, set_WaitUserChoose_0);


        }



        static object get_WaitUserChoose_0(ref object o)
        {
            return ((GPPlatform.BaseChannel)o).WaitUserChoose;
        }
        static void set_WaitUserChoose_0(ref object o, object v)
        {
            ((GPPlatform.BaseChannel)o).WaitUserChoose = (System.Func<System.Threading.Tasks.Task<GPPlatform.UserLoginApproach>>)v;
        }


    }
}
