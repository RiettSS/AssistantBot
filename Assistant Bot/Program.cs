using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Assistant_Bot;

public static class Program
{
    private const string PlaceholderText = "Explore our curated library of emotionally supportive chatbots with a single click.\nWe bring you a handpicked selection of AI partners designed for healing, listening, and personal growth — turning every conversation into a gentle journey toward emotional well-being.";

    private static readonly InlineKeyboardMarkup PlaceholderKeyboard = new(new[]
    {
        new[]
        {
            InlineKeyboardButton.WithUrl("Start Chatting", "https://google.com"),
            InlineKeyboardButton.WithUrl("Main Bot", "https://google.com")
        }
    });

    public static async Task Main(string[] args)
    {
        var token = "8200386835:AAGqYivW9t-ytS3BIUTxqZBorUlPR0UOwOs";

        using var cts = new CancellationTokenSource();
        var bot = new TelegramBotClient(token);

        var receiverOptions = new ReceiverOptions
        {
            AllowedUpdates = Array.Empty<UpdateType>() // получаем все виды обновлений
        };

        bot.StartReceiving(
            updateHandler: HandleUpdateAsync,
            errorHandler: HandlePollingErrorAsync,
            receiverOptions: receiverOptions,
            cancellationToken: cts.Token);

        var me = await bot.GetMe();
        Console.WriteLine($"Бот @{me.Username} запущен. Нажмите Enter для остановки.");
        Console.ReadLine();
        cts.Cancel();
    }

    private static async Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken cancellationToken)
    {
        // Обрабатываем только входящие сообщения
        if (update.Type != UpdateType.Message || update.Message is null)
            return;

        await bot.SendMessage(
            chatId: update.Message.Chat.Id,
            text: PlaceholderText,
            replyMarkup: PlaceholderKeyboard,
            cancellationToken: cancellationToken);
    }

    private static Task HandlePollingErrorAsync(ITelegramBotClient bot, Exception exception, CancellationToken cancellationToken)
    {
        var errorMessage = exception switch
        {
            ApiRequestException apiRequestException =>
                $"Telegram API Error:\n[{apiRequestException.ErrorCode}]\n{apiRequestException.Message}",
            _ => exception.ToString()
        };

        Console.WriteLine(errorMessage);
        return Task.CompletedTask;
    }
}