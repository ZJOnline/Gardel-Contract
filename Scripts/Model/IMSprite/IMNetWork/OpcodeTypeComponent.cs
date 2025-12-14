using System;
using System.Collections.Generic;

namespace IMModel
{
	public class OpcodeTypeComponent
	{
		private static readonly DoubleMap<ushort, Type> opcodeTypes = new DoubleMap<ushort, Type>();
		
		private static readonly Dictionary<ushort, object> typeMessages = new Dictionary<ushort, object>();

        public static void Init()
		{
			opcodeTypes.Clear();
			typeMessages.Clear();

            List<Type> types = EventSystem.GetTypes(typeof(MessageAttribute));
            foreach (Type type in types)
            {
                object[] attrs = type.GetCustomAttributes(typeof(MessageAttribute), false);
                if (attrs.Length == 0)
                {
                    continue;
                }

                MessageAttribute messageAttribute = attrs[0] as MessageAttribute;
                if (messageAttribute == null)
                {
                    continue;
                }

                opcodeTypes.Add(messageAttribute.Opcode, type);
                typeMessages.Add(messageAttribute.Opcode, Activator.CreateInstance(type));
            }
        }

		public static ushort GetOpcode(Type type)
		{
			return opcodeTypes.GetKeyByValue(type);
		}

		public static Type GetType(ushort opcode)
		{
			return opcodeTypes.GetValueByKey(opcode);
		}
		
		// 客户端为了0GC需要消息池，服务端消息需要跨协程不需要消息池
		public static object GetInstance(ushort opcode)
		{
			return typeMessages[opcode];
		}
        public static void Dispose()
		{
            opcodeTypes.Clear();
            typeMessages.Clear();
        }
	}
}