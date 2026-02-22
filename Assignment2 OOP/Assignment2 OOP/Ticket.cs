namespace Assignment2_OOP
{
    public class Ticket
    {
        private static int ticketCounter = 0;

        private string movieName;
        private double price;

        public int TicketId { get; private set; }

        public string MovieName
        {
            get { return movieName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    movieName = value;
            }
        }

        public TicketType Type { get; set; }
        public SeatLocation Seat { get; set; }

        public double Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public double PriceAfterTax
        {
            get { return Price * 1.14; }
        }

        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            ticketCounter++;
            TicketId = ticketCounter;

            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        public Ticket(string movieName)
        {
            ticketCounter++;
            TicketId = ticketCounter;

            MovieName = movieName;
            Type = TicketType.Standard;
            Seat = new SeatLocation('A', 1);
            Price = 50;
        }

        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }

        public override string ToString()
        {
            return $"Ticket #{TicketId} | {MovieName} | {Type} | Seat {Seat} | Price {Price:0.00} | AfterTax {PriceAfterTax:0.00}";
        }
    }
}