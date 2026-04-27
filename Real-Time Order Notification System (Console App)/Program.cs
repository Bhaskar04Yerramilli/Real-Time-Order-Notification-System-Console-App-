using Real_Time_Order_Notification_System__Console_App_.Services;

namespace Real_Time_Order_Notification_System__Console_App_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create publisher
            OrderProcessor processor = new OrderProcessor();

            // Create subscribers
            EmailService emailService = new EmailService();
            SMSService smsService = new SMSService();
            LoggerService loggerService = new LoggerService();

            // Subscribe all three
            processor.OnOrderPlaced += emailService.SendEmail;
            processor.OnOrderPlaced += smsService.SendSMS;
            processor.OnOrderPlaced += loggerService.LogOrder;

            // Place first order
            Order order1 = new Order(101, "Alice", 249.99);
            processor.PlaceOrder(order1);

            Console.WriteLine();

            // Unsubscribe SMS and place second order
            Console.WriteLine("--- SMS service unsubscribed ---");
            processor.OnOrderPlaced -= smsService.SendSMS;

            Order order2 = new Order(102, "Bob", 89.50);
            processor.PlaceOrder(order2);
        }
    }
}
