namespace AddisEats.Service;

using AddisEats.Entity;
using AddisEats.DTO;


public interface CartServiceInterface
{
    public Task<List<CartEntity>> GetAll();

    public Task<CartEntity> GetOne(string id);

    public Task<string> CreateOrder(CartDTO cart , string userId);
}