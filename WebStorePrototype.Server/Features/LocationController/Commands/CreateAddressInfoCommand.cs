using DAL.Models;
using MediatR;

namespace WebStorePrototype.Server.Features.LocationController.Commands
{
    public record CreateAddressInfoCommand(CityInfo CityInfo, StreetInfo StreetInfo, String HouseNumber) : IRequest<Location>;

    public class CreateAddressInfoCommandHandler : IRequestHandler<CreateAddressInfoCommand, Location>
    {
        public CreateAddressInfoCommandHandler()
        {
            
        }

        public Task<Location> Handle(CreateAddressInfoCommand request, CancellationToken cancellationToken)
        {
            AddressInfo addressInfo = new AddressInfo() { City = request.CityInfo, Street = request.StreetInfo, HouseNumber = request.HouseNumber };

        }
    }
}
