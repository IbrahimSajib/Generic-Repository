namespace GenericRepository.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Mobile { get; set; }
    }
    
    public class CustomerCreateDTO
    {
        public string Name { get; set; } = default!;
        public string? Mobile { get; set; }
    }
}
