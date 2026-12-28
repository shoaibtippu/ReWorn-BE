namespace ReWorn.Adapters.PostgreSql;

public static class DependencyInjection
{
    public static IServiceCollection AddPostgreSqlAdapter(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(opts =>
            opts.UseNpgsql(configuration.GetConnectionString("Default")));

        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IWishlistRepository, WishlistRepository>();
        services.AddScoped<IOfferRepository, OfferRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IAdminRepository, AdminRepository>();
        services.AddScoped<IBrandRepository, BrandRepository>();
        services.AddScoped<IProductImageRepository, ProductImageRepository>();

        return services;
    }
}
