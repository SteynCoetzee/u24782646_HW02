using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u24782646_HW02.Models
{
	public class Adoption
	{
        public int AdoptionId { get; set; }
        public int PetId { get; set; }
        public int UserId { get; set; }
        public DateTime AdoptionDate { get; set; }
        public virtual Pet Pet { get; set; }
        public virtual User User { get; set; }
    }
}