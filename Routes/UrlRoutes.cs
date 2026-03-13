namespace Routes;

public static class UrlRoutes
{
    public static void MapUrlRoutes(this IEndpointRouteBuilder routes)
    {
        
            // throw new ArgumentNullException("Website URL is not detected");

        var group  = routes.MapGroup("/api/url");

        group.MapPost("/shorten", () => "This is a test 1");

        group.MapGet("/{shortenHash}", (string shortenHash, IConfiguration config) => "This is a test 2");
    }   
}
