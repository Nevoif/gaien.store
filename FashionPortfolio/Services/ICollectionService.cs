namespace FashionPortfolio.Services
{
    using FashionPortfolio.Models;

    public interface ICollectionService
    {
        Task<List<Collection>> GetCollectionsAsync();
        Task<Collection?> GetCollectionByIdAsync(int id);
        Task<List<Garment>> GetGarmentsByCategoryAsync(int collectionId, string category);
    }
}
