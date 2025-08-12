using AutoMapper;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using SignalR.DtoLayer.MessageDto;
using SignalR.EntityLayer.Entities;
using Message = SignalR.EntityLayer.Entities.Message;

namespace SignalRApi.Mapping
{
    public class MessageMapping : Profile
    {
        public MessageMapping()
        {
            CreateMap<CreateMessageDto,Message>().ReverseMap();
            CreateMap<ResultMessageDto, Message>().ReverseMap();
            CreateMap<GetByIdMessageDto, Message>().ReverseMap();
            CreateMap<UpdateMessageDto, Message>().ReverseMap();
        }
    }
}
