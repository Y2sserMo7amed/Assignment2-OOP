namespace Assignment2_OOP
{
    public static class BookingHelper
    {
        private static int refCounter = 0;

        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double total = numberOfTickets * pricePerTicket;

            if (numberOfTickets >= 5)
                return total * 0.90; 

            return total;
        }

        public static string GenerateBookingReference()
        {
            refCounter++;
            return $"BK-{refCounter}";
        }
    }
}