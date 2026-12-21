using ArtifactDropper.Bot.Configuration;

using Microsoft.Extensions.Options;

namespace ArtifactDropper.Bot.Tests.TestHelpers;

/// <summary>Every text of the bot, short and told apart from one another, so a test sees which one went out.</summary>
internal static class TestOptions
{
    public static DropOptions Texts() =>
        new()
        {
            IntroText = "Что я умею",
            AddCommandDescription = "Добавить канал",
            ListCommandDescription = "Мои каналы",
            PickChannelText = "Выбери канал",
            PickChannelButtonText = "Выбрать канал",
            AskBonusUrlText = "Пришли ссылку",
            InvalidBonusUrlText = "Это не ссылка",
            NotChannelAdminText = "Ты не админ",
            DropCardText = "{channel} {bonus} {link}",
            DeleteButtonText = "Удалить",
            DropDeletedText = "Удалено: {channel}",
            NoDropsText = "Каналов нет",
            UnknownDropText = "Ссылка не работает",
            WelcomeText = "Подпишись на {channel}",
            ChannelButtonText = "Подписаться",
            CheckButtonText = "Я подписался",
            NotSubscribedText = "Не вижу подписки",
            BonusText = "Держи бонус",
            BonusButtonText = "Забрать",
            FailureText = "Что-то пошло не так"
        };

    public static IOptions<DropOptions> Of(DropOptions options) => Options.Create(options);

    /// <summary>The page of a drop, which the bot has only with an address of its own.</summary>
    public static IOptions<FormOptions> Form(string? publicUrl = null) =>
        Options.Create(new FormOptions { PublicUrl = publicUrl, EditButtonText = "Изменить", RefusedText = "Отказ: {reason}" });
}
