using ByteBankIO;
using System.Text;

partial class Program
{
    static void LidandoArquivoComStreamReader(string[] args)//manipulando arquivo de um jeito mais facil sem ter que trabalhar com buffer e bytes para string
    {//usando  StreamReader
        var enderecoDoArquivo = "contas.txt";

        using (var fluxoDeArquivo = new FileStream(enderecoDoArquivo, FileMode.Open))
        {
            var leitor = new StreamReader(fluxoDeArquivo);//streamreader tem metodos que le o arquivo

            //var linha = leitor.ReadLine();//le a linha

            //var texto = leitor.ReadToEnd();//le ate o final do arquivo || le o arquivo completo arquivo grande prejudica

            //var numero = leitor.Read();//proximo caractero do fluxo como byte

            while (!leitor.EndOfStream)//equanto nao chegar no fim do fluxo
            {
                var linha = leitor.ReadLine();//mostrando de linha a linha
                var contaCorrente = ConverterStringParaContaCorrente(linha);

                var msg = $"{contaCorrente.Titular.Nome} - Conta numero: {contaCorrente.Numero} - Agencia: {contaCorrente.Agencia} - Saldo: {contaCorrente.Saldo}";
                Console.WriteLine(msg);
            }
            CriarArquivo();
        }

        Console.ReadLine();

    }



    static ContaCorrente ConverterStringParaContaCorrente(string linha)
    {
        var campos = linha.Split(',');//separar strings por espaco

        var agencia = int.Parse(campos[0]);
        var numeroConta = int.Parse(campos[1]);
        var saldoConta = double.Parse(campos[2].Replace('.', ','));//modificar o saldo colocar a virgula
        var nomeTitular = campos[3];




        var titular = new Cliente { Nome = nomeTitular };

        var resultado = new ContaCorrente(agencia, numeroConta);
        resultado.Depositar(saldoConta);
        resultado.Titular = titular;

        return resultado;
    }
}