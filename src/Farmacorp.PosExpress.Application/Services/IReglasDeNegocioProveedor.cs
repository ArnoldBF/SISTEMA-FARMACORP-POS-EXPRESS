using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Farmacorp.PosExpress.Domain.Common;
using Farmacorp.PosExpress.Domain.Policies;

namespace Farmacorp.PosExpress.Application.Services
{
    public interface IReglasDeNegocioProveedor
    {
        ModoNegocio ModoActual { get; }
        IReglasDeNegocio Reglas { get; }

        void ElegirModo(ModoNegocio modo);
    }
}