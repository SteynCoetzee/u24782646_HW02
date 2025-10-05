using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;

namespace u24782646_HW02.Models
{
    public class Pet
    {
        public int PetId { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Breed { get; set; }
        public string Location { get; set; }
        public int Age { get; set; }
        public double Weight { get; set; }
        public string Gender { get; set; }
        public string Story { get; set; }
        public string ImagePath { get; set; }
        public string Status { get; set; }

        // Foreign key to User (the person who posted this pet)
        public int PostedById { get; set; }

        [ForeignKey("PostedById")]
        public virtual User PostedBy { get; set; }
    }
}