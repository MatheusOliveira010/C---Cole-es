/*
string[] funcionarios = { "João", "Maria", "Cláudia", "Oscar" };
Console.WriteLine(funcionarios[2]);
Console.WriteLine("");

int indice = Array.IndexOf(funcionarios, "Oscar"); // Retorna o índice do elemento no array
Console.WriteLine($"Posição do Oscar = {indice}");
Console.WriteLine("");

Array.Sort(funcionarios); // Ordena o array em ordem alfabética
foreach (string nome in funcionarios)
{
    Console.WriteLine(nome);
}

Console.WriteLine("");
string[] novoArray = new string[5];
Array.Copy(funcionarios, novoArray, funcionarios.Length); // Copia os elementos do array original para o novo array
foreach (string nome in novoArray)
{
    Console.WriteLine(nome);
}

novoArray[4] = "Joana"; // Adiciona um novo elemento ao novo array
foreach (string nome in novoArray)
{
    Console.WriteLine(nome);
}


// SOMANDO OS VALORES DE UM ARRAY
double[] doacoes = { 103.54, 259.72, 82.16, 154.87, 364.45, 14.49 };
double soma = 0;

Console.WriteLine("Doações recebidas: ");
foreach (double recebido in doacoes)
{
    Console.WriteLine(recebido);
}
Console.WriteLine("");
for (int i = 0; i < doacoes.Length; i++)
{
    soma+= doacoes[i];
}
Console.WriteLine($"Valor total das doações: {soma}");


// ORDENANDO LISTAS
string[] nomes = { "Fernanda", "Eduardo", "Gustavo", "Carolina", "Alice", "Bruno", "Daniel" };

Array.Sort(nomes);
Console.WriteLine("Nomes ordenados em ordem alfabética: ");
foreach (string nome in nomes)
{
    Console.WriteLine(nome);
}

Console.WriteLine("");

Console.WriteLine($"O terceiro nome da lista após a ordenação é: {nomes[2]}");


// DESVENDANDO O CÓDIGO
int[] numeros = { 5, 42, 8, 11, 23, 1, 14, 30, 19, 27, 36, 2, 50, 7, 18, 9 };

int primeiro = Array.IndexOf(numeros, 19);
int segundo = Array.IndexOf(numeros, 42);
int terceiro = Array.IndexOf(numeros, 7);

Console.WriteLine($"A combinação é: {primeiro} - {segundo} - {terceiro}");
*/
