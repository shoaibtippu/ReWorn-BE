namespace ReWorn.Adapters.FastEndpoint.Endpoints.Account.SignUp;

public record SignUpEndpointRequest(string Email, string Password, string FullName, string? City, string? PhoneNumber);
