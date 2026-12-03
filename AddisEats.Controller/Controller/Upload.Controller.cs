namespace AddisEats.Controller;

using System.Security.Claims;
using AddisEats.Model;
using AddisEats.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Net.Http.Headers;

public static class UploadEndpoints
{
    private static readonly HashSet<string> MenuPhotoExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp" };

    private static readonly HashSet<string> ConfirmationExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".pdf" };

    private const long MaxMenuPhotoBytes = 5 * 1024 * 1024;      // 5 MB
    private const long MaxConfirmationBytes = 10 * 1024 * 1024;  // 10 MB

    public static IEndpointRouteBuilder MapUploadEndpoints(this IEndpointRouteBuilder app)
    {
        // =========================================================================
        // 1. PUBLIC MENU PHOTOGRAPH (Authorized Upload, Public Read)
        // =========================================================================

        app.MapPut("/api/menu-items/{name}/photo", [Authorize] async (
            string name,
            IFormFile file,
            ClaimsPrincipal user,
            IFileStorage storage,
            IUploadMetadataStore metadataStore,
            IAuthorizationService authService,
            OrderItemModelInterface orderItemRepo,
            CancellationToken ct) =>
        {
            var menuItem = await orderItemRepo.GetByNameAsync(name, ct);
            if (menuItem is null)
                return Results.NotFound(new { code = FileErrorCodes.NotFound, message = $"Menu item '{name}' not found." });

            var authResult = await authService.AuthorizeAsync(user, menuItem, "CanManageMenuItem");
            if (!authResult.Succeeded)
                return Results.Forbid();

            await using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream, ct);

            var validation = await FileUploadValidator.ValidateAsync(
                file, memoryStream, MaxMenuPhotoBytes, MenuPhotoExtensions, ct);

            if (!validation.IsValid)
                return Results.BadRequest(new { code = validation.ErrorCode, message = validation.ErrorMessage });

            var previous = await metadataStore.GetAsync("menu-photo", name, ct);

            var saved = await storage.SaveAsync(
                memoryStream, file.FileName, file.ContentType, categoryFolder: "menu-photos", ct);

            await metadataStore.SetAsync("menu-photo", name, new StoredAssetMetadata
            {
                StoredFileName = saved.StoredFileName,
                DisplayFileName = saved.OriginalFileName,
                ContentType = saved.ContentType,
                SizeBytes = saved.SizeBytes
            }, ct);

            // Replacement deletes the previous file
            await storage.DeleteIfExistsAsync(previous?.StoredFileName, categoryFolder: "menu-photos", ct);

            return Results.Ok(new
            {
                itemName = name,
                displayFileName = saved.OriginalFileName,
                contentType = saved.ContentType,
                sizeBytes = saved.SizeBytes
            });
        })
        .DisableAntiforgery();

        app.MapGet("/api/menu-items/{name}/photo", [AllowAnonymous] async (
            string name,
            HttpContext httpContext,
            IFileStorage storage,
            IUploadMetadataStore metadataStore,
            OrderItemModelInterface orderItemRepo,
            CancellationToken ct) =>
        {
            var menuItem = await orderItemRepo.GetByNameAsync(name, ct);
            if (menuItem is null)
                return Results.NotFound(new { code = FileErrorCodes.NotFound, message = $"Menu item '{name}' not found." });

            var meta = await metadataStore.GetAsync("menu-photo", name, ct);
            if (meta is null)
                return Results.NotFound(new { code = FileErrorCodes.NotFound, message = "Menu photo not found." });

            var opened = await storage.OpenReadAsync(meta.StoredFileName, "menu-photos", meta.ContentType, ct);
            if (opened is null)
                return Results.NotFound(new { code = FileErrorCodes.NotFound, message = "Stored file missing." });

            httpContext.Response.Headers[HeaderNames.CacheControl] = "public, max-age=3600";

            return Results.File(
                opened.Value.Content,
                contentType: opened.Value.ContentType,
                fileDownloadName: meta.DisplayFileName);
        });

        // =========================================================================
        // 2. PRIVATE DELIVERY CONFIRMATION (Authorized Upload & Authorized Read)
        // =========================================================================

        app.MapPut("/api/orders/{id}/delivery-confirmation", [Authorize] async (
            string id,
            IFormFile file,
            ClaimsPrincipal user,
            IFileStorage storage,
            IUploadMetadataStore metadataStore,
            IAuthorizationService authService,
            CartModelRepositoryInterface cartRepo,
            CancellationToken ct) =>
        {
            var order = await cartRepo.GetByIdAsync(id, ct);
            if (order is null)
                return Results.NotFound(new { code = FileErrorCodes.NotFound, message = $"Order '{id}' not found." });

            var authResult = await authService.AuthorizeAsync(user, order, "CanUploadDeliveryConfirmation");
            if (!authResult.Succeeded)
                return Results.Forbid();

            await using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream, ct);

            var validation = await FileUploadValidator.ValidateAsync(
                file, memoryStream, MaxConfirmationBytes, ConfirmationExtensions, ct);

            if (!validation.IsValid)
                return Results.BadRequest(new { code = validation.ErrorCode, message = validation.ErrorMessage });

            var previous = await metadataStore.GetAsync("delivery-confirmation", id, ct);

            var saved = await storage.SaveAsync(
                memoryStream, file.FileName, file.ContentType, categoryFolder: "delivery-confirmations", ct);

            await metadataStore.SetAsync("delivery-confirmation", id, new StoredAssetMetadata
            {
                StoredFileName = saved.StoredFileName,
                DisplayFileName = saved.OriginalFileName,
                ContentType = saved.ContentType,
                SizeBytes = saved.SizeBytes
            }, ct);

            // Replacement deletes the previous file
            await storage.DeleteIfExistsAsync(previous?.StoredFileName, categoryFolder: "delivery-confirmations", ct);

            return Results.Ok(new
            {
                orderId = id,
                displayFileName = saved.OriginalFileName,
                contentType = saved.ContentType,
                sizeBytes = saved.SizeBytes
            });
        })
        .DisableAntiforgery();

        app.MapGet("/api/orders/{id}/delivery-confirmation", [Authorize] async (
            string id,
            ClaimsPrincipal user,
            HttpContext httpContext,
            IFileStorage storage,
            IUploadMetadataStore metadataStore,
            IAuthorizationService authService,
            CartModelRepositoryInterface cartRepo,
            CancellationToken ct) =>
        {
            var order = await cartRepo.GetByIdAsync(id, ct);
            if (order is null)
                return Results.NotFound(new { code = FileErrorCodes.NotFound, message = $"Order '{id}' not found." });

            var authResult = await authService.AuthorizeAsync(user, order, "CanViewDeliveryConfirmation");
            if (!authResult.Succeeded)
                return Results.Forbid();

            var meta = await metadataStore.GetAsync("delivery-confirmation", id, ct);
            if (meta is null)
                return Results.NotFound(new { code = FileErrorCodes.NotFound, message = "Delivery confirmation not found." });

            var opened = await storage.OpenReadAsync(
                meta.StoredFileName, "delivery-confirmations", meta.ContentType, ct);

            if (opened is null)
                return Results.NotFound(new { code = FileErrorCodes.NotFound, message = "Stored file missing." });

            httpContext.Response.Headers[HeaderNames.CacheControl] = "private, no-store";

            return Results.File(
                opened.Value.Content,
                contentType: opened.Value.ContentType,
                fileDownloadName: meta.DisplayFileName);
        });

        return app;
    }
}