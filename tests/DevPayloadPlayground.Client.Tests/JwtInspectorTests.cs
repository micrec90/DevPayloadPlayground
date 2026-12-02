using DevPayloadPlayground.Client.Pages;
using DevPayloadPlayground.Client.Services;
using DevPayloadPlayground.Core.Services;
using System.Linq;

namespace DevPayloadPlayground.Client.Tests;

public sealed class JwtInspectorTests : BunitContext
{
    public JwtInspectorTests()
    {
        Services.AddScoped<JwtDecoderService>();
        Services.AddScoped<ClipboardService>();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void JwtInspector_ClickLoadSampleToken_RendersDecodedHeaderAndPayload()
    {
        var cut = Render<JwtInspector>();

        var loadSampleButton = cut.FindAll("button")
            .First(b => b.TextContent.Contains("Load Sample Token"));
        loadSampleButton.Click();

        Assert.Contains("Ada Lovelace", cut.Markup);
        Assert.Contains("HS256", cut.Markup);
    }

    [Fact]
    public void JwtInspector_ClickClear_ResetsOutput()
    {
        var cut = Render<JwtInspector>();

        cut.FindAll("button").First(b => b.TextContent.Contains("Load Sample Token")).Click();
        Assert.Contains("Ada Lovelace", cut.Markup);

        cut.FindAll("button").First(b => b.TextContent.Contains("Clear")).Click();
        Assert.DoesNotContain("Ada Lovelace", cut.Markup);
    }
}