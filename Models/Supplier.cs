namespace GenericRepository.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Mobile { get; set; }
    }
    
    public class SupplierCreateDTO
    {
        public string Name { get; set; } = default!;
        public string? Mobile { get; set; }
    }
}
