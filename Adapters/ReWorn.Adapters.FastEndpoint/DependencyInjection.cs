namespace ReWorn.Adapters.FastEndpoint;

public static class DependencyInjection
{
    public static IServiceCollection AddFastEndpointAdapter(this IServiceCollection services)
    {
        services.AddFastEndpoints();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IOfferService, OfferService>();
        services.AddScoped<IWishlistService, WishlistService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IConversationService, ConversationService>();
        services.AddScoped<IAdminService, AdminService>();
        return services;
    }
}
