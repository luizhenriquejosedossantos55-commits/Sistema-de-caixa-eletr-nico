using System;
using caixaEletronico.Models;
{
    Cedulas cedulas = new Cedulas();
    int valor = cedulas.Mensagem();
    cedulas.CalcularCedulas(valor);
}
