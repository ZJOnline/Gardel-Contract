using System;
using System.Collections.Generic;
using System.Reflection;

namespace IMModel
{
	public sealed class EventSystem
	{
		private static readonly UnOrderMultiMap<Type, Type> types = new UnOrderMultiMap<Type, Type>();
        
		public static void Init()
		{
            types.Clear();
            Assembly value = typeof(IMSDK).Assembly;

            foreach (Type type in value.GetTypes())
            {
                object[] objects = type.GetCustomAttributes(typeof(BaseAttribute), false);
                if (objects.Length == 0)
                {
                    continue;
                }

                BaseAttribute baseAttribute = (BaseAttribute)objects[0];
                types.Add(baseAttribute.AttributeType, type);
            }
        }
        
		public static List<Type> GetTypes(Type systemAttributeType)
		{
			if (!types.ContainsKey(systemAttributeType))
			{
				return new List<Type>();
			}
			return types[systemAttributeType];
		}
        public static void Dispose()
        {
            if(types != null)
                types.Clear();
        }
    }
}