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
    unsafe class FightLogic_Model_Scripts_Core_Math_FixedPoint_Fix64_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64);
            MethodInfo[] methods = type.GetMethods(flag).Where(t => !t.IsGenericMethod).ToArray();
            args = new Type[]{typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64), typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)};
            method = type.GetMethod("op_LessThanOrEqual", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, op_LessThanOrEqual_0);
            args = new Type[]{typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64), typeof(System.Single)};
            method = type.GetMethod("op_Division", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, op_Division_1);
            args = new Type[]{typeof(System.Int64)};
            method = methods.Where(t => t.Name.Equals("op_Explicit") && t.ReturnType == typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64) && t.CheckMethodParams(args)).Single();
            app.RegisterCLRMethodRedirection(method, op_Explicit_2);
            args = new Type[]{typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64), typeof(System.Single)};
            method = type.GetMethod("op_Multiply", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, op_Multiply_3);
            args = new Type[]{typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)};
            method = methods.Where(t => t.Name.Equals("op_Explicit") && t.ReturnType == typeof(System.Int32) && t.CheckMethodParams(args)).Single();
            app.RegisterCLRMethodRedirection(method, op_Explicit_4);
            args = new Type[]{typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)};
            method = methods.Where(t => t.Name.Equals("op_Explicit") && t.ReturnType == typeof(System.Int64) && t.CheckMethodParams(args)).Single();
            app.RegisterCLRMethodRedirection(method, op_Explicit_5);
            args = new Type[]{typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64), typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)};
            method = type.GetMethod("op_Division", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, op_Division_6);
            args = new Type[]{typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64), typeof(System.Single)};
            method = type.GetMethod("op_LessThan", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, op_LessThan_7);
            args = new Type[]{typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)};
            method = methods.Where(t => t.Name.Equals("op_Explicit") && t.ReturnType == typeof(System.Single) && t.CheckMethodParams(args)).Single();
            app.RegisterCLRMethodRedirection(method, op_Explicit_8);
            args = new Type[]{typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64), typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)};
            method = type.GetMethod("op_Addition", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, op_Addition_9);
            args = new Type[]{typeof(System.Single)};
            method = methods.Where(t => t.Name.Equals("op_Explicit") && t.ReturnType == typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64) && t.CheckMethodParams(args)).Single();
            app.RegisterCLRMethodRedirection(method, op_Explicit_10);
            args = new Type[]{typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64), typeof(System.Int32)};
            method = type.GetMethod("op_Multiply", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, op_Multiply_11);
            args = new Type[]{typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64), typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)};
            method = type.GetMethod("op_GreaterThanOrEqual", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, op_GreaterThanOrEqual_12);

            field = type.GetField("Zero", flag);
            app.RegisterCLRFieldGetter(field, get_Zero_0);
            field = type.GetField("One", flag);
            app.RegisterCLRFieldGetter(field, get_One_1);

            app.RegisterCLRCreateDefaultInstance(type, () => new FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64());


        }

        static void WriteBackInstance(ILRuntime.Runtime.Enviorment.AppDomain __domain, StackObject* ptr_of_this_method, IList<object> __mStack, ref FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 instance_of_this_method)
        {
            ptr_of_this_method = ILIntepreter.GetObjectAndResolveReference(ptr_of_this_method);
            switch(ptr_of_this_method->ObjectType)
            {
                case ObjectTypes.Object:
                    {
                        __mStack[ptr_of_this_method->Value] = instance_of_this_method;
                    }
                    break;
                case ObjectTypes.FieldReference:
                    {
                        var ___obj = __mStack[ptr_of_this_method->Value];
                        if(___obj is ILTypeInstance)
                        {
                            ((ILTypeInstance)___obj)[ptr_of_this_method->ValueLow] = instance_of_this_method;
                        }
                        else
                        {
                            var t = __domain.GetType(___obj.GetType()) as CLRType;
                            t.SetFieldValue(ptr_of_this_method->ValueLow, ref ___obj, instance_of_this_method);
                        }
                    }
                    break;
                case ObjectTypes.StaticFieldReference:
                    {
                        var t = __domain.GetType(ptr_of_this_method->Value);
                        if(t is ILType)
                        {
                            ((ILType)t).StaticInstance[ptr_of_this_method->ValueLow] = instance_of_this_method;
                        }
                        else
                        {
                            ((CLRType)t).SetStaticFieldValue(ptr_of_this_method->ValueLow, instance_of_this_method);
                        }
                    }
                    break;
                 case ObjectTypes.ArrayReference:
                    {
                        var instance_of_arrayReference = __mStack[ptr_of_this_method->Value] as FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64[];
                        instance_of_arrayReference[ptr_of_this_method->ValueLow] = instance_of_this_method;
                    }
                    break;
            }
        }

        static StackObject* op_LessThanOrEqual_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 @y = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 @x = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = x <= y;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* op_Division_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Single @y = *(float*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 @x = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = x / y;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* op_Explicit_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @value = *(long*)&ptr_of_this_method->Value;


            var result_of_this_method = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)value;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* op_Multiply_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Single @y = *(float*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 @x = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = x * y;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* op_Explicit_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 @value = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = (System.Int32)value;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* op_Explicit_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 @value = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = (System.Int64)value;

            __ret->ObjectType = ObjectTypes.Long;
            *(long*)&__ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* op_Division_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 @y = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 @x = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = x / y;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* op_LessThan_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Single @y = *(float*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 @x = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = x < y;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* op_Explicit_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 @value = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = (System.Single)value;

            __ret->ObjectType = ObjectTypes.Float;
            *(float*)&__ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* op_Addition_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 @y = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 @x = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = x + y;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* op_Explicit_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Single @value = *(float*)&ptr_of_this_method->Value;


            var result_of_this_method = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)value;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* op_Multiply_11(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @y = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 @x = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = x * y;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* op_GreaterThanOrEqual_12(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 @y = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64 @x = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = x >= y;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }


        static object get_Zero_0(ref object o)
        {
            return FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64.Zero;
        }
        static object get_One_1(ref object o)
        {
            return FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64.One;
        }


    }
}
