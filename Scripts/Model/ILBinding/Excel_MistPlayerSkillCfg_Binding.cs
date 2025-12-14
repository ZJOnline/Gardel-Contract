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
    unsafe class Excel_MistPlayerSkillCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistPlayerSkillCfg);

            field = type.GetField("groupid", flag);
            app.RegisterCLRFieldGetter(field, get_groupid_0);
            app.RegisterCLRFieldSetter(field, set_groupid_0);
            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_1);
            app.RegisterCLRFieldSetter(field, set_type_1);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_2);
            app.RegisterCLRFieldSetter(field, set_icon_2);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_3);
            app.RegisterCLRFieldSetter(field, set_name_3);


        }



        static object get_groupid_0(ref object o)
        {
            return ((Excel.MistPlayerSkillCfg)o).groupid;
        }
        static void set_groupid_0(ref object o, object v)
        {
            ((Excel.MistPlayerSkillCfg)o).groupid = (System.Int32)v;
        }
        static object get_type_1(ref object o)
        {
            return ((Excel.MistPlayerSkillCfg)o).type;
        }
        static void set_type_1(ref object o, object v)
        {
            ((Excel.MistPlayerSkillCfg)o).type = (System.Int32)v;
        }
        static object get_icon_2(ref object o)
        {
            return ((Excel.MistPlayerSkillCfg)o).icon;
        }
        static void set_icon_2(ref object o, object v)
        {
            ((Excel.MistPlayerSkillCfg)o).icon = (System.String)v;
        }
        static object get_name_3(ref object o)
        {
            return ((Excel.MistPlayerSkillCfg)o).name;
        }
        static void set_name_3(ref object o, object v)
        {
            ((Excel.MistPlayerSkillCfg)o).name = (System.Int32)v;
        }


    }
}
