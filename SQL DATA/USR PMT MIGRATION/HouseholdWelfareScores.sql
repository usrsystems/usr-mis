SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HouseholdWelfareScores](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdId] [int] NOT NULL,
	[HWSConstantId] [int] NOT NULL,
	[Score] [decimal](18, 7) NOT NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[CreatedOn] [datetime2](7) NULL,
 CONSTRAINT [PK_HouseholdWelfareScores] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[HouseholdWelfareScores]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdWelfareScores_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[HouseholdWelfareScores] CHECK CONSTRAINT [FK_HouseholdWelfareScores_Households_HouseholdId]
GO
ALTER TABLE [dbo].[HouseholdWelfareScores]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdWelfareScores_HouseholdWelfareScoreConstants_HWSConstantId] FOREIGN KEY([HWSConstantId])
REFERENCES [dbo].[HouseholdWelfareScoreConstants] ([Id])
GO
ALTER TABLE [dbo].[HouseholdWelfareScores] CHECK CONSTRAINT [FK_HouseholdWelfareScores_HouseholdWelfareScoreConstants_HWSConstantId]
GO
