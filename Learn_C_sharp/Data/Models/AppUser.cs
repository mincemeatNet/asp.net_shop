using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Shop.Data.Models
{
    public class AppUser
    {
        [BindNever]
        public int id { get; set; }

        [Required]
        [StringLength(100)]
        public string email { get; set; }

        [Required]
        public string passwordHash { get; set; }

        [BindNever]
        public DateTime createdAt { get; set; } = DateTime.UtcNow;

        public List<Order> Orders { get; set; }
    }
}
