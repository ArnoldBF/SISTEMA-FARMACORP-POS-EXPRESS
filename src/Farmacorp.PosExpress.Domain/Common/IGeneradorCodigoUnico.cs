

namespace Farmacorp.PosExpress.Domain.Common
{
    public interface IGeneradorCodigoUnico
    {

        string NuevoCodigoProducto();
        string NuevoCodigoBarra();

    }
}