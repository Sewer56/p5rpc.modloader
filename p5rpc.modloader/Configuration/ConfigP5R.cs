using System.ComponentModel;
using p5rpc.modloader.Template.Configuration;

namespace p5rpc.modloader.Configuration;

public class ConfigP5R
{
    [DisplayName("Intro Skip")]
    [DefaultValue(false)]
    public bool IntroSkip { get; set; } = false;

    [DisplayName("Network On Startup")]
    [Description("Enable Network Functions at launch.\nUse with Intro Skip, which bypasses the startup network prompt and otherwise leaves network functions off.")]
    [DefaultValue(false)]
    public bool NetworkOnStartup { get; set; } = false;

    [DisplayName("Render In Background")]
    [DefaultValue(false)]
    public bool RenderInBackground { get; set; } = false;
}

/// <summary>
/// Allows you to override certain aspects of the configuration creation process (e.g. create multiple configurations).
/// Override elements in <see cref="ConfiguratorMixinBase"/> for finer control.
/// </summary>
public class ConfiguratorMixin : ConfiguratorMixinBase
{
    //
}