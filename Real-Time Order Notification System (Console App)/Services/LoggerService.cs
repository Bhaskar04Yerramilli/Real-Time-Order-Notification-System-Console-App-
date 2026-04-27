namespace Real_Time_Order_Notification_System__Console_App_.Services
{
    public class LoggerService
    {
        public void LogOrder(Order order)
        {
            Console.WriteLine($"Order logged successfully: #{order.OrderId} | Customer: {order.CustomerName} | Amount: ${order.Amount}");
        }
    }
}
