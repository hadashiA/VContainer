using System;
using System.Collections.Generic;

namespace VContainer.Internal
{
    /// <summary>
    /// Wraps the decorated registration builder so that the decorator and the remaining
    /// contract types (if any) share the same <see cref="Registration"/> instance.
    /// </summary>
    sealed class SharedRegistrationBuilder : RegistrationBuilder
    {
        readonly RegistrationBuilder source;
        readonly object syncRoot = new object();
        Registration registration;

        public SharedRegistrationBuilder(RegistrationBuilder source)
            : base(source.ImplementationType, source.Lifetime)
        {
            this.source = source;
            InterfaceTypes = source.InterfaceTypes;
            Key = source.Key;
        }

        public override Registration Build()
        {
            lock (syncRoot)
            {
                if (registration == null)
                {
                    registration = source.Build();
                }
                return registration;
            }
        }
    }

    sealed class DecoratorRegistrationBuilder : RegistrationBuilder
    {
        readonly SharedRegistrationBuilder inner;
        readonly Type interfaceType;
        readonly Func<object, IObjectResolver, object> factory;

        public DecoratorRegistrationBuilder(
            SharedRegistrationBuilder inner,
            Type interfaceType,
            Type decoratorType,
            Func<object, IObjectResolver, object> factory = null)
            : base(decoratorType, inner.Lifetime)
        {
            this.inner = inner;
            this.interfaceType = interfaceType;
            this.factory = factory;
            InterfaceTypes = new List<Type> { interfaceType };
            Key = inner.Key;
        }

        public override Registration Build()
        {
            var innerRegistration = inner.Build();

            IInstanceProvider provider;
            if (factory != null)
            {
                provider = new FuncInstanceProvider(resolver => factory(resolver.Resolve(innerRegistration), resolver));
            }
            else
            {
                var injector = InjectorCache.GetOrBuild(ImplementationType);
                var parameters = new List<IInjectParameter>
                {
                    new FuncTypedParameter(interfaceType, resolver => resolver.Resolve(innerRegistration))
                };
                if (Parameters != null)
                {
                    parameters.AddRange(Parameters);
                }
                provider = new InstanceProvider(injector, parameters);
            }

            return new Registration(
                ImplementationType,
                Lifetime,
                InterfaceTypes,
                new DecoratorInstanceProvider(interfaceType, innerRegistration, provider),
                Key);
        }

        public static RegistrationBuilder Decorate(
            IContainerBuilder builder,
            Type interfaceType,
            Type decoratorType,
            Func<object, IObjectResolver, object> factory = null)
        {
            // Shared by all decorators so that WithParameter on the returned builder applies to every target.
            var parameters = new List<IInjectParameter>();
            DecoratorRegistrationBuilder last = null;

            var count = builder.Count;
            for (var i = 0; i < count; i++)
            {
                var target = builder[i];
                if (!IsTarget(target, interfaceType))
                {
                    continue;
                }

                if (target.InterfaceTypes == null)
                {
                    target.InterfaceTypes = new List<Type>();
                }
                else
                {
                    target.InterfaceTypes.Remove(interfaceType);
                }

                var shared = target as SharedRegistrationBuilder ?? new SharedRegistrationBuilder(target);
                var decorator = new DecoratorRegistrationBuilder(shared, interfaceType, decoratorType, factory)
                {
                    Parameters = parameters
                };
                builder[i] = decorator;

                // The rest of the contract types continue to resolve the undecorated instance.
                if (shared.InterfaceTypes.Count > 0)
                {
                    builder.Register(shared);
                }
                last = decorator;
            }

            if (last == null)
            {
                throw new VContainerException(interfaceType, $"No registration found to decorate: {interfaceType}");
            }
            return last;
        }

        static bool IsTarget(RegistrationBuilder registrationBuilder, Type interfaceType)
        {
            if (registrationBuilder.InterfaceTypes is List<Type> interfaceTypes)
            {
                return interfaceTypes.Contains(interfaceType);
            }
            return registrationBuilder.ImplementationType == interfaceType;
        }
    }
}
