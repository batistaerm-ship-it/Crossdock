

CREATE TABLE [dbo].[CadOrd](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Motorista] [varchar](50) NULL,
	[Separador] [varchar](100) NULL,
	[Agendamento] [datetime] NULL,
	[Total] int NULL,
	[Inicializado] bit NULL,
	[Finalizado] bit NULL,
	[Incon] bit NULL,
	[Obs] [varchar](max) NULL,
	
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] 
GO
