using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace AllVerge.SystemPrimitives.Runtime
{
    public class RuntimeInfo
    {
        public enum OSTypes
        {
            Other,
            Linux,
            OSX,
            Windows
        }

        public static FrameworkDescription DotNetCore2 = new FrameworkDescription(".NET Core 2.0.0");
        public static FrameworkDescription DotNetCore3 = new FrameworkDescription(".NET Core 3.0.0");

        public struct FrameworkDescription 
        {
            private string framework;
            private Version version;

            public FrameworkDescription(string frameworkDescription)
            {
                //".NET Core 3.1.3"
                string[] segments = frameworkDescription.Split(' ');

                this.framework = String.Join(" ", segments.Take(segments.Length - 1));
                this.version = new Version(segments.Last());
                this.IsDotNetCore = framework.StartsWith(".NET Core", StringComparison.OrdinalIgnoreCase);
            }

            public Version Version { get => version; private set => version = value; }
            public string Framework { get => framework; private set => framework = value; }
            public bool IsDotNetCore { get; }

            public bool IsAtLeast(FrameworkDescription other)
            {
                if (this.Framework == other.Framework)
                {
                    return this.Version.CompareTo(other.Version) >= 0;
                }

                return false;
            }
        }

        static RuntimeInfo()
        {
            Framework = new FrameworkDescription(RuntimeInformation.FrameworkDescription);

            //CoreAssemblyName = typeof(System.String).Assembly.FullName;

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                OS = OSTypes.Windows;
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                OS = OSTypes.Linux;
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                OS = OSTypes.OSX;
            else
                OS = OSTypes.Other;
        }

        public static FrameworkDescription Framework { get; private set; }
        //public static String CoreAssemblyName { get; private set; }
        public static OSTypes OS { get; private set; }
    }
}
