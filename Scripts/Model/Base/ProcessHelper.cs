using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Path = System.IO.Path;

namespace ETModel
{
    public static class ProcessHelper
    {
        public static Process Run(string exe, string arguments, string workingDirectory = ".", bool waitExit = false)
        {
            Process process = new Process();
            try
            {
                bool redirectStandardOutput = true;
                bool redirectStandardError = true;
                bool useShellExecute = false;
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    redirectStandardOutput = false;
                    redirectStandardError = false;
                    useShellExecute = true;
                }

                if (waitExit)
                {
                    redirectStandardOutput = true;
                    redirectStandardError = true;
                    useShellExecute = false;
                }

                ProcessStartInfo info = new ProcessStartInfo
                {
                    FileName = exe,
                    Arguments = arguments,
                    CreateNoWindow = true,
                    UseShellExecute = useShellExecute,
                    WorkingDirectory = workingDirectory,
                    RedirectStandardOutput = redirectStandardOutput,
                    RedirectStandardError = redirectStandardError,
                };
                process.StartInfo = info;
                process.Start();

                if (waitExit)
                {
                    process.WaitForExit();
                    if (process.ExitCode != 0)
                    {
                        throw new Exception($"{process.StandardOutput.ReadToEnd()} {process.StandardError.ReadToEnd()}");
                    }
                }

                return process;
            }
            catch (Exception e)
            {
                process.Close();
                throw new Exception($"dir: {Path.GetFullPath(workingDirectory)}, command: {exe} {arguments}", e);
            }
        }


        public static void Run(string filePath, bool waitExit)
        {
            Process process = new Process();

            ProcessStartInfo info = new ProcessStartInfo
            {
                FileName = filePath,
                UseShellExecute = true,
                RedirectStandardOutput = false,
                RedirectStandardError = false,
            };
            process.StartInfo = info;
            process.Start();

            //string output = process.StandardOutput.ReadToEnd();
            //UnityEngine.Debug.Log("output:" + output);
            //string error = process.StandardError.ReadToEnd();
            //if (!string.IsNullOrEmpty(error))
            //{
            //    throw new Exception(error);
            //}

            if (waitExit)
            {
                process.WaitForExit();
                process.Close();
            }
        }
    }
}