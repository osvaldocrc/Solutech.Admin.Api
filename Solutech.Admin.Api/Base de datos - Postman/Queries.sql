-- Crear base de datos
CREATE DATABASE Solutech;
GO

--Utilizar base de datos
use Solutech;
go

--Crear tabla Usuario
Create table Usuario(
	IdUsuario int not null primary key identity(1,1),
	Nombre nvarchar(100) not null,
	Correo nvarchar(100) not null,
	Clave nvarchar(100) not null,
);


--Crear tabla Producto
create table Producto(
	IdProducto int not null primary key identity(1,1),
	Nombre nvarchar(100) not null,
	Marca nvarchar(255) not null,
	Precio decimal(18,2) not null,
	Cantidad int not null
);

--Scripts de consulta a la tabla Usuario
select * from Usuario;
--truncate table Usuario;


--Scripts de consulta a la tabla Producto
select * from Producto;

--Insercion inicial de registros en la tabla Producto
insert into Producto
	(Nombre, Marca, Precio, Cantidad)
	values
	('Laptop', 'Dell', 1200.00, 10),
	('Smartphone', 'Samsung', 800.00, 20),
	('Tablet', 'Apple', 600.00, 15);


--Crear tabla Pedidos
CREATE TABLE Pedidos (
    IdPedido INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    Fecha DATETIME NOT NULL DEFAULT GETDATE(),
    Cliente NVARCHAR(150) NOT NULL,
    Estado NVARCHAR(50) DEFAULT 'Pendiente' CHECK (Estado IN ('Pendiente','Pagado','Enviado','Cancelado'))
);

--Crear tabla DetallePedido
CREATE TABLE DetallePedido (
    IdDetalle INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    IdPedido INT NOT NULL,
    IdProducto INT NOT NULL,
    Cantidad INT NOT NULL,
    PrecioUnitario DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (IdPedido) REFERENCES Pedidos(IdPedido),
    FOREIGN KEY (IdProducto) REFERENCES Producto(IdProducto)
);

--Scripts de consulta a las tablas Pedidos y DetallePedido
select * from Pedidos;
select * from DetallePedido;


--Creación del contexto de base de datos
--Scaffold-DbContext "Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Solutech;Integrated Security=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models

--Generacion de un nuevo Id Jwt, ver archivo appsettings.json
select NEWID() -- El Id generado debe ser copiado en el appsettings.json
select len('05B3D2D8-E81A-4947-8C56-DD1E39B9EF08')