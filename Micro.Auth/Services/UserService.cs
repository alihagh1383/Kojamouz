using Common.Exception.Ex;
using Grpc.Core;
using Micro.Auth.Repositories.Interface;
using Micro.Share;
using Microsoft.AspNetCore.Authorization;

namespace Micro.Auth.Services;

public class UserService(IUserDbRepo userRepo) : Share.UserService.UserServiceBase
{
    [Authorize(Roles = "Micro")]
    public override Task<ChickInRoleRes> CheckInRole(CheckInRoleReq request, ServerCallContext context)
    {
        if (userRepo.GetById(Guid.Parse(request.UserId)) is not { } u) throw new UserIdNotExistEx();
        return Task.FromResult(new ChickInRoleRes() { UserId = request.UserId, Role = request.Role, InRole = u.Roles.Any(p => p == request.Role) });
    }
    [Authorize(Roles = "Micro")]
    public override Task<AddRoleRes> AddRole(AddRoleReq request, ServerCallContext context)
    {
        userRepo.AddRole(Guid.Parse(request.UserId), request.Role);
        return Task.FromResult(new AddRoleRes());
    }
}