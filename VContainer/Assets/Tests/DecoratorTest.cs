using System;
using System.Collections.Generic;
using NUnit.Framework;
using VContainer.Internal;

namespace VContainer.Tests
{
    interface IDecoratedService
    {
        IDecoratedService Inner { get; }
    }

    interface IDecoratedOtherService
    {
    }

    class DecoratedService : IDecoratedService, IDecoratedOtherService, IDisposable
    {
        public IDecoratedService Inner => null;
        public bool Disposed { get; private set; }
        public void Dispose() => Disposed = true;
    }

    class DecoratedService2 : IDecoratedService
    {
        public IDecoratedService Inner => null;
    }

    class ServiceDecorator1 : IDecoratedService
    {
        public IDecoratedService Inner { get; }

        public ServiceDecorator1(IDecoratedService inner)
        {
            Inner = inner;
        }
    }

    class ServiceDecorator2 : IDecoratedService
    {
        public IDecoratedService Inner { get; }

        public ServiceDecorator2(IDecoratedService inner)
        {
            Inner = inner;
        }
    }

    class ServiceDecoratorWithDependency : IDecoratedService
    {
        public IDecoratedService Inner { get; }
        public I2 Dependency { get; }
        public int Param { get; }

        public ServiceDecoratorWithDependency(I2 dependency, IDecoratedService inner, int param)
        {
            Inner = inner;
            Dependency = dependency;
            Param = param;
        }
    }

    class ServiceDecoratorWithMethodInjection : IDecoratedService
    {
        public IDecoratedService Inner { get; private set; }

        [Inject]
        public void Construct(IDecoratedService inner)
        {
            Inner = inner;
        }
    }

    class DecoratedServiceConsumer
    {
        public IDecoratedService Service { get; }

        public DecoratedServiceConsumer(IDecoratedService service)
        {
            Service = service;
        }
    }

    class DecoratorCircularDependency
    {
        public DecoratorCircularDependency(IDecoratedService service)
        {
        }
    }

    class ServiceDecoratorWithCircularDependency : IDecoratedService
    {
        public IDecoratedService Inner { get; }

        public ServiceDecoratorWithCircularDependency(IDecoratedService inner, DecoratorCircularDependency dependency)
        {
            Inner = inner;
        }
    }

    class ConcreteDecoratedService
    {
        public virtual ConcreteDecoratedService Inner => null;
    }

    class ConcreteServiceDecorator : ConcreteDecoratedService
    {
        public override ConcreteDecoratedService Inner { get; }

        public ConcreteServiceDecorator(ConcreteDecoratedService inner)
        {
            Inner = inner;
        }
    }

    [TestFixture]
    public class DecoratorTest
    {
        [Test]
        public void Decorate()
        {
            var builder = new ContainerBuilder();
            builder.Register<IDecoratedService, DecoratedService>(Lifetime.Singleton);
            builder.RegisterDecorator<IDecoratedService, ServiceDecorator1>();

            var container = builder.Build();
            var instance = container.Resolve<IDecoratedService>();
            Assert.That(instance, Is.TypeOf<ServiceDecorator1>());
            Assert.That(instance.Inner, Is.TypeOf<DecoratedService>());
        }

        [Test]
        public void DecorateMultipleTimes()
        {
            var builder = new ContainerBuilder();
            builder.Register<IDecoratedService, DecoratedService>(Lifetime.Singleton);
            builder.RegisterDecorator<IDecoratedService, ServiceDecorator1>();
            builder.RegisterDecorator<IDecoratedService, ServiceDecorator2>();

            var container = builder.Build();
            var instance = container.Resolve<IDecoratedService>();
            Assert.That(instance, Is.TypeOf<ServiceDecorator2>());
            Assert.That(instance.Inner, Is.TypeOf<ServiceDecorator1>());
            Assert.That(instance.Inner.Inner, Is.TypeOf<DecoratedService>());
        }

        [Test]
        public void DecorateWithSameDecoratorTwice()
        {
            var builder = new ContainerBuilder();
            builder.Register<IDecoratedService, DecoratedService>(Lifetime.Singleton);
            builder.RegisterDecorator<IDecoratedService, ServiceDecorator1>();
            builder.RegisterDecorator<IDecoratedService, ServiceDecorator1>();

            var container = builder.Build();
            var instance = container.Resolve<IDecoratedService>();
            Assert.That(instance, Is.TypeOf<ServiceDecorator1>());
            Assert.That(instance.Inner, Is.TypeOf<ServiceDecorator1>());
            Assert.That(instance.Inner.Inner, Is.TypeOf<DecoratedService>());
        }

        [Test]
        [TestCase(Lifetime.Singleton)]
        [TestCase(Lifetime.Scoped)]
        public void DecorateSharedLifetime(Lifetime lifetime)
        {
            var builder = new ContainerBuilder();
            builder.Register<IDecoratedService, DecoratedService>(lifetime);
            builder.RegisterDecorator<IDecoratedService, ServiceDecorator1>();

            var container = builder.Build();
            var a = container.Resolve<IDecoratedService>();
            var b = container.Resolve<IDecoratedService>();
            Assert.That(a, Is.SameAs(b));
            Assert.That(a.Inner, Is.SameAs(b.Inner));
        }

        [Test]
        public void DecorateTransient()
        {
            var builder = new ContainerBuilder();
            builder.Register<IDecoratedService, DecoratedService>(Lifetime.Transient);
            builder.RegisterDecorator<IDecoratedService, ServiceDecorator1>();

            var container = builder.Build();
            var a = container.Resolve<IDecoratedService>();
            var b = container.Resolve<IDecoratedService>();
            Assert.That(a, Is.Not.SameAs(b));
            Assert.That(a.Inner, Is.Not.SameAs(b.Inner));
        }

        [Test]
        public void DecorateScopedInChildScope()
        {
            var builder = new ContainerBuilder();
            builder.Register<IDecoratedService, DecoratedService>(Lifetime.Scoped);
            builder.RegisterDecorator<IDecoratedService, ServiceDecorator1>();

            var container = builder.Build();
            var parentInstance = container.Resolve<IDecoratedService>();

            var scope = container.CreateScope();
            var childInstance = scope.Resolve<IDecoratedService>();
            Assert.That(childInstance, Is.TypeOf<ServiceDecorator1>());
            Assert.That(childInstance, Is.Not.SameAs(parentInstance));
            Assert.That(childInstance.Inner, Is.Not.SameAs(parentInstance.Inner));
            Assert.That(scope.Resolve<IDecoratedService>(), Is.SameAs(childInstance));
        }

        [Test]
        public void DecorateRegistrationInScope()
        {
            var builder = new ContainerBuilder();
            var container = builder.Build();

            var scope = container.CreateScope(childBuilder =>
            {
                childBuilder.Register<IDecoratedService, DecoratedService>(Lifetime.Scoped);
                childBuilder.RegisterDecorator<IDecoratedService, ServiceDecorator1>();
            });
            var instance = scope.Resolve<IDecoratedService>();
            Assert.That(instance, Is.TypeOf<ServiceDecorator1>());
            Assert.That(instance.Inner, Is.TypeOf<DecoratedService>());
        }

        [Test]
        public void DecorateKeepsOtherInterfaces()
        {
            var builder = new ContainerBuilder();
            builder.Register<DecoratedService>(Lifetime.Singleton)
                .As<IDecoratedService, IDecoratedOtherService>()
                .AsSelf();
            builder.RegisterDecorator<IDecoratedService, ServiceDecorator1>();

            var container = builder.Build();
            var decorated = container.Resolve<IDecoratedService>();
            var other = container.Resolve<IDecoratedOtherService>();
            var self = container.Resolve<DecoratedService>();

            Assert.That(decorated, Is.TypeOf<ServiceDecorator1>());
            Assert.That(other, Is.TypeOf<DecoratedService>());
            Assert.That(decorated.Inner, Is.SameAs(other));
            Assert.That(self, Is.SameAs(other));
        }

        [Test]
        public void DecorateImplementationType()
        {
            var builder = new ContainerBuilder();
            builder.Register<ConcreteDecoratedService>(Lifetime.Singleton);
            builder.RegisterDecorator<ConcreteDecoratedService, ConcreteServiceDecorator>();

            var container = builder.Build();
            var instance = container.Resolve<ConcreteDecoratedService>();
            Assert.That(instance, Is.TypeOf<ConcreteServiceDecorator>());
            Assert.That(instance.Inner, Is.TypeOf<ConcreteDecoratedService>());
        }

        [Test]
        public void DecorateInstance()
        {
            var original = new DecoratedService();

            var builder = new ContainerBuilder();
            builder.RegisterInstance<IDecoratedService>(original);
            builder.RegisterDecorator<IDecoratedService, ServiceDecorator1>();

            var container = builder.Build();
            var instance = container.Resolve<IDecoratedService>();
            Assert.That(instance, Is.TypeOf<ServiceDecorator1>());
            Assert.That(instance.Inner, Is.SameAs(original));
        }

        [Test]
        public void DecorateCollection()
        {
            var builder = new ContainerBuilder();
            builder.Register<IDecoratedService, DecoratedService>(Lifetime.Singleton);
            builder.Register<IDecoratedService, DecoratedService2>(Lifetime.Singleton);
            builder.RegisterDecorator<IDecoratedService, ServiceDecorator1>();

            var container = builder.Build();
            var instances = container.Resolve<IReadOnlyList<IDecoratedService>>();
            Assert.That(instances.Count, Is.EqualTo(2));
            Assert.That(instances[0], Is.TypeOf<ServiceDecorator1>());
            Assert.That(instances[0].Inner, Is.TypeOf<DecoratedService>());
            Assert.That(instances[1], Is.TypeOf<ServiceDecorator1>());
            Assert.That(instances[1].Inner, Is.TypeOf<DecoratedService2>());

            // The last registration wins, as usual.
            var single = container.Resolve<IDecoratedService>();
            Assert.That(single, Is.SameAs(instances[1]));
        }

        [Test]
        public void DecorateKeyed()
        {
            var builder = new ContainerBuilder();
            builder.Register<IDecoratedService, DecoratedService>(Lifetime.Singleton).Keyed("a");
            builder.Register<IDecoratedService, DecoratedService2>(Lifetime.Singleton).Keyed("b");
            builder.RegisterDecorator<IDecoratedService, ServiceDecorator1>();

            var container = builder.Build();
            var a = container.Resolve<IDecoratedService>("a");
            var b = container.Resolve<IDecoratedService>("b");
            Assert.That(a, Is.TypeOf<ServiceDecorator1>());
            Assert.That(a.Inner, Is.TypeOf<DecoratedService>());
            Assert.That(b, Is.TypeOf<ServiceDecorator1>());
            Assert.That(b.Inner, Is.TypeOf<DecoratedService2>());
        }

        [Test]
        public void DecorateWithDependencyAndParameter()
        {
            var builder = new ContainerBuilder();
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Singleton);
            builder.Register<IDecoratedService, DecoratedService>(Lifetime.Singleton);
            builder.RegisterDecorator<IDecoratedService, ServiceDecoratorWithDependency>()
                .WithParameter("param", 123);

            var container = builder.Build();
            var instance = (ServiceDecoratorWithDependency)container.Resolve<IDecoratedService>();
            Assert.That(instance.Inner, Is.TypeOf<DecoratedService>());
            Assert.That(instance.Dependency, Is.TypeOf<NoDependencyServiceA>());
            Assert.That(instance.Param, Is.EqualTo(123));
        }

        [Test]
        public void DecorateWithMethodInjection()
        {
            var builder = new ContainerBuilder();
            builder.Register<IDecoratedService, DecoratedService>(Lifetime.Singleton);
            builder.RegisterDecorator<IDecoratedService, ServiceDecoratorWithMethodInjection>();

            var container = builder.Build();
            var instance = container.Resolve<IDecoratedService>();
            Assert.That(instance, Is.TypeOf<ServiceDecoratorWithMethodInjection>());
            Assert.That(instance.Inner, Is.TypeOf<DecoratedService>());
        }

        [Test]
        public void DecorateWithFactory()
        {
            var builder = new ContainerBuilder();
            builder.Register<IDecoratedService, DecoratedService>(Lifetime.Singleton);
            builder.RegisterDecorator<IDecoratedService, ServiceDecorator1>((inner, resolver) => new ServiceDecorator1(inner));

            var container = builder.Build();
            var instance = container.Resolve<IDecoratedService>();
            Assert.That(instance, Is.TypeOf<ServiceDecorator1>());
            Assert.That(instance.Inner, Is.TypeOf<DecoratedService>());
            Assert.That(container.Resolve<IDecoratedService>(), Is.SameAs(instance));
        }

        [Test]
        public void ConsumerReceivesDecorated()
        {
            var builder = new ContainerBuilder();
            builder.Register<IDecoratedService, DecoratedService>(Lifetime.Singleton);
            builder.Register<DecoratedServiceConsumer>(Lifetime.Transient);
            builder.RegisterDecorator<IDecoratedService, ServiceDecorator1>();

            var container = builder.Build();
            var consumer = container.Resolve<DecoratedServiceConsumer>();
            Assert.That(consumer.Service, Is.TypeOf<ServiceDecorator1>());
        }

        [Test]
        public void DisposeDecoratedSingleton()
        {
            var builder = new ContainerBuilder();
            builder.Register<IDecoratedService, DecoratedService>(Lifetime.Singleton);
            builder.RegisterDecorator<IDecoratedService, ServiceDecorator1>();

            var container = builder.Build();
            var inner = (DecoratedService)container.Resolve<IDecoratedService>().Inner;
            container.Dispose();
            Assert.That(inner.Disposed, Is.True);
        }

        [Test]
        public void CircularDependencyThroughDecorator()
        {
            var builder = new ContainerBuilder();
            builder.Register<IDecoratedService, DecoratedService>(Lifetime.Transient);
            builder.Register<DecoratorCircularDependency>(Lifetime.Transient);
            builder.RegisterDecorator<IDecoratedService, ServiceDecoratorWithCircularDependency>();

            var injector = InjectorCache.GetOrBuild(typeof(ServiceDecoratorWithCircularDependency));

            // Only reflection mode can detect circular dependency errors at runtime.
            if (injector is ReflectionInjector)
            {
                Assert.Throws<VContainerException>(() => builder.Build());
            }
        }

        [Test]
        public void DecorateNotRegistered()
        {
            var builder = new ContainerBuilder();
            Assert.Throws<VContainerException>(() => builder.RegisterDecorator<IDecoratedService, ServiceDecorator1>());
        }
    }
}
