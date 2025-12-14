using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using ETModel;
using Google.Protobuf;
using UnityEngine;

namespace ETHotfix
{
    public static class Dumper
    {
        private static readonly StringBuilder _text = new StringBuilder("", 1024);
        private static Dictionary<object, bool> lookupObject = new Dictionary<object, bool>();
        private static string LineBreakChar = Environment.NewLine;
#if !LOG_MESSAGE_FORMAT
        private static string IndentChar = "";
#else
        private static string IndentChar = "  ";
#endif
        private static int IndentSize = 2;
        private static int nesting;
        private static void AppendIndent(int num)
        {
#if LOG_MESSAGE_FORMAT
            _text.Append(' ', num);
#endif            
        }

        private static void AppendLine(string s,bool isComma=false)
        {
#if !LOG_MESSAGE_FORMAT
            _text.Append(isComma ? s + "," : s);
#else
            if (isComma)
            {
                _text.Append(s);
                _text.AppendLine(",");
            }
            else
            {
                _text.AppendLine(s);
            }
#endif

        }

        private static void Append(string s)
        {
            _text.Append(s);
        }
        private static void AppendLineBreak()
        {
            _text.Append(LineBreakChar);
        }
        private static string FormatValue(object obj)
        {
            if (obj is string @string)
            {
                return $"\"{@string}\"";
            }
            if (obj is ByteString @byteString)
            {
                return $"\"{@byteString.bytes.Utf8ToStr()}\"";
            }
            if (obj is long @long)
            {
                if (@long == long.MinValue)
                {
                    return "long.MinValue";
                }
                else if (@long == long.MaxValue)
                {
                    return "long.MaxValue";
                }
                else
                {
                    return $"{@long.ToString(CultureInfo.InvariantCulture)}L";
                }
            }
            var t = obj.GetType();
            if (obj is Enum)
            {
                return $"{t.Name}.{obj}";
            }
            return obj.ToString();
        }
        private static void Dump(object obj, string description, string indent, int nest)
        {
            var fieldName = string.IsNullOrEmpty(description) ? "" : $"{description} = ";
            if (obj == null)
            {
                AppendLine(indent+fieldName+"null",true);
                return;
            }
            Type t = obj.GetType();
            
            //repeat field
            if (obj is IList list)
            {
                AppendLine($"{indent}{fieldName}");
                AppendLine($"{indent}[");
                var indent2 = indent + IndentChar;
                foreach (object v in list)
                {
                    Dump(v,"",indent2,nest+1);
                }
                AppendLine(indent + "]",true);
            }
            else if (t.IsValueType || obj is string || obj is ByteString)
            {
                AppendLine(string.Format("{0}{1}{2}", indent, fieldName, FormatValue(obj)),true);
            }
            else if (lookupObject.ContainsKey(obj))
            {
                AppendLine(string.Format("{0}{1}*REF*", indent, fieldName),true);
            }
            else if (t.IsArray)
            {
                Array a = (Array) obj;
                AppendLine($"{indent}{fieldName}");
                AppendLine($"{indent}[");
                // AppendLine(string.Format("{0}{1} = [", indent, DumpValue(description)));
                var indent2 = indent + IndentChar;
                for (int i = 0; i < a.Length; i++)
                {
                    Dump(a.GetValue(i),"",indent2,nest+1);
                }
                AppendLine(indent + "]",true);
            }
            else if (t.IsClass)
            {
                lookupObject.Add(obj,true);
                if (nest > nesting)
                {
                    AppendLine(string.Format("{0}{1}*MAX NESTING*", indent, fieldName));
                }
                else
                {
                    AppendLine($"{indent}{fieldName}new {t.Name}");
                    AppendLine(indent + "{");
                    string indent2 = indent + IndentChar;
                    
                    var fields = t.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                    if (fields.Length > 0)
                    {
                        foreach (PropertyInfo info in fields)
                        {
                            object value = info.GetGetMethod().Invoke(obj, null);
                            Dump(value, info.Name, indent2, nest + 1);
                        }
                    }
                    
                    AppendLine(indent+"}",true);
                }
            }
            else
            {
                Debug.LogWarning("unsupport type: " + t.FullName);
                AppendLine($"{indent}{fieldName}{obj}",true);
            }
        }
        private static void Dump(object value, string description="", int nesting=10)
        {
            _text.Clear();
            lookupObject.Clear();
            Dumper.nesting = nesting;
            description = string.IsNullOrEmpty(description) ? "var obj" : description;
            Dump(value, description, IndentChar, 1);
        }

        public static string DumpAsString(object obj, string hint = "")
        {
            lock(_text)
            {
                Dump(obj,hint);
                return _text.ToString();
            }
        }
    }
}