namespace Assignment2_OOP
{
    public class Cinema
    {
        private Ticket[] tickets = new Ticket[20];

        public Ticket this[int index]
        {
            get
            {
                if (index < 0 || index >= tickets.Length)
                    return null;

                return tickets[index];
            }
            set
            {
                if (index < 0 || index >= tickets.Length)
                    return;

                tickets[index] = value;
            }
        }

        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }
            return false;
        }

        public Ticket GetMovieByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] != null && tickets[i].MovieName.ToLower() == name.ToLower())
                    return tickets[i];
            }
            return null;
        }
    }
}