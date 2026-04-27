namespace Real_Time_Order_Notification_System__Console_App_.Services
{
    public class SMSService
    {
        public void SendSMS(Order order)
        {
            Console.WriteLine($"SMS sent to customer: {order.CustomerName} for Order #{order.OrderId}");
        }
    }
}
