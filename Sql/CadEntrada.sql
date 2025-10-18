
CREATE TABLE [dbo].[CadNota](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Nota] [varchar](50) NULL,
	[Cliente] [varchar](50) NULL,
	[Endereco] [varchar](50) NULL,
	[Qtd] int NULL,
	[dataAtual] [datetime] NULL,
	[HoraFinal] [datetime] NULL,
	[Situacao] int,	
	[NOrdem] int,	
	[Nfinal] Bit,	
	[Liberado] Bit,	
	[Usuario] [varchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] 
GO
