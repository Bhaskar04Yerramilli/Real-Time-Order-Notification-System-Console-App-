namespace Real_Time_Order_Notification_System__Console_App_.Services
{
    public class EmailService
    {
        public void SendEmail(Order order)
        {
            Console.WriteLine($"Email sent to customer: {order.CustomerName} for Order #{order.OrderId}");
        }
    }
}
