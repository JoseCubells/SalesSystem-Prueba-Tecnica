using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSystem.Application.DTOs;

public class CustomerDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    public string DocumentNumber { get; set; } = default!;
    public string Email { get; set; } = default!;
}
