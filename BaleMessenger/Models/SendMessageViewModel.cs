using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace BaleMessenger.Models
{
    public class SendMessageViewModel
    {
        [Required]
        public string Recipient { get; set; }
        public string? Message { get; set; }
        public string? Image { get; set; }
    }
}