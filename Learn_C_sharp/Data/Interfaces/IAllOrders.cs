using System;
using System.Collections.Generic;
using Shop.Data.Models;

namespace Shop.Data.Interfaces
{
    public interface IAllOrders
    {
        Order createOrder(Order order); // функция для создания заказа
        IEnumerable<Order> getOrdersByUserId(int userId);
        void saveStripeSessionId(int orderId, string stripeSessionId);
        void markOrderPaid(int orderId);
        void markOrderPaidByStripeSessionId(string stripeSessionId);
    }
}
    
