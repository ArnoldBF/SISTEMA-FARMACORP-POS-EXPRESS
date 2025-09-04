using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Farmacorp.PosExpress.Domain.Common;

namespace Farmacorp.PosExpress.Infrastructure.Services
{
    public class GeneradorCodigoUnico : IGeneradorCodigoUnico
    {

        private static string NuevoCodigo(string prefijo)
        {
            Span<byte> bytes = stackalloc byte[9];
            RandomNumberGenerator.Fill(bytes);
            var codigo = Convert.ToBase64String(bytes)
            .Replace('+', 'X')
            .Replace('/', 'Y')
            .Replace('=', 'Z')
            .Substring(0, 12)
            .ToUpperInvariant();

            return $"{prefijo}{codigo}";
        }
        public string NuevoCodigoBarra() => NuevoCodigo("BAR-");


        public string NuevoCodigoProducto() => NuevoCodigo("PRD-");

    }
}