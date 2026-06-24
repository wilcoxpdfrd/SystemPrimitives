using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace AllVerge.SystemPrimitives.Diagnostics
{
    public static class DiagnosticHelper
    {
        private static ExceptionHelper exceptionHelper = null;
        private static object lockObject = new object();

        public static ExceptionHelper ExceptionHelper { 
            get
            {
                return DiagnosticHelper.exceptionHelper ?? GetExceptionUtility();
            }
        }

        private static ExceptionHelper GetExceptionUtility()
        {
            lock (DiagnosticHelper.lockObject)
            {
                if (DiagnosticHelper.exceptionHelper == null)
                {
                    DiagnosticHelper.exceptionHelper = new ExceptionHelper();
                }
            }
            return DiagnosticHelper.exceptionHelper;
        }
    }

    public class ExceptionHelper
    {
        internal ExceptionHelper() { }

        public T ThrowHelperError<T>(T exception) where T : Exception 
        {
            return exception;
        }

        public ArgumentNullException ThrowHelperArgumentNull(string paramName)
        {
            return ThrowHelperError(new ArgumentNullException(paramName));
        }
    }

}
