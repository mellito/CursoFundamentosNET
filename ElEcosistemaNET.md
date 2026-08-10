## Cómo el motor de .NET ejecuta tu código C#
 Paso 1
 traductor universal (IL): intermedia lenguaje
 Paso 2 
 Gerente CLR common lenguaje runtime
 Paso 3
 Interprete rapido (JIT) just intime compile
 Paso 4
 Aplicacion arranca
 
 - esto permite compilar y correr en cualquier parte

 ## Cómo .NET corre código en tres sistemas

 .net inclule 3 componente primordiales

 - runtime CLR: ejecuta codigo, memoria, seguridad, hilos de ejecucion
 - BCL: blibliotecas bases: componentes preconstruidos
 - SDK: compilador, herramientas, plantillas

 .net soporta 3 lenguajes c#, f#, visal basic

 Paso 1
 codigo => compila => IL
 cuando se ejecuta la aplicacion 
 IL lo ejecuta el CLR(JIT) y lo transforma en codigo-maquina justo cuando lo necesita

 desde .net 7 existe
 Native AOT: compilacion adelantada
 compila a codigo maquina antes de ejecutar para aplicaciones que necesiten respuesta rapida que la compilacion con JIT retrasa

 JIT: mas optimizacion , arranque lento
 AOT: arranque instantaneo, archivo mas grande

 cuando nacio .net solo era para windows y luego .net core multi plataforma luego de .net 5 ya el core se quito

 ## Creación de un proyecto de consola en C#

 dotnet run: correr programa
 dotnet build: crear una build del programa para verificar errores

 - las plantillas son una configuracion predefinida por .net para crear ciertos proyectos

 - src: almacena codigo fuente
 - <AssemblyName>InventarioApp</AssemblyName> : nombre que ejecutable del proyecto
 - <RootNamespace>InventarioApp</RootNamespace>: nombre del namespace del proyecto 
 - <Version>1.0.0</Version>: version del proyecto
 - <Description>Sistema de gestion de inventario - cursos fundamentos .NET</Description>: descripcion del proyecto

 - namespace: carpeta para archivos pero codigo evita problemas de referencia con el mismo nombre entre archivos

 ## Carpetas bin y obj en .NET: qué son y cuándo ignorarlas
 - bin: binarios codigo listo para ejecutar
 - dll: dinamic link library ejecutable
 - obj:  archivos temporales de compilacion .net las usa, casi nunca se modifican
