using BaleMessenger.Models;
using BaleMessenger.Models.Bale;
using BaleMessenger.Services;
using Microsoft.AspNetCore.Mvc;

namespace BaleMessenger.Controllers;

public class MessageController : Controller
{
    private readonly MessageService _messageService;
    private readonly IBaleBotClient _baleBotClient;

    public MessageController(
        MessageService messageService,
        IBaleBotClient baleBotClient)
    {
        _messageService = messageService;
        _baleBotClient = baleBotClient;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Index(SendMessageViewModel model)
    {
        var recipientType = _messageService.GetRecipientType(model.Recipient);

        if (recipientType == "Invalid")
        {
            ViewBag.Result = "Recipient is invalid.";
            return View(model);
        }

        var request = _messageService.PrepareRequest(model);

        BaleResponse? result = null;

        switch (request)
        {
            case SendMessageRequest messageRequest:

                result = await _baleBotClient.SendMessageAsync(messageRequest);

                break;

            case SendPhotoRequest photoRequest:

                result = await _baleBotClient.SendPhotoAsync(photoRequest);

                break;
        }

        if (result.Ok)
        {
            ViewBag.Result =
                $"Message sent successfully to {recipientType}";
        }
        else
        {
            ViewBag.Result =
                result.Description;
        }

        return View(model);
    }
}