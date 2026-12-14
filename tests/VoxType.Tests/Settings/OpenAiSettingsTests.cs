using VoxType.Core.Settings;
using VoxType_App.ViewModels;

namespace VoxType.Tests.Settings;

[TestClass]
public sealed class OpenAiSettingsTests
{
    [TestMethod]
    public async Task SelectingOpenAi_RequiresAnExplicitAddressAndModel()
    {
        var session = new SettingsSession(new());
        var model = new MainPageViewModel(session, next => { session.Publish(next); return Task.CompletedTask; });
        model.SelectedProvider = model.Providers.Single(provider => provider.Id == "openai-compatible");
        Assert.AreEqual("", model.BaseUrl);
        Assert.AreEqual("", model.Model);
        await model.SaveCommand.ExecuteAsync(null);
        Assert.Contains("请输入识别服务地址", model.Message);
        Assert.AreEqual("whisper-local", session.Current.ProviderId);

        model.BaseUrl = "https://speech.example.test/v1";
        await model.SaveCommand.ExecuteAsync(null);
        Assert.Contains("请输入模型名称", model.Message);
        Assert.AreEqual("whisper-local", session.Current.ProviderId);

        model.Model = "speech-model";
        await model.SaveCommand.ExecuteAsync(null);
        Assert.AreEqual("openai-compatible", session.Current.ProviderId);
        Assert.AreEqual(model.BaseUrl, session.Current.BaseUrl);
    }

    [TestMethod]
    public async Task ChatAddress_ShowsAndValidatesTheAudioTemplate()
    {
        const string baseUrl = "https://speech.example.test/v1";
        var session = new SettingsSession(new() { ProviderId = "openai-compatible", BaseUrl = baseUrl, Model = "speech-model", Language = "zh" });
        var model = new MainPageViewModel(session, next => { session.Publish(next); return Task.CompletedTask; });
        Assert.IsFalse(model.ShowChatAudioTemplate);
        Assert.IsTrue(model.CanSelectLanguage);

        model.BaseUrl = baseUrl + "/chat/completions";
        Assert.IsTrue(model.ShowChatAudioTemplate);
        Assert.IsFalse(model.CanSelectLanguage);
        model.OpenAiAudioTemplate = "{}";
        await model.SaveCommand.ExecuteAsync(null);
        Assert.Contains("{{audio}}", model.Message);
        Assert.AreEqual(baseUrl, session.Current.BaseUrl);

        model.OpenAiAudioTemplate = """{"type":"audio_url","audio_url":{"url":"{{audio}}"}}""";
        await model.SaveCommand.ExecuteAsync(null);
        Assert.AreEqual(model.BaseUrl, session.Current.BaseUrl);
        Assert.AreEqual(model.OpenAiAudioTemplate, session.Current.OpenAiAudioTemplate);

        model.BaseUrl = baseUrl;
        Assert.IsFalse(model.ShowChatAudioTemplate);
        Assert.IsTrue(model.CanSelectLanguage);
        Assert.AreEqual("zh", model.Language);
    }
}
