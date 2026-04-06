using Azure;
using ESavarApp.BusinessLogic.Implimentation;
using ESavarApp.Models;
using Microsoft.AspNetCore.JsonPatch;

namespace ESavarApp.BusinessLogic.Contracts
{
    public interface ICustomerRepository : IGenericRepository<Customer, CustomerCreate, CustomerUpdate, CustomerResponse>
    {

    }
}
