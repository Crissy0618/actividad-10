Dictionary<int, string> estudiantes = new Dictionary<int, string>();
estudiantes.Add(1, "Juan");
estudiantes.Add(2, "María");
estudiantes.Add(3, "Pedro");

foreach (var item in estudiantes)
{
    Console.WriteLine($"ID: {item.Key}, Nombre: {item.Value}");

}
