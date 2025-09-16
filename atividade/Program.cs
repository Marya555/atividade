// Atividade 1
string nome;
int idade;
string cidade;
string programacao;
string hobbies;

Console.WriteLine("Digite seu nome:");
nome = Console.ReadLine();

Console.WriteLine("Digite sua idade:");
idade = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Digite a sua cidade:");
cidade = Console.ReadLine();

Console.WriteLine("Digite a sua área da programação que mais gosta:");
programacao = Console.ReadLine();

Console.WriteLine("Digite seus hobbies:");
hobbies = Console.ReadLine();

Console.WriteLine($"O seu nome é {nome}, você tem {idade} anos, sua cidade é {cidade}, sua área da programação que mais gosta é {programacao} e seus hobbies são {hobbies}");

// Atividade 2
Console.WriteLine("Digite uma letra:");
char letra = Convert.ToChar(Console.ReadLine().ToUpper());
Console.ReadLine();
Console.WriteLine($"Você digitou a letra: {letra}");

Console.WriteLine("\n :");

// Atividade 3
Console.WriteLine("Digite o primeiro número inteiro:");
int num1 = Convert.ToInt16(Console.ReadLine());
Console.ReadLine();

Console.WriteLine("Digite o segundo número inteiro:");
int num2 = Convert.ToInt16(Console.ReadLine());

int soma = num1 + num2;
Console.WriteLine($"A soma de {num1} + {num2} é: {soma}");


