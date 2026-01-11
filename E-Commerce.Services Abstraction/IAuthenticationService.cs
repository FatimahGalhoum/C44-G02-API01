using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.IdentityDTOs;
using E_Commerce.Shared.DTOs.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services_Abstraction
{
    public interface IAuthenticationService
    {
        //Login
        //email, password => Token, DisplayName, Email
        Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO);

        //Register
        //email, displayname, username, password, phonenumber => Token, DisplayName, Email
        Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO);
        
        Task<bool> CheckEmailAsync(string email);
        Task<Result<UserDTO>> GetUserByEmailAsync(string email);

        //GetCurrentUserAddress
        Task<Result<AddressDTO>> GetCurrentUserAddressAsync(string email);

        //UpdateUserAddress
        Task<Result<AddressDTO>> UpdateUserAddressAsync(string email, AddressDTO addressDTO);
    }
}
