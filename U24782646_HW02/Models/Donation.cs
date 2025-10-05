using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u24782646_HW02.Models
{
	public class Donation
	{
        public int DonationId { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public DateTime DonationDate { get; set; }
        public virtual User User { get; set; }
    }
}