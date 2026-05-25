using AutoMapper;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.Application.Transactions.Mappings;

public sealed class TransactionMappingProfile : Profile
{
    public TransactionMappingProfile()
    {
        CreateMap<LedgerEntry, LedgerEntryDto>()
            .ForMember(d => d.EntryType, o => o.MapFrom(s => s.EntryType.ToString()));

        CreateMap<Transaction, TransferSummaryDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));

        CreateMap<Transaction, TransferDetailsDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));
    }
}
