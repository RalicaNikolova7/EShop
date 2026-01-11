using System;

namespace EShop.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }           
        public string? UserName { get; set; }   
        public string? ProductName { get; set; } 
        public int Quantity { get; set; }      
        public decimal TotalPrice { get; set; } 
        public DateTime OrderDate { get; set; } 
    }
}
