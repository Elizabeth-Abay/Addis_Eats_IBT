namespace AddisEats.Service;

using AddisEats.Entity;

using AddisEats.Model;

using AddisEats.DTO;

using AddisEats.Util;

using AddisEats.Data;

public class CartService : CartServiceInterface
{
    // inversion of control
    private readonly CartModelRepositoryInterface _cartModel;
    private readonly OrderItemInterface _orderService;
    private readonly ILogger<CartService> _logger;

    public CartService(CartModelRepositoryInterface _cartModel, OrderItemInterface _orderService, ILogger<CartService> _logger) 
    { 
        this._cartModel = _cartModel;
        this._orderService = _orderService;
        this._logger = _logger;
    }

 

    public async Task<List<CartEntity>> GetAll()
    {
        // if there is a mapper it gets called here
        // here we await to get the actual values of the list not the Task
        _logger.LogDebug("Loading all carts from repository");

        List<CartEntity> carts = await _cartModel.GetAllAsync();


        _logger.LogInformation("Loaded {CartCount} carts from repository", carts.Count);
        return carts;

    }

    public async Task<CartEntity> GetOne(string id)
    {
        _logger.LogDebug("Looking up cart {CartId} in repository", id);
        CartEntity? cartFound = await _cartModel.GetByIdAsync(id);
        _logger.LogInformation("Cart {CartId} lookup completed; found={Found}", id, cartFound is not null);
        return cartFound;

    }

    public async Task<string> CreateOrder(CartDTO orderNew , string userId)
    {
        // here we need to add the data
        // grandTotal , totalPrice , deliveryFee add ,

        List<OrderItemDTO> orders = orderNew.cart;
        _logger.LogDebug("Calculating subtotal for {ItemCount} cart items", orders?.Count ?? 0);
        // but we gotta translate the orders into the proper items
        // calculate their total as well


        decimal totalPrice = await _orderService.CalculateTotal(orders);
        // total price never comes from the person , only the amount and name

        decimal? deliveryFee = DeliveryFee.GetFeeByPlace(orderNew.destinationPlace);

        if (deliveryFee == null) return string.Empty;

        decimal grandTotal = CartUtil.CalculateGrandTotal(totalPrice , deliveryFee!.Value);


        // create the entity for the model
        // not trusting the client
        CartEntity orderFinal = new CartEntity( totalPrice, grandTotal , deliveryFee!.Value , orderNew.destinationPlace , orders , userId);

        string cartId = await _cartModel.CreateAsync(orderFinal);


      


        return cartId;
    }
}