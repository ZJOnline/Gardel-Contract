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
    unsafe class SuperScrollView_LoopListView_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(SuperScrollView.LoopListView);
            args = new Type[]{typeof(System.Int32), typeof(System.Single)};
            method = type.GetMethod("MovePanelToItemIndex", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, MovePanelToItemIndex_0);
            args = new Type[]{};
            method = type.GetMethod("get_ScrollRect", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_ScrollRect_1);
            args = new Type[]{};
            method = type.GetMethod("get_ItemTotalCount", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_ItemTotalCount_2);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("SetSnapTargetItemIndex", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetSnapTargetItemIndex_3);
            args = new Type[]{};
            method = type.GetMethod("RefreshAllShownItem", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, RefreshAllShownItem_4);
            args = new Type[]{typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("SetListItemCount", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetListItemCount_5);
            args = new Type[]{typeof(System.String)};
            method = type.GetMethod("NewListViewItem", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, NewListViewItem_6);
            args = new Type[]{};
            method = type.GetMethod("get_CurSnapNearestItemIndex", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_CurSnapNearestItemIndex_7);
            args = new Type[]{};
            method = type.GetMethod("get_IsInited", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IsInited_8);
            args = new Type[]{};
            method = type.GetMethod("ResetListView", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ResetListView_9);
            args = new Type[]{typeof(System.Int32), typeof(System.Func<SuperScrollView.LoopListView, System.Int32, SuperScrollView.LoopListViewItem>), typeof(SuperScrollView.LoopListViewInitParam)};
            method = type.GetMethod("InitListView", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, InitListView_10);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("GetShownItemByIndex", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetShownItemByIndex_11);
            args = new Type[]{};
            method = type.GetMethod("get_ShownItemCount", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_ShownItemCount_12);
            args = new Type[]{typeof(System.Boolean)};
            method = type.GetMethod("set_ItemSnapEnable", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_ItemSnapEnable_13);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("GetShownItemByItemIndex", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetShownItemByItemIndex_14);
            args = new Type[]{};
            method = type.GetMethod("ClearSnapData", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ClearSnapData_15);
            args = new Type[]{typeof(SuperScrollView.LoopListViewItem), typeof(SuperScrollView.ItemCornerEnum)};
            method = type.GetMethod("GetItemCornerPosInViewPort", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetItemCornerPosInViewPort_16);
            args = new Type[]{};
            method = type.GetMethod("FinishSnapImmediately", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, FinishSnapImmediately_17);
            args = new Type[]{};
            method = type.GetMethod("UpdateAllShownItemSnapData", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, UpdateAllShownItemSnapData_18);

            field = type.GetField("mOnSnapNearestChanged", flag);
            app.RegisterCLRFieldGetter(field, get_mOnSnapNearestChanged_0);
            app.RegisterCLRFieldSetter(field, set_mOnSnapNearestChanged_0);
            field = type.GetField("mOnGetItemByIndex", flag);
            app.RegisterCLRFieldGetter(field, get_mOnGetItemByIndex_1);
            app.RegisterCLRFieldSetter(field, set_mOnGetItemByIndex_1);
            field = type.GetField("mOnBeginDragAction", flag);
            app.RegisterCLRFieldGetter(field, get_mOnBeginDragAction_2);
            app.RegisterCLRFieldSetter(field, set_mOnBeginDragAction_2);
            field = type.GetField("mOnDragingAction", flag);
            app.RegisterCLRFieldGetter(field, get_mOnDragingAction_3);
            app.RegisterCLRFieldSetter(field, set_mOnDragingAction_3);
            field = type.GetField("mOnEndDragAction", flag);
            app.RegisterCLRFieldGetter(field, get_mOnEndDragAction_4);
            app.RegisterCLRFieldSetter(field, set_mOnEndDragAction_4);


        }


        static StackObject* MovePanelToItemIndex_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Single @offset = *(float*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @itemIndex = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.MovePanelToItemIndex(@itemIndex, @offset);

            return __ret;
        }

        static StackObject* get_ScrollRect_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.ScrollRect;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_ItemTotalCount_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.ItemTotalCount;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* SetSnapTargetItemIndex_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @itemIndex = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetSnapTargetItemIndex(@itemIndex);

            return __ret;
        }

        static StackObject* RefreshAllShownItem_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.RefreshAllShownItem();

            return __ret;
        }

        static StackObject* SetListItemCount_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @resetPos = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @itemCount = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetListItemCount(@itemCount, @resetPos);

            return __ret;
        }

        static StackObject* NewListViewItem_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @itemPrefabName = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.NewListViewItem(@itemPrefabName);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_CurSnapNearestItemIndex_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.CurSnapNearestItemIndex;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_IsInited_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsInited;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* ResetListView_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.ResetListView();

            return __ret;
        }

        static StackObject* InitListView_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 4);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            SuperScrollView.LoopListViewInitParam @initParam = (SuperScrollView.LoopListViewInitParam)typeof(SuperScrollView.LoopListViewInitParam).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Func<SuperScrollView.LoopListView, System.Int32, SuperScrollView.LoopListViewItem> @onGetItemByIndex = (System.Func<SuperScrollView.LoopListView, System.Int32, SuperScrollView.LoopListViewItem>)typeof(System.Func<SuperScrollView.LoopListView, System.Int32, SuperScrollView.LoopListViewItem>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Int32 @itemTotalCount = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.InitListView(@itemTotalCount, @onGetItemByIndex, @initParam);

            return __ret;
        }

        static StackObject* GetShownItemByIndex_11(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @index = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetShownItemByIndex(@index);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_ShownItemCount_12(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.ShownItemCount;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* set_ItemSnapEnable_13(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @value = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.ItemSnapEnable = value;

            return __ret;
        }

        static StackObject* GetShownItemByItemIndex_14(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @itemIndex = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetShownItemByItemIndex(@itemIndex);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* ClearSnapData_15(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.ClearSnapData();

            return __ret;
        }

        static StackObject* GetItemCornerPosInViewPort_16(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            SuperScrollView.ItemCornerEnum @corner = (SuperScrollView.ItemCornerEnum)typeof(SuperScrollView.ItemCornerEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            SuperScrollView.LoopListViewItem @item = (SuperScrollView.LoopListViewItem)typeof(SuperScrollView.LoopListViewItem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetItemCornerPosInViewPort(@item, @corner);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* FinishSnapImmediately_17(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.FinishSnapImmediately();

            return __ret;
        }

        static StackObject* UpdateAllShownItemSnapData_18(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            SuperScrollView.LoopListView instance_of_this_method = (SuperScrollView.LoopListView)typeof(SuperScrollView.LoopListView).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.UpdateAllShownItemSnapData();

            return __ret;
        }


        static object get_mOnSnapNearestChanged_0(ref object o)
        {
            return ((SuperScrollView.LoopListView)o).mOnSnapNearestChanged;
        }
        static void set_mOnSnapNearestChanged_0(ref object o, object v)
        {
            ((SuperScrollView.LoopListView)o).mOnSnapNearestChanged = (System.Action<SuperScrollView.LoopListView, SuperScrollView.LoopListViewItem>)v;
        }
        static object get_mOnGetItemByIndex_1(ref object o)
        {
            return ((SuperScrollView.LoopListView)o).mOnGetItemByIndex;
        }
        static void set_mOnGetItemByIndex_1(ref object o, object v)
        {
            ((SuperScrollView.LoopListView)o).mOnGetItemByIndex = (System.Func<SuperScrollView.LoopListView, System.Int32, SuperScrollView.LoopListViewItem>)v;
        }
        static object get_mOnBeginDragAction_2(ref object o)
        {
            return ((SuperScrollView.LoopListView)o).mOnBeginDragAction;
        }
        static void set_mOnBeginDragAction_2(ref object o, object v)
        {
            ((SuperScrollView.LoopListView)o).mOnBeginDragAction = (System.Action)v;
        }
        static object get_mOnDragingAction_3(ref object o)
        {
            return ((SuperScrollView.LoopListView)o).mOnDragingAction;
        }
        static void set_mOnDragingAction_3(ref object o, object v)
        {
            ((SuperScrollView.LoopListView)o).mOnDragingAction = (System.Action)v;
        }
        static object get_mOnEndDragAction_4(ref object o)
        {
            return ((SuperScrollView.LoopListView)o).mOnEndDragAction;
        }
        static void set_mOnEndDragAction_4(ref object o, object v)
        {
            ((SuperScrollView.LoopListView)o).mOnEndDragAction = (System.Action)v;
        }


    }
}
