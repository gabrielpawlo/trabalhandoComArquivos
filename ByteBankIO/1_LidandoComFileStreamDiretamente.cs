using ByteBankIO;
using System.Text;

partial class Program
{
    static void LidandoComFileStreamDiretamente(string[] args)
    {
        var enderecoDoArquivo = "contas.txt";
        var numeroBytesLidos = -1;

        using (var fluxoDoArquivo = new FileStream(enderecoDoArquivo, FileMode.Open))//verificacao se fluxo e nulo
        {
            //var fluxoDoArquivo = new FileStream(enderecoDoArquivo, (FileMode)3); FileMode e um enum entao pode ser criado assim

            var buffer = new byte[1024];//1kbyt

            while (numeroBytesLidos != 0)//lendo o arquivo inteiro
            {
                numeroBytesLidos = fluxoDoArquivo.Read(buffer, 0, 1024);//ele vai pegar a quantidade de bytes do buffer e pega do 0 ate o 1024
                EscreverBuffer(buffer, numeroBytesLidos);
            }
            fluxoDoArquivo.Close();//"liberando" arquivo depois de ler ele inteiro

            Console.ReadLine();
        }
    }

    static void EscreverBuffer(byte[] buffer, int bytesLidos)
    {
        var utf8 = new UTF8Encoding();

        var texto = utf8.GetString(buffer, 0, bytesLidos);
        Console.Write(texto);

        /*foreach(byte b in buffer)
        {
            Console.Write(b);
            Console.Write(" ");
        }*/
    }
}