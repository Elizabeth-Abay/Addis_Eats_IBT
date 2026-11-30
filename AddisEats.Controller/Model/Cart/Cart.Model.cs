namespace AddisEats.Model;


using AddisEats.Data;
using AddisEats.Entity;


// will do the interaction with CartTable

/// <summary>Handles persistence operations for carts.</summary>
public class CartModel : CartModelRepositoryInterface
{

    private readonly ILogger<CartModel> _logger;
    // this models will get replaced for async implementation with the real db
    public CartModel(ILogger<CartModel> _logger) {
        this._logger = _logger;
    }
  

    //private const CancellationToken ctoken = new CancellationToken();

    /// <summary>Adds a new cart record to storage.</summary>
    public async Task<string> CreateAsync(CartEntity order , CancellationToken ctoken = default)
        {

            int lenBefore = CartTable.carts.Count;
            CartTable.carts.Add(order);

            string resultId = (lenBefore < CartTable.carts.Count) ? order.id : "";

            _logger.LogDebug("Cart store insert finished with CartId {CartId}", resultId);

            return resultId;
        }
        
        public async Task<CartEntity?> GetByIdAsync(string id , CancellationToken ctoken = default)
        {
            CartEntity? cart = CartTable.carts.FirstOrDefault(order => order.id == id);
            _logger.LogDebug("Cart store lookup for {CartId} returned {Found}", id, cart is not null);
            return cart;
        }

        public async Task<List<CartEntity>> GetAllAsync(CancellationToken ctoken= default)
        {
            List<CartEntity> items = CartTable.carts;
            _logger.LogDebug("Cart store returned {CartCount} carts", items.Count);
            return items;
        }

}