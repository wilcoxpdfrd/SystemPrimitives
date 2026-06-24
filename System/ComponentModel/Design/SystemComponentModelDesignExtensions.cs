using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace System.ComponentModel.Design
{
    public static class SystemComponentModelDesignExtensions
    {
        public static void AddService<TService>(this IServiceContainer serviceContainer, TService service)
        {
            serviceContainer.AddService(typeof(TService), service);
        }

        public static void AddService<TService>(this IServiceContainer serviceContainer, TService service, bool promote)
        {
            serviceContainer.AddService(typeof(TService), service, promote);
        }
    }
}
