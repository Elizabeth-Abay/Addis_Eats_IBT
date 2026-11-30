using Microsoft.AspNetCore.Mvc;

using AddisEats.Service;
using AddisEats.Entity;
using AddisEats.DTO;

namespace AddisEats.Controller;

[ApiController]
[Route("/cart")]
public class CartController : ControllerBase
{
    private readonly CartServiceInterface _cartService;
    public CartController(CartServiceInterface _cartService) 
    {
        this._cartService = _cartService;
    }


    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        List<CartEntity> items = await _cartService.GetAll();

        return items.Count > 0 ? Ok(items) : NotFound();

    }

    [HttpPost]
    public async Task<ActionResult> CreateOrder(CartDTO orderNew)
    {
  
        string cartId = await _cartService.CreateOrder(orderNew);

        return cartId != null ? Ok(cartId) : BadRequest();
    }


    [HttpGet("{id}")]
    public async Task<ActionResult> GetOne(string id)
    {
        CartEntity item =  await _cartService.GetOne(id);

        return item != null ?  Ok(item) : NotFound();
    }



}