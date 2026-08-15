using BaleMessenger.Models.Bale;

namespace BaleMessenger.Services;

public class BaleBotClient : IBaleBotClient
{
    private readonly HttpRequestClient _client;
    private readonly IConfiguration _configuration;

    public BaleBotClient(
        HttpRequestClient client,
        IConfiguration configuration)
    {
        _client = client;
        _configuration = configuration;
    }

    public async Task<BaleResponse> SendMessageAsync(
     SendMessageRequest request)
    {
        var token = _configuration["BaleBot:Token"];

        var url = $"https://tapi.bale.ai/bot{token}/sendMessage";

        var data = new
        {
            chat_id = request.ChatId,
            text = request.Text,

            reply_markup = new
            {
                keyboard = new List<object>(),
                resize_keyboard = true,
                one_time_keyboard = true,
                selective = true
            },

            reply_to_message_id = 0
        };

        return await _client.SendPostRequestAsync<BaleResponse>(
            url,
            data
        );
    }

    public async Task<BaleResponse> SendPhotoAsync(
     SendPhotoRequest request)
    {
        var token = _configuration["BaleBot:Token"];

        var url = $"https://tapi.bale.ai/bot{token}/sendPhoto";

        var data = new
        {
            chat_id = request.ChatId,
            photo = request.Photo,
            caption = request.Caption
        };

        return await _client.SendPostRequestAsync<BaleResponse>(
            url,
            data
        );
    }
}