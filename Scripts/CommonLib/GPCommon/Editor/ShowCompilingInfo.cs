using System.IO;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;

namespace GPCommon
{
    [InitializeOnLoad]
    public static class ShowCompilingInfo
    {
        public static double LastComplingBeginTime
        {
            get
            {
                var s = EditorPrefs.GetString("LastComplingBeginTime");
                return s.IsNullOrEmpty() ? 0d : double.Parse(s);
            }
            private set { EditorPrefs.SetString("LastComplingBeginTime", value.ToString()); }
        }

        static ShowCompilingInfo()
        {
            CompilationPipeline.assemblyCompilationStarted += assemblyCompilationStarted;
            CompilationPipeline.assemblyCompilationFinished += assemblyCompilationFinished;
        }

        private static void assemblyCompilationFinished(string s, CompilerMessage[] m)
        {
            if (File.Exists(s))
            {
                var elapsed = DateTimeUtils.NowDateTimestampInSec - LastComplingBeginTime;
                var color = "white";
                if (elapsed > 3)
                    color = "yellow";
                else if (elapsed > 10)
                    color = "red";

                var file = new FileInfo(s);
                Debug.Log($"{s} {file.Length.ToSizeSuffix()} cost: {elapsed.ToString("n1").Colored(color)}s");
            }
            else
            {
                Debug.LogError($"{s} not exist!");
            }
        }

        private static void assemblyCompilationStarted(string s)
        {
            LastComplingBeginTime = DateTimeUtils.NowDateTimestampInSec;
        }
    }
}