using Grpc.Core;
using AkvelonSmallAPI.Grpc;
using AkvelonSmallAPI.src.Application.Interfaces;

namespace AkvelonSmallAPI.src.Infrastructure.Grpc.Server;

public class UserGrpcService : UserService.UserServiceBase
{
    private readonly IPersonService _personService;

    public UserGrpcService(IPersonService personService)
    {
        _personService = personService;
    }

    public override async Task<UserReply> GetUserById(UserRequest request, ServerCallContext context)
    {
        var person = await _personService.GetByIdWithPostsAsync(request.Id);

        if (person == null)
            throw new RpcException(new Status(StatusCode.NotFound, $"User with Id {request.Id} not found"));

        var reply = new UserReply
        {
            Id = person.Id,
            FirstName = person.FirstName,
            LastName = person.LastName
        };

       
        reply.Postes.AddRange(person.Posts.Select(r => r.Title));

        return reply;
    }
}
