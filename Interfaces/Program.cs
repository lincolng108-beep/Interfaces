using Interfaces.Entidades;
using Interfaces.Serviços;
using System.Globalization;

Console.WriteLine("Digite os dados do contrato:");
Console.Write("Número: ");
int numero = int.Parse(Console.ReadLine());
Console.Write("Data: ");
DateTime data = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
Console.Write("Valor do contrato: ");
double valorContrato = double.Parse(Console.ReadLine(),CultureInfo.InvariantCulture);
Console.Write("Digite o número de parcelas: ");
int parcelas = int.Parse(Console.ReadLine());

Contrato contrato = new Contrato(numero, data, valorContrato);
ServicoPaypal servicoPaypal = new ServicoPaypal();
ServicoContrato servicoContrato = new ServicoContrato(servicoPaypal);
servicoContrato.GerarContrato(contrato, parcelas);

Console.WriteLine();
Console.WriteLine("Parcelas:");
foreach (Parcela parcela in contrato.Parcelas)
{
    Console.WriteLine(parcela);
}

