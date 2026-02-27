using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace AutoRefillSystem
{
    public class SimpleInjectorDependencyResolver : IDependencyResolver
    {
        private readonly Dictionary<Type, Func<object>> _registrations = new Dictionary<Type, Func<object>>();

        public void Register<TInterface>(Func<object> creator) where TInterface : class
        {
            _registrations[typeof(TInterface)] = creator;
        }

        public void Register<TInterface, TImplementation>()
            where TInterface : class
            where TImplementation : class, TInterface, new()
        {
            _registrations[typeof(TInterface)] = () => new TImplementation();
        }

        public object GetService(Type serviceType)
        {
            if (_registrations.ContainsKey(serviceType))
            {
                return _registrations[serviceType]();
            }

            if (!serviceType.IsAbstract && !serviceType.IsInterface)
            {
                try { return Activator.CreateInstance(serviceType); }
                catch { return null; }
            }

            return null;
        }

        public IEnumerable<object> GetServices(Type serviceType)
        {
            if (_registrations.ContainsKey(serviceType))
                yield return _registrations[serviceType]();
        }
    }
}
