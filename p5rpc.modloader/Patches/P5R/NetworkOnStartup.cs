using System.Runtime.InteropServices;
using p5rpc.modloader.Patches.Common;

namespace p5rpc.modloader.Patches.P5R;

/// <summary>
/// Re-enables Network Functions when Intro Skip bypasses the startup network prompt.
/// </summary>
internal static class NetworkOnStartup
{
    // Persona 5 Royal (Steam) 1.0.4.x: 1 = Network Functions On, 0 = Off.
    private const int NetworkFunctionsFlagRva = 0x28DF33E;

    public static void Activate(in PatchContext context)
    {
        if (!context.Config.P5RConfig.NetworkOnStartup)
            return;

        IntPtr flagAddress = context.BaseAddress + NetworkFunctionsFlagRva;
        byte previousValue = Marshal.ReadByte(flagAddress);

        if (previousValue != 1)
        {
            Marshal.WriteByte(flagAddress, 1);
            context.Logger.Info($"Network On Startup: set Network Functions to On at 0x{flagAddress.ToInt64():X} (was {previousValue}).");
        }
    }
}
