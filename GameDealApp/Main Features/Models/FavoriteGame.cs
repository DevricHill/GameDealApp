using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GameDealApp.Main_Features.Models
{
    public class FavoriteGame
    {
        [Key]
        public int Id { get; set; }
        public string? Image { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price {  get; set; }
        public DateTime TimeAdded { get; set; }

        [NotMapped] public string PriceText { get { return Price > 0 ? $"{Price:C}" : "Free"; } }
        [NotMapped] public string TimeAddedText { 
            get 
            {
                DateOnly dateOnly = DateOnly.FromDateTime(TimeAdded);
                return "Date added: " +dateOnly.ToShortDateString();
            }  
        }

    }
}
