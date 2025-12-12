namespace FashionPortfolio.Models
{
  public class Garment
  {
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int CollectionId { get; set; }
    public Collection? Collection { get; set; }
  }

  public class Collection
  {
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    //public string Season { get; set; } = string.Empty;
    //public int Year { get; set; }
    public List<Garment> Garments { get; set; } = new();
  }
}
