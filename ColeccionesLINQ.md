## Anatomía de un método en C#

- metodos: bloques de codigo reuzables que hacen algo bien, tiene 4 partes
- tipo de retorno
- nombre
- parametros
- cuerpo

- tipoRetorno NombreMetodo(tipo paremetro)
  {
  cuerpo
  return valor;
  // no retorna si el tipo de retorno es void
  }
- se recomienda por buenas practicas que los metodos tengan una responsabilidad unica;

- scope de variable: limita donde se puede usar la variable

## Clases, enums y records en C#

- clase: molde para crear objetos define propiedades metodos (como se comporta)
- propiedad de una clase alcance tipo nombre {get; = obtener valor set;= sobre escribir valor}

- enum: conjunto de constantes con nombre
- Record: clases inmutables
- class: clase mutable

### Class vs Record

- Class(mutable):
- Cambios permitidos
- Comparacion por referencia (compara los valores que sean iguales)
- Uso: producto, entidades del dominio

- Record(inmutable):
- No cambia despues de crearse
- Comparacion por valor(espacio en memoria)
- Uso: Proveedor, datos de consulta

## Guard clauses: validación temprana en C#

- Guard clauses: validacion temprana que falla rapido si falla tira excepcion
- fail fast: validacion rapida
- factory: centralizar creacion de objetos 1 solo lugar para validacion y logica
- clase estatica una clase que no se puede instanciar
