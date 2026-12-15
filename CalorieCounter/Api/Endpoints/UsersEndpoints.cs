using CalorieCounter.Api.Mapping;
using CalorieCounter.Application.DTO;
using CalorieCounter.Application.UseCases.UserCases.Commands;
using CalorieCounter.Application.UseCases.UserCases.Queries;
using Contracts.Requests;
using Contracts.Responses;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CalorieCounter.Api.Endpoints
{
    public static class UsersEndpoints
    {
        private const string BaseAddress = "/api/user";

        public static IEndpointRouteBuilder MapUsersEndpoints(this IEndpointRouteBuilder app)
        {
            RouteGroupBuilder user = app.MapGroup(BaseAddress);
            user.MapGet("/{id}", GetUser);
            user.MapPost("/", CreateUser);
            user.MapPut("/{id}", UpdateUserGeneralData);
            user.MapPut("/{id}/name", ChangeUserName);
            user.MapPut("/{id}/weight", UpdateWeight);
            user.MapPut("/{id}/target-weight", ChangeTargetWeight);

            return app;
        }

        private async static Task
            <Results<Ok<UserResponse>,
                NotFound,
                BadRequest<IEnumerable<string>>,
                ProblemHttpResult>>
        GetUser(Guid id, IMediator mediator)
        {
            GetUserInfoQuery query = new(id);
            ErrorOr<UserDto> commandResult = await mediator.Send(query);

            if (commandResult.IsError)
            {
                if (commandResult.FirstError.Type == ErrorType.NotFound)
                    return TypedResults.NotFound();
                else if (commandResult.FirstError.Type == ErrorType.Validation)
                    return TypedResults.BadRequest(commandResult.Errors.Select(e => e.Description));
                else
                    return TypedResults.Problem(); // Write errors into internal server logs
            }

            UserResponse response = commandResult.Value.MapToResponse();

            return TypedResults.Ok(response);
        }

        private async static Task
            <Results<Created<UserResponse>,
                BadRequest<IEnumerable<string>>,
                ValidationProblem,
                Conflict<IEnumerable<string>>>>
        CreateUser(CreateUserRequest request, IMediator mediator)
        {
            IEnumerable<string> errors = ValidateUserEnums(request.Gender, request.PhysicalActivityLevel);

            if (errors.Any())
                return TypedResults.BadRequest(errors);

            CreateUserCommand command = new(request.Name, request.Age, request.Gender.MapToDomain(), request.Weight, request.Height, request.PhysicalActivityLevel.MapToDomain(), request.TargetWeight);
            ErrorOr<UserDto> commandResult = await mediator.Send(command);

            if (commandResult.IsError)
            {
                IEnumerable<string> errorDescriptions = commandResult.Errors.Select(e => e.Description);

                if (commandResult.FirstError.Type == ErrorType.Validation)
                    return TypedResults.BadRequest(errorDescriptions); // Change to validation problem
                else if (commandResult.FirstError.Type == ErrorType.Conflict)
                    return TypedResults.Conflict(errorDescriptions);
            }

            UserResponse response = commandResult.Value.MapToResponse();

            return TypedResults.Created($"{BaseAddress}/{response.Id}", response);
        }

        private async static Task
            <Results<Ok<UserResponse>,
                NotFound<IEnumerable<string>>,
                BadRequest<IEnumerable<string>>,
                ProblemHttpResult>>
        ChangeUserName(Guid id, ChangeUserNameRequest request, IMediator mediator)
        {
            ChangeUserNameCommand command = new(id, request.NewName);
            ErrorOr<UserDto> commandResult = await mediator.Send(command);

            if (commandResult.IsError)
            {
                return GetErrors(commandResult);
            }

            UserResponse response = commandResult.Value.MapToResponse();

            return TypedResults.Ok(response);
        }

        private async static Task
            <Results<Ok<UserResponse>,
                NotFound<IEnumerable<string>>,
                BadRequest<IEnumerable<string>>,
                ProblemHttpResult>>
        UpdateUserGeneralData(Guid id, UpdateUserGeneralDataRequest request, IMediator mediator)
        {
            IEnumerable<string> errors = ValidateUserEnums(request.Gender, request.PhysicalActivityLevel);

            if (errors.Any())
                return TypedResults.BadRequest(errors);

            UpdateUserGeneralDataCommand command = new(id, request.Name, request.Age, request.Gender.MapToDomain(), request.Weight, request.Height, request.PhysicalActivityLevel.MapToDomain(), request.TargetWeight);
            ErrorOr<UserDto> commandResult = await mediator.Send(command);

            if (commandResult.IsError)
            {
                return GetErrors(commandResult);
            }

            UserResponse response = commandResult.Value.MapToResponse();

            return TypedResults.Ok(response);
        }

        private async static Task
            <Results<Ok<UserResponse>,
                NotFound<IEnumerable<string>>,
                BadRequest<IEnumerable<string>>,
                ProblemHttpResult>>
        UpdateWeight(Guid id, UpdateUserWeightRequest request, IMediator mediator)
        {
            UpdateUserWeightCommand command = new(id, request.Weight);
            ErrorOr<UserDto> commandResult = await mediator.Send(command);

            if (commandResult.IsError)
            {
                return GetErrors(commandResult);
            }

            UserResponse response = commandResult.Value.MapToResponse();

            return TypedResults.Ok(response);
        }

        private async static Task
            <Results<Ok<UserResponse>,
                NotFound<IEnumerable<string>>,
                BadRequest<IEnumerable<string>>,
                ProblemHttpResult>>
        ChangeTargetWeight(Guid id, ChangeUserTargetWeightRequest request, IMediator mediator)
        {
            ChangeUserTargetWeightCommand command = new(id, request.TargetWeight);
            ErrorOr<UserDto> commandResult = await mediator.Send(command);

            if (commandResult.IsError)
            {
                return GetErrors(commandResult);
            }

            UserResponse response = commandResult.Value.MapToResponse();

            return TypedResults.Ok(response);
        }

        private static Results<Ok<UserResponse>,
                NotFound<IEnumerable<string>>,
                BadRequest<IEnumerable<string>>,
                ProblemHttpResult> GetErrors(ErrorOr<UserDto> commandResult)
        {
            IEnumerable<string> errorDescriptions = commandResult.Errors.Select(e => e.Description);
            switch (commandResult.FirstError.Type)
            {
                case ErrorType.NotFound:
                    return TypedResults.NotFound(errorDescriptions);
                case ErrorType.Validation:
                    return TypedResults.BadRequest(errorDescriptions);
                default:
                    return TypedResults.Problem(commandResult.FirstError.Description);
            }
        }

        private static List<string> ValidateUserEnums(
            Contracts.Common.Gender gender,
            Contracts.Common.PhysicalActivityLevel activityLevel)
        {
            List<string> errors = [];

            if (!Enum.IsDefined(gender))
                errors.Add($"Unknown gender index: {(int)gender}");

            if (!Enum.IsDefined(activityLevel))
                errors.Add($"Unknown activity level index: {(int)activityLevel}");

            return errors;
        }
    }
}
