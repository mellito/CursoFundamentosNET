## Cómo funcionan los argumentos en C#
args: es un arreglo de string que le mandamos a la app desde consola 
ejemplo dotnet run -- help donde help es un args

-exits code
- 0: todo salio bien
- 1: algo fallo
- 2: uso incorrecto

stdin: standar input - usuario
stdout: standar out - consola

## Conversión segura con TryParse en C#
- int: numeros enteros
- decimal: numeros con decimales siempre con m al final lento pero mas preciso
- string texto
- bool: verdadero/falso
- double: rapido errores presicion
- nota para formateo de decimales a string se agrega :N2 al final de la variable cantidadProductos:N2 existen mas
- parce lanza excepción
- tryparse retorna falso si falla no arroja excepciones

## Null en C#: validar entrada del usuario
- ?? se usa para nulabilidad segura para dar un valor por defecto si un valor es nulo
- ? al final de una variable permite interactuar con la variable sin romper el codigo ejemplo 
string ejemplo = null
ejemplo.toLower(); fallara
ejemplo?.toLower(); no fallara pero no pasara nada