

using Farmacorp.PosExpress.Domain.Common;
using Farmacorp.PosExpress.Domain.Policies;

namespace Farmacorp.PosExpress.Application.Services
{
    public class ReglasDeNegocioProveedor : IReglasDeNegocioProveedor
    {

        private IReglasDeNegocio _reglas = new ReglasDeNegocioBase();

        public ModoNegocio ModoActual { get; private set; } = ModoNegocio.Base;

        public IReglasDeNegocio Reglas => _reglas;

        public void ElegirModo(ModoNegocio modo)
        {
            ModoActual = modo;
            _reglas = modo == ModoNegocio.GanaMax
            ? new ReglasDeNegocioGanaMax()
            : new ReglasDeNegocioBase();
        }

    }
}