using ByteBankIO;
using System.Text;

partial class Program
{
    static void EscritaBinaria()//criar arquivo formato binario
    {
        using (var fs = new FileStream("contaCorrente.txt", FileMode.Create))
        using (var escritor = new BinaryWriter(fs))
        {
            escritor.Write(456);//agencia
            escritor.Write(546544);//num conta
            escritor.Write(4000.50);//saldo
            escritor.Write("Gustavo Santos");//nome
        }
    }

    static void LeituraBinaria()
    {
        using (var fs = new FileStream("contaCorrente.txt", FileMode.Open))//fazendo leitura do arquivo
        using (var leitor = new BinaryReader(fs))//fazendo leitura do arquivo
        {
            var agencia = leitor.ReadInt32();
            var numConta = leitor.ReadInt32();
            var saldo = leitor.ReadDouble();
            var nome = leitor.ReadString();

            Console.WriteLine($"{nome} - {numConta} - {saldo} - {agencia}");
        }
    }
}
