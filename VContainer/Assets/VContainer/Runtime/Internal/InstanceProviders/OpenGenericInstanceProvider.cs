using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using TypeParametersKey = VContainer.Internal.OpenGenericTypeParametersKey;

namespace VContainer.Internal
{
    public class OpenGenericInstanceProvider : IInstanceProvider, IClosedRegistrationProvider
    {
        readonly Lifetime lifetime;
        readonly Type implementationType;
        readonly IReadOnlyList<IInjectParameter> customParameters;

        readonly ConcurrentDictionary<TypeParametersKey, Registration> constructedRegistrations = new ConcurrentDictionary<TypeParametersKey, Registration>();
        readonly Func<TypeParametersKey, Registration> createRegistrationFunc;

        public OpenGenericInstanceProvider(Type implementationType, Lifetime lifetime, List<IInjectParameter> injectParameters)
        {
            this.implementationType = implementationType;
            this.lifetime = lifetime;
            customParameters = injectParameters;
            createRegistrationFunc = CreateRegistration;
        }

        public Registration GetClosedRegistration(Type closedInterfaceType, Type[] typeParameters, object key = null)
        {
            var typeParametersKey = new TypeParametersKey(typeParameters, key);
            return constructedRegistrations.GetOrAdd(typeParametersKey, createRegistrationFunc);
        }

        Registration CreateRegistration(TypeParametersKey key)
        {
            var newType = implementationType.MakeGenericType(key.TypeParameters);
            var injector = InjectorCache.GetOrBuild(newType);
            var spawner = new InstanceProvider(injector, customParameters);
            return new Registration(newType, lifetime, new List<Type>(1) { newType }, spawner, key.Key);
        }

        public object SpawnInstance(IObjectResolver resolver)
        {
            throw new InvalidOperationException();
        }
   }
}