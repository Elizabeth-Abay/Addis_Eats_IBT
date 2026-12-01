using Microsoft.AspNetCore.Mvc;

using AddisEats.Service;
using AddisEats.Entity;
using AddisEats.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using AddisEats.Authorization;

using Microsoft.AspNetCore.RateLimiting;

namespace AddisEats.Controller;



[ApiController]
[Route("/cart")]
[Tags("Cart")]
public class CartController : ControllerBase
{
    private readonly CartServiceInterface _cartService;
    private readonly ILogger<CartController> _logger;
    private readonly IAuthorizationService _authorizationService;


    public CartController(CartServiceInterface _cartService, ILogger<CartController> _logger , IAuthorizationService _authorizationService)
    {
        this._cartService = _cartService;
        this._logger = _logger;
        this._authorizationService = _authorizationService;
    }


    /// <summary>Gets all carts and order items.</summary>
    /// <response code="200">Returns the list of carts.</response>
    /// <response code="404">No carts were found.</response>
    [HttpGet]
    [Authorize(Roles ="Admin")]
    [EnableRateLimiting("fixed-api")]
    [ProducesResponseType(typeof(List<CartEntity>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetAll()
    {

        var correlationId = HttpContext.TraceIdentifier;
        List<CartEntity> items = await _cartService.GetAll();

        _logger.LogDebug("Fetching all carts for CorrelationId {CorrelationId}", correlationId);

        if (items.Count > 0)
        {
            _logger.LogInformation("Returned {CartCount} carts for CorrelationId {CorrelationId}", items.Count, correlationId);
            return Ok(items);
        }

        else
        {
            _logger.LogInformation("No carts found for CorrelationId {CorrelationId}", correlationId);
            return NotFound();
        };

    }


    /// <summary>Creates a new cart/order from the submitted cart payload.</summary>
    /// <param name="orderNew">Cart destination and selected order items.</param>
    /// <response code="200">Cart created; returns the generated cart ID.</response>
    /// <response code="400">Invalid request payload or cart could not be created.</response>
    [HttpPost]
    [Authorize(Roles = "Customer,Admin")]
    [EnableRateLimiting("fixed-api")]
    [RequestSizeLimit(2 * 1024 * 1024)]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> CreateOrder(CartDTO orderNew)
    {

        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var correlationId = HttpContext.TraceIdentifier;

        int itemCount = orderNew?.cart?.Count ?? 0;

        _logger.LogDebug(
            "Creating cart with {ItemCount} items for CorrelationId {CorrelationId}",
            itemCount, correlationId
        );

        string cartId = await _cartService.CreateOrder(orderNew , userId);

        if (string.IsNullOrEmpty(cartId))
        {
            _logger.LogWarning("Cart creation failed for CorrelationId {CorrelationId}", correlationId);
            return BadRequest();
        }

        _logger.LogInformation(
            "Cart created with CartId {CartId} for CorrelationId {CorrelationId}",
            cartId, correlationId
        );



        return cartId != null ? Ok(cartId) : BadRequest();
    }



    /// <summary>Gets a single cart by ID.</summary>
    /// <param name="id">Unique cart identifier.</param>
    /// <response code="200">Returns the matching cart.</response>
    /// <response code="404">Cart with the specified ID was not found.</response>
    [HttpGet("{id}")]
    [Authorize(Roles = "Customer,Admin,Restaurant")]
    [EnableRateLimiting("fixed-api")]
    [ProducesResponseType(typeof(CartEntity), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetOne(string id)
    {

        var correlationId = HttpContext.TraceIdentifier;

        _logger.LogDebug("Fetching cart {CartId} for CorrelationId {CorrelationId}", id, correlationId);

        CartEntity item = await _cartService.GetOne(id);

        if (item is null)
        {
            _logger.LogInformation("Cart {CartId} not found for CorrelationId {CorrelationId}", id, correlationId);
            return NotFound();
        }

        // check for the resource authorization
        var authResult = await _authorizationService.AuthorizeAsync(User, item, "CanAccessCart");


        if (!authResult.Succeeded)
        {
            _logger.LogWarning("Forbidden access to cart {CartId} for CorrelationId {CorrelationId}", id, correlationId);
            return Forbid();
        }

        _logger.LogInformation("Retrieved cart {CartId} for CorrelationId {CorrelationId}", id, correlationId);
        return Ok(item);



    }
}