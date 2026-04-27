namespace Real_Time_Order_Notification_System__Console_App_
{
    public class Order
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public double Amount { get; set; }

        public Order(int orderId, string customerName, double amount)
        {
            OrderId = orderId;
            CustomerName = customerName;
            Amount = amount;
        }
    }
}
