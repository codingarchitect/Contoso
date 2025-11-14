using AutoMapper;
using Contoso.AccountService.Domain.Entities;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.AutoMapper.DtoMappingProfile", Version = "1.0")]

namespace Contoso.AccountService.Application.Contacts
{
    public class ContactDtoProfile : Profile
    {
        public ContactDtoProfile()
        {
            CreateMap<Contact, ContactDto>();
        }
    }

    public static class ContactDtoMappingExtensions
    {
        public static ContactDto MapToContactDto(this Contact projectFrom, IMapper mapper) => mapper.Map<ContactDto>(projectFrom);

        public static List<ContactDto> MapToContactDtoList(this IEnumerable<Contact> projectFrom, IMapper mapper) => projectFrom.Select(x => x.MapToContactDto(mapper)).ToList();
    }
}