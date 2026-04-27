namespace Real_Time_Order_Notification_System__Console_App_
{
    public delegate void OrderPlacedHandler(Order order);

    public class OrderProcessor
    {
        public event OrderPlacedHandler OnOrderPlaced;

        public void PlaceOrder(Order order)
        {
            Console.WriteLine($"Order Placed: {order.OrderId}");
            OnOrderPlaced?.Invoke(order);
        }
    }
}