using core.Models;
using Microsoft.AspNetCore.Http;


namespace core.Interfaces
{
    public interface IActiveUser
    {
        User ActiveUser { get; }
    }
}