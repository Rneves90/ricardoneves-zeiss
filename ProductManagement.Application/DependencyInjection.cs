using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ProductManagement.Application.Common.Behaviours;
using ProductManagement.Application.Products.Validations;

namespace ProductManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);

            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);

        services.AddAutoMapper(cfg =>
        {
            cfg.LicenseKey = "eyJhbGciOiJSUzI1NiIsImtpZCI6Ikx1Y2t5UGVubnlTb2Z0d2FyZUxpY2Vuc2VLZXkvYmJiMTNhY2I1OTkwNGQ4OWI0Y2IxYzg1ZjA4OGNjZjkiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2x1Y2t5cGVubnlzb2Z0d2FyZS5jb20iLCJhdWQiOiJMdWNreVBlbm55U29mdHdhcmUiLCJleHAiOiIxODE0MzEzNjAwIiwiaWF0IjoiMTc4MjgwODUwMCIsImFjY291bnRfaWQiOiIwMTlmMTdhYTE2MDE3MWMxOTc2NmI1ZTFjZjNmZTI4ZCIsImN1c3RvbWVyX2lkIjoiY3RtXzAxa3didG5wOGhtc2FoODBnZndhYmJqdmI5Iiwic3ViX2lkIjoiLSIsImVkaXRpb24iOiIwIiwidHlwZSI6IjIifQ.l2qgYevCBmkTXKeTkgYKL045opYwziWtKePkGBjuIZPuJtdtgpdm2iLy1HGdb91S1lDmWp8mWu-Vbh-M39hm-8cofL7vZ1_gQGZgyUN1SddBEzHFR9e6rqr15QE8BaKqusS5P-rT5ucKF1EufNGfrtJydfAeyNndkfwB115v5haq9yag2Ih2TjpGhkfg0ndKkOHeaaIhPfU-3pEcEUuPmHJ7vNNQR6AOOKgBGyS07z4zvHc4ygPd7JbUTnN928muLPyoqkxXmw08BuW17W25D7yVOQAHORHPwBNo0Wp0-XAFt0BrW74JQOKzrHoJVe20ZSQ6DjkrGYD6p47SaNxDGw";
            cfg.AddMaps(assembly);
        });

        services.AddScoped<ProductValidationMethods>();

        return services;
    }
}