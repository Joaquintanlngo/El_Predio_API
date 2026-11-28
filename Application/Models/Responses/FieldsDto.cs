using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Responses
{
    public class FieldsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Duration { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public bool IsAvailable { get; set; }
        public string Category { get; set; }


        public static FieldsDto Create(Court court)
        {
            return new FieldsDto
            {
                Id = court.Id,
                Name = court.Name,
                Duration = court.Duration,
                Price = court.Price,
                Description = court.Description,
                IsAvailable = court.IsAvailable,
                Category = court.Category
            };
        }
    }
}
