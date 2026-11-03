using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Text;
using System.Timers;
using Microsoft.Extensions.DependencyInjection;

namespace Veritas.Domain;

public static class DependencyInjection
{
    public static IServiceCollection AddDomainDI(this IServiceCollection services)
    {
        return services;
    }
    
}
