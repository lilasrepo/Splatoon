using Dalamud.Hooking;
using Dalamud.Memory;
using Dalamud.Utility.Signatures;
using ECommons.DalamudServices.Legacy;
using ECommons.EzHookManager;
using FFXIVClientStructs.FFXIV.Client.Game.Object;
using Splatoon.Modules;
using Splatoon.SplatoonScripting;
using GameObject = FFXIVClientStructs.FFXIV.Client.Game.Object.GameObject;

namespace Splatoon.Memory;

internal unsafe class ObjectEffectProcessor : IDisposable
{
    // porting-note(api13): CS 6966 has no EventObject.PlayAnimation; the signature is upstream CS' (one match on TC client 2026.11.05).
    internal delegate void PlayAnimation(EventObject* thisPtr, uint sharedTimelineState, uint bitmask, ulong unknown);
    private const string PlayAnimationSig = "4C 8B DC 53 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 84 24 ?? ?? ?? ?? 49 89 6B ?? 48 8B D9 49 89 7B";
    internal Hook<PlayAnimation> ProcessObjectEffectHook = null;
    internal void ProcessObjectEffectDetour(EventObject* thisPtr, uint entityId, uint actionId, ulong a4)
    {
        try
        {
            if(P.Config.Logging)
            {
                var text = $"ObjectEffect: on {thisPtr->Name.Read()} {thisPtr->EntityId.Format()}/{thisPtr->BaseId.Format()} data {entityId}, {actionId}";
                Logger.Log(text);
                if(thisPtr->ObjectKind != ObjectKind.Pc) P.LogWindow.Log(text);
            }
            var ptr = (nint)thisPtr;
            if(!AttachedInfo.ObjectEffectInfos.ContainsKey(ptr))
            {
                AttachedInfo.ObjectEffectInfos[ptr] = [];
            }
            AttachedInfo.ObjectEffectInfos[ptr].Add(new()
            {
                StartTime = Environment.TickCount64,
                data1 = entityId,
                data2 = actionId
            });
            ScriptingProcessor.OnObjectEffect(thisPtr->EntityId, entityId, actionId);
        }
        catch(Exception e)
        {
            e.Log();
        }
        ProcessObjectEffectHook.Original(thisPtr, entityId, actionId, a4);
    }

    public void Dispose()
    {
        ProcessObjectEffectHook?.Disable();
        ProcessObjectEffectHook?.Dispose();
    }

    private ObjectEffectProcessor()
    {
        try
        {
            ProcessObjectEffectHook = Svc.Hook.HookFromAddress<PlayAnimation>(Svc.SigScanner.ScanText(PlayAnimationSig), this.ProcessObjectEffectDetour);
            ProcessObjectEffectHook.Enable();
        }
        catch(Exception e)
        {
            e.LogWarning();
        }
    }
}
