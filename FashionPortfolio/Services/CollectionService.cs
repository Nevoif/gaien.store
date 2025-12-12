namespace FashionPortfolio.Services
{
  using FashionPortfolio.Models;

  public class CollectionService : ICollectionService
  {
    private readonly List<Collection> _collections;

    public CollectionService()
    {
      _collections = new List<Collection>
            {
                new Collection
                {
                    Id = 1,
                    Name = "Shoes",
                    //Season = "Spring",
                    //Year = 2025,
                    Garments = new List<Garment>
                    {
                        new Garment { Id = 2, Name = "Karhide #A", ImageUrl = "/images/ShoeOne2.jpg", Category = "Karhide", CollectionId = 1 },
                        new Garment { Id = 3, Name = "Karhide #B", ImageUrl = "/images/ShoeOne3.jpg", Category = "Karhide", CollectionId = 1 },
                        new Garment { Id = 4, Name = "Karhide #C", ImageUrl = "/images/ShoeOne4.jpg", Category = "Karhide", CollectionId = 1 },

                        new Garment { Id = 6, Name = "Wingline #A", ImageUrl = "/images/ShoeTwo3.jpg", Category = "Wingline", CollectionId = 1 },
                        new Garment { Id = 7, Name = "Wingline #B", ImageUrl = "/images/ShoeTwo2.jpg", Category = "Wingline", CollectionId = 1 },
                        new Garment { Id = 8, Name = "Wingline #C", ImageUrl = "/images/ShoeTwo1.jpg", Category = "Wingline", CollectionId = 1 },

                        new Garment { Id = 11, Name = "Scorp #A", ImageUrl = "/images/ShoeThree3.jpg", Category = "Scorp", CollectionId = 1 },
                        new Garment { Id = 12, Name = "Scorp #B", ImageUrl = "/images/ShoeThree2.jpg", Category = "Scorp", CollectionId = 1 },
                        new Garment { Id = 13, Name = "Scorp #C", ImageUrl = "/images/ShoeThree1.jpg", Category = "Scorp", CollectionId = 1 },

                        new Garment { Id = 16, Name = "Orgoreyn #A", ImageUrl = "/images/ShoeFour1.jpg", Category = "Orgoreyn", CollectionId = 1 },
                        new Garment { Id = 17, Name = "Orgoreyn #B", ImageUrl = "/images/ShoeFour2.jpg", Category = "Orgoreyn", CollectionId = 1 },
                        new Garment { Id = 18, Name = "Orgoreyn #C", ImageUrl = "/images/ShoeFour3.jpg", Category = "Orgoreyn", CollectionId = 1 },

                    }
                },

                new Collection
                {
                    Id = 2,
                    Name = "Bags",
                    //Season = "Fall",
                    //Year = 2024,
                    Garments = new List<Garment>
                    {
                        new Garment { Id = 22, Name = "Modular Tote", ImageUrl = "/images/BagOne2.jpg", Category = "Modular", CollectionId = 2 },
                        new Garment { Id = 23, Name = "Modular", ImageUrl = "/images/BagOne3.jpg", Category = "Modular", CollectionId = 2 },
                        new Garment { Id = 24, Name = "Modular Bucket", ImageUrl = "/images/BagOne4.jpg", Category = "Modular", CollectionId = 2 },

                        new Garment { Id = 26, Name = "Insect Bag #A", ImageUrl = "/images/BagTwo3.jpg", Category = "Insect Bag", CollectionId = 2 },
                        new Garment { Id = 27, Name = "Insect Bag #B", ImageUrl = "/images/BagTwo2.jpg", Category = "Insect Bag", CollectionId = 2 },
                        new Garment { Id = 28, Name = "Insect Bag #C", ImageUrl = "/images/BagTwo1.jpg", Category = "Insect Bag", CollectionId = 2 },

                        new Garment { Id = 31, Name = "Beetle #A", ImageUrl = "/images/BagThree1.jpg", Category = "Beetle", CollectionId = 2 },
                        new Garment { Id = 32, Name = "Beetle #B", ImageUrl = "/images/BagThree2.jpg", Category = "Beetle", CollectionId = 2 },
                        new Garment { Id = 33, Name = "Beetle #C", ImageUrl = "/images/BagThree3.jpg", Category = "Beetle", CollectionId = 2 },

                        new Garment { Id = 36, Name = "Tech-biz #A", ImageUrl = "/images/BagFour1.jpg", Category = "Tech-biz", CollectionId = 2 },
                        new Garment { Id = 39, Name = "Tech-biz #B", ImageUrl = "/images/BagFour4.jpg", Category = "Tech-biz", CollectionId = 2 },
                        new Garment { Id = 40, Name = "Tech-biz #C", ImageUrl = "/images/BagFour5.jpg", Category = "Tech-biz", CollectionId = 2 },
                    }
                },

                new Collection
                {
                    Id = 3,
                    Name = "Accessories",
                    //Season = "Winter",
                    //Year = 2024,
                    Garments = new List<Garment>
                    {
                      new Garment { Id = 41, Name = "Belt #A", ImageUrl = "/images/AccessoryOne1.jpg", Category = "Gaien Accesories", CollectionId = 3 },
                      new Garment { Id = 42, Name = "Belt #B", ImageUrl = "/images/AccessoryOne2.jpg", Category = "Gaien Accesories", CollectionId = 3 },
                      new Garment { Id = 43, Name = "Glasses #A", ImageUrl = "/images/AccessoryOne3.jpg", Category = "Gaien Accesories", CollectionId = 3 },
                      new Garment { Id = 44, Name = "Accessory Set", ImageUrl = "/images/AccessoryOne4.jpg", Category = "Gaien Accesories", CollectionId = 3 },
                      new Garment { Id = 45, Name = "Gloves", ImageUrl = "/images/AccessoryOne5.jpg", Category = "Gaien Accesories", CollectionId = 3 },
                      new Garment { Id = 46, Name = "Glasses #B", ImageUrl = "/images/AccessoryOne6.jpg", Category = "Gaien Accesories", CollectionId = 3 },
                      new Garment { Id = 46, Name = "Mask-Hat", ImageUrl = "/images/AccessoryOne7.jpg", Category = "Gaien Accesories", CollectionId = 3 },
                      new Garment { Id = 46, Name = "Glasses #C", ImageUrl = "/images/AccessoryOne8.jpg", Category = "Gaien Accesories", CollectionId = 3 },

                    }
                }
            };
    }

    public Task<List<Collection>> GetCollectionsAsync()
    {
      return Task.FromResult(_collections);
    }

    public Task<Collection?> GetCollectionByIdAsync(int id)
    {
      var collection = _collections.FirstOrDefault(c => c.Id == id);
      return Task.FromResult(collection);
    }

    public Task<List<Garment>> GetGarmentsByCategoryAsync(int collectionId, string category)
    {
      var collection = _collections.FirstOrDefault(c => c.Id == collectionId);
      var garments = collection?.Garments.Where(g => g.Category == category).ToList() ?? new List<Garment>();
      return Task.FromResult(garments);
    }
  }
}
