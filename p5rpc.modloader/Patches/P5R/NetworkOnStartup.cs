using System.Runtime.InteropServices;
using p5rpc.modloader.Patches.Common;

namespace p5rpc.modloader.Patches.P5R;

/// <summary>
/// Re-enables Network Functions when Intro Skip bypasses the startup network prompt.
/// </summary>
internal static class NetworkOnStartup
{
    // Matches the getter function for the Network Functions flag:
    //   0F B6 15 ?? ?? ?? ??   movzx edx, byte ptr [rip + flag]
    //   B9 01 00 00 40         mov ecx, 0x40000001
    //   E9 ?? ?? ?? ??         jmp <shared function>
    private const string NetworkFunctionsFlagPattern = "0F B6 15 ?? ?? ?? ?? B9 01 00 00 40 E9";
    private const int FlagReadDisplacementOffset = 3;
    private const int FlagReadInstructionLength = 7;

    public static void Activate(in PatchContext context)
    {
        if (!context.Config.P5RConfig.NetworkOnStartup)
            return;

        var baseAddress = context.BaseAddress;
        var logger = context.Logger;
        context.ScanHelper.FindPatternOffset(NetworkFunctionsFlagPattern, (offset) =>
        {
            var flagReadAddress = baseAddress + (int)offset;
            int relativeDisplacement = Marshal.ReadInt32(flagReadAddress + FlagReadDisplacementOffset);
            var flagAddress = flagReadAddress + FlagReadInstructionLength + relativeDisplacement;
            byte previousValue = Marshal.ReadByte(flagAddress);

            if (previousValue != 1)
            {
                Marshal.WriteByte(flagAddress, 1);
                logger.Info($"Network On Startup: set Network Functions to On at 0x{flagAddress.ToInt64():X} (was {previousValue}).");
            }
        }, "Network Functions flag");
    }
}
