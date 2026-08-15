
using BaleMessenger.Models;
using BaleMessenger.Models.Bale;
namespace BaleMessenger.Services;
public class MessageService
{
    public MessageType GetMessageType(SendMessageViewModel model)
    {
        if (!string.IsNullOrWhiteSpace(model.Image))
        {
            return MessageType.Image;
        }

        return MessageType.Text;
    }

    public object PrepareRequest(SendMessageViewModel model)
    {
        var messageType = GetMessageType(model);

        switch (messageType)
        {
            case MessageType.Text:

                return new SendMessageRequest
                {
                    ChatId = model.Recipient,
                    Text = model.Message
                };

            case MessageType.Image:

                return new SendPhotoRequest
                {
                    ChatId = model.Recipient,
                    Photo = model.Image,
                    Caption = string.IsNullOrWhiteSpace(model.Message)
                        ? null
                        : model.Message
                };

            default:

                throw new ArgumentOutOfRangeException();
        }
    }

    public string GetRecipientType(string recipient)
    {
        if (recipient.StartsWith("@"))
        {
            return "Group/Channel";
        }

        if (long.TryParse(recipient, out _))
        {
            return "Person";
        }

        return "Invalid";
    }
}