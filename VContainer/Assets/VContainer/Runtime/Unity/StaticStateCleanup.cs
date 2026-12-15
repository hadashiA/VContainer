using UnityEngine;
using VContainer.Diagnostics;
using VContainer.Internal;
#if UNITY_7000_0_OR_NEWER && UNITY_EDITOR
using Unity.Scripting.LifecycleManagement;
#endif

namespace VContainer.Unity
{
    /// <summary>
    /// Resets VContainer's static state for Play Mode entered without domain reload
    /// (an option since Unity 2019.3, and the only mode in Unity 7000+).
    /// </summary>
    static partial class StaticStateCleanup
    {
#if UNITY_2019_3_OR_NEWER
        // SubsystemRegistration runs on every Play Mode entry, before any scene is loaded.
        // With domain reload enabled the statics are already fresh, so this is a no-op.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlayModeEnter()
        {
            ResetRuntimeState();
        }

        static void ResetRuntimeState()
        {
            PlayerLoopHelper.Reset();
            LifetimeScope.ResetStaticState();
            VContainerSettings.ResetStaticState();
            DiagnositcsContext.Clear();
        }
#endif

#if UNITY_7000_0_OR_NEWER && UNITY_EDITOR
        // Called before assemblies are unloaded by a code reload.
        // Statics that keep references to types of the unloading assemblies prevent them from being unloaded,
        // and the PlayerLoop must not keep delegates into unloaded code.
        [OnCodeUnloading]
        static void ReleaseBeforeCodeUnloading()
        {
            ResetRuntimeState();
            DiagnositcsContext.ReleaseContainerBuiltSubscribers();
            TypeAnalyzer.ClearCache();
            InjectorCache.Clear();
            RuntimeTypeCache.Clear();
        }
#endif
    }
}
