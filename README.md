1. Introducciones
--
  Prueba práctica: Backend Developer
    Objetivo: Evaluar la capacidad del candidato para diseñar e implementar componentes
    backend robustos, escalables y alineados a la arquitectura del proyecto, utilizando el
    ecosistema .NET y las mejores prácticas de desarrollo.
    Alcance de la prueba: El candidato deberá construir una API RESTful en ASP.NET Core
    que permita la gestión de Pacientes (preferible) o bien, la gestión de un catálogo de
    productos y pedidos, incluyendo:
    1. Modelado de entidades con relaciones adecuadas y uso de Entity Framework Core.
    2. Operaciones CRUD completas para productos y pedidos.
    3. Autenticación y autorización con JWT.
    4. Validaciones de entrada y manejo centralizado de errores.
    5. Consultas avanzadas (filtrado, paginación y ordenamiento) optimizadas para rendimiento.
    6. Documentación de API usando Swagger/OpenAPI.
    7. Pruebas unitarias para validar la lógica de negocio.



2. Insumos para el desarrollo del proyecto
--
• Microsoft Visual Studio Community 2022 (64 bits) - Current
  Versión 17.14.13 (August 2025)
  
• Microsoft SQL Server Express Edition (64-bit)
  Data Source=(localdb)\MSSQLLocalDB
  
• String de conexión
  "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Solutech;Integrated Security=True;TrustServerCertificate=True"

Nota: Se requieren conicimientos básicos del uso del entorno de desarollo de Visual Studio para realizar las ejecuciones necesarias



3. Detalles del proceso para la creación de la base de datos
--
• Abrir el explorador de Objetos de SQL Server.

• Dentro del proyecto Solutech.Admin.Api\Solutech.Admin.Api\Base de datos - Postman, encontrara los scripts requeridos para la creación de la base de datos:
  El archivo Queries.sql contiene las instruccines linea por linea para crear una estructura básica para el cumplimiento de lo solicitado en el punto #1.
    Una vez realizado el paso anterior debe de abrirse el proyecto en el visual studio con la versión mencionada en el punto #2.
   
• La solución del proyecto se encuentra en la ruta base del proyecto Solutech.Admin.Api\Solutech.Admin.Api.sln.
  O bien utilizar el entorno de desarrollo para abrirla con la función de abrir proyecto,
  Se debe cargar la solución y sus dependencias en el entorno de desarrollo.

• Verificar que la compilación de la solución sea exitosa y ejecutarla para visualizarla en un navegador web:
  <img width="1999" height="1202" alt="image" src="https://github.com/user-attachments/assets/b9d3b44e-20b2-4a6c-88c0-afbd05d56277" />
  
• Abrir la aplicación postman y cargar el archivo: Solutech.postman_collection.json, este archivo tiene las ejecuciones de los métodos implementados para la prueba.



4. Orden de ejecución inicial
--
• En Postman
  <img width="831" height="577" alt="image" src="https://github.com/user-attachments/assets/c66e1fd5-c246-478d-8c51-69c6f6439b9d" />
  Se debe ejecutar inicialmente el metodo /Registrarse, el cual creará un usuario en la tabla Usuario
  Ej:
    {
    "nombre": "Solutech3",
    "correo": "admin@solutech.com",
    "clave": "123456"}
    }

• Una vez creado un registro de usuario para la ejecución del programa se debe realizar un login, esto permite crear el token Jwt que mantiene la seguridad del programa:
  <img width="2227" height="578" alt="image" src="https://github.com/user-attachments/assets/221648b4-ea5f-45f0-9398-7ee3426bfa44" />

• Una vez generado el Jwt se debe asociar a cada ejecución de lo métodos siguientes a probar:
  <img width="1421" height="534" alt="image" src="https://github.com/user-attachments/assets/756331f9-ee91-45e4-949c-ba894be4fa92" />



5. Ejecuciones y pruebas en postman para PRODUCTOS
--
Nota: El puerto lo define la puesta en marcha del proyecto al ejecutarse.

• El orden indicado de ejeciones se recomienda ser el siguiente:
  a. /AgregarProducto - POST : http://localhost:5107/api/Producto/AgregarProducto
    {
      "nombre": "Pantalla 4k",
      "marca": "SoluScreen",
      "precio": 450.00,
      "cantidad": 3
  <img width="875" height="321" alt="image" src="https://github.com/user-attachments/assets/1eebfc67-b0c3-4d36-ba02-e9f8675c41ea" />

  
  b. /ListarProductos - GET : http://localhost:5107/api/Producto/ListarProductos
  <img width="805" height="513" alt="image" src="https://github.com/user-attachments/assets/2a6c84ba-4780-4a5e-be8c-1848b17635af" />

  c. /Producto/2 - GET : http://localhost:5107/api/Producto/2
    <img width="1027" height="547" alt="image" src="https://github.com/user-attachments/assets/e292c6af-5204-46af-8730-d9c352aa9985" />

  d. /Producto/1005 - PUT : http://localhost:5107/api/Producto/1005
     {
        "idProducto": 1005,
        "nombre": "Pantalla 4k",
        "marca": "SoluScreen",
        "precio": 450.00,
        "cantidad": 4
    }
  <img width="1009" height="551" alt="image" src="https://github.com/user-attachments/assets/e8ea4ca6-9f74-402c-9e49-e77b80857641" />

  e. /Producto/1005 - Delete : http://localhost:5107/api/Producto/1005
     <img width="990" height="531" alt="image" src="https://github.com/user-attachments/assets/63b29420-f86a-45b2-91a8-9e6076b59a81" />



6. Ejecuciones y pruebas en postman para PEDIDOS
--
• El orden indicado de ejeciones se recomienda ser el siguiente:
  a. /AgregarPedido - POST : http://localhost:5107/api/Pedidos/AgregarPedido

{
  "fecha": "2025-08-20T00:26:57.522Z",
  "cliente": "Dire Straits",
  "estado": "Cancelado",
  "detallePedidos": [
{
      "idProducto": 2,
      "cantidad": 1,
      "precioUnitario": 1500.50
    },
    {
      "idProducto": 3,
      "cantidad": 1,
      "precioUnitario": 750.00
    }
  ]
}

<img width="1097" height="607" alt="image" src="https://github.com/user-attachments/assets/b6750d90-23f6-450c-bdb0-cf104469de5c" />

b. /ListarPedidos - GET : http://localhost:5107/api/Pedidos/ListarPedidos
	<img width="1025" height="1377" alt="image" src="https://github.com/user-attachments/assets/23b74903-5866-4c87-ad94-a66b8857f7a6" />

c. /Pedidos/7 - Get : http://localhost:5107/api/Pedidos/7
	<img width="903" height="882" alt="image" src="https://github.com/user-attachments/assets/cc830c2b-7ec6-494f-b755-0123e299ee7c" />

d. /Pedidos/7 - PUT : http://localhost:5107/api/Pedidos/7
	{
  "idPedido": 7,
  "fecha": "2025-08-20T12:30:00",
  "cliente": "Rolling Stones",
  "estado": "Pagado",
  "detallePedidos": [
    {
      "idDetalle": 1,
      "idPedido": 2,
      "idProducto": 1,
      "cantidad": 3,
      "precioUnitario": 500.50
    },
    {
      "idDetalle": 2,
      "idPedido": 2,
      "idProducto": 3,
      "cantidad": 2,
      "precioUnitario": 250.00
    }
  ]
}
	<img width="1022" height="1193" alt="image" src="https://github.com/user-attachments/assets/054def7e-9d24-41cf-9b8b-582a8204e911" />

e. /Pedidos/8 - DELETE : http://localhost:5107/api/Pedidos/8
	<img width="976" height="571" alt="image" src="https://github.com/user-attachments/assets/356d2e52-acef-4059-9413-9ab0dd060102" />

f. /Pedidos/ConsultasAvanzadas - GET : /Pedidos/ConsultasAvanzadas?cliente=Rolling Stones&estado=Pagado&pagina=1&pageSize=5&ordenarPor=Cliente&asc=true
	<img width="1496" height="1368" alt="image" src="https://github.com/user-attachments/assets/7383d646-48b6-4e7b-818b-277e4ca511bb" />



7. Pruebas Unitarias
--
	Click derecho en el proyecto: Solutech.Admin.Api.Tests y a continuación la opción ejecutar pruebas
	<img width="584" height="1301" alt="image" src="https://github.com/user-attachments/assets/1abcc6d4-df68-43e6-a0ad-5464115ae2cb" />

 Se evidencia una prueba fallida
 <img width="1163" height="313" alt="image" src="https://github.com/user-attachments/assets/74bf8956-2140-4d4d-aee2-e19682e376b9" />

 Corrección de datos
 <img width="1202" height="416" alt="image" src="https://github.com/user-attachments/assets/994c5e8f-02ae-41c3-b2e0-ad2aeb0943a8" />

----------------------------- ÚLTIMA LINEA -----------------------------
