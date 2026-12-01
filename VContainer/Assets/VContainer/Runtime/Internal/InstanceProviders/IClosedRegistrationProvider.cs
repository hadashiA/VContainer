using System;

namespace VContainer.Internal
{
    interface IClosedRegistrationProvider
    {
        Registration GetClosedRegistration(Type closedInterfaceType, Type[] typeParameters, object key = null);
    }
}
