using AutoMapper;
using Contoso.AccountService.Domain.Entities;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.AutoMapper.DtoMappingProfile", Version = "1.0")]

namespace Contoso.AccountService.Application.Suppliers
{
    public class SupplierDtoProfile : Profile
    {
        public SupplierDtoProfile()
        {
            CreateMap<Supplier, SupplierDto>();
        }
    }

    public static class SupplierDtoMappingExtensions
    {
        public static SupplierDto MapToSupplierDto(this Supplier projectFrom, IMapper mapper) => mapper.Map<SupplierDto>(projectFrom);

        public static List<SupplierDto> MapToSupplierDtoList(this IEnumerable<Supplier> projectFrom, IMapper mapper) => projectFrom.Select(x => x.MapToSupplierDto(mapper)).ToList();
    }
}