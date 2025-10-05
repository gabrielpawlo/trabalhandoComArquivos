using ByteBankIO;
using System.Text;
partial class Program
{
    static void CriarArquivoComWriter()//criar arquivo jeito mais simplificada
    {
        var caminhoNovoArquivo = "contasExportadas.csv";

        using (var fluxoDeArquivo = new FileStream(caminhoNovoArquivo, FileMode.Create))//createnew vai criar arquivo se nao existir aquele arquivo
        using (var escritor = new StreamWriter(fluxoDeArquivo))//o fluxo do arquivo virou a var escritor - StreamWriter
        {
            escritor.Write("4724,678321,524.2,Pedro");
        }
    }

    static void TesterEscrita()
    {
        var caminhoNovoArquivo = "teste.txt";

        using (var fluxoDeArquivo = new FileStream(caminhoNovoArquivo, FileMode.Create))//createnew vai criar arquivo se nao existir aquele arquivo
        using (var escritor = new StreamWriter(fluxoDeArquivo))//o fluxo do arquivo virou a var escritor - StreamWriter
        {
            for(int i = 0; i < 100000; i++)
            {
                escritor.WriteLine($"Teste velocidade {i}");
                escritor.Flush();//despeja o buffer para o stream - nao demora pros dados ir para o arquivo
                //flush == tempo real || O método Flush limpa os buffers do fluxo fazendo com que
                //os dados armazenados nele sejam gravados no arquivo
                Console.WriteLine($"Linha escrita {i} no arquivo");
                Console.ReadLine();
            }
        }
    }
}
