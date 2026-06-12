using System;
using Shop.Data.Interfaces;
using Shop.Data.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop.Data.Repository
{
    public class OrdersRepository : IAllOrders
    {
        private readonly AppDBContent appDBcontent; // для работы с базой данных
        private readonly ShopCart shopCart; // сама корзина, что в ней есть

        public OrdersRepository(AppDBContent appDBcontent, ShopCart shopCart)
        {
            this.appDBcontent = appDBcontent;
            this.shopCart = shopCart;
        }
             
        public Order createOrder(Order order)
        {
            order.orderTime = DateTime.Now; // устанавливаем время заказа
            order.paymentStatus = "Pending";
            appDBcontent.Order.Add(order); // обращаемся в БД к таблице Order и добавляем заказ
            appDBcontent.SaveChanges();

            var items = shopCart.listShopItem;// все товары, которые покупает пользователь

            foreach(var el in items)
            {
                var orderDetail = new OrderDetail()
                {
                    carId = el.car.id,
                    orderAD = order.id,
                    price = (uint)el.car.priceCar, //(uint) явное приведение int в uint
                    order = order
                };
                appDBcontent.OrderDetail.Add(orderDetail);// добавляем в базу данных созданные объекты
            }

            appDBcontent.SaveChanges();
            return order;
        }

        public IEnumerable<Order> getOrdersByUserId(int userId)
        {
            return appDBcontent.Order
                .Where(o => o.userId == userId)
                .Include(o => o.OrderDetail)
                    .ThenInclude(d => d.car)
                .OrderByDescending(o => o.orderTime)
                .ToList();
        }

        public void saveStripeSessionId(int orderId, string stripeSessionId)
        {
            var order = appDBcontent.Order.FirstOrDefault(o => o.id == orderId);
            if(order == null)
            {
                return;
            }

            order.StripeSessionId = stripeSessionId;
            appDBcontent.SaveChanges();
        }

        public void markOrderPaid(int orderId)
        {
            var order = appDBcontent.Order.FirstOrDefault(o => o.id == orderId);
            if(order == null)
            {
                return;
            }

            order.paymentStatus = "Paid";
            appDBcontent.SaveChanges();
        }

        public void markOrderPaidByStripeSessionId(string stripeSessionId)
        {
            var order = appDBcontent.Order.FirstOrDefault(o => o.StripeSessionId == stripeSessionId);
            if(order == null)
            {
                return;
            }

            order.paymentStatus = "Paid";
            appDBcontent.SaveChanges();
        }
    }
}
