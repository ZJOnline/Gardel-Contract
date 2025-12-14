using System;
using UnityEngine;

// Container for a simple debug entry
namespace IngameDebugConsole
{
    public class DebugLogEntry : System.IEquatable<DebugLogEntry>
    {
        private const int HASH_NOT_CALCULATED = -623218;

        public string logString;
        public string stackTrace;
        public LogType logType;

        private string completeLog = null;

        // Sprite to show with this entry
        public Sprite logTypeSpriteRepresentation;

        // Collapsed count
        public int count;

        private int hashValue = HASH_NOT_CALCULATED;

        public DebugLogEntry(string logString, string stackTrace, Sprite sprite, LogType logType)
        {
            this.logString = logString;
            this.stackTrace = stackTrace;
            this.logType = logType;

            logTypeSpriteRepresentation = sprite;

            count = 1;
        }

        // Check if two entries have the same origin
        public bool Equals(DebugLogEntry other)
        {
            return this.logString == other.logString && this.stackTrace == other.stackTrace;
        }

        // Return a string containing complete information about this debug entry
        public override string ToString()
        {
            if (completeLog == null)
                completeLog = string.Concat(logString, "\n", stackTrace);

            return completeLog;
        }

        public string ToStringForRemote()
        {
            var s = logType != LogType.Log ? stackTrace : "";
            return $"[{logType}] {DateTime.Now:HH时mm分ss秒 fff} :{logString} \n {s}";
        }

        // Credit: https://stackoverflow.com/a/19250516/2373034
        public override int GetHashCode()
        {
            if (hashValue == HASH_NOT_CALCULATED)
            {
                unchecked
                {
                    hashValue = 17;
                    hashValue = hashValue * 23 + logString == null ? 0 : logString.GetHashCode();
                    hashValue = hashValue * 23 + stackTrace == null ? 0 : stackTrace.GetHashCode();
                }
            }

            return hashValue;
        }
    }
}