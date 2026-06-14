namespace BRB.Application.Common.Interfaces;

public interface IEventHandler<TEvent>
{
    Task Handle(TEvent domainEvent, CancellationToken cancellationToken);
}
