using System;
using System.Runtime.CompilerServices;

namespace VContainer.Internal
{
    sealed class DecoratorInstanceProvider : IInstanceProvider
    {
        public readonly Type InterfaceType;
        public readonly Registration InnerRegistration;

        readonly IInstanceProvider decoratorProvider;

        public DecoratorInstanceProvider(Type interfaceType, Registration innerRegistration, IInstanceProvider decoratorProvider)
        {
            InterfaceType = interfaceType;
            InnerRegistration = innerRegistration;
            this.decoratorProvider = decoratorProvider;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object SpawnInstance(IObjectResolver resolver) => decoratorProvider.SpawnInstance(resolver);
    }
}
