using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace httpValidaCpf
{
    public class FnValidaCpf
    {
        private readonly ILogger _logger;

        public FnValidaCpf(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<FnValidaCpf>();
        }

        [Function("FnValidaCpf")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            _logger.LogInformation("Iniciando validação do CPF");

            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(requestBody))
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Informe o CPF.");
                return badResponse;
            }

            var cpf = requestBody.Trim();

            if (!ValidaCpf(cpf))
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("CPF inválido.");
                return badResponse;
            }

            var okResponse = req.CreateResponse(HttpStatusCode.OK);
            await okResponse.WriteStringAsync("CPF válido.");
            return okResponse;
        }

        public static bool ValidaCpf(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                return false;

            cpf = Regex.Replace(cpf, @"\D", "");

            if (cpf.Length != 11)
                return false;

            int[] numeros = new int[11];

            for (int i = 0; i < cpf.Length; i++)
                numeros[i] = cpf[i] - '0';

            int soma1 = 0;
            for (int i = 0; i < 9; i++)
                soma1 += numeros[i] * (10 - i);

            int resto1 = soma1 % 11;
            int digito1 = resto1 < 2 ? 0 : 11 - resto1;

            if (numeros[9] != digito1)
                return false;

            int soma2 = 0;
            for (int i = 0; i < 10; i++)
                soma2 += numeros[i] * (11 - i);

            int resto2 = soma2 % 11;
            int digito2 = resto2 < 2 ? 0 : 11 - resto2;

            return numeros[10] == digito2;
        }
    }
}