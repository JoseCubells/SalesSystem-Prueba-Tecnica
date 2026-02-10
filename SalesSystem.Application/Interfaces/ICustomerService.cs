using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SalesSystem.Application.DTOs;

namespace SalesSystem.Application.Interfaces;

public interface ICustomerService
{
    Task<int> CreateAsync(CreateCustomerDto dto);
    Task<IEnumerable<CustomerDto>> GetAllAsync();
    Task<CustomerDto?> GetByIdAsync(int id);
}
