using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Diagnostics
{
    public class ProcessManager
    {
        static CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        static Dictionary<String, Task> processMap = new Dictionary<string, Task>();

        public static void StartDotNetProcess(FileInfo processDllInfo, String[] args)
        {
            StartDotNetProcess(processDllInfo, DetermineWorkingDirectory(processDllInfo), args);
        }

        private static DirectoryInfo DetermineWorkingDirectory(FileInfo processDllInfo)
        {
            DirectoryInfo workingDirectory = processDllInfo.Directory;

            while (workingDirectory != null && workingDirectory.Name != "bin")

                workingDirectory = workingDirectory.Parent;

            if (workingDirectory == null)

                workingDirectory = processDllInfo.Directory;

            else

                workingDirectory = workingDirectory.Parent;

            return workingDirectory;
        }

        public static void StartDotNetProcess(FileInfo dllInfo, DirectoryInfo workingDirectory, String[] args)
        {
            processMap.Add(
                dllInfo.FullName,
                Task.Run(() =>
                {
                    var processInfo = new ProcessStartInfo
                    {
                        UseShellExecute = true,
                        ErrorDialog = true,
                        WorkingDirectory = workingDirectory.FullName,
                        FileName = "dotnet.exe",
                        Arguments = dllInfo.FullName + " " + String.Join(" ", args),
                    };

                    Console.WriteLine($"Starting {dllInfo.Name} process ...");

                    using (var process = Process.Start(processInfo))
                    {
                        cancellationTokenSource.Token.Register(() =>
                        {
                            try
                            {
                                if (!process.HasExited)
                                {
                                    Console.WriteLine($"Stopping {process.Id}");

                                    process.Kill();
                                }
                            }
                            catch (InvalidOperationException e) //No process is associated with this object.
                            {
                                Console.WriteLine(e.Message);
                            }
                        });

                        process.WaitForExit();
                    }
                }));
        }

        public static void StopAllProcesses()
        {
            cancellationTokenSource.Cancel();

            Task.WaitAll(processMap.Select(e => e.Value).ToArray());
        }
    }
}
