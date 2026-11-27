using System;
using System.Collections.Generic;
using System.Text;

namespace HWT.Domain.Models
{
    public class GebruikerModel
    {
        public int Id { get; set; }
        public string? HogentId { get; set; }
        public string? IdentityserverId { get; set; }
        public string Naam { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public DateTime AangemaaktOp { get; set; }
    }
}

