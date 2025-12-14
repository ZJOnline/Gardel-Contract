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
    unsafe class CellSelectEffect_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(global::CellSelectEffect);
            args = new Type[]{typeof(System.Collections.Generic.IEnumerable<UnityEngine.Vector2Int>), typeof(global::CellSelectEffect.TemplateTypeEnum)};
            method = type.GetMethod("SetSelectCell", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetSelectCell_0);
            args = new Type[]{typeof(ETModel.TheWarLogicCell), typeof(global::CellSelectEffect.TemplateTypeEnum)};
            method = type.GetMethod("SetSelectCell", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetSelectCell_1);


        }


        static StackObject* SetSelectCell_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::CellSelectEffect.TemplateTypeEnum @templateType = (global::CellSelectEffect.TemplateTypeEnum)typeof(global::CellSelectEffect.TemplateTypeEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Collections.Generic.IEnumerable<UnityEngine.Vector2Int> @selectCells = (System.Collections.Generic.IEnumerable<UnityEngine.Vector2Int>)typeof(System.Collections.Generic.IEnumerable<UnityEngine.Vector2Int>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            global::CellSelectEffect instance_of_this_method = (global::CellSelectEffect)typeof(global::CellSelectEffect).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetSelectCell(@selectCells, @templateType);

            return __ret;
        }

        static StackObject* SetSelectCell_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::CellSelectEffect.TemplateTypeEnum @templateType = (global::CellSelectEffect.TemplateTypeEnum)typeof(global::CellSelectEffect.TemplateTypeEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarLogicCell @dataContext = (ETModel.TheWarLogicCell)typeof(ETModel.TheWarLogicCell).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            global::CellSelectEffect instance_of_this_method = (global::CellSelectEffect)typeof(global::CellSelectEffect).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetSelectCell(@dataContext, @templateType);

            return __ret;
        }



    }
}
