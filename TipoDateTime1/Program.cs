Console.WriteLine("# Struct DateTime #\n");

object risco = "================================";

// exibindo a data atual
DateTime hoje = DateTime.Now;
//Console.WriteLine("Data atual: " + hoje);

Console.WriteLine();

// criando uma data específica
DateTime dataHoje = new DateTime(2025, 08, 16);
//Console.WriteLine("Data hoje: " + dataHoje);

// criando data e hora específica
DateTime dataHoraHoje = new DateTime(2025, 08, 16, 15, 30, 0); // 16/08/2025 15:30:00
//Console.WriteLine("Data e hora específica: " + dataHoraHoje);

//espaço

Console.WriteLine(risco);
Console.WriteLine();

//extrair informações da data atual

//Console.WriteLine(hoje.Year);
//Console.WriteLine(hoje.Month);
//Console.WriteLine(hoje.Day);
//Console.WriteLine(hoje.Hour);
//Console.WriteLine(hoje.Minute);
//Console.WriteLine(hoje.Second);
//Console.WriteLine(hoje.Millisecond);

//adicionando valores 

Console.WriteLine($"hoje: {hoje}\n");

//Console.WriteLine(hoje.AddDays(30));
//Console.WriteLine(hoje.AddMonths(30));
//Console.WriteLine(hoje.AddHours(30));
//Console.WriteLine(hoje.AddYears(30));

//obter o dia da semana e do ano
Console.WriteLine(hoje.DayOfWeek);
Console.WriteLine(hoje.DayOfYear);

//data no formato longo e curto
Console.WriteLine(hoje.ToLongDateString());
Console.WriteLine(hoje.ToShortDateString());

Console.WriteLine(hoje.ToLongTimeString());
Console.WriteLine(hoje.ToShortTimeString());

Console.ReadKey();