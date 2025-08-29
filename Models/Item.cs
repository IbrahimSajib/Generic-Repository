namespace GenericRepository.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public double Price { get; set; }
    }
    
    public class ItemCreateDTO
    {
        public string Name { get; set; } = default!;
        public double Price { get; set; }
    }
}
