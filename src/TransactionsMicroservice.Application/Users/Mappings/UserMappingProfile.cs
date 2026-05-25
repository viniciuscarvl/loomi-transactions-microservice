using AutoMapper;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.Application.Users.Mappings;

public sealed class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<User, UserDto>();
    }
}
