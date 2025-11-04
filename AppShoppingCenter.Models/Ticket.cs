using System;

namespace AppShoppingCenter.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string TicketNumber { get; set; } = null!;

        public DateTimeOffset DataIn { get; set; }
        public DateTimeOffset DataOut { get; set; }
        
        public DateTimeOffset Tolerance { get; set; }

        public double Price { get; set; }
        


    }
    
}

