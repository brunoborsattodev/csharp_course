
Console.WriteLine("Nullable Type\n");

// nullable type ou tipos anuláveis permitem atribuir um valor nulo a um tipo de valor

int valor = 100;
//Console.WriteLine(valor);

// nullable<T> <nome> = null; (T = int, double, decimal, bool, etc.)

Nullable<int> i = null;
Nullable<double> d= null;
Nullable<bool> ab = null;

//Console.WriteLine(i);
//Console.WriteLine(d);
//Console.WriteLine(ab);

//não exibe nada porque é nulo
// para simplificar a sintaxe, podemos usar o ? após o tipo de valor
//exemplo:
// int? i = null;
// double? d = null;    
// bool? b = null;
// float? f = null;

int? i2 = null;
double? d2 = null;
bool? b2 = null;
float? f2 = null;

//Console.WriteLine(i2);
//Console.WriteLine(d2);
//Console.WriteLine(b2);
//Console.WriteLine(f2);

//convertendo um nullable type para um tipo de valor não anulável
// utilizando o operador de coalescência nula (??) pode-se fazer uma conversão segura e direta

//exemplo:
// int? a = null;
// int b = a ?? 0; 
// se i3 for nulo, atribui 0 a i4

int? a = 1;
int b = a ?? 0;

Console.WriteLine(b);

//propriedade HasValue e Value
// HasValue retorna true se o valor não for nulo.
// Value retorna o valor do tipo anulável, se não for nulo, caso contrário gera uma exceção.

// exemplo: if (i2.HasValue)
//{
//    Console.WriteLine(i2.Value);
//}
//else
//{
//    Console.WriteLine("i2 é nulo");
//}

