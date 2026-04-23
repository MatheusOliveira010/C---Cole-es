/*
Dictionary<int, string> produtos = new Dictionary<int, string>
{
    { 4587963, "Teclado" },
    { 3374561, "Cadeira gamer" },
    { 2456987, "Notebook" },
    { 6356984, "Teclado" },
    { 8647921, "Mouse" },
};

Console.WriteLine(produtos[3374561]);

Dictionary<string, string> palavras = new Dictionary<string, string>
{
    { "Olá", "Hello"},
    { "Mundo", "World"},
};

Console.WriteLine($"A tradução de Olá é {palavras["Olá"]}");

// LISTANDO OS ALUNOS

Dictionary<string, decimal> informacaoAluno  = new Dictionary<string, decimal>();
informacaoAluno.Add("Matheus", 10);
informacaoAluno.Add("Maria", 7.4m);
informacaoAluno.Add("João", 5.9m);
informacaoAluno.Add("Ana", 8.1m);

foreach (var aluno in informacaoAluno)
{
    Console.WriteLine($"O aluno {aluno.Key} tem nota {aluno.Value}");
    Console.WriteLine("");
}
Console.WriteLine("");

// GERENCIANDO ITENS NO INVENTÁRIO

Dictionary<int, string> inventario = new Dictionary<int, string>()
        {
            { 1, "Espada Longa" },
            { 2, "Arco Curto" },
            { 3, "Escudo de Ferro" }
        };

Console.WriteLine("Itens no inventário inicial: ");
foreach (var item in inventario)
{
    Console.WriteLine($"ID: {item.Key} - Item: {item.Value}");
}
Console.WriteLine("");

inventario.Remove(2);
inventario.Add(4, "Poção de Vida");

Console.WriteLine("Itens no inventário atualizado: ");
foreach (var item in inventario)
{
    Console.WriteLine($"ID: {item.Key} - Item: {item.Value}");
}
Console.WriteLine("");

// MANIPULANDO DICIONÁRIOS

Dictionary<string, string> tarefas = new Dictionary<string, string>()
        {
            { "Refatorar módulo de login", "Ana" },
            { "Testar API de pagamentos", "Pedro" },
            { "Atualizar documentação", "Maria" },
        };

Console.WriteLine("Tarefas antes da atualização: ");
foreach (var tarefa in tarefas)
{
    Console.WriteLine($"Tarefa: {tarefa.Key} - Responsável: {tarefa.Value}");
}
Console.WriteLine("");

tarefas.Clear();

tarefas.Add("Implementar autenticação OAuth", "João");
tarefas.Add("Otimizar consultas SQL", "Maria");
tarefas.Add("Atualizar documentação", "Carlos");

Console.WriteLine("Tarefas após atualizações: ");
foreach (var tarefa in tarefas)
{
    Console.WriteLine($"Tarefa: {tarefa.Key} - Responsável: {tarefa.Value}");
}
*/