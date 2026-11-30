namespace AddisEats.Model;


using AddisEats.Data;
using AddisEats.Entity;


// will do the interaction with CartTable
public class CartModel : CartModelRepositoryInterface
{
    // this models will get replaced for async implementation with the real db
    public CartModel() { }

    //private const CancellationToken ctoken = new CancellationToken();

    public async Task<string> CreateAsync(CartEntity order , CancellationToken ctoken = default)
    {

        int lenBefore = CartTable.carts.Count;
        CartTable.carts.Add(order);

        string resultId = (lenBefore < CartTable.carts.Count) ? order.id : "";

        return resultId;
    }
        
    public async Task<CartEntity?> GetByIdAsync(string id , CancellationToken ctoken = default)
    {
        CartEntity? cart = CartTable.carts.FirstOrDefault(order => order.id == id);
        return cart;
    }

    public async Task<List<CartEntity>> GetAllAsync(CancellationToken ctoken= default)
    {
        List<CartEntity> items = CartTable.carts;
        return items;
    }

}