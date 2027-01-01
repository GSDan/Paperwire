using Paperwire.Client.Extensions;

namespace Paperwire.Client.Tests.Extensions;

public sealed class ClientUiExtensionsTests
{
    private sealed class CustomBrandingUiExtensions : IClientUiExtensions
    {
        public string AppName => "Custom Reader";
        public string? AppSubtitle => null;
    }

    [Fact]
    public void EmptyClientUiExtensions_DefaultsToPaperwireBrandingAndNullSlots()
    {
        IClientUiExtensions extensions = new EmptyClientUiExtensions();

        extensions.AppName.Should().Be("Paperwire");
        extensions.AppSubtitle.Should().Be("for Instapaper");
        extensions.UseEmailLogin.Should().BeFalse();
        extensions.MainBannerExtra.Should().BeNull();
        extensions.NavMenuExtra.Should().BeNull();
        extensions.UserIndicatorOverride.Should().BeNull();
        extensions.SettingsExtra.Should().BeNull();
        extensions.DashboardLimitNotice.Should().BeNull();
        extensions.FeedCardStatusExtra.Should().BeNull();
        extensions.PollIntervalNotice.Should().BeNull();
        extensions.LoginFooterExtra.Should().BeNull();
        extensions.AdminUsersSectionOverride.Should().BeNull();
        extensions.AdminExtra.Should().BeNull();
        extensions.AboutPageOverride.Should().BeNull();
        extensions.AnonymousHomeOverride.Should().BeNull();
    }

    [Fact]
    public void CustomBrandingOverrides_PreserveOtherDefaults()
    {
        IClientUiExtensions extensions = new CustomBrandingUiExtensions();

        extensions.AppName.Should().Be("Custom Reader");
        extensions.AppSubtitle.Should().BeNull();
        extensions.UseEmailLogin.Should().BeFalse();
        extensions.AboutPageOverride.Should().BeNull();
    }
}
