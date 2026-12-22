using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Memory;
using ECommons.ExcelServices;
using ECommons.EzHookManager;
using ECommons.MathHelpers;
using Splatoon.SplatoonScripting;
using System;
using System.Collections.Generic;
using System.Text;

namespace Splatoon.Memory;

public unsafe class LogHooks
{
    private LogHooks()
    {
        EzSignatureHelper.Initialize(this);
    }

    private delegate void ActorCastDelegate(uint sourceId, nint packetPtr);

    // porting-note(api13): upstream takes this address from CS PacketDispatcher.HandleActorCastPacket, absent from CS 6966; same signature, one match on TC client 2026.11.05
    [EzHook("40 53 57 48 81 EC ?? ?? ?? ?? 48 8B FA 8B")]
    private EzHook<ActorCastDelegate> ActorCastHook;
    private void ActorCastDetour(uint sourceId, nint packetPtr)
    {
        try
        {
            var packet = (PacketActorCast*)packetPtr;
            /*PluginLog.Debug($"""
                ActorCast:
                {ExcelActionHelper.GetActionName(packet->ActionID, true)}
                Rotation: {packet->RotationRadians} {packet->RotationRadians.RadToDeg()}
                {MemoryHelper.ReadRaw(packetPtr, sizeof(PacketActorCast)).ToHexString()}
                """);*/
            S.Projection.LastCast.GetOrCreate(sourceId)[packet->ActionDescriptor] = *packet;
            ScriptingProcessor.OnStartingCast(sourceId, packet);
        }
        catch(Exception e)
        {
            e.Log();
        }
        ActorCastHook.Original(sourceId, packetPtr);
    }
}
