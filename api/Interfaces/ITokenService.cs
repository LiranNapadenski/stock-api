using System;
using api.Models;

namespace api.Interface
{

    public interface ITokenService
    {

        string createToken(AppUser user);

    }

}