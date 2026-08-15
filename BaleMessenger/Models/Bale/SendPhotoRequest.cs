using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BaleMessenger.Models.Bale
{
    public class SendPhotoRequest
    {
        public string ChatId { get; set; }
        public string Photo { get; set; }
        public string? Caption { get; set; }
    }
}