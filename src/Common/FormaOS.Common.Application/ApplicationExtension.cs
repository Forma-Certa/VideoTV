namespace FormaOS.Common.Application;
public static class ApplicationExtension
{
    public static IServiceCollection AddApplication(this IServiceCollection servico, Assembly[] bibliotecasModulo)
    {
        servico.AddMediatR(config =>
        {
            config.RegisterServicesFromAssemblies(bibliotecasModulo);
            config.AddOpenBehavior(typeof(RequestLoggingPipelineBehavior<,>));
            config.AddOpenBehavior(typeof(ExceptionHandlingPipelineBehavior<,>));
            config.AddOpenBehavior(typeof(ValidationPipelineBehavior<,>));


        });
        servico.AddValidatorsFromAssemblies(bibliotecasModulo, includeInternalTypes: true);
        return servico;
    }
}
