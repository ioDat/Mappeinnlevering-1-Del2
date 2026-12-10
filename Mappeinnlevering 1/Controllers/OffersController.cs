using Mappeinnlevering_1.DTOs;
using Mappeinnlevering_1.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Mappeinnlevering_1.Controllers;

[ApiController]
[Authorize]
[Route("api/offers")]
public class OffersController : ControllerBase
{
    private readonly IOfferService _service;

    public OffersController(IOfferService service)
    {
        _service = service;
    }

    private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    // GET /api/listings/{id}/offers  (bare selger)
    // Ruten starter med "/" og erstatter derfor "api/offers"
    [HttpGet("/api/listings/{listingId:int}/offers")]
    public async Task<ActionResult<List<OfferDto>>> GetForListing(int listingId)
    {
        string? userId = UserId;
        if (userId == null)
            return Unauthorized();

        try
        {
            return Ok(await _service.GetForListingAsync(listingId, userId));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // POST /api/listings/{id}/offers  (innlogget, ikke selger)
    [HttpPost("/api/listings/{listingId:int}/offers")]
    public async Task<ActionResult<OfferDto>> Create(
        int listingId,
        CreateOfferDto dto)
    {
        string? userId = UserId;
        if (userId == null)
            return Unauthorized();

        try
        {
            var offer =
                await _service.CreateAsync(
                    listingId,
                    userId,
                    dto);

            return Created($"/api/listings/{listingId}/offers", offer);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            if (ex.Message.Contains("own listing") ||
                ex.Message.Contains("50%"))
            {
                return BadRequest(ex.Message);
            }

            return Conflict(ex.Message);
        }
    }

    // GET /api/offers/my
    [HttpGet("my")]
    public async Task<ActionResult<List<OfferDto>>> GetMyOffers()
    {
        string? userId = UserId;
        if (userId == null)
            return Unauthorized();

        return Ok(await _service.GetMyOffersAsync(userId));
    }

    // POST /api/offers/{id}/withdraw  (budgiver)
    [HttpPost("{id:int}/withdraw")]
    public async Task<IActionResult> Withdraw(int id)
    {
        string? userId = UserId;
        if (userId == null)
            return Unauthorized();

        return await Run(() => _service.WithdrawAsync(id, userId));
    }

    // POST /api/offers/{id}/accept  (selger av annonsen)
    [HttpPost("{id:int}/accept")]
    public async Task<IActionResult> Accept(int id)
    {
        string? userId = UserId;
        if (userId == null)
            return Unauthorized();

        return await Run(() => _service.AcceptAsync(id, userId));
    }

    // POST /api/offers/{id}/reject  (selger av annonsen)
    [HttpPost("{id:int}/reject")]
    public async Task<IActionResult> Reject(int id)
    {
        string? userId = UserId;
        if (userId == null)
            return Unauthorized();

        return await Run(() => _service.RejectAsync(id, userId));
    }

    // Felles statuskoder for withdraw/accept/reject: 204, 404, 403 eller 409
    private async Task<IActionResult> Run(Func<Task<bool>> action)
    {
        try
        {
            if (!await action())
                return NotFound();

            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}
