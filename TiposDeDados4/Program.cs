// See https://aka.ms/new-console-template for more information

//object = variável coringa {suporta diversos tipos de dados} (tipo var do Java)
object risco = "==========================================================";

Console.WriteLine(risco);
Console.WriteLine(" TESTANDO O TIPO OBJECT");
Console.WriteLine(risco);
Console.WriteLine();
object nota = 10;
object valor1 = 8.55m;
object nome1 = "Bruno";
object ativada = true;
object letra = 'A';

void ExibirVariaveis()
{
    // $ serve para criar uma string interpolada, ou seja,
    // pode colocar variáveis e expressões direto dentro da string,
    // usando { }, sem precisar ficar concatenando com +.

    Console.WriteLine($"{nota} \n" +
        $"{valor1} \n" +
        $"{nome1} \n" +
        $"{ativada} \n" +
        $"{letra} \n");
}

ExibirVariaveis();

Console.WriteLine(risco);
Console.WriteLine(" Definindo variáveis do tipo string e object e dynamic   ");
Console.WriteLine(risco);

Console.WriteLine();
// A Variável string/String não é recomendada para textos que serão modificados muitas vezes. 
// Para isto, existe o StringBuilder.

string nome = "Curso C#";
String titulo = "Curso C# Essencial";

Console.WriteLine(nome);
Console.WriteLine(titulo);

Console.ReadLine();
