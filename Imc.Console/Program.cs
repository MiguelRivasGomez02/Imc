// See https://aka.ms/new-console-template for more information
using Imc.Models;

Console.WriteLine("Aplicación que calcula el indice de masa corporal de una persona");


decimal peso =
    ReadDecimal("Proporcione el peso de la persona en Kilogramos: ");


decimal estatura =
    ReadDecimal("Proporcione la estatura de la persona en metros: ");



decimal imc = CalculadoraImc.IndiceDeMasaCorporal(peso, estatura);

Console
    .WriteLine($"El indice de masa corporal de la persona es {imc:F4}");

Console
    .WriteLine($"El estado nutricional de la persona es {CalculadoraImc.SituacionNutricional(imc)}");

static decimal ReadDecimal(String indicacion)
{
    Console.Write(indicacion);
    var entrada = Console.ReadLine();
    return Convert.ToDecimal(entrada);

}

