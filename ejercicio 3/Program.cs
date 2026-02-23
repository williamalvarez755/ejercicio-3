Console.WriteLine("1 Estudiante");
Console.WriteLine("2 Docente");
Console.WriteLine("3 Administrativo");
Console.WriteLine("4 Externo");
int cliente = int.Parse(Console.ReadLine());
Console.WriteLine("Ingrese monto base:");
double monto = double.Parse(Console.ReadLine());
Console.WriteLine("1 Efectivo");
Console.WriteLine("2 Tarjeta");
Console.WriteLine("3 Transferencia");
int metodo = int.Parse(Console.ReadLine());
Console.WriteLine("¿Tiene cupón? S/N");
string opcionCupon = Console.ReadLine().ToUpper();
bool cuponValido = false;
if (opcionCupon == "S")
{
    Console.WriteLine("Ingrese código:");
    string codigo = Console.ReadLine().ToUpper();
    char primera = codigo[0];
    char ultima = codigo[codigo.Length - 1];

    if (primera == 'U' && char.IsDigit(ultima) && (ultima - '0') % 2 == 0)
    {
        cuponValido = true;
    }
}
Console.WriteLine("Reporte antifraude:");
Console.WriteLine("1 Ninguno");
Console.WriteLine("2 Cupón inválido repetido");
Console.WriteLine("3 Pagos rechazados múltiples");
int fraude = int.Parse(Console.ReadLine());
double descuento = 0;
double recargo = 0;
switch (cliente)
{
    case 1:
        descuento = monto * 0.10;
        break;
    case 2:
        descuento = monto * 0.08;
        break;
    case 3:
        descuento = monto * 0.05;
        break;
    case 4:
        descuento = 0;
        break;
}
switch (metodo)
{
    case 1:
        descuento += monto * 0.05;
        break;
    case 2:
        descuento += monto * 0.03;
        break;
    case 3:
        descuento += monto * 0.02;
        break;
}
if (cuponValido)
{
    descuento += monto * 0.05;
}
else if (opcionCupon == "S")
{
    Console.WriteLine("Cupón inválido");
}
if (fraude == 2 || fraude == 3)
{
    if (descuento > 0)
    {
        descuento = 0;
    }

    if (fraude == 2)
    {
        recargo = monto * 0.10;
    }
    else
    {
        recargo = monto * 0.15;
    }
}
double total = monto - descuento + recargo;
Console.WriteLine("\nDescuentos: Q" + descuento);
Console.WriteLine("Recargos: Q" + recargo);
Console.WriteLine("Total final: Q" + total);