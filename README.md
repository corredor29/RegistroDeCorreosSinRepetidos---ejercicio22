Aquí tienes la solución en **C#** + README.

---

## Código C#

```csharp id="r5m2kx"
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        HashSet<string> Correos = new HashSet<string>();
        string Correo;

        while (true)
        {
            Console.Write("Ingrese un correo (o 'salir' para terminar): ");
            Correo = Console.ReadLine();

            if (Correo.ToLower() == "salir")
            {
                break;
            }

            // Intentar agregar
            if (Correos.Add(Correo))
            {
                Console.WriteLine("Correo registrado.");
            }
            else
            {
                Console.WriteLine("El correo ya existe.");
            }
        }

        // Mostrar resultados
        Console.WriteLine("\nCorreos registrados:");
        foreach (string c in Correos)
        {
            Console.WriteLine(c);
        }
    }
}
```

---

## README

# Ejercicio 22: Registro de correos sin repetidos (C#)

## Descripción

Este programa permite registrar múltiples correos electrónicos usando un `HashSet<string>` para evitar duplicados. El ingreso termina cuando el usuario escribe **"salir"**.

## Temas utilizados

* `HashSet<string>`
* Ciclo `while`
* Validaciones
* Método `Add()`

## ¿Cómo funciona?

1. Se crea un `HashSet<string>` para almacenar correos.
2. Se solicita al usuario ingresar correos en un ciclo `while`.
3. Si el usuario escribe `"salir"`, el programa finaliza.
4. Se usa `Add()`:

   * Si el correo es nuevo → se agrega.
   * Si ya existe → se muestra un mensaje.
5. Se muestran todos los correos registrados.

## Ejemplo de ejecución

```id="9q2wxe"
Ingrese un correo (o 'salir' para terminar): test@gmail.com
Correo registrado.
Ingrese un correo (o 'salir' para terminar): hola@gmail.com
Correo registrado.
Ingrese un correo (o 'salir' para terminar): test@gmail.com
El correo ya existe.
Ingrese un correo (o 'salir' para terminar): salir

Correos registrados:
test@gmail.com
hola@gmail.com
```

## Notas

* `HashSet` evita duplicados automáticamente.
* El método `Add()` retorna `true` si se agrega y `false` si ya existía.
* Se usa `.ToLower()` para detectar correctamente la palabra `"salir"`.

---

## Autor

Felipe Corredor