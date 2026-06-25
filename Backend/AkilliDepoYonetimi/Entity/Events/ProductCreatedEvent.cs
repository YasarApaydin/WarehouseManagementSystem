using MediatR;

namespace Entity.Events;
public sealed record ProductCreatedEvent(Guid ProductId,Guid CompanyId,int InitialStock): INotification;