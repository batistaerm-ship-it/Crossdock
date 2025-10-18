
CREATE TABLE [dbo].[Empresa](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Razao] [varchar](50) NULL,
	[Fantasia] [varchar](50) NULL,
	[Endereco] [varchar](50) NULL,
	[numero] [varchar](50) NULL,
	[Compl] [varchar](50) NULL,
	[Cep] [varchar](50) NULL,
	[Bairro] [varchar](50) NULL,
	[Cidade] [varchar](50) NULL,
	[Estado] [varchar](50) NULL,
	[Cnpj] [varchar](50) NULL,
	[InscrEst] [varchar](50) NULL,
	[IncrMun] [varchar](50) NULL,
	[Telefone] [varchar](20) NULL,
	[dataAtual] [datetime] NULL,
	[IdUsuario] [int] NULL,
	[Usuario] [varchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
