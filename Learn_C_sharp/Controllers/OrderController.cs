// когда создаем контроллер, не забывать создавать View
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Shop.Data.Interfaces;
using Shop.Data.Models;
using Stripe;
using Stripe.Checkout;

namespace Shop.Controllers
{
    public class OrderController : Controller
    {
        private readonly IAllOrders allOrders; // для работы с базой данных
        private readonly ShopCart shopCart; // сама корзина, что в ней есть
        private readonly IConfiguration configuration;

        public OrderController(IAllOrders allOrders, ShopCart shopCart, IConfiguration configuration)
        {
            this.allOrders = allOrders;
            this.shopCart = shopCart;
            this.configuration = configuration;
        }

        [Authorize]
        public IActionResult CheckOut () //возвращает Views/Order/Checkout
        {
            return View();
        }

        [HttpPost] // функция ниже вызывается когда происходит отправка данных
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult CheckOut(Order order) //возвращает View
        {

            shopCart.listShopItem = shopCart.getShopItems(); // берем все товары которые есть
            if(shopCart.listShopItem.Count == 0)
            {
                ModelState.AddModelError("", "У кошику немає товарів");
            }
            else if(ModelState.IsValid) //вернет тру, только если на форме нет ошибок
            {
                var stripeSecretKey = configuration["Stripe:SecretKey"];
                if(string.IsNullOrWhiteSpace(stripeSecretKey))
                {
                    ModelState.AddModelError("", "Тестовий ключ Stripe не налаштовано.");
                    return View(order);
                }

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if(int.TryParse(userId, out var parsedUserId))
                {
                    order.userId = parsedUserId;
                }

                var createdOrder = allOrders.createOrder(order);

                try
                {
                    var session = createStripeCheckoutSession(createdOrder, shopCart.listShopItem, stripeSecretKey);
                    allOrders.saveStripeSessionId(createdOrder.id, session.Id);

                    return Redirect(session.Url);
                }
                catch(StripeException)
                {
                    ModelState.AddModelError("", "Не вдалося створити платіжну сесію Stripe. Перевірте тестовий ключ Stripe.");
                }
            }

            return View(order); //так как View возвращаем с объектом, то поля формы будут заполнены даже после перезагрузки, например, когда по части полей ошибка
        }

        public IActionResult Success(int orderId)
        {
            allOrders.markOrderPaid(orderId);
            shopCart.ClearCart();

            ViewBag.Message = "Дякуємо! Оплату через Stripe завершено. Замовлення оплачено.";
            ViewBag.OrderId = orderId;
            return View();
        }

        public IActionResult Cancel(int orderId)
        {
            ViewBag.Message = "Оплату скасовано. Ваше замовлення залишилося зі статусом очікування.";
            ViewBag.OrderId = orderId;
            return View();
        }

        [Authorize]
        public IActionResult History()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(!int.TryParse(userId, out var parsedUserId))
            {
                return RedirectToAction("Login", "Auth");
            }

            var orders = allOrders.getOrdersByUserId(parsedUserId);
            return View(orders);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> StripeWebhook()
        {
            var webhookSecret = configuration["Stripe:WebhookSecret"];
            if(string.IsNullOrWhiteSpace(webhookSecret))
            {
                return BadRequest();
            }

            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var signatureHeader = Request.Headers["Stripe-Signature"];
            Event stripeEvent;

            try
            {
                stripeEvent = EventUtility.ConstructEvent(json, signatureHeader, webhookSecret);
            }
            catch(StripeException)
            {
                return BadRequest();
            }

            if(stripeEvent.Type == "checkout.session.completed")
            {
                var session = stripeEvent.Data.Object as Session;
                if(session != null && !string.IsNullOrWhiteSpace(session.Id))
                {
                    allOrders.markOrderPaidByStripeSessionId(session.Id);
                }
            }

            return Ok();
        }

        public IActionResult Complete()
        {
            ViewBag.Message = "Замовлення успішно оброблено";
            return View();
        }

        private Session createStripeCheckoutSession(Order order, List<ShopCartItem> cartItems, string stripeSecretKey)
        {
            StripeConfiguration.ApiKey = stripeSecretKey;

            var successUrl = Url.Action("Success", "Order", new { orderId = order.id }, Request.Scheme);
            var cancelUrl = Url.Action("Cancel", "Order", new { orderId = order.id }, Request.Scheme);

            var options = new SessionCreateOptions
            {
                Mode = "payment",
                Locale = "auto",
                PaymentMethodTypes = new List<string> { "card" },
                SuccessUrl = successUrl,
                CancelUrl = cancelUrl,
                ClientReferenceId = order.id.ToString(),
                Metadata = new Dictionary<string, string>
                {
                    { "order_id", order.id.ToString() }
                },
                LineItems = cartItems.Select(item => new SessionLineItemOptions
                {
                    Quantity = 1,
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "usd",
                        UnitAmount = item.car.priceCar * 100,
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.car.nameCar
                        }
                    }
                }).ToList()
            };

            var service = new SessionService();
            return service.Create(options);
        }

    }
}
