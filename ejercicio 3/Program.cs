
Console.WriteLine("BIENVENIDO AL SISTEMA DE FACTURACION CON CONTROL ANTIFRAUDE");
Console.WriteLine("Tipo de cliente");
Console.WriteLine("1 Estudiante");
Console.WriteLine("2 Docente");
Console.WriteLine("3 Administrativo");
Console.WriteLine("4 Externo");
int cliente = int.Parse(Console.ReadLine());
Console.WriteLine("Monto base");
double monto = double.Parse(Console.ReadLine());
Console.WriteLine("Metodo de pago");
Console.WriteLine("1 Efectivo");
Console.WriteLine("2 Tarjeta");
Console.WriteLine("3 Transferencia");
int metodo = int.Parse(Console.ReadLine());
Console.WriteLine("Tiene cupon S/N");
string cupon = Console.ReadLine();
string codigo = "";
if (cupon == "s")
{
    Console.WriteLine("Ingrese codigo del cupon");
    codigo = Console.ReadLine();
}
Console.WriteLine("Reporte antifraude");
Console.WriteLine("1 Ninguno");
Console.WriteLine("2 Cupon invalido repetido");
Console.WriteLine("3 Pagos rechazados multiples");
int fraude = int.Parse(Console.ReadLine());
double descuento = 0;
double recargo = 0;
double total = 0; 
if (cliente >= 1 && cliente <= 4 && metodo >= 1 && metodo <= 3 && fraude >= 1 && fraude <= 3 && monto > 0)
{
    if (cliente == 1)
    {
        Console.WriteLine("Cliente: Estudiante");

        if (metodo == 1)
        {
            descuento = descuento + monto * 0.10;
        }
        if (metodo == 2)
        {
            descuento = descuento + monto * 0.07;
        }
    }
    if (cliente == 2)
    {
        Console.WriteLine("Cliente: Docente");
        descuento = descuento + monto * 0.05;
    }
    if (cliente == 3)
    {
        Console.WriteLine("Cliente: Administrativo");
        descuento = descuento + monto * 0.03;
    }
    if (cliente == 4)
    {
        Console.WriteLine("Cliente: Externo");
    }
    if (cupon == "s")
    {
        int longitud = codigo.Length;
        if (longitud >= 2)
        {
            string primeraletra = codigo[0].ToString();
            if (primeraletra == "U")
            {
                string ultimoCaracter = codigo[longitud - 1].ToString();
                bool esNumero = char.IsDigit(codigo[longitud - 1]);

                if (esNumero == true)
                {
                    int numeroFinal = int.Parse(ultimoCaracter);
                    int residuo = numeroFinal % 2;

                    if (residuo == 0)
                    {
                        descuento = descuento + monto * 0.05;
                        Console.WriteLine("Cupon valido aplicado");
                    }
                    else
                    {
                        Console.WriteLine("Cupon invalido");
                    }
                }
            }
        }
    }
    if (fraude == 2 || fraude == 3)
    {
        Console.WriteLine("Alerta de fraude detectada");
        descuento = 0;

        if (fraude == 2)
        {
            recargo = monto * 0.10;
        }
        else if (fraude == 3) 
        {
            recargo = monto * 0.15;
        }
    }
    total = monto - descuento + recargo;
    Console.WriteLine("Descuentos aplicados: Q" + descuento);
    Console.WriteLine("Recargos: Q" + recargo);
    Console.WriteLine("Total final: Q" + total);
}
else
{
    Console.WriteLine("Datos ingresados no validos");
}