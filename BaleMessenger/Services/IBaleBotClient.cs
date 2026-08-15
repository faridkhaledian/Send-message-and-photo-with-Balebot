using BaleMessenger.Models.Bale;

namespace BaleMessenger.Services;

public interface IBaleBotClient
{
    Task<BaleResponse> SendMessageAsync(SendMessageRequest request);

    Task<BaleResponse> SendPhotoAsync(SendPhotoRequest request);
}