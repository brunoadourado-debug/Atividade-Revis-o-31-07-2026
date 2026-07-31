using AtividadePOO;

// Console.WriteLine($"Titular : {contaCorrente.Titular}");

// Console.WriteLine($"Saldo : {contaCorrente.Saldo}");


// contaCorrente.Depositar(2200);

// Console.WriteLine(contaCorrente.Saldo);



// Console.WriteLine($"Titular : {contapoupanca.Titular}");

// Console.WriteLine($"Saldo : {contapoupanca.Saldo}");

// contapoupanca.Depositar(0);

// Console.WriteLine(contapoupanca.Saldo);

// contapoupanca.Sacar(1000);

// Console.WriteLine(contapoupanca.Saldo);


ContaCorrente contaCorrente = new ContaCorrente("Bruno", 1000);
Contapoupanca contapoupanca = new Contapoupanca("Lucao", 1000);


bool menu = true;

while (menu)
{
Console.WriteLine("Escolha o metodo que deseja \n [0] Conta Corrente \n [1] Conta Poupança \n [2] Sair");

int opcao = int.Parse(Console.ReadLine());

switch (opcao)
{
    case 0:
       Console.WriteLine($"Nome : {contaCorrente.Titular}");
        Console.WriteLine($"Saldo : {contaCorrente.Saldo}");

        Console.WriteLine("Escolha o metodo que deseja [0] Saque [1] Deposito ");
        int opcaosaquedeposito = int.Parse(Console.ReadLine());
        switch (opcaosaquedeposito)
        {
            case 0:
                Console.WriteLine($"Saldo atual {contaCorrente.Saldo}");
                Console.WriteLine("-------------------------------------------------------");
                Console.WriteLine("Informe o valor que deseja sacar");
                int ValorSaque = int.Parse(Console.ReadLine());
                contaCorrente.Sacar(ValorSaque);
                Console.WriteLine($"Saldo atual pós saque {contaCorrente.Saldo}");
                break;

            case 1:
                Console.WriteLine($"Saldo atual {contaCorrente.Saldo}");
                Console.WriteLine("-------------------------------------------------------");
                Console.WriteLine("Informe o valor que deseja Depositar");
                int ValorDeposito = int.Parse(Console.ReadLine());
                contaCorrente.Depositar(ValorDeposito);
                Console.WriteLine($"Saldo atual pós deposito {contaCorrente.Saldo}");
                break;
        }
        
        break;


    case 1:
        Console.WriteLine($"Nome : {contapoupanca.Titular}");
        Console.WriteLine($"Saldo : {contapoupanca.Saldo}");

        Console.WriteLine("Escolha o metodo que deseja [0] Saque [1] Deposito ");
        int opcaosaquedepositopoupanca = int.Parse(Console.ReadLine());
        switch (opcaosaquedepositopoupanca)
        {
            case 0:
                Console.WriteLine($"Saldo atual {contaCorrente.Saldo}");
                Console.WriteLine("-------------------------------------------------------");
                Console.WriteLine("Informe o valor que deseja sacar");
                int ValorSaque = int.Parse(Console.ReadLine());
                contaCorrente.Sacar(ValorSaque);
                Console.WriteLine($"Saldo atual pos saque {contaCorrente.Saldo}");
                break;

            case 1:
                Console.WriteLine($"Saldo atual {contaCorrente.Saldo}");
                Console.WriteLine("-------------------------------------------------------");
                Console.WriteLine("Informe o valor que deseja Depositar");
                int ValorDeposito = int.Parse(Console.ReadLine());
                contaCorrente.Depositar(ValorDeposito);
                Console.WriteLine($"Saldo atual pos Deposito {contaCorrente.Saldo}");
                break;
        }
        break;


        case 2:
        menu = false;
        break;


    default: Console.WriteLine("Opção invalida."); break;

}
}