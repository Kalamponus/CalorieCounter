using CalorieCounter.Application.DTO;
using CalorieCounter.Application.ErrorCodes;
using CalorieCounter.Application.Mapping;
using CalorieCounter.Domain.AggregatesModels;
using CalorieCounter.Infrastructure.Contexts;
using ErrorOr;
using MediatR;

namespace CalorieCounter.Application.UseCases.UserCases.Commands
{
    public class ChangeUserActivityLevelCommandHandler : IRequestHandler<ChangeUserActivityLevelCommand, ErrorOr<UserDto>>
    {
        private readonly UserContext _userContext;

        public ChangeUserActivityLevelCommandHandler(UserContext userContext)
        {
            _userContext = userContext;
        }

        public async Task<ErrorOr<UserDto>> Handle(ChangeUserActivityLevelCommand request, CancellationToken cancellationToken)
        {
            User? user = await _userContext.Users.FindAsync(request.Id, cancellationToken);

            if (user is null)
                return Error.NotFound(UserErrorCodes.NotFound, $"Couldn't find user {request.Id}");

            FluentResults.Result result = user.ChangePhysicalActivity(request.PhysicalActivityLevel);

            if (result.IsFailed)
            {
                List<Error> errors = result.Errors
                    .Select(e => Error.Validation(UserErrorCodes.UpdateFailed, e.Message))
                    .ToList();

                return errors;
            }

            await _userContext.SaveChangesAsync(cancellationToken);

            return user.MapToDto();
        }
    }
}
