
CREATE TABLE [dbo].[Permision](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[idUsuario] int NULL,
	[Ace] bit NULL,
	[pce] bit NULL,
	[ece] bit NULL,
	[xce] bit NULL,
	[Acs] bit NULL,
	[pcs] bit NULL,
	[ecs] bit NULL,
	[xcs] bit NULL,
	[aos] bit NULL,
	[pos] bit NULL,
	[eos] bit NULL,
	[xos] bit NULL,
	[ac] bit NULL,
	[pc] bit NULL,
	[ec] bit NULL,
	[xc] bit NULL,
	[ap] bit NULL,
	[pp] bit NULL,
	[ep] bit NULL,
	[xp] bit NULL,
	[ass] bit NULL,
	[ps] bit NULL,
	[es] bit NULL,
	[xs] bit NULL,
	[Auditoria] bit NULL,
	[Config] bit NULL
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] 
GO
