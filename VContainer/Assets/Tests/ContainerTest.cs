using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using VContainer.Internal;

namespace VContainer.Tests
{
    [TestFixture]
    public class ContainerTest
    {
        [Test]
        public void ResolveTransient()
        {
            var builder = new ContainerBuilder();
            builder.Register<NoDependencyServiceA>(Lifetime.Transient);

            var container = builder.Build();
            var obj1 = container.Resolve<NoDependencyServiceA>();
            var obj2 = container.Resolve<NoDependencyServiceA>();

            Assert.That(obj1, Is.TypeOf<NoDependencyServiceA>());
            Assert.That(obj2, Is.TypeOf<NoDependencyServiceA>());
            Assert.That(obj1, Is.Not.EqualTo(obj2));
        }

        [Test]
        public void ResolveSingleton()
        {
            var builder = new ContainerBuilder();
            builder.Register<NoDependencyServiceA>(Lifetime.Singleton);

            var container = builder.Build();
            var obj1 = container.Resolve<NoDependencyServiceA>();
            var obj2 = container.Resolve<NoDependencyServiceA>();

            Assert.That(obj1, Is.TypeOf<NoDependencyServiceA>());
            Assert.That(obj2, Is.TypeOf<NoDependencyServiceA>());
            Assert.That(obj1, Is.EqualTo(obj2));
        }

        [Test]
        public void ResolveScoped()
        {
            var builder = new ContainerBuilder();
            builder.Register<DisposableServiceA>(Lifetime.Scoped);

            var container = builder.Build();
            var obj1 = container.Resolve<DisposableServiceA>();
            var obj2 = container.Resolve<DisposableServiceA>();

            Assert.That(obj1, Is.TypeOf<DisposableServiceA>());
            Assert.That(obj2, Is.TypeOf<DisposableServiceA>());
            Assert.That(obj1, Is.EqualTo(obj2));

            container.Dispose();

            Assert.That(obj1.Disposed, Is.True);
        }

        [Test]
        public void ResolveAsInterfaces()
        {
            var builder = new ContainerBuilder();
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Singleton);
            builder.Register<MultipleInterfaceServiceA>(Lifetime.Singleton)
                .As<I1>()
                .As<I3>();

            var container = builder.Build();

            var obj1 = container.Resolve<I1>();
            var obj2 = container.Resolve<I2>();
            var obj3 = container.Resolve<I3>();

            Assert.That(obj1, Is.InstanceOf<I1>());
            Assert.That(obj2, Is.InstanceOf<I2>());
            Assert.That(obj3, Is.InstanceOf<I3>());
            Assert.That(obj1, Is.EqualTo(obj3));
            Assert.Throws<VContainerException>(() => container.Resolve<MultipleInterfaceServiceA>());
        }

        [Test]
        public void ResolveAsInterfacesAndSelf()
        {
            var builder = new ContainerBuilder();
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Singleton);
            builder.Register<MultipleInterfaceServiceA>(Lifetime.Singleton)
                .AsSelf()
                .As<I1>()
                .As<I3>();

            var container = builder.Build();

            var obj1 = container.Resolve<I1>();
            var obj2 = container.Resolve<I2>();
            var obj3 = container.Resolve<I3>();
            var obj4 = container.Resolve<MultipleInterfaceServiceA>();

            Assert.That(obj1, Is.InstanceOf<I1>());
            Assert.That(obj2, Is.InstanceOf<I2>());
            Assert.That(obj3, Is.InstanceOf<I3>());
            Assert.That(obj4, Is.InstanceOf<MultipleInterfaceServiceA>());
            Assert.That(obj4, Is.EqualTo(obj1));
            Assert.That(obj4, Is.EqualTo(obj3));
        }

        [Test]
        public void ResolveDependencies()
        {
            var builder = new ContainerBuilder();
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Singleton);
            builder.Register<I3, NoDependencyServiceB>(Lifetime.Singleton);
            builder.Register<I4, ServiceA>(Lifetime.Singleton);
            builder.Register<I5, ServiceB>(Lifetime.Singleton);
            builder.Register<I6, ServiceC>(Lifetime.Singleton);

            var container = builder.Build();

            var obj2 = container.Resolve<I2>();
            var obj3 = container.Resolve<I3>();
            var obj4 = container.Resolve<I4>();
            var obj5 = container.Resolve<I5>();
            var obj6 = container.Resolve<I6>();

            Assert.That(obj2, Is.InstanceOf<I2>());
            Assert.That(obj3, Is.InstanceOf<I3>());
            Assert.That(obj4, Is.InstanceOf<I4>());
            Assert.That(obj5, Is.InstanceOf<I5>());
            Assert.That(obj6, Is.InstanceOf<I6>());
        }

        [Test]
        public void ResolveAllInjectableFeatures()
        {
            var builder = new ContainerBuilder();
            builder.Register<I1, AllInjectionFeatureService>(Lifetime.Singleton);
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Singleton);
            builder.Register<I3, NoDependencyServiceB>(Lifetime.Singleton);
            builder.Register<I4, ServiceA>(Lifetime.Singleton);
            builder.Register<I5, ServiceB>(Lifetime.Singleton);
            builder.Register<I6, ServiceC>(Lifetime.Singleton);
            builder.Register<I7, ServiceD>(Lifetime.Singleton);

            var container = builder.Build();

            var obj1 = container.Resolve<I1>();
            var obj2 = container.Resolve<I2>();
            var obj3 = container.Resolve<I3>();
            var obj4 = container.Resolve<I4>();
            var obj5 = container.Resolve<I5>();
            var obj6 = container.Resolve<I6>();
            var obj7 = container.Resolve<I7>();

            Assert.That(obj1, Is.InstanceOf<I1>());
            Assert.That(obj2, Is.InstanceOf<I2>());
            Assert.That(obj3, Is.InstanceOf<I3>());
            Assert.That(obj4, Is.InstanceOf<I4>());
            Assert.That(obj5, Is.InstanceOf<I5>());
            Assert.That(obj6, Is.InstanceOf<I6>());
            Assert.That(obj7, Is.InstanceOf<I7>());

            Assert.That(((AllInjectionFeatureService)obj1).ConstructorCalled, Is.True);
            Assert.That(((AllInjectionFeatureService)obj1).Method1Called, Is.True);
            Assert.That(((AllInjectionFeatureService)obj1).Method2Called, Is.True);
            Assert.That(((AllInjectionFeatureService)obj1).MethodCalledAfterFieldInjected, Is.True);
            Assert.That(((AllInjectionFeatureService)obj1).MethodCalledAfterPropertyInjected, Is.True);
            Assert.That(((AllInjectionFeatureService)obj1).GetPrivateProperty(), Is.InstanceOf<I2>());
            Assert.That(((AllInjectionFeatureService)obj1).PublicPropertyInjectable, Is.InstanceOf<I3>());
            Assert.That(((AllInjectionFeatureService)obj1).GetPrivateFieldInjectable(), Is.InstanceOf<I4>());
            Assert.That(((AllInjectionFeatureService)obj1).PublicFieldInjectable, Is.InstanceOf<I5>());
            Assert.That(((AllInjectionFeatureService)obj1).FromConstructor1, Is.InstanceOf<I6>());
            Assert.That(((AllInjectionFeatureService)obj1).FromConstructor2, Is.InstanceOf<I7>());
        }

        [Test]
        public void ResolveCollection()
        {
            var builder = new ContainerBuilder();
            builder.Register<I1, MultipleInterfaceServiceA>(Lifetime.Singleton);
            builder.Register<I1, MultipleInterfaceServiceB>(Lifetime.Transient);

            var container = builder.Build();
            var enumerable = container.Resolve<IEnumerable<I1>>();
            var e0 = enumerable.ElementAt(0);
            var e1 = enumerable.ElementAt(1);
            Assert.That(e0, Is.TypeOf<MultipleInterfaceServiceA>());
            Assert.That(e1, Is.TypeOf<MultipleInterfaceServiceB>());

            var list = container.Resolve<IReadOnlyList<I1>>();
            Assert.That(list[0], Is.TypeOf<MultipleInterfaceServiceA>());
            Assert.That(list[1], Is.TypeOf<MultipleInterfaceServiceB>());

            // Singleton
            Assert.That(list[0], Is.EqualTo(e0));

            // Empty
            var empty = container.Resolve<IEnumerable<I7>>();
            Assert.That(empty, Is.Empty);
        }

        [Test]
        public void ResolveLastOneWhenConflicted()
        {
            var builder = new ContainerBuilder();
            builder.Register<I1, MultipleInterfaceServiceA>(Lifetime.Transient);
            builder.Register<I1, MultipleInterfaceServiceB>(Lifetime.Transient);

            builder.Register<I3, MultipleInterfaceServiceB>(Lifetime.Transient);
            builder.Register<I3, MultipleInterfaceServiceA>(Lifetime.Transient);
            builder.Register<I3, MultipleInterfaceServiceB>(Lifetime.Transient);

            var container = builder.Build();
            var i1 = container.Resolve<I1>();
            var i3 = container.Resolve<I3>();
            Assert.That(i1, Is.InstanceOf<MultipleInterfaceServiceB>());
            Assert.That(i3, Is.InstanceOf<MultipleInterfaceServiceB>());
        }

        [Test]
        public void ResolveOnceAsCollection()
        {
            var builder = new ContainerBuilder();
            builder.Register<I1, MultipleInterfaceServiceA>(Lifetime.Singleton);

            var container = builder.Build();
            var enumerable = container.Resolve<IEnumerable<I1>>();
            var e0 = enumerable.ElementAt(0);
            Assert.That(e0, Is.TypeOf<MultipleInterfaceServiceA>());
            Assert.That(enumerable.Count(), Is.EqualTo(1));

            var list = container.Resolve<IReadOnlyList<I1>>();
            Assert.That(list[0], Is.TypeOf<MultipleInterfaceServiceA>());
            Assert.That(list.Count, Is.EqualTo(1));
        }

        [Test]
        public void ResolveGenerics()
        {
            var builder = new ContainerBuilder();
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Singleton);
            builder.Register<GenericsService<I2>>(Lifetime.Singleton);
            builder.Register<GenericsArgumentService>(Lifetime.Singleton);

            var container = builder.Build();

            var resolved = container.Resolve<GenericsArgumentService>();
            Assert.That(resolved.GenericsService, Is.InstanceOf<GenericsService<I2>>());
            Assert.That(resolved.GenericsService.ParameterService, Is.InstanceOf<NoDependencyServiceA>());
        }

        [Test]
        public void ResolveOpenGeneric()
        {
            var builder = new ContainerBuilder();

            builder.Register<I2, NoDependencyServiceA>(Lifetime.Transient).AsSelf();
            builder.Register(typeof(GenericsService<>), Lifetime.Transient)
                .AsImplementedInterfaces()
                .AsSelf();
            builder.Register(typeof(GenericsService2<,>), Lifetime.Singleton)
                .As(typeof(IGenericService<,>))
                .AsSelf();
            builder.Register<HasGenericDependency>(Lifetime.Singleton);

            var container = builder.Build();
            var obj1 = container.Resolve<IGenericService<NoDependencyServiceA>>();
            var obj2 = container.Resolve<IGenericService<string, NoDependencyServiceA>>();
            var obj3 = container.Resolve<IGenericService<string, NoDependencyServiceA>>();
            var obj4 = container.Resolve<GenericsService2<string, NoDependencyServiceA>>();
            var obj5 = container.Resolve<GenericsService<NoDependencyServiceA>>();
            var obj6 = container.Resolve<HasGenericDependency>();

            Assert.That(obj1, Is.TypeOf<GenericsService<NoDependencyServiceA>>());
            Assert.That(obj2, Is.TypeOf<GenericsService2<string, NoDependencyServiceA>>());
            Assert.AreSame(obj2, obj3);
            Assert.AreSame(obj3, obj4);
            Assert.AreNotSame(obj1, obj5);
            Assert.That(obj6.Service, Is.TypeOf<GenericsService<NoDependencyServiceA>>());
        }

        [Test]
        public void ResolveOpenGenericFunc()
        {
            var builder = new ContainerBuilder();

            builder.Register<I2, NoDependencyServiceA>(Lifetime.Transient).AsSelf();
            builder.Register(typeof(IGenericService<>), (resolver, t) =>
                Activator.CreateInstance(typeof(GenericsService<>).MakeGenericType(t), resolver.Resolve(t)),
                Lifetime.Transient);
            builder.Register(typeof(IGenericService<,>), (resolver, t1, t2) =>
                Activator.CreateInstance(typeof(GenericsService2<,>).MakeGenericType(t1, t2),
                    resolver.Resolve(typeof(IGenericService<>).MakeGenericType(t2))),
                Lifetime.Transient);
            builder.Register<HasGenericDependency>(Lifetime.Singleton);

            var container = builder.Build();
            var obj1 = container.Resolve<IGenericService<NoDependencyServiceA>>();
            var obj2 = container.Resolve<IGenericService<string, NoDependencyServiceA>>();
            var obj3 = container.Resolve<HasGenericDependency>();

            Assert.That(obj1, Is.TypeOf<GenericsService<NoDependencyServiceA>>());
            Assert.That(obj2, Is.TypeOf<GenericsService2<string, NoDependencyServiceA>>());
            Assert.That(((GenericsService2<string, NoDependencyServiceA>)obj2).ParameterService,
                Is.TypeOf<GenericsService<NoDependencyServiceA>>());
            Assert.That(obj3.Service, Is.TypeOf<GenericsService<NoDependencyServiceA>>());
            Assert.AreNotSame(obj1, container.Resolve<IGenericService<NoDependencyServiceA>>());
        }

        [Test]
        public void ResolveOpenGenericFuncWithLifetime()
        {
            object Factory(IObjectResolver resolver, Type t) =>
                Activator.CreateInstance(typeof(GenericsService<>).MakeGenericType(t), resolver.Resolve(t));

            var singletonBuilder = new ContainerBuilder();
            singletonBuilder.Register<I2, NoDependencyServiceA>(Lifetime.Transient);
            singletonBuilder.Register(typeof(IGenericService<>), Factory, Lifetime.Singleton);
            var singletonContainer = singletonBuilder.Build();
            using (var child = singletonContainer.CreateScope(_ => { }))
            {
                var obj = singletonContainer.Resolve<IGenericService<I2>>();
                Assert.AreSame(obj, singletonContainer.Resolve<IGenericService<I2>>());
                Assert.AreSame(obj, child.Resolve<IGenericService<I2>>());
            }

            var scopedBuilder = new ContainerBuilder();
            scopedBuilder.Register<I2, NoDependencyServiceA>(Lifetime.Transient);
            scopedBuilder.Register(typeof(IGenericService<>), Factory, Lifetime.Scoped);
            var scopedContainer = scopedBuilder.Build();
            using (var child = scopedContainer.CreateScope(_ => { }))
            {
                var obj = child.Resolve<IGenericService<I2>>();
                Assert.AreSame(obj, child.Resolve<IGenericService<I2>>());
                Assert.AreNotSame(obj, scopedContainer.Resolve<IGenericService<I2>>());
            }
        }

        [Test]
        public void ResolveOpenGenericFuncWithKey()
        {
            var builder = new ContainerBuilder();

            builder.Register<I2, NoDependencyServiceA>(Lifetime.Transient);
            builder.Register(typeof(IGenericService<>), (resolver, t) =>
                Activator.CreateInstance(typeof(GenericsService<>).MakeGenericType(t), resolver.Resolve(t)),
                Lifetime.Singleton)
                .Keyed("key");

            var container = builder.Build();

            Assert.That(container.Resolve<IGenericService<I2>>("key"), Is.TypeOf<GenericsService<I2>>());
            Assert.Throws<VContainerException>(() => container.Resolve<IGenericService<I2>>());
        }

        [Test]
        public void RegisterInvalidOpenGenericFunc()
        {
            var builder = new ContainerBuilder();

            Assert.Throws<VContainerException>(() =>
                builder.Register(typeof(IGenericService<I2>), (resolver, t) => null, Lifetime.Transient));

            Assert.Throws<VContainerException>(() =>
                builder.Register(typeof(IGenericService<,>), (resolver, t) => null, Lifetime.Transient));

            Assert.Throws<VContainerException>(() =>
                builder.Register(typeof(IGenericService<>), (resolver, t1, t2) => null, Lifetime.Transient));
        }

        [Test]
        public void ResolveOpenGenericCollection()
        {
            var builder = new ContainerBuilder();
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Transient);
            builder.Register(typeof(GenericsService<>), Lifetime.Transient).As(typeof(IGenericService<>));

            var container = builder.Build();

            var list = container.Resolve<IReadOnlyList<IGenericService<I2>>>();
            Assert.That(list.Count, Is.EqualTo(1));
            Assert.That(list[0], Is.TypeOf<GenericsService<I2>>());

            var enumerable = container.Resolve<IEnumerable<IGenericService<I2>>>();
            Assert.That(enumerable.Single(), Is.TypeOf<GenericsService<I2>>());
        }

        [Test]
        public void ResolveOpenGenericCollectionWithMultipleRegistrations()
        {
            var builder = new ContainerBuilder();
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Transient);
            builder.Register(typeof(GenericsService<>), Lifetime.Transient).As(typeof(IGenericService<>));
            builder.Register(typeof(AnotherGenericsService<>), Lifetime.Transient).As(typeof(IGenericService<>));
            builder.Register(typeof(IGenericService<>), (resolver, t) =>
                Activator.CreateInstance(typeof(GenericsService<>).MakeGenericType(t), resolver.Resolve(t)),
                Lifetime.Transient);

            var container = builder.Build();
            var list = container.Resolve<IReadOnlyList<IGenericService<I2>>>();

            Assert.That(list.Count, Is.EqualTo(3));
            Assert.That(list[0], Is.TypeOf<GenericsService<I2>>());
            Assert.That(list[1], Is.TypeOf<AnotherGenericsService<I2>>());
            Assert.That(list[2], Is.TypeOf<GenericsService<I2>>());
        }

        [Test]
        public void ResolveOpenGenericCollectionWithClosedRegistrations()
        {
            {
                var builder = new ContainerBuilder();
                builder.Register<I2, NoDependencyServiceA>(Lifetime.Transient);
                builder.Register(typeof(GenericsService<>), Lifetime.Transient).As(typeof(IGenericService<>));
                builder.Register<ClosedGenericsService>(Lifetime.Transient).As<IGenericService<I2>>();

                var list = builder.Build().Resolve<IReadOnlyList<IGenericService<I2>>>();
                Assert.That(list.Select(x => x.GetType()), Is.EquivalentTo(new[]
                {
                    typeof(ClosedGenericsService),
                    typeof(GenericsService<I2>),
                }));
            }
            {
                // Multiple closed registrations are stored as a collection at build time.
                var builder = new ContainerBuilder();
                builder.Register<I2, NoDependencyServiceA>(Lifetime.Transient);
                builder.Register(typeof(GenericsService<>), Lifetime.Transient).As(typeof(IGenericService<>));
                builder.Register<ClosedGenericsService>(Lifetime.Transient).As<IGenericService<I2>>();
                builder.Register<AnotherGenericsService<I2>>(Lifetime.Transient).As<IGenericService<I2>>();

                var list = builder.Build().Resolve<IReadOnlyList<IGenericService<I2>>>();
                Assert.That(list.Select(x => x.GetType()), Is.EquivalentTo(new[]
                {
                    typeof(ClosedGenericsService),
                    typeof(AnotherGenericsService<I2>),
                    typeof(GenericsService<I2>),
                }));
            }
            {
                // A closed registration of the same implementation is not added twice.
                var builder = new ContainerBuilder();
                builder.Register<I2, NoDependencyServiceA>(Lifetime.Transient);
                builder.Register(typeof(GenericsService<>), Lifetime.Singleton).As(typeof(IGenericService<>));
                builder.Register<GenericsService<I2>>(Lifetime.Singleton).As<IGenericService<I2>>();

                var list = builder.Build().Resolve<IReadOnlyList<IGenericService<I2>>>();
                Assert.That(list.Count, Is.EqualTo(1));
                Assert.That(list[0], Is.TypeOf<GenericsService<I2>>());
            }
        }

        [Test]
        public void ResolveOpenGenericCollectionWithSingleton()
        {
            var builder = new ContainerBuilder();
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Transient);
            builder.Register(typeof(GenericsService<>), Lifetime.Singleton).As(typeof(IGenericService<>));

            var container = builder.Build();
            var single = container.Resolve<IGenericService<I2>>();
            var list = container.Resolve<IReadOnlyList<IGenericService<I2>>>();

            Assert.That(list.Count, Is.EqualTo(1));
            Assert.AreSame(single, list[0]);

            using (var child = container.CreateScope(_ => { }))
            {
                var childList = child.Resolve<IReadOnlyList<IGenericService<I2>>>();
                Assert.That(childList.Count, Is.EqualTo(1));
                Assert.AreSame(single, childList[0]);
            }
        }

        [Test]
        public void RegisterInstance()
        {
            var builder = new ContainerBuilder();
            var instance1 = new NoDependencyServiceB();
            var instance2 = new MultipleInterfaceServiceA();
            builder.RegisterInstance(instance1);
            builder.RegisterInstance<I2>(instance2);

            var container = builder.Build();

            var resolve1a = container.Resolve<NoDependencyServiceB>();
            var resolve1b = container.Resolve<NoDependencyServiceB>();
            var resolve2a = container.Resolve<I2>();
            var resolve2b = container.Resolve<I2>();
            Assert.That(resolve1a, Is.EqualTo(instance1));
            Assert.That(resolve1b, Is.EqualTo(instance1));
            Assert.That(resolve2a, Is.EqualTo(instance2));
            Assert.That(resolve2b, Is.EqualTo(instance2));
            Assert.Throws<VContainerException>(() => container.Resolve<I3>());
        }

        [Test]
        public void RegisterInstanceWithEnum()
        {
            var builder = new ContainerBuilder();
            builder.RegisterInstance(Lifetime.Scoped);

            var container = builder.Build();
            var enumResolved = container.Resolve<Lifetime>();
            Assert.That(enumResolved, Is.EqualTo(Lifetime.Scoped));
        }

        [Test]
        public void RegisterFromFunc()
        {
            var builder = new ContainerBuilder();
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Transient);

            builder.Register(c =>
            {
                return new ServiceA(c.Resolve<I2>());
            }, Lifetime.Scoped);

            var container = builder.Build();
            var resolved = container.Resolve<ServiceA>();
            Assert.That(resolved, Is.InstanceOf<ServiceA>());
            Assert.That(resolved.Service2, Is.InstanceOf<NoDependencyServiceA>());
        }

        [Test]
        public void RegisterValueTypeFromFunc()
        {
            var builder = new ContainerBuilder();
            builder.Register<GenericsService<bool>>(Lifetime.Transient);

            builder.Register(_ => true, Lifetime.Scoped);

            var container = builder.Build();
            var resolved = container.Resolve<GenericsService<bool>>();
            Assert.That(resolved.ParameterService, Is.True);
        }

        [Test]
        public void RegisterFromFuncWithInterface()
        {
            var builder = new ContainerBuilder();
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Transient);

            builder.Register<I4>(c =>
            {
                return new ServiceA(c.Resolve<I2>());
            }, Lifetime.Scoped);

            var container = builder.Build();
            var resolved = container.Resolve<I4>();
            Assert.That(resolved, Is.InstanceOf<ServiceA>());
            Assert.Throws<VContainerException>(() => container.Resolve<ServiceA>());
        }

        [Test]
        public void RegisterFromFuncWithDisposable()
        {
            var builder = new ContainerBuilder();
            builder.Register(_ =>
            {
                return new DisposableServiceA();
            }, Lifetime.Scoped);

            var container = builder.Build();
            var resolved = container.Resolve<DisposableServiceA>();
            Assert.That(resolved, Is.InstanceOf<DisposableServiceA>());
            Assert.That(resolved.Disposed, Is.False);

            container.Dispose();
            Assert.That(resolved.Disposed, Is.True);
        }

        [Test]
        public void RegisterMultipleDisposables()
        {
            var builder = new ContainerBuilder();
            builder.Register<IDisposable, DisposableServiceA>(Lifetime.Singleton);
            builder.Register<IDisposable, DisposableServiceB>(Lifetime.Scoped);

            var container = builder.Build();
            var disposables = container.Resolve<IReadOnlyList<IDisposable>>();
            container.Dispose();

            Assert.That(disposables[0], Is.TypeOf<DisposableServiceA>());
            Assert.That(disposables[1], Is.TypeOf<DisposableServiceB>());
            Assert.That(disposables[0], Is.InstanceOf<IDisposable>());
            Assert.That(disposables[1], Is.InstanceOf<IDisposable>());
            Assert.That(((DisposableServiceA)disposables[0]).Disposed, Is.True);
            Assert.That(((DisposableServiceB)disposables[1]).Disposed, Is.True);
        }

        [Test]
        public void RegisterWithParameter()
        {
            {
                var paramValue = new NoDependencyServiceA();
                var builder = new ContainerBuilder();
                builder.Register<ServiceA>(Lifetime.Scoped)
                    .WithParameter<I2>(paramValue);

                var container = builder.Build();
                var resolved = container.Resolve<ServiceA>();
                Assert.That(resolved.Service2, Is.EqualTo(paramValue));
            }

            {
                var paramValue = new NoDependencyServiceA();
                var builder = new ContainerBuilder();
                builder.Register<ServiceA>(Lifetime.Scoped)
                    .WithParameter("service2", paramValue);

                var container = builder.Build();
                var resolved = container.Resolve<ServiceA>();
                Assert.That(resolved.Service2, Is.EqualTo(paramValue));
            }

            {
                var paramValue = new NoDependencyServiceA();
                var builder = new ContainerBuilder();
                builder.Register<HasMethodInjection>(Lifetime.Scoped)
                    .WithParameter<I2>(paramValue);

                var container = builder.Build();
                var resolved = container.Resolve<HasMethodInjection>();
                Assert.That(resolved.Service2, Is.EqualTo(paramValue));
            }

            {
                var paramValue = new NoDependencyServiceA();
                var builder = new ContainerBuilder();
                builder.Register<HasMethodInjection>(Lifetime.Scoped)
                    .WithParameter("service2", paramValue);

                var container = builder.Build();
                var resolved = container.Resolve<HasMethodInjection>();
                Assert.That(resolved.Service2, Is.EqualTo(paramValue));
            }

            {
                var builder = new ContainerBuilder();
                builder.Register<I2, NoDependencyServiceA>(Lifetime.Scoped);
                builder.Register<HasMethodInjection>(Lifetime.Scoped)
                    .WithParameter(resolver => resolver.Resolve<I2>());

                var container = builder.Build();
                var resolved = container.Resolve<HasMethodInjection>();
                Assert.That(resolved.Service2, Is.Not.Null);
            }
        }

        [Test]
        public void RegisterSystem()
        {
            var builder = new ContainerBuilder();
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Singleton);
            builder.RegisterContainer();

            var container = builder.Build();
            var resolve = container.Resolve<IObjectResolver>();
            Assert.That(resolve, Is.EqualTo(container));
        }

        // [Test]
        // public void RegisterConflictImplementations()
        // {
        //     var builder = new ContainerBuilder();
        //     builder.Register<IDisposable, DisposableServiceA>(Lifetime.Scoped);
        //     builder.Register<IDisposable, DisposableServiceA>(Lifetime.Scoped);
        //
        //     Assert.Throws<VContainerException>(() => builder.Build());
        // }

        [Test]
        public void RegisterInvalidInterface()
        {
            var builder = new ContainerBuilder();
            Assert.Throws<VContainerException>(() => builder.Register<NoDependencyServiceA>(Lifetime.Scoped).As<I1>());
        }

        [Test]
        public void RegisterInvalidOpenGeneric()
        {
            var builder = new ContainerBuilder();
            Assert.Throws<VContainerException>(() =>
                builder.Register(typeof(GenericsService<int>), Lifetime.Transient)
                    .As(typeof(IGenericService<>))
            );
            Assert.Throws<VContainerException>(() =>
                builder.Register(typeof(GenericsService<>), Lifetime.Transient)
                    .As(typeof(IGenericService<int>))
            );
            Assert.Throws<VContainerException>(() =>
                builder.Register(typeof(GenericsService<>), Lifetime.Transient)
                    .As(typeof(IGenericService<int>))
            );
        }

        [Test]
        public void ErrorMessageIncludesDependency()
        {
            var builder = new ContainerBuilder();
            builder.Register<AllInjectionFeatureService>(Lifetime.Scoped);

            var container = builder.Build();
            Assert.Throws<VContainerException>(() => container.Resolve<AllInjectionFeatureService>(),
                "Failed to resolve VContainer.Tests.AllInjectionFeatureService : No such registration of type: VContainer.Tests.I6");
       }

        [Test]
        public void CircularDependency()
        {
            var builder = new ContainerBuilder();
            builder.Register<HasCircularDependency1>(Lifetime.Transient);
            builder.Register<HasCircularDependency2>(Lifetime.Transient);

            var injector = InjectorCache.GetOrBuild(typeof(HasCircularDependency1));

            // Only reflection mode can detect circular dependency errors at runtime.
            if (injector is ReflectionInjector)
            {
                Assert.Throws<VContainerException>(() => builder.Build());
            }
        }

        [Test]
        public void CircularDependencyWithAbstract()
        {
            var builder = new ContainerBuilder();
            builder.Register<HasAbstractCircularDependency1>(Lifetime.Transient);
            builder.Register<HasAbstractCircularDependency2>(Lifetime.Transient).As<I2>();

            var injector = InjectorCache.GetOrBuild(typeof(HasCircularDependency1));

            // Only reflection mode can detect circular dependency errors at runtime.
            if (injector is ReflectionInjector)
            {
                Assert.Throws<VContainerException>(() => builder.Build());
            }
        }

        [Test]
        public void CircularDependencyMsg()
        {
            var builder = new ContainerBuilder();
            builder.Register<HasCircularDependencyMsg1>(Lifetime.Transient);
            builder.Register<HasCircularDependencyMsg2>(Lifetime.Transient);
            builder.Register<HasCircularDependencyMsg3>(Lifetime.Transient);
            builder.Register<HasCircularDependencyMsg4>(Lifetime.Transient);

            var injector = InjectorCache.GetOrBuild(typeof(HasCircularDependencyMsg1));

            // Only reflection mode can detect circular dependency errors at runtime.
            if (injector is ReflectionInjector)
            {
                var ex = Assert.Throws<VContainerException>(() => builder.Build());
                string expected =
                    "Circular dependency detected!\n" +
                    "    [1] VContainer.Tests.HasCircularDependencyMsg1..ctor(dependency2) --> VContainer.Tests.HasCircularDependencyMsg2\n" +
                    "    [2] VContainer.Tests.HasCircularDependencyMsg2.Method(dependency3) --> VContainer.Tests.HasCircularDependencyMsg3\n" +
                    "    [3] VContainer.Tests.HasCircularDependencyMsg3.Field --> VContainer.Tests.HasCircularDependencyMsg4\n" +
                    "    [4] VContainer.Tests.HasCircularDependencyMsg4.Prop --> VContainer.Tests.HasCircularDependencyMsg1";
                Assert.That(ex.Message, Is.EqualTo(expected));
            }
        }

        [Test]
        public void Inject()
        {
            var builder = new ContainerBuilder();
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Singleton);

            var container = builder.Build();

            var methodInjectable = new HasMethodInjection();
            Assert.That(methodInjectable.Service2, Is.Null);

            container.Inject(methodInjectable);
            Assert.That(methodInjectable.Service2, Is.InstanceOf<I2>());

            var noInjectable = new NoDependencyServiceA();
            Assert.DoesNotThrow(() => container.Inject(noInjectable));

            var ctorInjectable = new ServiceA(new NoDependencyServiceA());
            Assert.DoesNotThrow(() => container.Inject(ctorInjectable));
        }

        [Test]
        public void OnContainerDisposeCallback()
        {
            NoDependencyServiceA resolvedJustBeforeDispose = null;
            NoDependencyServiceB resolvedJustBeforeDispose2 = null;

            var builder = new ContainerBuilder();

            builder.Register<NoDependencyServiceA>(Lifetime.Scoped);
            builder.Register<NoDependencyServiceB>(Lifetime.Scoped);
            builder.RegisterDisposeCallback(resolver =>
                resolvedJustBeforeDispose = resolver.Resolve<NoDependencyServiceA>());
            builder.RegisterDisposeCallback(resolver =>
                resolvedJustBeforeDispose2 = resolver.Resolve<NoDependencyServiceB>());

            var container = builder.Build();

            Assert.That(resolvedJustBeforeDispose, Is.Null);
            Assert.That(resolvedJustBeforeDispose2, Is.Null);

            container.Dispose();

            Assert.That(resolvedJustBeforeDispose, Is.Not.Null);
            Assert.That(resolvedJustBeforeDispose2, Is.Not.Null);
        }

        [Test]
        public void OnContainerDisposeCallback_ParentChild()
        {
            var parentDisposeCalled = false;
            var childDisposeCalled = false;

            var builder = new ContainerBuilder();
            builder.Register<NoDependencyServiceA>(Lifetime.Scoped);

            builder.RegisterDisposeCallback(x => parentDisposeCalled = true);

            var container = builder.Build();

            var childContainer = container.CreateScope(childBuilder =>
            {
                childBuilder.Register<NoDependencyServiceB>(Lifetime.Scoped);
                childBuilder.RegisterDisposeCallback(x => childDisposeCalled = true);
            });

            childContainer.Dispose();

            Assert.That(childDisposeCalled, Is.True);
            Assert.That(parentDisposeCalled, Is.False);
        }

        [Test]
        public void TryResolveTransient()
        {
            var builder = new ContainerBuilder();
            builder.Register<NoDependencyServiceA>(Lifetime.Transient);

            var container = builder.Build();

            Assert.That(container.TryResolve<NoDependencyServiceA>(out var obj1), Is.True);
            Assert.That(container.TryResolve<NoDependencyServiceA>(out var obj2), Is.True);
            Assert.That(container.TryResolve<NoDependencyServiceB>(out var obj3), Is.False);

            Assert.That(obj1, Is.TypeOf<NoDependencyServiceA>());
            Assert.That(obj2, Is.TypeOf<NoDependencyServiceA>());
            Assert.That(obj1, Is.Not.EqualTo(obj2));
            Assert.That(obj3, Is.Null);
        }

        [Test]
        public void TryResolveSingleton()
        {
            var builder = new ContainerBuilder();
            builder.Register<NoDependencyServiceA>(Lifetime.Singleton);

            var container = builder.Build();
            Assert.That(container.TryResolve<NoDependencyServiceA>(out var obj1), Is.True);
            Assert.That(container.TryResolve<NoDependencyServiceA>(out var obj2), Is.True);
            Assert.That(container.TryResolve<NoDependencyServiceB>(out var obj3), Is.False);

            Assert.That(obj1, Is.TypeOf<NoDependencyServiceA>());
            Assert.That(obj2, Is.TypeOf<NoDependencyServiceA>());
            Assert.That(obj1, Is.EqualTo(obj2));
            Assert.That(obj3, Is.Null);
        }

        [Test]
        public void TryResolveScoped()
        {
            var builder = new ContainerBuilder();
            builder.Register<DisposableServiceA>(Lifetime.Scoped);

            var container = builder.Build();
            Assert.That(container.TryResolve<DisposableServiceA>(out var obj1), Is.True);
            Assert.That(container.TryResolve<DisposableServiceA>(out var obj2), Is.True);
            Assert.That(container.TryResolve<DisposableServiceB>(out var obj3), Is.False);

            Assert.That(obj1, Is.TypeOf<DisposableServiceA>());
            Assert.That(obj2, Is.TypeOf<DisposableServiceA>());
            Assert.That(obj1, Is.EqualTo(obj2));
            Assert.That(obj3, Is.Null);

            container.Dispose();

            Assert.That(obj1.Disposed, Is.True);
        }

        [Test]
        public void RegisterAndResolveWithStringKey()
        {
            var builder = new ContainerBuilder();
            
            builder.Register<NoDependencyServiceA>(Lifetime.Singleton).Keyed("Service1");
            builder.Register<NoDependencyServiceA>(Lifetime.Transient).Keyed("Service2");
            builder.Register<NoDependencyServiceB>(Lifetime.Scoped).Keyed("Service1");
            builder.Register<NoDependencyServiceA>(Lifetime.Singleton);
            
            var container = builder.Build();
            
            var service1 = container.Resolve<NoDependencyServiceA>("Service1");
            var service2 = container.Resolve<NoDependencyServiceA>("Service2");
            var service1B = container.Resolve<NoDependencyServiceB>("Service1");
            var defaultService = container.Resolve<NoDependencyServiceA>();
            
            Assert.That(service1, Is.Not.SameAs(service2));
            Assert.That(service1, Is.Not.SameAs(defaultService));
            Assert.That(service2, Is.Not.SameAs(defaultService));
            
            Assert.That(container.Resolve<NoDependencyServiceA>("Service1"), Is.SameAs(service1));
            Assert.That(container.Resolve<NoDependencyServiceA>("Service2"), Is.Not.SameAs(service2));
        }
        
        // Injection with Key Tests
        
        [Test]
        public void InjectConstructorKeyAttributeTest()
        {
            var builder = new ContainerBuilder();
            
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Singleton).Keyed(InjectionKey.Primary);
            builder.Register<I2, NoDependencyServiceB>(Lifetime.Singleton).Keyed(InjectionKey.Secondary);
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Singleton);
            builder.Register<KeyedConstructorInjectionClass>(Lifetime.Transient);
            
            var container = builder.Build();
            var ctorTest = container.Resolve<KeyedConstructorInjectionClass>();
            
            Assert.That(ctorTest.Primary, Is.TypeOf<NoDependencyServiceA>());
            Assert.That(ctorTest.Secondary, Is.TypeOf<NoDependencyServiceB>());
        }
        
        [Test]
        public void InjectFieldKeyAttributeTest()
        {
            var builder = new ContainerBuilder();
            
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Singleton).Keyed("field-id");
            builder.Register<I2, NoDependencyServiceB>(Lifetime.Singleton);
            builder.Register<KeyedFieldInjectionClass>(Lifetime.Transient);
            
            var container = builder.Build();
            var fieldTest = container.Resolve<KeyedFieldInjectionClass>();
            
            Assert.That(fieldTest.Field, Is.TypeOf<NoDependencyServiceA>());
        }
        
        [Test]
        public void InjectPropertyKeyAttributeTest()
        {
            var builder = new ContainerBuilder();
            
            builder.Register<I3, NoDependencyServiceB>(Lifetime.Singleton).Keyed("prop-id");
            builder.Register<I3, NoDependencyServiceB>(Lifetime.Singleton);
            builder.Register<KeyedPropertyInjectionClass>(Lifetime.Transient);
            
            var container = builder.Build();
            var propTest = container.Resolve<KeyedPropertyInjectionClass>();
            
            Assert.That(propTest.Property, Is.TypeOf<NoDependencyServiceB>());
        }

        [Test]
        public void ResolveWithStringKey()
        {
            var builder = new ContainerBuilder();
            
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Singleton).Keyed("primary");
            builder.Register<I2, NoDependencyServiceB>(Lifetime.Singleton).Keyed("secondary");
            
            var container = builder.Build();
            
            var primary = container.Resolve<I2>("primary");
            var secondary = container.Resolve<I2>("secondary");
            
            Assert.That(primary, Is.TypeOf<NoDependencyServiceA>());
            Assert.That(secondary, Is.TypeOf<NoDependencyServiceB>());
            Assert.That(primary, Is.Not.SameAs(secondary));
        }

        [Test]
        public void ResolveWithObjectKey()
        {
            var builder = new ContainerBuilder();
            
            var first = new { Key = "primary" };
            var second = new { Key = "secondary" };
            
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Singleton).Keyed(first);
            builder.Register<I2, NoDependencyServiceB>(Lifetime.Singleton).Keyed(second);
            
            var container = builder.Build();
            
            var primary = container.Resolve<I2>(first);
            var secondary = container.Resolve<I2>(second);
            
            Assert.That(primary, Is.TypeOf<NoDependencyServiceA>());
            Assert.That(secondary, Is.TypeOf<NoDependencyServiceB>());
            Assert.That(primary, Is.Not.SameAs(secondary));
        }
        
        [Test]
        public void ResolveWithoutKeyWhenKeyedRegistrationExists()
        {
            // The hash of a type differs per process. Consecutive int keys make at least one
            // of the keyed registrations share a bucket with the unkeyed one.
            for (var key = 0; key < 64; key++)
            {
                var keyed = new NoDependencyServiceA();
                var unkeyed = new NoDependencyServiceA();

                var builder = new ContainerBuilder();
                builder.RegisterInstance(keyed).Keyed(key);
                builder.RegisterInstance(unkeyed);

                var container = builder.Build();

                Assert.That(container.Resolve<NoDependencyServiceA>(), Is.SameAs(unkeyed));
                Assert.That(container.Resolve<NoDependencyServiceA>(key), Is.SameAs(keyed));
            }
        }

        [Test]
        public void TryResolveWithoutKeyWhenOnlyKeyedRegistrationExists()
        {
            for (var key = 0; key < 64; key++)
            {
                var builder = new ContainerBuilder();
                builder.RegisterInstance(new NoDependencyServiceA()).Keyed(key);

                var container = builder.Build();

                Assert.That(container.TryResolve<NoDependencyServiceA>(out _), Is.False);
                Assert.That(container.TryResolve<NoDependencyServiceA>(out _, key), Is.True);
            }
        }

        [Test]
        public void ResolveCollectionWithAndWithoutKey()
        {
            var builder = new ContainerBuilder();
            
            builder.Register<I2, NoDependencyServiceA>(Lifetime.Singleton).Keyed("primary");
            builder.Register<I2, NoDependencyServiceB>(Lifetime.Singleton).Keyed("secondary");
            builder.Register<I2, DisposableServiceB>(Lifetime.Singleton);
            
            var container = builder.Build();
            
            var enumerableCollection = container.Resolve<IEnumerable<I2>>().ToArray();
            var readonlyCollection = container.Resolve<IReadOnlyList<I2>>();
            
            Assert.That(enumerableCollection.Length, Is.EqualTo(3));
            Assert.That(readonlyCollection.Count, Is.EqualTo(3));
            
            Assert.That(enumerableCollection[0], Is.TypeOf<NoDependencyServiceA>());
            Assert.That(enumerableCollection[1], Is.TypeOf<NoDependencyServiceB>());
            Assert.That(enumerableCollection[2], Is.TypeOf<DisposableServiceB>());
            
            Assert.That(readonlyCollection[0], Is.TypeOf<NoDependencyServiceA>());
            Assert.That(readonlyCollection[1], Is.TypeOf<NoDependencyServiceB>());
            Assert.That(readonlyCollection[2], Is.TypeOf<DisposableServiceB>());
        }
        
        [Test]
        public void InjectKeyedMethodTest()
        {
            var builder = new ContainerBuilder();
            
            var primaryInstance = new NoDependencyServiceA();
            var secondaryInstance = new NoDependencyServiceB();
            
            builder.RegisterInstance(primaryInstance).As<I2>().Keyed(InjectionKey.Primary);
            builder.RegisterInstance(secondaryInstance).As<I2>().Keyed(InjectionKey.Secondary);
            
            builder.Register<KeyedMethodInjectionClass>(Lifetime.Transient);
            
            var container = builder.Build();
            var instance = container.Resolve<KeyedMethodInjectionClass>();
            
            Assert.That(instance.Primary, Is.SameAs(primaryInstance));
            Assert.That(instance.Secondary, Is.SameAs(secondaryInstance));
        }
        
        [Test]
        public void InjectKeyedMixedScopeTest()
        {
            var rootBuilder = new ContainerBuilder();
            
            var rootPrimary = new NoDependencyServiceA();
            var rootSecondary = new NoDependencyServiceB();
            
            rootBuilder.RegisterInstance(rootPrimary).As<I2>().Keyed(InjectionKey.Primary);
            rootBuilder.RegisterInstance(rootSecondary).As<I2>().Keyed(InjectionKey.Secondary);
            
            var rootContainer = rootBuilder.Build();
            
            var childSecondary = new NoDependencyServiceB();
            var childScope = rootContainer.CreateScope(childBuilder => {
                childBuilder.RegisterInstance(rootPrimary).As<I2>().Keyed(InjectionKey.Primary);
                childBuilder.RegisterInstance(childSecondary).As<I2>().Keyed(InjectionKey.Secondary);
                childBuilder.Register<KeyedConstructorInjectionClass>(Lifetime.Transient);
            });
            
            var instance = childScope.Resolve<KeyedConstructorInjectionClass>();
            
            Assert.That(instance.Primary, Is.SameAs(rootPrimary));
            Assert.That(instance.Secondary, Is.SameAs(childSecondary));
            Assert.That(instance.Secondary, Is.Not.SameAs(rootSecondary));
        }
    }
}
