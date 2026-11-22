using Microsoft.AspNetCore.Http.HttpResults;
using AuthServiceContracts.Requests;
using AuthServiceContracts.Responses;

namespace AuthService.Api.Endpoints
{
    public static class AccountEndpoints
    {

        private const string BaseAddress = "/api/account";

        public static IEndpointRouteBuilder MapUsersEndpoints(this IEndpointRouteBuilder app)
        {
            RouteGroupBuilder user = app.MapGroup(BaseAddress);
            user.MapGet("/", LogInUserAccount);
            user.MapPost("/", RegisterUser);
            user.MapPost("/{id}", DeleteUserAccount);
            user.MapPut("/{id}/password", ChangeAccountPassword);
            user.MapPut("/{id}/email", ChangeAccountEmail);

            return app;
        }

        private static async Task
            <Results<Ok<RegisterAccountResponse>,
                BadRequest<IEnumerable<string>>,
                Conflict<IEnumerable<string>>,
                UnauthorizedHttpResult>> 
        RegisterUser(RegisterAccountRequest request)
        {
            RegisterAccountResponse response = new();
            return TypedResults.Ok(response);
        }

        private static async Task
            <Results<Ok<LogInAccountResponse>,
                BadRequest<IEnumerable<string>>>>
        LogInUserAccount(LogInAccountRequest request)
        {
            LogInAccountResponse response = new();
            return TypedResults.Ok(response);
        }

        private static async Task
            <Results<Ok<DeleteAccountResponse>,
                NotFound<IEnumerable<string>>,
                BadRequest<IEnumerable<string>>,
                UnauthorizedHttpResult>>
        DeleteUserAccount(DeleteAccountRequest request)
        {
            DeleteAccountResponse response = new();
            return TypedResults.Ok(response);
        }

        private static async Task
            <Results<Ok<ChangeAccountPasswordResponse>,
                NotFound<IEnumerable<string>>,
                BadRequest<IEnumerable<string>>,
                UnauthorizedHttpResult>>
        ChangeAccountPassword(ChangeAccountPasswordRequest request)
        {
            ChangeAccountPasswordResponse response = new();
            return TypedResults.Ok(response);
        }

        private static async Task
            <Results<Ok<ChangeAccountEmailResponse>,
                NotFound<IEnumerable<string>>,
                BadRequest<IEnumerable<string>>,
                UnauthorizedHttpResult>>
        ChangeAccountEmail(ChangeAccountEmailRequest request)
        {
            ChangeAccountEmailResponse response = new();
            return TypedResults.Ok(response);
        }
    }
}
