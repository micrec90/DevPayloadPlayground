using DevPayloadPlayground.Client.Components.Common;
using DevPayloadPlayground.Client.Services;

namespace DevPayloadPlayground.Client.Tests;

public sealed class CopyButtonTests : BunitContext
{
    public CopyButtonTests()
    {
        Services.AddScoped<ClipboardService>();
    }

    [Fact]
    public void CopyButton_WhenTextIsNullOrEmpty_IsDisabled()
    {
        var cut = Render<CopyButton>(parameters => parameters
            .Add(p => p.Text, ""));

        var button = cut.Find("button");
        Assert.True(button.HasAttribute("disabled"));
        Assert.Equal("Copy", button.TextContent.Trim());
    }

    [Fact]
    public void CopyButton_WhenClickedWithText_InvokesJsInteropAndShowsCopiedLabel()
    {
        var invocation = JSInterop.Setup<bool>("payloadPlaygroundInterop.copyText", "{\"ok\":true}")
            .SetResult(true);

        var cut = Render<CopyButton>(parameters => parameters
            .Add(p => p.Text, "{\"ok\":true}")
            .Add(p => p.Label, "Copy")
            .Add(p => p.CopiedLabel, "Copied!"));

        cut.Find("button").Click();

        invocation.VerifyInvoke("payloadPlaygroundInterop.copyText");
        Assert.Equal("Copied!", cut.Find("button").TextContent.Trim());
    }
}