using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BaleMessenger.Models.Bale
{
    public class SendMessageRequest
    {
        public string ChatId { get; set; }
        public string Text { get; set; }
    }
}