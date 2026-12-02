USE [StudentRegDB]
GO
/****** Object:  Table [dbo].[Students]    Script Date: 12/2/2026 6:58:43 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Students](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[StudetCardID] [nvarchar](50) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	[Father] [nvarchar](100) NULL,
	[Mother] [nvarchar](100) NULL,
	[DOB] [datetime2](7) NOT NULL,
 CONSTRAINT [PK_Students] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 12/2/2026 6:58:43 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserName] [nvarchar](100) NOT NULL,
	[Password] [nvarchar](255) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Students] ON 
GO
INSERT [dbo].[Students] ([Id], [StudetCardID], [Name], [Father], [Mother], [DOB]) VALUES (1, N'STU-2026-001', N'John Doe', N'Robert Doeeeeee', N'Mary Doe', CAST(N'2005-04-15T00:00:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Students] ([Id], [StudetCardID], [Name], [Father], [Mother], [DOB]) VALUES (2, N'STU-2026-002', N'Jane Smith', N'Michael Smith', N'Sarah Smith', CAST(N'2006-08-22T00:00:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Students] ([Id], [StudetCardID], [Name], [Father], [Mother], [DOB]) VALUES (3, N'STU-2026-003', N'Alex Johnson', N'David Johnson', N'Emma Johnson', CAST(N'2005-11-03T00:00:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Students] ([Id], [StudetCardID], [Name], [Father], [Mother], [DOB]) VALUES (4, N'STU-2026-004', N'Emily Davis', NULL, N'Laura Davis', CAST(N'2006-01-30T00:00:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Students] ([Id], [StudetCardID], [Name], [Father], [Mother], [DOB]) VALUES (10, N'S1001', N'Alice Doe', N'John Doe Sr.', N'Jane Doe', CAST(N'2005-05-15T00:00:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Students] ([Id], [StudetCardID], [Name], [Father], [Mother], [DOB]) VALUES (11, N'STU001', N'Alice Johnson', N'John Doe Senior', N'Jane Doe Senior', CAST(N'2005-05-15T00:00:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Students] ([Id], [StudetCardID], [Name], [Father], [Mother], [DOB]) VALUES (12, N'STU002', N'Bob Smith', N'Robert Smith Senior', N'Sarah Smith Senior', CAST(N'2006-08-20T00:00:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Students] ([Id], [StudetCardID], [Name], [Father], [Mother], [DOB]) VALUES (13, N'STU003', N'Charlie Brown', N'Michael Brown Senior', N'Emily Brown Senior', CAST(N'2004-12-10T00:00:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Students] ([Id], [StudetCardID], [Name], [Father], [Mother], [DOB]) VALUES (14, N'STU001', N'Alice Doe', N'John Doe Sr.', N'Jane Doe', CAST(N'2005-05-15T00:00:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Students] ([Id], [StudetCardID], [Name], [Father], [Mother], [DOB]) VALUES (15, N'STU002', N'Bob Smith', N'Robert Smith Sr.', N'Mary Smith', CAST(N'2006-08-20T00:00:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Students] ([Id], [StudetCardID], [Name], [Father], [Mother], [DOB]) VALUES (16, N'STU003', N'Charlie Johnson', N'Michael Johnson Sr.', N'Sarah Johnson', CAST(N'2004-12-10T00:00:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Students] ([Id], [StudetCardID], [Name], [Father], [Mother], [DOB]) VALUES (17, N'STU-2026-002', N'Enam', N'Robert Doeeeeee', N'Mary Doe', CAST(N'2007-01-01T00:00:00.0000000' AS DateTime2))
GO
SET IDENTITY_INSERT [dbo].[Students] OFF
GO
SET IDENTITY_INSERT [dbo].[Users] ON 
GO
INSERT [dbo].[Users] ([Id], [UserName], [Password]) VALUES (1, N'admin', N'123456')
GO
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
