
CREATE TABLE [dbo].[CadAgenda](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Motorista] [varchar](100) NULL,
	[Agenda] datetime,
	[Previsao] datetime,
	[Volume] [varchar](50) NULL,
	[Veiculo] [varchar](50) NULL,
	[Atividade] [varchar](50) NULL,
	[IdSepara] int NULL,
	[IdUsuario] int NULL,
	[IdOrdem] int NULL,
	[datainicial] datetime,
	[DataFinal] datetime,
	[IdUsuarioInicial] int NULL,
	[IdUsuarioFinal] int NULL,
	[Situacao] int NULL,
	[Cliente] [varchar](50) NULL,
	[Doca] [varchar](50) NULL,
		[obs] [varchar](max) NULL
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] 
GO
