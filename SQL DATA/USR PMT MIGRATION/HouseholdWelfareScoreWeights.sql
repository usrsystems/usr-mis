SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HouseholdWelfareScoreWeights](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HWSConstantId] [int] NOT NULL,
	[CategoryId] [int] NOT NULL,
	[Weight] [decimal](18, 7) NOT NULL,
 CONSTRAINT [PK_HouseholdWelfareScoreWeights] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_HouseholdWelfareScoreWeights_CategoryId] ON [dbo].[HouseholdWelfareScoreWeights]
(
	[CategoryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_HouseholdWelfareScoreWeights_HWSConstantId] ON [dbo].[HouseholdWelfareScoreWeights]
(
	[HWSConstantId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
ALTER TABLE [dbo].[HouseholdWelfareScoreWeights]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdWelfareScoreWeights_HouseholdWelfareScoreConstants_HWSConstantId] FOREIGN KEY([HWSConstantId])
REFERENCES [dbo].[HouseholdWelfareScoreConstants] ([Id])
GO
ALTER TABLE [dbo].[HouseholdWelfareScoreWeights] CHECK CONSTRAINT [FK_HouseholdWelfareScoreWeights_HouseholdWelfareScoreConstants_HWSConstantId]
GO
ALTER TABLE [dbo].[HouseholdWelfareScoreWeights]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdWelfareScoreWeights_SystemCodeDetails_CategoryId] FOREIGN KEY([CategoryId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdWelfareScoreWeights] CHECK CONSTRAINT [FK_HouseholdWelfareScoreWeights_SystemCodeDetails_CategoryId]
GO
