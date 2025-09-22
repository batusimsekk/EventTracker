using System.ComponentModel.DataAnnotations;

namespace App.Mvc.Models
{
    public class EventModel
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
    }
}
