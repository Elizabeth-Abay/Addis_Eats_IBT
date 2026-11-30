using Microsoft.AspNetCore.Mvc;

using AddisEats.Service;
using AddisEats.Entity;
using AddisEats.DTO;

namespace AddisEats.Controller;

[ApiController]
[Route("/cart")]
[Tags("Cart")]
public class CartController : ControllerBase
{
    private readonly CartServiceInterface _cartService;
    private readonly ILogger<CartController> _logger;


    public CartController(CartServiceInterface _cartService , ILogger<CartController> _logger) 
    {
        this._cartService = _cartService;
        this._logger = _logger;
    }


    /// <summary>Gets all carts and order items.</summary>
    /// <response code="200">Returns the list of carts.</response>
    /// <response code="404">No carts were found.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<CartEntity>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetAll()
    {
        List<CartEntity> items = await _cartService.GetAll();

        return items.Count > 0 ? Ok(items) : NotFound();

    }


    /// <summary>Creates a new cart/order from the submitted cart payload.</summary>
    /// <param name="orderNew">Cart destination and selected order items.</param>
    /// <response code="200">Cart created; returns the generated cart ID.</response>
    /// <response code="400">Invalid request payload or cart could not be created.</response>
    [HttpPost]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> CreateOrder(CartDTO orderNew)
    {
        var correlationId = HttpContext.TraceIdentifier;

        string cartId = await _cartService.CreateOrder(orderNew);

        _logger.LogInformation(
            "Cart has been created  cart id ${cartId} correlation id ${correlationId}",
            cartId, correlationId
         );

        return cartId != null ? Ok(cartId) : BadRequest();
    }



    /// <summary>Gets a single cart by ID.</summary>
    /// <param name="id">Unique cart identifier.</param>
    /// <response code="200">Returns the matching cart.</response>
    /// <response code="404">Cart with the specified ID was not found.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CartEntity), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetOne(string id)
    {
        CartEntity item =  await _cartService.GetOne(id);

        return item != null ?  Ok(item) : NotFound();
    }



}