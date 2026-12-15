using System;
using System.Collections.Generic;

namespace VContainer.Internal
{
    public class OpenGenericFuncRegistrationBuilder : RegistrationBuilder
    {
        readonly Func<IObjectResolver, Type[], object> factory;

        public OpenGenericFuncRegistrationBuilder(
            Type openGenericType,
            Func<IObjectResolver, Type[], object> factory,
            Lifetime lifetime,
            int typeParameterCount) : base(openGenericType, lifetime)
        {
            if (!openGenericType.IsGenericType || openGenericType.IsConstructedGenericType)
                throw new VContainerException(openGenericType, "Type is not open generic type.");

            var actualTypeParameterCount = openGenericType.GetGenericArguments().Length;
            if (actualTypeParameterCount != typeParameterCount)
                throw new VContainerException(openGenericType,
                    $"The factory receives {typeParameterCount} type parameter(s), but {openGenericType} has {actualTypeParameterCount}.");

            this.factory = factory;
        }

        public override Registration Build()
        {
            var provider = new OpenGenericFuncInstanceProvider(ImplementationType, Lifetime, factory);
            return new Registration(ImplementationType, Lifetime, InterfaceTypes, provider, Key);
        }

        public override RegistrationBuilder AsImplementedInterfaces()
        {
            if (InterfaceTypes == null)
                InterfaceTypes = new List<Type>();
            foreach (var i in ImplementationType.GetInterfaces())
            {
                if (!i.IsGenericType)
                    continue;

                var def = i.GetGenericTypeDefinition();
                if (!InterfaceTypes.Contains(def))
                    InterfaceTypes.Add(def);
            }
            return this;
        }

        protected override void AddInterfaceType(Type interfaceType)
        {
            if (interfaceType.IsConstructedGenericType)
                throw new VContainerException(interfaceType, "Type is not open generic type.");

            foreach (var i in ImplementationType.GetInterfaces())
            {
                if (!i.IsGenericType || i.GetGenericTypeDefinition() != interfaceType)
                    continue;

                if (InterfaceTypes == null)
                    InterfaceTypes = new List<Type>();

                if (!InterfaceTypes.Contains(interfaceType))
                    InterfaceTypes.Add(interfaceType);

                return;
            }

            base.AddInterfaceType(interfaceType);
        }
    }
}