/*
List<string> listaFuncionarios = new List<string>
{
    "João", "Maria", "Cláudia", "Oscar"
};

Console.WriteLine(listaFuncionarios[2]);
Console.WriteLine("");

int indice = listaFuncionarios.IndexOf("Oscar");
Console.WriteLine($"Oscar está no indice = {indice}");
Console.WriteLine("");

listaFuncionarios.Sort();
foreach (var funcionario in listaFuncionarios)
{
    Console.WriteLine(funcionario);
}
Console.WriteLine("");

listaFuncionarios.Add("Iasmin");
listaFuncionarios.Remove("Oscar");
foreach (var funcionario in listaFuncionarios)
{
    Console.WriteLine(funcionario);
}
Console.WriteLine("");

listaFuncionarios.Reverse();
foreach (var funcionario in listaFuncionarios)
{
    Console.WriteLine(funcionario);
}

// REVELANDO MENSAGENS

List<char> mensagem = new List<char>
        {
            'o', 'd', 'n', 'u', 'm', ' ', 'á', 'l', 'o'
        };


mensagem.Reverse();

foreach (char letra in mensagem)
{
    Console.WriteLine(letra);
}
Console.WriteLine("");

// MANIPULANDO LISTAS

List<string> nomes = new List<string> { "Ana", "Carlos", "Mariana", "João", "Lúcia" };

nomes.Sort();
Console.WriteLine("Nomes da lista em ordem: ");
Console.WriteLine(string.Join(", ", nomes));

Console.WriteLine("-----------------------------------");

nomes.Reverse();
Console.WriteLine("Nomes da lista invertida a ordem: ");
Console.WriteLine(string.Join(", ", nomes));

Console.WriteLine("-----------------------------------");

string primeiro = nomes[0];
nomes.Remove(primeiro);
nomes.Add(primeiro);
Console.WriteLine("Após remover o primeiro e adicioná-lo: ");
Console.WriteLine(string.Join(", ", nomes));
Console.WriteLine("-----------------------------------");

Console.WriteLine($"O nome no indice 3 é: {nomes[3]}");
Console.WriteLine("");

// CONSOLIDANDO LISTAS DE PRODUTOS

List<string> produtosPrincipal = new List<string> { "Mouse", "Teclado", "Monitor", "Joystick"};
List<string> produtosSecundaria = new List<string> { "Headset", "Webcam", "Smartphone", "Mousepad"};

produtosPrincipal.AddRange(produtosSecundaria);

Console.WriteLine("Lista de produtos:");
foreach (string produto in produtosPrincipal)
{
    Console.WriteLine(produto);
}
*/