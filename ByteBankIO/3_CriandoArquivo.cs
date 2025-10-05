using System.Text;
using ByteBankIO;

partial class Program
{
    static void CriarArquivo()
    {
        var caminhoArquivo = "contasExportadas.csv";

        using (var fluxoDeArquivo = new FileStream(caminhoArquivo, FileMode.Create))//criar novo arquivo
        {
            var contaComoString = "456, 7895, 4785.40, Gustavo Santos";

            var encoding = Encoding.UTF8;

            var bytes = encoding.GetBytes(contaComoString);//pega bytes do contacomostring

            fluxoDeArquivo.Write(bytes, 0, bytes.Length);//escreve inves de ler
        }
    }


}
