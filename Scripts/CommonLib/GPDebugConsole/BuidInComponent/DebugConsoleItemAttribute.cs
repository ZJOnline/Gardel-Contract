using System;

namespace GPCommon
{
    public class DebugConsoleItemAttribute : Attribute
    {
        /// <summary>
        /// Preset command will display a button in console
        /// </summary>
        public bool IsPreset { get; }

        /// <summary>
        /// Parse multiple parameters as a single string
        /// </summary>
        public bool IsListString { get; }

        public string Info { get; }

        public DebugConsoleItemAttribute(string info = null, bool isPreset = false, bool isListString = false)
        {
            Info = info;
            IsPreset = isPreset;
            IsListString = isListString;
        }
    }
}