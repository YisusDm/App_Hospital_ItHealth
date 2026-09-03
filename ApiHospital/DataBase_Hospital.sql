/* ESTADOS

1 = Actibo
2 = Inactivo
3 = Eliminado

*/


create database Hospital

use database Hospital

create table pacientes (
Id int identity (1,1) not null,
TipoDocumento int ,
NumeroDocumento int not null,
Nombre varchar(50) not null,
FechaNacimiento datetime2 not null,
CorreoElectronico varchar(100) null,
Genero varchar(50) not null,
Direccion varchar(80) null,
Telefono varchar(25) null,
Activo int not null,
constraint pk_Id primary key (Id),
constraint UQ_Paciente unique (TipoDocumento, NumeroDocumento)
);


select * from pacientes


Create procedure [SP_AddPaciente]
@TipoDocumento int,
@NumeroDocumento int,
@Nombre varchar(50),
@FechaNacimiento datetime2,
@CorreoElectronico varchar(100),
@Genero varchar(50),
@Direccion varchar(80),
@Telefono varchar(25),
@Activo int
AS 
Begin
	INSERT INTO [dbo].[pacientes]
           ([TipoDocumento]
           ,[NumeroDocumento]
           ,[Nombre]
           ,[FechaNacimiento]
           ,[CorreoElectronico]
           ,[Genero]
           ,[Direccion]
           ,Telefono
           ,[Activo])
     VALUES (@TipoDocumento,
		@NumeroDocumento,
		@Nombre,
		@FechaNacimiento,
		@CorreoElectronico,
		@Genero,
		@Direccion,
		@Telefono,
		@Activo );
END


Create procedure [SP_UpdatePaciente]
@Id int,
@TipoDocumento int,
@NumeroDocumento int,
@Nombre varchar(50),
@FechaNacimiento datetime2,
@CorreoElectronico varchar(100),
@Genero varchar(50),
@Direccion varchar(80),
@Telefono varchar(25),
@Activo int
AS 
Begin
	UPDATE P SET 
	TipoDocumento = @TipoDocumento,
	NumeroDocumento = @NumeroDocumento,
	Nombre = @Nombre,
	FechaNacimiento = @FechaNacimiento,
	CorreoElectronico = @CorreoElectronico,
	Genero = @Genero,
	Direccion = @Direccion,
	Telefono = @Telefono,
	Activo = @Activo
	FROM pacientes P
	WHERE 1 = 1
	AND P.Id = @Id
END




Create procedure [SP_DeletePaciente]
@Id int
AS 
Begin
	UPDATE P SET 
	Activo = 3 /*Estado Eliminado*/
	FROM pacientes P
	WHERE 1 = 1
	AND P.Id = @Id
END


Create procedure [SP_GetPaciente]
AS 
Begin
	SELECT 
		[Id]
		,[TipoDocumento]
		,[NumeroDocumento]
		,[Nombre]
		,[FechaNacimiento]
		,[CorreoElectronico]
		,[Genero]
		,[Direccion]
		,[Telefono]
		,[Activo]
	FROM pacientes P
	WHERE 1 = 1
END



Create procedure [SP_GetByIdPaciente]
@Id int
AS 
Begin
	SELECT 
		[Id]
		,[TipoDocumento]
		,[NumeroDocumento]
		,[Nombre]
		,[FechaNacimiento]
		,[CorreoElectronico]
		,[Genero]
		,[Direccion]
		,[Telefono]
		,[Activo]
	FROM pacientes P
	WHERE 1 = 1
	AND P.Id = @Id
END