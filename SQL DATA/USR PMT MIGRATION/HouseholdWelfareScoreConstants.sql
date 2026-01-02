SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HouseholdWelfareScoreConstants](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](max) NULL,
	[PMTParameterId] [int] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
 CONSTRAINT [PK_HouseholdWelfareScoreConstants] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
CREATE NONCLUSTERED INDEX [IX_HouseholdWelfareScoreConstants_CreatedById] ON [dbo].[HouseholdWelfareScoreConstants]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
CREATE NONCLUSTERED INDEX [IX_HouseholdWelfareScoreConstants_ModifiedById] ON [dbo].[HouseholdWelfareScoreConstants]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_HouseholdWelfareScoreConstants_PMTParameterId] ON [dbo].[HouseholdWelfareScoreConstants]
(
	[PMTParameterId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
ALTER TABLE [dbo].[HouseholdWelfareScoreConstants]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdWelfareScoreConstants_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[HouseholdWelfareScoreConstants] CHECK CONSTRAINT [FK_HouseholdWelfareScoreConstants_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[HouseholdWelfareScoreConstants]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdWelfareScoreConstants_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[HouseholdWelfareScoreConstants] CHECK CONSTRAINT [FK_HouseholdWelfareScoreConstants_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[HouseholdWelfareScoreConstants]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdWelfareScoreConstants_SystemCodeDetails_PMTParameterId] FOREIGN KEY([PMTParameterId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdWelfareScoreConstants] CHECK CONSTRAINT [FK_HouseholdWelfareScoreConstants_SystemCodeDetails_PMTParameterId]
GO
