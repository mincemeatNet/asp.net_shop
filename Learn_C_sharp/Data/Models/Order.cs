using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.VisualBasic.CompilerServices;
// поля формы для заказа
namespace Shop.Data.Models
{
    public class Order
    {

        [BindNever]// поле которое ниже никогда не будет показываться
        public int id { get; set; }
        [Display(Name = "Введіть ім'я")] // с каким название поле будет отображатсья на странице
        [StringLength(25)] // проверка на длинну
        [Required(ErrorMessage = "Довжина імені має бути не менше 4 символів")] // сообщение с ошибкой
        public string name { get; set; }

        [Display(Name = "Введіть прізвище")] // с каким название поле будет отображатсья на странице
        [StringLength(25)] // проверка на длинну
        [Required(ErrorMessage = "Довжина прізвища має бути не менше 4 символів")] // сообщение с ошибкой
        public string surName { get; set; }

        [Display(Name = "Введіть адресу")] // с каким название поле будет отображатсья на странице
        [StringLength(25)] // проверка на длинну
        [Required(ErrorMessage = "Довжина адреси має бути не менше 4 символів")] // сообщение с ошибкой
        public string adress { get; set; }

        [Display(Name = "Введіть телефон")] // с каким название поле будет отображатсья на странице
        [StringLength(10)] // проверка на длинну
        [Required(ErrorMessage = "Довжина телефону має бути не менше 4 символів")] // сообщение с ошибкой
        public string phone { get; set; }

        [Display(Name = "Введіть email")] // с каким название поле будет отображатсья на странице
        [DataType(DataType.EmailAddress)]
        [StringLength(25)] // проверка на длинну
        [Required(ErrorMessage = "Довжина email має бути не менше 4 символів")] // сообщение с ошибкой
        public string email { get; set; }

        [BindNever]
        [ScaffoldColumn(false)] // скроется из кода
        public DateTime orderTime { get; set; }

        [BindNever]
        [ScaffoldColumn(false)]
        public string paymentStatus { get; set; } = "Pending";

        [BindNever]
        [ScaffoldColumn(false)]
        public string StripeSessionId { get; set; }

        [BindNever]
        [ScaffoldColumn(false)]
        public int? userId { get; set; }

        [BindNever]
        [ScaffoldColumn(false)]
        public virtual AppUser user { get; set; }

        public List<OrderDetail> OrderDetail { get; set; }//список заказа
    }
}
