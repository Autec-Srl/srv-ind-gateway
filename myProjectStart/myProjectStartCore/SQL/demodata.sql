/****** Object:  Table [dbo].[App]    Script Date: 20/02/2026 17:01:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[App](
	[AppID] [nvarchar](50) NOT NULL,
	[AppName] [nvarchar](100) NOT NULL,
	[AppDataPath] [nvarchar](300) NOT NULL,
	[AppEnvironment] [nvarchar](5) NOT NULL,
	[UsernameJob] [nvarchar](50) NULL,
	[EmailFrom] [nvarchar](200) NULL,
	[EmailAlert] [nvarchar](200) NULL,
	[SmtpServer] [nvarchar](50) NULL,
	[SmtpPort] [int] NULL,
	[SmtpUsername] [nvarchar](50) NULL,
	[SmtpPassword] [nvarchar](50) NULL,
	[EmailTemplate] [nvarchar](max) NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_App] PRIMARY KEY CLUSTERED 
(
	[AppID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AppEmail]    Script Date: 20/02/2026 17:01:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppEmail](
	[EmailID] [int] IDENTITY(1,1) NOT NULL,
	[EmailFrom] [nvarchar](300) NOT NULL,
	[EmailFromName] [nvarchar](300) NOT NULL,
	[EmailFromTo] [nvarchar](max) NOT NULL,
	[EmailFromCC] [nvarchar](max) NULL,
	[EmailFromCCN] [nvarchar](max) NULL,
	[EmailSubject] [nvarchar](500) NOT NULL,
	[EmailBody] [nvarchar](max) NOT NULL,
	[EmailSent] [bit] NOT NULL,
	[EmailSentTime] [datetime] NULL,
	[EmailErrors] [nvarchar](max) NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_AppEmail] PRIMARY KEY CLUSTERED 
(
	[EmailID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AppEmailAttachment]    Script Date: 20/02/2026 17:01:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppEmailAttachment](
	[AttachmentID] [int] IDENTITY(1,1) NOT NULL,
	[EmailID] [int] NOT NULL,
	[AttachmentName] [nvarchar](100) NOT NULL,
	[AttachmentPath] [nvarchar](500) NOT NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_AppEmailAttachment] PRIMARY KEY CLUSTERED 
(
	[AttachmentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AppLanguage]    Script Date: 20/02/2026 17:01:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppLanguage](
	[LanguageID] [nchar](2) NOT NULL,
	[LanguageDescr] [nvarchar](50) NOT NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_T_Language] PRIMARY KEY CLUSTERED 
(
	[LanguageID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AppMenu]    Script Date: 20/02/2026 17:01:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppMenu](
	[MenuID] [int] IDENTITY(1,1) NOT NULL,
	[MenuDescr] [nvarchar](50) NOT NULL,
	[MenuPage] [nvarchar](200) NOT NULL,
	[MenuClass] [nvarchar](50) NOT NULL,
	[MenuOrder] [int] NOT NULL,
	[isLink] [bit] NOT NULL,
	[RoleID] [nvarchar](10) NOT NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_SYSMENU] PRIMARY KEY CLUSTERED 
(
	[MenuID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AppMenuDetail]    Script Date: 20/02/2026 17:01:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppMenuDetail](
	[SubMenuID] [int] IDENTITY(1,1) NOT NULL,
	[MenuID] [int] NOT NULL,
	[SubMenuDescr] [nvarchar](50) NOT NULL,
	[SubMenuPage] [nvarchar](200) NOT NULL,
	[SubMenuClass] [nvarchar](50) NOT NULL,
	[SubMenuOrder] [int] NOT NULL,
	[ShowMenuLine] [bit] NOT NULL,
	[RoleID] [nvarchar](10) NOT NULL,
	[isLink] [bit] NOT NULL,
	[ShowOnHome] [bit] NOT NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_SYSMENU_DETAIL_1] PRIMARY KEY CLUSTERED 
(
	[SubMenuID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AppRole]    Script Date: 20/02/2026 17:01:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppRole](
	[RoleID] [nvarchar](10) NOT NULL,
	[RoleDescr] [nvarchar](50) NOT NULL,
	[isEnabled] [bit] NOT NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_AppRole] PRIMARY KEY CLUSTERED 
(
	[RoleID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AppSettings]    Script Date: 20/02/2026 17:01:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppSettings](
	[SettingsID] [nvarchar](30) NOT NULL,
	[SettingsDescr] [nvarchar](100) NOT NULL,
	[SettingsValue] [nvarchar](1000) NOT NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_SYSHDSETTINGS] PRIMARY KEY CLUSTERED 
(
	[SettingsID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AppSettingsUser]    Script Date: 20/02/2026 17:01:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppSettingsUser](
	[UserSettingID] [nvarchar](50) NOT NULL,
	[UserSettingDescription] [nvarchar](500) NOT NULL,
	[isEnabled] [bit] NOT NULL,
	[rowOrder] [int] NOT NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_SYSUSERSETTINGS] PRIMARY KEY CLUSTERED 
(
	[UserSettingID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AppTable]    Script Date: 20/02/2026 17:01:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppTable](
	[TableID] [int] IDENTITY(1,1) NOT NULL,
	[TableDescr] [nvarchar](200) NOT NULL,
	[TableCode] [nvarchar](20) NULL,
	[isEnabled] [bit] NOT NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_AppTable] PRIMARY KEY CLUSTERED 
(
	[TableID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AppTableRow]    Script Date: 20/02/2026 17:01:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppTableRow](
	[TableRowID] [int] IDENTITY(1,1) NOT NULL,
	[TableID] [int] NOT NULL,
	[TableRowValue] [nvarchar](50) NOT NULL,
	[TableRowDescr] [nvarchar](500) NOT NULL,
	[isEnabled] [bit] NOT NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_AppTableRow] PRIMARY KEY CLUSTERED 
(
	[TableRowID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AppText]    Script Date: 20/02/2026 17:01:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppText](
	[TextID] [nvarchar](50) NOT NULL,
	[LanguageID] [nchar](2) NOT NULL,
	[TextDescr] [nvarchar](4000) NOT NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_T_Messages] PRIMARY KEY CLUSTERED 
(
	[TextID] ASC,
	[LanguageID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AppCompany]    Script Date: 23/02/2026 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppCompany](
	[CompanyID] [nvarchar](10) NOT NULL,
	[CompanyDescr] [nvarchar](100) NOT NULL,
	[isEnabled] [bit] NOT NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_AppCompany] PRIMARY KEY CLUSTERED 
(
	[CompanyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AppUser]    Script Date: 20/02/2026 17:01:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppUser](
	[UserID] [nvarchar](50) NOT NULL,
	[Firstname] [nvarchar](100) NOT NULL,
	[Surname] [nvarchar](100) NOT NULL,
	[CompleteName] [nvarchar](200) NOT NULL,
	[Email] [nvarchar](300) NULL,
	[CompanyID] [nvarchar](10) NOT NULL,
	[Language] [nvarchar](5) NOT NULL,
	[DateFormat] [nvarchar](12) NOT NULL,
	[TimeAMPM] [bit] NOT NULL,
	[NumberDecimalSeparator] [nvarchar](5) NOT NULL,
	[NumberGroupSeparator] [nvarchar](5) NOT NULL,
	[PasswordExternal] [nvarchar](100) NULL,
	[PasswordHash] [nvarchar](256) NULL,
	[LastAccess] [datetime] NULL,
	[LocationDescr] [nvarchar](100) NULL,
	[DepartmentDescr] [nvarchar](100) NULL,
	[EmployeeJobDescription] [nvarchar](100) NULL,
	[isEnabled] [bit] NOT NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_AppUser] PRIMARY KEY CLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[AppUser] WITH CHECK ADD CONSTRAINT [FK_AppUser_AppCompany] FOREIGN KEY([CompanyID]) REFERENCES [dbo].[AppCompany] ([CompanyID])
GO
ALTER TABLE [dbo].[AppUser] CHECK CONSTRAINT [FK_AppUser_AppCompany]
GO
/****** Object:  Table [dbo].[AppUserRole]    Script Date: 20/02/2026 17:01:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppUserRole](
	[UserRoleAssignedID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [nvarchar](50) NOT NULL,
	[RoleID] [nvarchar](10) NOT NULL,
	[isEnabled] [bit] NOT NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_AppUserRole] PRIMARY KEY CLUSTERED 
(
	[UserRoleAssignedID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AppUserSettings]    Script Date: 20/02/2026 17:01:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppUserSettings](
	[SettingsUserID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [nvarchar](50) NOT NULL,
	[UserSettingID] [nvarchar](50) NOT NULL,
	[UserSettingValue] [nvarchar](1000) NOT NULL,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_SYSUSERSETTINGS_VALUE] PRIMARY KEY CLUSTERED 
(
	[SettingsUserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
INSERT [dbo].[App] ([AppID], [AppName], [AppDataPath], [AppEnvironment], [UsernameJob], [EmailFrom], [EmailAlert], [SmtpServer], [SmtpPort], [SmtpUsername], [SmtpPassword], [EmailTemplate], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'MYAPP', N'My App Template Core', N'/App_Data', N'TEST', N'Job', N'apps.name@autecsafety.com', N'mauro.rilla@autecsafety.com', N'10.16.0.10', 25, N'apps@autecsafety.com', NULL, N'<p class="ql-align-center"><img src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAMgAAAAeCAYAAABpP1GsAAAACXBIWXMAAC4jAAAuIwF4pT92AAAKuGlDQ1BQaG90b3Nob3AgSUNDIHByb2ZpbGUAAHjarZZnUFP5Gsbfc056gUBCBKQEQkeQIl16DUWQDjZCAiEQYggJKjZUFldwLYiIYEVXQBRcCyCLiliwsAj2viCLirouFmyo3A8sYe/cuR/uzH1nzpzfPPP+n/f9n/PlAaDd5MtkEpQBkC1VyKOD/TiJSckc4iAgQAQSMIDLF+TKfKOiwgEAJt7/KATgw21AAABu2PBlMgn8b6UhTMsVACBRAJAqzBVkAyDHAZA2gUyuAMBkAMBdpJApALAyAGDJE5OSAbBaAGCJxrkNAFip49wDACx5bLQ/APYHAInG58tFANRhAODkCUQKABoDAOykQrEUgOYDAF6CDL4QgFYAANOysxcKAWiHAMAi9R8+on/zTFV58vkiFY/fBQAASAHiXJmEvwT+35UtUU7M4AIALUMeEg0AJADkeNbCMBVLU2dFTrBYOL4TAHI8QxkSN8GCXP/kCRbyA8JUZyWzwic4XRzEU/koeLETLF8YrfJPyw2MmWC+fHKWMivOVzU3jafyzM+ITZjgPHH8rAnOzYoJm+zxV+lyZbRq53R5kOqO2bn/uJeYp+oX8Cf3UWTEhkzumajaQZgWEKjSpXGqfpnCT+Uvk0Sp+tMkwSo9Ny9GdVYhj53sV0Spvk8mPzRqgkEMEcAHgSJtsQIAwH+hbIlcLMpQcHxlMkkahycV2E7jONg52AMkJiVzxn/vOzYgAICwr0xqOe0AbsUAiGhS43MBTj4FYH6Y1LhvAWibAE71CJTyvHENBwCABwqoAwt0wAC4YAE24ADO4AE+EAihEAmxkATzQQAZkA1yWATLYBUUQQlsgq1QCbthH9TCYTgKzdAGZ+EiXIUeuAUPoA8G4SUMwwcYRRCEiNARJqKDGCKmiDXigLgiXkggEo5EI0lICiJCpIgSWYasQUqQUqQS2YvUIb8gJ5GzyGWkF7mH9CNDyFvkC4qhNJSF6qNm6HTUFfVFw9BYdB4qQnPQfLQQ3YBWoNXoIbQJPYteRW+hfehLdAQDjIqxMSPMBnPF/LFILBlLx+TYCqwYK8eqsQasFevEbmB92CvsM46AY+I4OBucBy4EF4cT4HJwK3DrcZW4WlwT7jzuBq4fN4z7jqfj9fDWeHc8D5+IF+EX4Yvw5fgD+BP4C/hb+EH8BwKBwCaYE1wIIYQkQiZhKWE9YSehkdBO6CUMEEaIRKIO0ZroSYwk8okKYhFxO/EQ8QzxOnGQ+IlEJRmSHEhBpGSSlLSaVE46SDpNuk56RholM8imZHdyJFlIXkLeSN5PbiVfIw+SRykaFHOKJyWWkklZRamgNFAuUB5S3lGpVGOqG3U2VUwtoFZQj1AvUfupn2maNCuaP20uTUnbQKuhtdPu0d7R6XQzug89ma6gb6DX0c/RH9M/qTHVbNV4akK1lWpVak1q19Veq5PVTdV91eer56uXqx9Tv6b+ikFmmDH8GXzGCkYV4yTjDmNEg6lhrxGpka2xXuOgxmWN55pETTPNQE2hZqHmPs1zmgNMjMll+jMFzDXM/cwLzEEWgWXO4rEyWSWsw6xu1rCWptYMrXitxVpVWqe0+tgY24zNY0vYG9lH2bfZX6boT/GdkjZl3ZSGKdenfNSequ2jnaZdrN2ofUv7iw5HJ1AnS2ezTrPOI12crpXubN1Furt0L+i+msqa6jFVMLV46tGp9/VQPSu9aL2levv0uvRG9A30g/Vl+tv1z+m/MmAb+BhkGpQZnDYYMmQaehmKDcsMzxi+4GhxfDkSTgXnPGfYSM8oxEhptNeo22jU2Nw4zni1caPxIy6F68pN55ZxO7jDJoYmESbLTOpN7puSTV1NM0y3mXaafjQzN0swW2vWbPbcXNucZ55vXm/+0IJu4W2RY1FtcdOSYOlqmWW507LHCrVyssqwqrK6Zo1aO1uLrXda907DT3ObJp1WPe2ODc3G1ybPpt6m35ZtG2672rbZ9vV0k+nJ0zdP75z+3c7JTmK33+6BvaZ9qP1q+1b7tw5WDgKHKoebjnTHIMeVji2Ob2ZYz0ibsWvGXSemU4TTWqcOp2/OLs5y5wbnIRcTlxSXHS53XFmuUa7rXS+54d383Fa6tbl9dnd2V7gfdf/Lw8Yjy+Ogx/OZ5jPTZu6fOeBp7Mn33OvZ58XxSvHa49XnbeTN9672fuLD9RH6HPB55mvpm+l7yPe1n52f3O+E30d/d//l/u0BWEBwQHFAd6BmYFxgZeDjIOMgUVB90HCwU/DS4PYQfEhYyOaQOzx9noBXxxsOdQldHno+jBYWE1YZ9iTcKlwe3hqBRoRGbIl4OMt0lnRWcyRE8iK3RD6KMo/Kifp1NmF21Oyq2U+j7aOXRXfGMGMWxByM+RDrF7sx9kGcRZwyriNePX5ufF38x4SAhNKEvsTpicsTrybpJomTWpKJyfHJB5JH5gTO2TpncK7T3KK5t+eZz1s87/J83fmS+acWqC/gLziWgk9JSDmY8pUfya/mj6TyUnekDgv8BdsEL4U+wjLhUJpnWmnas3TP9NL05yJP0RbRUIZ3RnnGK7G/uFL8JjMkc3fmx6zIrJqsMUmCpDGblJ2SfVKqKc2Snl9osHDxwl6ZtaxI1pfjnrM1Z1geJj+Qi+TOy21RsBQyRZfSQvmDsj/PK68q79Oi+EXHFmssli7uWmK1ZN2SZ/lB+T8vxS0VLO1YZrRs1bL+5b7L965AVqSu6FjJXVm4crAguKB2FWVV1qrfVtutLl39fk3CmtZC/cKCwoEfgn+oL1IrkhfdWeuxdvePuB/FP3avc1y3fd33YmHxlRK7kvKSr+sF66/8ZP9TxU9jG9I3dG903rhrE2GTdNPtzd6ba0s1SvNLB7ZEbGkq45QVl73fumDr5fIZ5bu3UbYpt/VVhFe0bDfZvmn718qMyltVflWNO/R2rNvxcadw5/VdPrsaduvvLtn9ZY94z929wXubqs2qy/cR9uXte7o/fn/nz64/1x3QPVBy4FuNtKavNrr2fJ1LXd1BvYMb69F6Zf3QobmHeg4HHG5psGnY28huLDkCR5RHXvyS8svto2FHO465Hms4bnp8xwnmieImpGlJ03BzRnNfS1JL78nQkx2tHq0nfrX9tabNqK3qlNapjacppwtPj53JPzPSLmt/dVZ0dqBjQceDc4nnbp6ffb77QtiFSxeDLp7r9O08c8nzUttl98snr7heab7qfLWpy6nrxG9Ov53odu5uuuZyraXHrae1d2bv6eve18/eCLhx8Sbv5tVbs2713o67fffO3Dt9d4V3n9+T3HtzP+/+6IOCh/iHxY8Yj8of6z2u/t3y98Y+575T/QH9XU9injwYEAy8/CP3j6+DhU/pT8ufGT6re+7wvG0oaKjnxZwXgy9lL0dfFf2p8eeO1xavj//l81fXcOLw4Bv5m7G369/pvKt5P+N9x0jUyOMP2R9GPxZ/0vlU+9n1c+eXhC/PRhd9JX6t+Gb5rfV72PeHY9ljYzK+nA8AABgAoOnpAG9rAOhJAMweAMqc8Xz8d65HJhP+f+PxDA0AAM4ANT4AcQUA4e0Au9oBTAsAaO0AUQAQ6wOoo6Pq+bty0x0dxr1ocgD8p7Gxd/oAxFaAb/KxsdGdY2Pf9gNg9wDac8ZzOQAAgQGwRxMAoMtgxX/k438BBtcGEwIGqs0AAAAgY0hSTQAAbXUAAHOgAAD83QAAg2QAAHDoAADsaAAAMD4AABCQ5OyZ6gAAB7ZJREFUeNrsnHeMFVUUxn9vcYvuguCKBUHEjiXWBLsUNRISeydWLFFDYqJRE+zxHxVL7C0YEQO2GLtiN5aoWABRsIPiKmuhl3Xfrn/cb9zD3fvmFdz1vc39kpf3ZubOnTt3zrnnnO+ceZn29nYiIiLCqIpTEBGRG+tV4qAzmYzd7A8cBowCdgU2BTYAWoE/ge+Ad4GXgFnxkZcfytmLyVSiiyUF2Qy4CDhdv/Phb2A6cBPwdhTLqCA9WUF2lLAPKuV5AHcDlwPLK1iu9gbGA3WyllNkJaOC/NeDq7QPsL8EfV0+7wMDK1hBnvDuZxaQqVQFKddPpQbp7wHXrGMf+wIvAptU6Bz0CljGSEnGIP1fXAtsB4wNHFsBtAG1QE1KH7sCk4Aj1D4NNZqvjD5V5jc6f40++bCBvlcVINRJ2zVA1uz3x5sB6k1/7eo/DfUBRctq/kryfjXeatNXK9DijR21aQD+igrSdThXbtIesgYvAV8Av+vB9AaGAAcDxwDbB/oYA1wI3JFynTMUs9QZ5aiScCVWuFUxzULgA+BRYI7XTwMwWeMFaJaCfxO4Zi3wkCwdwBLgHODjHGPcQfduFWiyFhLfcp4EDBO5UWOUvF1kxq+y0lOAT/M8gwHAscBwYBugn5mnFmC1FHWWSJVmtTtDczYPmBb9v/82BvFXwUKC9XrgAmBRIB5pxtHDufBpCTHOcimexW6BduNyXHMrCblte5U5/mQBY1hgLGgNcKdW8kLvoQW4PmVezpMyFdrfyTrvLOB24B7g0hiDdC1WAD8V2O5u4ABghndsY+DslHNLcQPqJZDDA7FC2raF7yK1FTmGxca1uUwKW8wzrwYmAJcGjk0A7s2zsPhI3M+lGtf3QN/oYnUd9gK+LMDXtvgaGA28Cuxu9p8C3CgXw8d44HjjSmXN6p4IUqOUYU/v3IuBt9KMeDEGP+XYb8CDapPRGF/Qd4PcM4tWHZ8DLFO7arldhwBDPWV4BGjS9ogclmUR8JEEf6WUMYkDm4BX1O55zXO9xhApti5wscZLGN6htHzIjlphE/Of9RSmFNRpPNatWGRWyd0CbtOZKS7WCq/thBQX65OUcQ0LuDtXprRvBOZ77U80gfgbgf7uorCEbaR5uwEbGWE5UNag0WtzKHAbLl/wIC7j3tscnyuLkaAqsPoXi9XAY96+fsDm3UT75sqDbB2wRE+n9PUH8Iu3b7C+hwIHecemy337NdK85YGjPN93M3MvjcD9Yq0sxskPP0cMDcB9Ylb6a3vbPNfdVKxNGnU8KDDHdf/zfPUJULk1hkL2xztCFLhFi773C1DD99NDUakKMsbbvkU+eC3wODAyx3lD5f8eBMzWSvkmcIKOb5jjvMHADfLNG3vIc3/OCL1FjRYBH7P1vX1A2eZGBSkv7GR+rwQeNlZiZJ5z+wITgcPlaswwChLCxsDLill6EgYU0XYGriI6ZI1a9Ax6JCo1BrGr+FcKKDPAqQWeP9KshPPN/iWBtuf3QOUoBm+J4Vtj4iw/9qmOFqS8YH3gn8zKtk0R970DLotrS0N+CLQd7W3/iUvYzaZzXqJd8dElxZA4RezP5Pid1k+obRsuR9Oco32b7nMmrirAYkHAJRuIo8+jgpQJFuOYLCi9gjURqI3Mvplem1o6FzM+gqM0c2Fnb7vVKGGbPr0KeAZVgWC41fz28zXVmouQorQE7v0m4OcS5i1U6nIsjvqNLlaZ4FvzO2GNluLeHiwESQ2QFegfTSBqBamtiJUaOmqnEizH5ULA1Yj5/vqwlDir1ttnadQm79hAxUsh/BKwwMNLnPuPzdwlOIvOrGG0IP8jXsO9ZovigyFyjyYD+xRw/uu4AsGMEZSn6ZyRb1G77cy+U3Wtz+lI5K0nF+9gOuqNEszBsWVIUb7GVQAkOA2XyX5PMVCt3L/xAbfHlsh8gKOoE2yIK5B8AMfoteEy2gtxhYLLcRn1BBNx9PZnuo+sWTQzUqJeijlsEnI1Lr90j9lXh8s3TcPlRL43C0ESoyyjEl95rtBM+mA98CSLe53xh6eTXjD3h2HBRkmQVhGu9AVHKa/Li1k+cXB2if284LmTfSSIaefMpyNf9Og63MO4wML6bJF9/E0OhrGsZa2CS01uNpO/WKsuOBp3Wo6HNMtYmFqtyO3qKw1XlyhYkwJubK8ShHWerGSIjVuS59zEWm2Jq1sr5T7uDVy7AZhaZD8XRgXpPgXpK4o3mfzPWbsWaIQC0alyB8biiuMSTDJK07sAY3skLqm4NEUA2nCVv+/j3lVJY+EuAD5M6W+N3LGJpFfM7q4FoYnOpewLWTvfsQmuvGaeXKVCBTvtXo6WNWlSbJerj5W4SuqKUpBK/lcTcOUQrxoB+lJ5i3dSTh8I3AocJ5pzVCA4J8/5A6RU1R5TtUz+f1MR/Q3C1Wol/WUlTM2iVFcX2E8/9dVgXLEFhF8FqJVF6U/HW4VWybOGcVuhOKW9gOtvoe/1ZTmzdLxVuIgcGff4ryZdpyDgKmSnALtoOws8pVV1ptyvOuVIxigGaNTDGkv+N+YiuiEOjgrSdQqSrF5XSPj7eHTuKtZ+N30VrkjxesMuRUQF6dEKkmCI+PhRYqUaDXM1V/TuM4Qz5hFRQXqGgkREdBf+GQDtc7loSPfh2AAAAABJRU5ErkJggg=="></p><p><br></p><p><br></p><p>#BODY</p><p><br></p><p><br></p><p class="ql-align-center">AUTEC Srl - Via Pomaroli, 65 - 36030 Caldogno (VI) - Italy</p>', CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2026-02-16T15:30:18.970' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppLanguage] ([LanguageID], [LanguageDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'EN', N'#ENGLISH', CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2021-03-14T20:40:21.967' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppLanguage] ([LanguageID], [LanguageDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'IT', N'#ITALIAN', CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2021-02-06T23:22:44.863' AS DateTime), N'desktop-teu65i0\mauro')
GO
SET IDENTITY_INSERT [dbo].[AppMenu] ON 
GO
INSERT [dbo].[AppMenu] ([MenuID], [MenuDescr], [MenuPage], [MenuClass], [MenuOrder], [isLink], [RoleID], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (100, N'#HOME', N'/', N'ri-home-line', 10, 0, N'USER', CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2024-02-29T12:38:59.860' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppMenu] ([MenuID], [MenuDescr], [MenuPage], [MenuClass], [MenuOrder], [isLink], [RoleID], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (200, N'#ADMINMENU', N'/', N'ri-menu-line', 30, 0, N'ADMIN', CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2024-02-29T12:39:13.363' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppMenu] ([MenuID], [MenuDescr], [MenuPage], [MenuClass], [MenuOrder], [isLink], [RoleID], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (202, N'#MENU-DATA', N'/', N'ri-database-2-line', 20, 0, N'SUPERVISOR', CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2024-02-29T12:39:06.600' AS DateTime), N'dom1\mauro.rilla')
GO
SET IDENTITY_INSERT [dbo].[AppMenu] OFF
GO
SET IDENTITY_INSERT [dbo].[AppMenuDetail] ON 
GO
INSERT [dbo].[AppMenuDetail] ([SubMenuID], [MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (1, 202, N'#TEXTEDIT', N'/AppText', N'ri-file-text-line', 1, 0, N'SUPERVISOR', 0, 1, CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2025-12-19T13:14:46.170' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppMenuDetail] ([SubMenuID], [MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (4, 200, N'#APP', N'/App', N'ri-box-3-line', 10, 0, N'ADMIN', 0, 0, CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2024-02-29T12:39:13.373' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppMenuDetail] ([SubMenuID], [MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (5, 200, N'#APPMENU', N'/AppMenu', N'ri-menu-line', 30, 1, N'ADMIN', 0, 0, CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2024-02-29T12:39:13.390' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppMenuDetail] ([SubMenuID], [MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (6, 200, N'#CHANGEUSER', N'/changeUser', N'ri-user-shared-line', 90, 1, N'ADMIN', 0, 0, CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2024-02-29T12:39:13.443' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppMenuDetail] ([SubMenuID], [MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (7, 200, N'#APPSETTINGS', N'/AppSettings', N'ri-settings-2-line', 20, 0, N'ADMIN', 0, 1, CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2024-02-29T12:39:13.383' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppMenuDetail] ([SubMenuID], [MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (8, 200, N'#APPLANGUAGE', N'/AppLanguage', N'ri-translate-2', 40, 1, N'ADMIN', 0, 0, CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2024-02-29T12:39:13.400' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppMenuDetail] ([SubMenuID], [MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (13, 202, N'#APPUSER', N'/AppUser', N'ri-team-line', 999, 1, N'SUPERVISOR', 0, 1, CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2025-12-19T13:14:46.170' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppMenuDetail] ([SubMenuID], [MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (14, 200, N'#APPROLE', N'/AppRole', N'ri-shield-user-line', 50, 0, N'ADMIN', 0, 0, CAST(N'2021-02-07T11:29:11.427' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2024-02-29T12:39:13.410' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppMenuDetail] ([SubMenuID], [MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (17, 200, N'#APPEMAIL', N'/AppEmail', N'ri-mail-line', 70, 1, N'ADMIN', 0, 0, CAST(N'2021-02-08T18:04:00.420' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2024-02-29T12:39:13.423' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppMenuDetail] ([SubMenuID], [MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (18, 200, N'#ADMIN-TABLES', N'/AppTable', N'ri-table-line', 60, 1, N'ADMIN', 0, 0, CAST(N'2022-05-05T12:47:56.473' AS DateTime), N'dom1\mauro.rilla', CAST(N'2024-02-29T12:39:13.417' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppMenuDetail] ([SubMenuID], [MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (19, 200, N'#DBBROWSER', N'/DbBrowser', N'ri-database-2-line', 65, 1, N'ADMIN', 0, 1, CAST(N'2026-02-20T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-20T00:00:00.000' AS DateTime), N'system')
GO
INSERT [dbo].[AppMenuDetail] ([SubMenuID], [MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (22, 200, N'API Docs', N'/App/ApiDocs', N'ri-braces-line', 66, 0, N'ADMIN', 0, 0, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
INSERT [dbo].[AppMenuDetail] ([SubMenuID], [MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (20, 202, N'#EMAILTEMPLATES', N'/AppEmailTemplate', N'ri-mail-settings-line', 3, 0, N'SUPERVISOR', 0, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
INSERT [dbo].[AppMenuDetail] ([SubMenuID], [MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (21, 202, N'#SLOOKUP', N'/SLookup', N'ri-database-2-line', 80, 1, N'ADMIN', 0, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
SET IDENTITY_INSERT [dbo].[AppMenuDetail] OFF
GO
INSERT [dbo].[AppRole] ([RoleID], [RoleDescr], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'ADMIN', N'Administrator', 1, CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2021-03-19T16:56:42.360' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppRole] ([RoleID], [RoleDescr], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'SUPERVISOR', N'Supervisor', 1, CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.')
GO
INSERT [dbo].[AppRole] ([RoleID], [RoleDescr], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'USER', N'User', 1, CAST(N'2021-03-01T00:00:00.000' AS DateTime), N'.', CAST(N'2021-03-14T20:42:14.997' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppSettings] ([SettingsID], [SettingsDescr], [SettingsValue], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'AppIcon', N'Icona App', N'https://apps.autecsafety.com/Home/GetAppImage?SoftwareID=33', CAST(N'2021-04-01T00:00:00.000' AS DateTime), N'.', CAST(N'2026-02-16T15:47:38.433' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppSettings] ([SettingsID], [SettingsDescr], [SettingsValue], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'OLLAMADEFAULT', N'Ollama URL', N'gemma3:latest', CAST(N'2021-04-01T00:00:00.000' AS DateTime), N'.', CAST(N'2021-04-02T09:03:06.257' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppSettings] ([SettingsID], [SettingsDescr], [SettingsValue], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'OLLAMAURL', N'Ollama URL', N'http://serverai:8101/', CAST(N'2021-04-01T00:00:00.000' AS DateTime), N'.', CAST(N'2021-04-02T09:03:06.257' AS DateTime), N'dom1\mauro.rilla')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppSettings] WHERE [SettingsID] = N'OLLAMAPROMPT')
INSERT [dbo].[AppSettings] ([SettingsID], [SettingsDescr], [SettingsValue], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'OLLAMAPROMPT', N'Ollama translation prompt ({language}, {text})', N'I need to translate into {language}. Reply only with the translated text, no explanation.  1) Split into words '{text}' , 2)then  translate into {language}  3)Need the result in {language} in one line.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'.')
GO
INSERT [dbo].[AppSettings] ([SettingsID], [SettingsDescr], [SettingsValue], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'PeopleUrl', N'Url App People', N'http://10.16.0.233:8090/', CAST(N'2021-04-01T00:00:00.000' AS DateTime), N'.', CAST(N'2021-04-02T09:03:06.257' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppSettings] ([SettingsID], [SettingsDescr], [SettingsValue], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'PictureUrl', N'Url App People', N'https://apps.autecsafety.com:8100/', CAST(N'2021-04-01T00:00:00.000' AS DateTime), N'.', CAST(N'2021-04-02T09:03:06.257' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppSettingsUser] ([UserSettingID], [UserSettingDescription], [isEnabled], [rowOrder], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'APPUSER_SEARCHNAME', N'APPUSER_SEARCHNAME', 1, 0, CAST(N'2026-02-16T15:20:40.870' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:20:40.870' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppSettingsUser] ([UserSettingID], [UserSettingDescription], [isEnabled], [rowOrder], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'APPUSER_SEARCHROLES', N'APPUSER_SEARCHROLES', 1, 0, CAST(N'2026-02-16T15:20:40.973' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:20:40.973' AS DateTime), N'dom1\mauro.rilla')
GO
SET IDENTITY_INSERT [dbo].[AppTable] ON 
GO
INSERT [dbo].[AppTable] ([TableID], [TableDescr], [TableCode], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (1, N'Table TEST', N'TEST', 1, CAST(N'2022-05-05T12:46:06.723' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:46:06.723' AS DateTime), N'dom1\mauro.rilla')
GO
SET IDENTITY_INSERT [dbo].[AppTable] OFF
GO
SET IDENTITY_INSERT [dbo].[AppTableRow] ON 
GO
INSERT [dbo].[AppTableRow] ([TableRowID], [TableID], [TableRowValue], [TableRowDescr], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (1, 1, N'1', N'1', 1, CAST(N'2022-05-05T12:46:28.260' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:46:28.260' AS DateTime), N'dom1\mauro.rilla')
GO
SET IDENTITY_INSERT [dbo].[AppTableRow] OFF
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ACCESSERROR', N'EN', N'Access Error', CAST(N'2021-02-04T23:39:40.737' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:01:59.770' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ACCESSERROR', N'IT', N'Non autorizzato', CAST(N'2021-02-04T23:39:55.397' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.397' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ADD-SUBMENU', N'EN', N'Add Submenu', CAST(N'2025-12-19T13:13:56.267' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:26.157' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ADD-SUBMENU', N'IT', N'Aggiungi sottomenù', CAST(N'2025-12-19T13:13:56.287' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:48.030' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ADD-USER', N'EN', N'Add User', CAST(N'2021-11-15T10:08:18.177' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-11-15T10:09:01.677' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ADD-USER', N'IT', N'Aggiugi Utente', CAST(N'2021-11-15T10:08:18.353' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-11-15T10:09:01.677' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ADD-VALUE', N'EN', N'Add value', CAST(N'2022-05-05T12:46:23.530' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:46:39.807' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ADD-VALUE', N'IT', N'Aggiungi Valore', CAST(N'2022-05-05T12:46:23.547' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:46:39.807' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ADMINMENU', N'EN', N'Admin Menu', CAST(N'2021-02-04T23:43:42.037' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:43:42.037' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ADMINMENU', N'IT', N'Menu Amministratore', CAST(N'2021-02-04T23:43:42.037' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:43:42.037' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ADMIN-TABLES', N'EN', N'Admin Table', CAST(N'2022-05-05T12:47:56.567' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:48:17.350' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ADMIN-TABLES', N'IT', N'Gestione Tabelle Generiche', CAST(N'2022-05-05T12:47:56.580' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:48:17.350' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DBBROWSER', N'EN', N'Database Browser', CAST(N'2026-02-20T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-20T00:00:00.000' AS DateTime), N'system')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DBBROWSER', N'IT', N'Esplora Database', CAST(N'2026-02-20T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-20T00:00:00.000' AS DateTime), N'system')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APP', N'EN', N'App', CAST(N'2021-02-04T23:39:55.400' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:24:51.083' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APP', N'IT', N'App', CAST(N'2021-02-04T23:39:55.400' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.400' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPDASHBOARD', N'EN', N'Dashboard', CAST(N'2023-02-14T23:20:56.620' AS DateTime), N'dom1\mauro.rilla', CAST(N'2023-02-14T23:23:06.287' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPDASHBOARD', N'IT', N'Dashboard', CAST(N'2023-02-14T23:20:56.880' AS DateTime), N'dom1\mauro.rilla', CAST(N'2023-02-14T23:23:06.287' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPDATAPATH', N'EN', N'Data Path', CAST(N'2021-02-05T16:45:21.683' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:24:56.013' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPDATAPATH', N'IT', N'Percorso Dati', CAST(N'2021-02-05T16:45:21.690' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:25:26.367' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APP-DESCR', N'EN', N'Description', CAST(N'2021-02-04T23:39:55.403' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.403' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APP-DESCR', N'IT', N'Descrizione', CAST(N'2021-02-04T23:39:55.403' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.403' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPEMAIL', N'EN', N'Log Email', CAST(N'2021-02-08T18:04:00.457' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:07:03.487' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPEMAIL', N'IT', N'Log Email', CAST(N'2021-02-08T18:04:00.463' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:07:14.973' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPENVIRONMENT', N'EN', N'Environment', CAST(N'2021-02-05T16:45:21.697' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:25:32.533' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPENVIRONMENT', N'IT', N'Ambiente', CAST(N'2021-02-05T16:45:21.703' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:25:38.350' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPID', N'EN', N'App ', CAST(N'2021-02-05T16:45:21.660' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:25:42.680' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPID', N'IT', N'App', CAST(N'2021-02-05T16:45:21.663' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:25:48.373' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPLANGUAGE', N'EN', N'App Language', CAST(N'2021-02-04T23:43:42.067' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:43:42.067' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPLANGUAGE', N'IT', N'Lingua App', CAST(N'2021-02-04T23:43:42.067' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:43:42.067' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPMENU', N'EN', N'Admin Menu', CAST(N'2021-02-04T23:43:42.050' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:41:51.440' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPMENU', N'IT', N'Gestione Menu', CAST(N'2021-02-04T23:43:42.050' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-04-06T07:54:57.020' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPNAME', N'EN', N'App Name', CAST(N'2021-02-05T16:45:21.670' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:25:54.817' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPNAME', N'IT', N'Nome App', CAST(N'2021-02-05T16:45:21.677' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:26:01.943' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPNLOG', N'EN', N'App Logs', CAST(N'2021-02-08T13:26:21.120' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:26:33.200' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPNLOG', N'IT', N'App logs', CAST(N'2021-02-08T13:26:21.130' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:26:43.887' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPROLE', N'EN', N'Admin Roles', CAST(N'2021-02-07T11:42:22.597' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:42:33.767' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPROLE', N'IT', N'Gestione Ruoli', CAST(N'2021-02-07T11:42:22.613' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:42:38.693' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPSETTINGS', N'EN', N'Settings', CAST(N'2021-02-04T23:43:42.060' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:43:42.060' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPSETTINGS', N'IT', N'Impostazioni', CAST(N'2021-02-04T23:43:42.063' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:43:42.063' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPTABLE', N'EN', N'Admin Tables', CAST(N'2021-02-04T23:43:42.070' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:41:07.443' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPTABLE', N'IT', N'Gestione Tabelle', CAST(N'2021-02-04T23:43:42.073' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:41:14.887' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPTABLEROW', N'EN', N'Table Row', CAST(N'2022-05-05T12:46:23.603' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:47:02.543' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPTABLEROW', N'IT', N'Riga tabella', CAST(N'2022-05-05T12:46:23.617' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:47:02.543' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPTEXT', N'EN', N'Text management', CAST(N'2021-03-14T21:00:35.687' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-03-14T21:01:25.640' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPTEXT', N'IT', N'Gestione testi', CAST(N'2021-03-14T21:00:35.707' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-03-14T21:01:25.640' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPUSER', N'EN', N'Admin Users', CAST(N'2021-02-04T23:43:42.077' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:41:23.330' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPUSER', N'IT', N'Gestione Utenti', CAST(N'2021-02-04T23:43:42.080' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:41:32.410' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#BACK', N'EN', N'Back', CAST(N'2021-03-14T20:06:43.667' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-03-14T20:26:53.920' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#BACK', N'IT', N'Indietro', CAST(N'2021-03-14T20:06:43.690' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-03-14T20:26:53.920' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CALLSITE', N'EN', N'Site URL', CAST(N'2021-02-08T22:52:12.767' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:00:13.423' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CALLSITE', N'IT', N'Site URL', CAST(N'2021-02-08T22:52:12.770' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:00:17.240' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CANCEL', N'EN', N'Cancel', CAST(N'2025-12-19T13:13:56.820' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:32:43.677' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CANCEL', N'IT', N'Annulla', CAST(N'2025-12-19T13:13:56.863' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:32:43.677' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CANNOT-MOVE-TO-SAME-MENU', N'EN', N'Cannot move to same menu.', CAST(N'2025-12-19T13:14:25.657' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:29:46.670' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CANNOT-MOVE-TO-SAME-MENU', N'IT', N'IMPOSSIBILE MUOVERSI NELL''STESSA MENU.', CAST(N'2025-12-19T13:14:25.680' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:48.720' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CHANGE', N'EN', N'Change', CAST(N'2021-02-06T21:35:39.750' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T21:36:31.153' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CHANGE', N'IT', N'Cambia', CAST(N'2021-02-06T21:35:39.753' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T21:36:37.010' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CHANGEUSER', N'EN', N'Change User', CAST(N'2021-02-04T23:43:42.053' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:43:42.053' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CHANGEUSER', N'IT', N'Cambia Utente', CAST(N'2021-02-04T23:43:42.057' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:43:42.057' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CHANGE-USER', N'EN', N'Change  User', CAST(N'2021-02-06T21:35:39.633' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T21:36:42.313' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CHANGE-USER', N'IT', N'Cambia Utente', CAST(N'2021-02-06T21:35:39.743' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T21:36:48.093' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CHECK-ENABLED', N'EN', N'Check if user are enabled ', CAST(N'2026-02-16T15:25:31.823' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:26:56.333' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CHECK-ENABLED', N'IT', N'Verifica utenti in people', CAST(N'2026-02-16T15:25:31.993' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:26:56.333' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CHECK-ENABLED-RESULT', N'EN', N'CHECK ENABLED RESULT.', CAST(N'2026-02-16T15:25:34.010' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:25:49.360' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CHECK-ENABLED-RESULT', N'IT', N'RISULTATO ABILITÀ ATTIVATA.', CAST(N'2026-02-16T15:25:34.017' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:25:50.013' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CLEAR', N'EN', N'Clear', CAST(N'2026-02-16T13:30:02.550' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:26:37.200' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CLEAR', N'IT', N'Pulisci', CAST(N'2026-02-16T13:30:02.557' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:26:37.200' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CLONE', N'EN', N'Clone', CAST(N'2023-04-14T12:15:43.787' AS DateTime), N'dom1\mauro.rilla', CAST(N'2023-04-14T12:16:28.497' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CLONE', N'IT', N'Clona', CAST(N'2023-04-14T12:15:43.797' AS DateTime), N'dom1\mauro.rilla', CAST(N'2023-04-14T12:16:28.497' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#COMPANYID', N'EN', N'Company', CAST(N'2021-02-06T23:22:47.527' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:59:04.800' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#COMPANYID', N'IT', N'Società', CAST(N'2021-02-06T23:22:47.530' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:59:17.753' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#COMPLETENAME', N'EN', N'Complete Name', CAST(N'2021-02-06T23:22:47.507' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:59:23.030' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#COMPLETENAME', N'IT', N'Nome Completo', CAST(N'2021-02-06T23:22:47.513' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:59:28.030' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CONFIRM-DELETE', N'EN', N'CONFIRM DELETE.', CAST(N'2025-12-19T13:14:25.557' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:50.263' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CONFIRM-DELETE', N'IT', N'CONFERMA ELIMINA.', CAST(N'2025-12-19T13:14:25.577' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:50.840' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CONFIRMPASSWORD', N'EN', N'CONFIRMPASSWORD', CAST(N'2026-02-16T15:20:57.870' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:25:50.573' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CONFIRMPASSWORD', N'IT', N'CONFERMA PASSWORD', CAST(N'2026-02-16T15:20:57.877' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:25:51.083' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CONFIRM-PROMOTE-TO-MENU', N'EN', N'Confirm promote to menu.', CAST(N'2025-12-19T13:14:25.717' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:51.340' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CONFIRM-PROMOTE-TO-MENU', N'IT', N'CONFERMA PROMOSSI AL MENU.', CAST(N'2025-12-19T13:14:25.747' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:51.963' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CREATE', N'EN', N'Create', CAST(N'2021-02-06T23:22:38.623' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:59:32.270' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CREATE', N'IT', N'Crea', CAST(N'2021-02-06T23:22:38.633' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:59:37.080' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CREATESUBMENU', N'EN', N'Create Sub Menu', CAST(N'2021-04-06T07:53:04.040' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-04-08T10:21:55.993' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CREATESUBMENU', N'IT', N'Crea sotto menù', CAST(N'2021-04-06T07:53:04.167' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-04-08T10:21:55.993' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CREATE-SUBMENU', N'EN', N'Add Submenu', CAST(N'2021-02-07T11:23:44.173' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:23:52.753' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CREATE-SUBMENU', N'IT', N'Aggiungi sottomenu', CAST(N'2021-02-07T11:23:44.190' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T20:00:08.153' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DASHBOARD-EDIT', N'EN', N'Edit Dashboard', CAST(N'2023-02-14T23:21:22.033' AS DateTime), N'dom1\mauro.rilla', CAST(N'2023-02-14T23:23:13.720' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DASHBOARD-EDIT', N'IT', N'Modifica Dashboard', CAST(N'2023-02-14T23:21:22.127' AS DateTime), N'dom1\mauro.rilla', CAST(N'2023-02-14T23:23:13.720' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DASHBOARD-VIEW', N'EN', N'View Dashboard', CAST(N'2023-02-14T23:21:59.620' AS DateTime), N'dom1\mauro.rilla', CAST(N'2023-02-14T23:23:21.650' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DASHBOARD-VIEW', N'IT', N'Visualizza Dashboard', CAST(N'2023-02-14T23:21:59.713' AS DateTime), N'dom1\mauro.rilla', CAST(N'2023-02-14T23:23:21.650' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DATEFORMAT', N'EN', N'Date Format', CAST(N'2021-02-06T23:22:47.547' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:59:42.127' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DATEFORMAT', N'IT', N'Formato Data', CAST(N'2021-02-06T23:22:47.550' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:59:47.047' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DELETE', N'EN', N'Delete', CAST(N'2021-02-07T11:15:22.780' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:19:27.500' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DELETE', N'IT', N'Elimina', CAST(N'2021-02-07T11:15:22.790' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:19:31.310' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DELETED-SUCCESSFULLY', N'EN', N'Deleted successfully.', CAST(N'2025-12-19T13:14:59.867' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:34.703' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DELETED-SUCCESSFULLY', N'IT', N'CANCELLATO CON SUCCESSO.', CAST(N'2025-12-19T13:14:59.920' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:52.543' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DETAIL', N'EN', N'Detail', CAST(N'2021-02-06T23:41:43.560' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:59:51.447' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DETAIL', N'IT', N'Dettaglio', CAST(N'2021-02-06T23:41:43.563' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:59:55.703' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DETAILS', N'EN', N'Details', CAST(N'2021-02-05T16:45:21.760' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:26:08.863' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DETAILS', N'IT', N'Dettagli', CAST(N'2021-02-05T16:45:21.767' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:26:17.880' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DONE', N'EN', N'DONE.', CAST(N'2026-02-16T14:08:38.177' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:35.713' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DONE', N'IT', N'Fatto.', CAST(N'2026-02-16T14:08:38.187' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:36.270' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EDIT', N'EN', N'Edit', CAST(N'2021-02-05T16:45:21.740' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:26:24.440' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EDIT', N'IT', N'Modifica', CAST(N'2021-02-05T16:45:21.747' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:26:30.927' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EDIT-APP', N'EN', N'Edit App', CAST(N'2022-05-12T10:01:12.027' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-12T10:01:31.403' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EDIT-APP', N'IT', N'Modifica App', CAST(N'2022-05-12T10:01:12.100' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-12T10:01:31.403' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EDIT-AREA', N'EN', N'Edit Area', CAST(N'2022-05-12T09:36:06.270' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-12T10:01:41.627' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EDIT-AREA', N'IT', N'Modifica Area', CAST(N'2022-05-12T09:36:06.477' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-12T10:01:41.627' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EDITSUBMENU', N'EN', N'Edit Sub Menu', CAST(N'2021-04-01T23:48:52.200' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-04-01T23:50:40.457' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EDITSUBMENU', N'IT', N'Modifica Sotto Menù', CAST(N'2021-04-01T23:48:52.337' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-04-01T23:50:40.457' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EDITTEMPLATE', N'EN', N'Edit Template', CAST(N'2021-03-14T23:31:21.370' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-04-01T23:46:52.530' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EDITTEMPLATE', N'IT', N'Modifica Template', CAST(N'2021-03-14T23:31:21.500' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-04-01T23:46:52.530' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EDIT-TEMPLATE', N'EN', N'Edit Template', CAST(N'2021-02-08T23:07:59.303' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:07:59.303' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EDIT-TEMPLATE', N'IT', N'Edit Template', CAST(N'2021-02-08T23:07:59.423' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:07:59.423' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EDIT-VALUES', N'EN', N'Edit value', CAST(N'2022-05-05T12:46:06.783' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:46:55.867' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EDIT-VALUES', N'IT', N'Modifica valore', CAST(N'2022-05-05T12:46:06.797' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:46:55.867' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAIL', N'EN', N'Email', CAST(N'2021-02-06T23:22:47.517' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:59:59.263' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAIL', N'IT', N'Email', CAST(N'2021-02-06T23:22:47.520' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:00:02.797' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILALERT', N'EN', N'Email Alert', CAST(N'2021-02-05T16:45:21.730' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:27:34.010' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILALERT', N'IT', N'Email per allarmi', CAST(N'2021-02-05T16:45:21.733' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:28:13.403' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILBODY', N'EN', N'Body', CAST(N'2021-02-08T17:56:43.650' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:04:40.340' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILBODY', N'IT', N'Corpo del messaggio', CAST(N'2021-02-08T17:56:43.653' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:04:46.430' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILERRORS', N'EN', N'Errors', CAST(N'2021-02-08T17:56:43.683' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:04:49.750' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILERRORS', N'IT', N'Errori', CAST(N'2021-02-08T17:56:43.687' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:04:53.350' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILFROM', N'EN', N'Email From', CAST(N'2021-02-05T16:45:21.720' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:28:21.323' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILFROM', N'IT', N'Email da', CAST(N'2021-02-05T16:45:21.723' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:28:27.657' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILFROMCC', N'EN', N'CC', CAST(N'2021-02-08T17:56:43.620' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:04:57.047' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILFROMCC', N'IT', N'CC', CAST(N'2021-02-08T17:56:43.623' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:04:59.903' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILFROMCCN', N'EN', N'ccn', CAST(N'2021-02-08T17:56:43.630' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:05:03.173' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILFROMCCN', N'IT', N'ccn', CAST(N'2021-02-08T17:56:43.633' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:05:06.310' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILFROMNAME', N'EN', N'From Name', CAST(N'2021-02-08T17:56:43.597' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:05:10.127' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILFROMNAME', N'IT', N'Da : ', CAST(N'2021-02-08T17:56:43.603' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:05:14.620' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILFROMTO', N'EN', N'To', CAST(N'2021-02-08T17:56:43.607' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:05:34.133' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILFROMTO', N'IT', N'To', CAST(N'2021-02-08T17:56:43.613' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:05:47.623' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILID', N'EN', N'Email', CAST(N'2021-02-08T17:56:43.483' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:05:51.277' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILID', N'IT', N'Email', CAST(N'2021-02-08T17:56:43.590' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:05:55.280' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILS', N'EN', N'Emails', CAST(N'2026-02-16T09:21:49.003' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:53.007' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILS', N'IT', N'Elenco email', CAST(N'2026-02-16T09:21:49.010' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:53.737' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILSENT', N'EN', N'Sent', CAST(N'2021-02-08T17:56:43.660' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:05:58.510' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILSENT', N'IT', N'Inviata', CAST(N'2021-02-08T17:56:43.663' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:06:02.253' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILSENTTIME', N'EN', N'Sent Time', CAST(N'2021-02-08T17:56:43.673' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:06:05.743' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILSENTTIME', N'IT', N'Orario Invio', CAST(N'2021-02-08T17:56:43.677' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:06:14.237' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILSUBJECT', N'EN', N'Subject', CAST(N'2021-02-08T17:56:43.640' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:06:18.690' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILSUBJECT', N'IT', N'Oggetto', CAST(N'2021-02-08T17:56:43.643' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T18:06:22.407' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATE', N'EN', N'Edit Template', CAST(N'2021-02-08T23:07:59.457' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:07:59.457' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATE', N'IT', N'Edit Template', CAST(N'2021-02-08T23:07:59.463' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:07:59.463' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ENGLISH', N'EN', N'English', CAST(N'2021-02-08T23:53:00.653' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:53:00.653' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ENGLISH', N'IT', N'Inglese', CAST(N'2021-02-08T23:53:00.770' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:53:00.770' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ERROR', N'EN', N'Error', CAST(N'2021-02-08T22:07:53.980' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:07:53.980' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ERROR', N'IT', N'Errore', CAST(N'2021-02-08T22:07:54.093' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:07:54.093' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ERROR-LOADING', N'EN', N'Error loading.', CAST(N'2025-12-19T13:14:25.417' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:29:52.153' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ERROR-LOADING', N'IT', N'Errore di caricamento', CAST(N'2025-12-19T13:14:25.450' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:54.343' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ERROR-SAVING', N'EN', N'Error saving.', CAST(N'2026-02-16T13:45:34.840' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:54.900' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ERROR-SAVING', N'IT', N'ERRORE SALVATAGGIO.', CAST(N'2026-02-16T13:45:34.943' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:55.457' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EXCEPTION', N'EN', N'Exception', CAST(N'2021-02-08T22:52:12.777' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.777' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EXCEPTION', N'IT', N'Eccezione', CAST(N'2021-02-08T22:52:12.780' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.780' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EXPAND-COLLAPSE', N'EN', N'Expand/Collapse', CAST(N'2025-12-19T13:13:56.373' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:55.873' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EXPAND-COLLAPSE', N'IT', N'Espandi/Chiusi', CAST(N'2025-12-19T13:13:56.393' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:56.493' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EXTERNAL-USER-HINT', N'EN', N'External user insert procedure', CAST(N'2026-02-16T15:20:57.833' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:25:51.630' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EXTERNAL-USER-HINT', N'IT', N'Inserimento utente esterno', CAST(N'2026-02-16T15:20:57.837' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:25:52.277' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIRSTNAME', N'EN', N'Firstname', CAST(N'2021-02-06T23:22:47.487' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:00:11.550' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIRSTNAME', N'IT', N'Nome', CAST(N'2021-02-06T23:22:47.493' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:00:15.247' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#GLOBAL-DASHBOARD', N'EN', N'Global Dashboard', CAST(N'2023-04-14T12:15:43.567' AS DateTime), N'dom1\mauro.rilla', CAST(N'2023-04-14T12:16:41.177' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#GLOBAL-DASHBOARD', N'IT', N'Global Dashboard', CAST(N'2023-04-14T12:15:43.767' AS DateTime), N'dom1\mauro.rilla', CAST(N'2023-04-14T12:16:41.177' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#GROUP', N'EN', N'Group', CAST(N'2021-02-04T23:39:55.407' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.407' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#GROUP', N'IT', N'Gruppo', CAST(N'2021-02-04T23:39:55.407' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.407' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#HOME', N'EN', N'Home', CAST(N'2021-02-04T23:43:41.907' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:43:41.907' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#HOME', N'IT', N'Home', CAST(N'2021-02-04T23:43:42.030' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:43:42.030' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#HTTPS', N'EN', N'Https', CAST(N'2021-02-08T22:52:12.727' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.727' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#HTTPS', N'IT', N'Https', CAST(N'2021-02-08T22:52:12.730' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.730' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ID', N'EN', N'id', CAST(N'2021-02-08T13:26:46.397' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:27:00.570' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ID', N'IT', N'ID', CAST(N'2021-02-08T13:26:46.403' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:27:06.797' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#INSERTED', N'EN', N'Inserted', CAST(N'2021-02-04T23:39:55.287' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.287' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#INSERTED', N'IT', N'Inserito', CAST(N'2021-02-04T23:39:55.387' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.387' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#INSERTEDBY', N'EN', N'Inserted By', CAST(N'2021-02-04T23:39:55.290' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.290' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#INSERTEDBY', N'IT', N'Inserito da', CAST(N'2021-02-04T23:39:55.387' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.387' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ISENABLED', N'EN', N'is Enabled', CAST(N'2021-02-06T22:17:30.147' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:21:33.593' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ISENABLED', N'IT', N'E'' abilitato', CAST(N'2021-02-06T22:17:30.153' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:21:42.783' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ITALIAN', N'EN', N'Italian', CAST(N'2021-02-08T23:53:00.777' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:53:00.777' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ITALIAN', N'IT', N'Italiano', CAST(N'2021-02-08T23:53:00.783' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:53:00.783' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LANGUAGE', N'EN', N'Language', CAST(N'2021-02-06T23:22:47.537' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:00:19.053' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LANGUAGE', N'IT', N'Lingua', CAST(N'2021-02-06T23:22:47.540' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:00:23.133' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LANGUAGEDESCR', N'EN', N'Description', CAST(N'2021-02-06T21:35:43.873' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T21:36:54.840' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LANGUAGEDESCR', N'IT', N'Descrizione', CAST(N'2021-02-06T21:35:43.877' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T21:36:59.603' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LANGUAGEID', N'EN', N'Language', CAST(N'2021-02-04T23:39:55.280' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.280' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LANGUAGEID', N'IT', N'Lingua', CAST(N'2021-02-04T23:39:55.390' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.390' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LANGUAGES', N'EN', N'Languages', CAST(N'2026-02-16T09:21:39.190' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:56.960' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LANGUAGES', N'IT', N'LINGUE', CAST(N'2026-02-16T09:21:39.197' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:57.497' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LASTACCESS', N'EN', N'Last access', CAST(N'2021-02-06T23:22:47.587' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:00:50.680' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LASTACCESS', N'IT', N'Ultimo accesso', CAST(N'2021-02-06T23:22:47.590' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:00:58.913' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOGGED', N'EN', N'Logged', CAST(N'2021-02-08T13:26:46.433' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:27:18.387' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOGGED', N'IT', N'Data/ora', CAST(N'2021-02-08T13:26:46.437' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:27:29.480' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOGGER', N'EN', N'Logger', CAST(N'2021-02-08T13:26:46.477' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:29:42.030' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOGGER', N'IT', N'Logger', CAST(N'2021-02-08T13:26:46.480' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:29:49.423' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOGIN', N'EN', N'Login', CAST(N'2021-03-14T16:58:04.137' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-03-14T20:26:59.240' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOGIN', N'IT', N'Login', CAST(N'2021-03-14T16:58:04.313' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-03-14T20:26:59.240' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOGLEVEL', N'EN', N'Log Level', CAST(N'2021-02-08T13:26:46.443' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:29:33.043' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOGLEVEL', N'IT', N'Log Level', CAST(N'2021-02-08T13:26:46.447' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:30:02.440' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOGOUT', N'EN', N'Logout', CAST(N'2021-02-07T21:01:57.833' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T21:02:12.700' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOGOUT', N'IT', N'Logout', CAST(N'2021-02-07T21:01:57.957' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T21:02:16.920' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MACHINENAME', N'EN', N'Macchine Name', CAST(N'2021-02-08T13:26:46.410' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:27:51.110' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MACHINENAME', N'IT', N'Nome macchina', CAST(N'2021-02-08T13:26:46.417' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:28:00.507' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MANAGE', N'EN', N'Manage', CAST(N'2021-02-07T20:07:18.310' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T20:08:36.857' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MANAGE', N'IT', N'Gestione', CAST(N'2021-02-07T20:07:18.323' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T20:08:40.873' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MANDATORY-FIELD', N'EN', N'Mandatory field', CAST(N'2021-02-04T23:39:55.270' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.270' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MANDATORY-FIELD', N'IT', N'Campo obbligatorio', CAST(N'2021-02-04T23:39:55.393' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.393' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MAX-ERROR', N'EN', N'Field {0} max length is {1}', CAST(N'2021-07-16T08:36:45.970' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-07-29T08:47:18.867' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MAX-ERROR', N'IT', N'Per {0} la lunghezza massima è {1}', CAST(N'2021-07-16T08:36:46.030' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-07-29T08:47:18.867' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENU', N'EN', N'Menu.', CAST(N'2025-12-19T13:13:56.487' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:57.977' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENU', N'IT', N'MENU', CAST(N'2025-12-19T13:13:56.533' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:36:58.523' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENUCLASS', N'EN', N'Class', CAST(N'2021-02-06T23:40:40.780' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:01:02.617' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENUCLASS', N'IT', N'Classe', CAST(N'2021-02-06T23:40:40.783' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:01:06.390' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENU-DATA', N'EN', N'Data', CAST(N'2021-02-06T12:50:52.397' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T12:51:16.447' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENU-DATA', N'IT', N'Dati', CAST(N'2021-02-06T12:50:52.513' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T12:51:23.713' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENUDESCR', N'EN', N'Description', CAST(N'2021-02-06T23:40:40.757' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:00:41.567' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENUDESCR', N'IT', N'Descrizione', CAST(N'2021-02-06T23:40:40.763' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:01:11.240' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENUID', N'EN', N'Menu', CAST(N'2021-02-06T23:40:40.630' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:00:36.287' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENUID', N'IT', N'Menu', CAST(N'2021-02-06T23:40:40.750' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:01:15.990' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENU-MANAGEMENT', N'EN', N'Menu Management', CAST(N'2025-12-19T13:13:55.933' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:49:00.993' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENU-MANAGEMENT', N'IT', N'Gestione Menù', CAST(N'2025-12-19T13:13:56.033' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:49:00.993' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENUORDER', N'EN', N'Menu Order', CAST(N'2021-02-06T23:40:40.787' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:01:21.333' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENUORDER', N'IT', N'Ordinamento', CAST(N'2021-02-06T23:40:40.790' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:01:26.097' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENUPAGE', N'EN', N'Page', CAST(N'2021-02-06T23:40:40.770' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:01:31.687' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MENUPAGE', N'IT', N'Pagina', CAST(N'2021-02-06T23:40:40.773' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:01:36.980' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MESSAGE', N'EN', N'Message', CAST(N'2021-02-08T13:26:46.467' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:28:28.823' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MESSAGE', N'IT', N'Messaggio', CAST(N'2021-02-08T13:26:46.470' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:28:14.470' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MODIFIED', N'EN', N'Modified', CAST(N'2021-02-04T23:39:55.290' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.290' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MODIFIED', N'IT', N'Modificato', CAST(N'2021-02-04T23:39:55.383' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.383' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MODIFIEDBY', N'EN', N'Modified by', CAST(N'2021-02-04T23:39:55.293' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.293' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MODIFIEDBY', N'IT', N'Modificato da', CAST(N'2021-02-04T23:39:55.380' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.380' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MOVE', N'EN', N'Move.', CAST(N'2025-12-19T13:13:56.913' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:42.110' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MOVE', N'IT', N'Sposta', CAST(N'2025-12-19T13:13:56.943' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:42.660' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MOVE-TO-SUBMENU', N'EN', N'Move to submenu', CAST(N'2025-12-19T13:13:56.317' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:43.257' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MOVE-TO-SUBMENU', N'IT', N'Sposta di sottomenù', CAST(N'2025-12-19T13:13:56.340' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:35:14.370' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYCALENDAR', N'EN', N'Agenda', CAST(N'2022-05-05T23:06:48.913' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-06T09:08:03.710' AS DateTime), N'dom1\maurot')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYCALENDAR', N'IT', N'Calendario', CAST(N'2022-05-05T23:06:49.093' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-06T09:07:16.100' AS DateTime), N'dom1\maurot')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYDIAGRAM', N'EN', N'my Diagram', CAST(N'2022-05-05T22:48:59.863' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T22:51:17.557' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYDIAGRAM', N'IT', N'my Diagram', CAST(N'2022-05-05T22:49:00.917' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T22:51:17.557' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYDOC', N'EN', N'Documents', CAST(N'2022-05-05T22:56:43.270' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-06T09:08:36.637' AS DateTime), N'dom1\maurot')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYDOC', N'IT', N'Documenti', CAST(N'2022-05-05T22:56:44.350' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-06T09:08:36.637' AS DateTime), N'dom1\maurot')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYGANTT', N'EN', N'Gantt', CAST(N'2022-05-05T23:06:12.073' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-06T09:08:46.937' AS DateTime), N'dom1\maurot')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYGANTT', N'IT', N'Gantt', CAST(N'2022-05-05T23:06:13.120' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-06T09:08:46.937' AS DateTime), N'dom1\maurot')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYGRID', N'EN', N'my Grid', CAST(N'2022-05-05T22:41:44.953' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T22:45:04.080' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYGRID', N'IT', N'my Grid', CAST(N'2022-05-05T22:41:46.080' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T22:45:04.080' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYQUERY', N'EN', N'my Query', CAST(N'2022-05-05T22:27:18.623' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T22:45:10.287' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYQUERY', N'IT', N'my Query', CAST(N'2022-05-05T22:27:19.720' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T22:45:10.287' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYSPREADSHEET', N'EN', N'Spreadsheets', CAST(N'2022-05-06T08:52:58.320' AS DateTime), N'dom1\navjot.kaur', CAST(N'2022-05-06T09:09:31.553' AS DateTime), N'dom1\maurot')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYSPREADSHEET', N'IT', N'Fogli dati', CAST(N'2022-05-06T08:52:58.493' AS DateTime), N'dom1\navjot.kaur', CAST(N'2022-05-06T09:09:31.553' AS DateTime), N'dom1\maurot')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYSPREEDSHEET', N'EN', N'my SpreadSheet', CAST(N'2022-05-05T22:45:27.887' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T22:51:46.553' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MYSPREEDSHEET', N'IT', N'my SpreadSheet', CAST(N'2022-05-05T22:45:28.060' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T22:51:46.553' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NEW', N'EN', N'New', CAST(N'2021-02-05T16:45:21.523' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:26:39.790' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NEW', N'IT', N'Nuovo', CAST(N'2021-02-05T16:45:21.640' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:28:31.273' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NEW-EXTERNAL-USER', N'EN', N'New external user', CAST(N'2026-02-16T15:20:33.947' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:25:52.870' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NEW-EXTERNAL-USER', N'IT', N'Nuovo utente esterno', CAST(N'2026-02-16T15:20:34.107' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:25:53.453' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NEW-TABLE', N'EN', N'New Table', CAST(N'2022-05-05T12:45:49.110' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:47:10.050' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NEW-TABLE', N'IT', N'Nuova tabella', CAST(N'2022-05-05T12:45:49.360' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:47:10.050' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NOT-AUTHORIZED', N'EN', N'Not Authorized', CAST(N'2021-02-04T23:39:55.397' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.397' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NOT-AUTHORIZED', N'IT', N'Non autorizzato', CAST(N'2021-02-04T23:39:55.397' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.397' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NOTHINGTOTRANSLATE', N'EN', N'Nothing to translate', CAST(N'2026-02-16T14:15:19.893' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:43.777' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NOTHINGTOTRANSLATE', N'IT', N'Niente da tradurre', CAST(N'2026-02-16T14:15:20.043' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:44.567' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NUMBERDECIMALSEPARATOR', N'EN', N'Number decimal separator', CAST(N'2021-02-06T23:22:47.563' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:36:28.080' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NUMBERDECIMALSEPARATOR', N'IT', N'Separatore decimale', CAST(N'2021-02-06T23:22:47.570' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:36:34.800' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NUMBERGROUPSEPARATOR', N'EN', N'Number group separator', CAST(N'2021-02-06T23:22:47.577' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:36:20.540' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NUMBERGROUPSEPARATOR', N'IT', N'Separatore numerico', CAST(N'2021-02-06T23:22:47.580' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:36:17.357' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#OF', N'EN', N'OF.', CAST(N'2026-02-16T14:15:20.057' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:45.137' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#OF', N'IT', N'Risposta.', CAST(N'2026-02-16T14:15:20.063' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:45.773' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#OLLAMAMODEL', N'EN', N'AI Models', CAST(N'2026-02-16T14:03:50.663' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:30:50.590' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#OLLAMAMODEL', N'IT', N'Modelli AI', CAST(N'2026-02-16T14:03:50.670' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:30:50.590' AS DateTime), N'dom1\mauro.rilla')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#OLLAMAPROMPT' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#OLLAMAPROMPT', N'EN', N'Translation prompt', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'.')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#OLLAMAPROMPT' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#OLLAMAPROMPT', N'IT', N'Prompt di traduzione', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'.')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ORDER-UPDATED', N'EN', N'Order updated', CAST(N'2025-12-19T13:14:25.487' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:46.793' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ORDER-UPDATED', N'IT', N'Ordinamento aggiornato', CAST(N'2025-12-19T13:14:25.520' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:47.333' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PARENT-MENU', N'EN', N'Parent Menu', CAST(N'2025-12-19T13:13:56.700' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:47.867' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PARENT-MENU', N'IT', N'Menu Principale', CAST(N'2025-12-19T13:13:56.727' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:48.460' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PASSWORD', N'EN', N'Password', CAST(N'2026-02-16T15:20:57.857' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:25:54.023' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PASSWORD', N'IT', N'Password.', CAST(N'2026-02-16T15:20:57.860' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:25:54.560' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PASSWORDEXTERNAL', N'EN', N'Password (External)', CAST(N'2021-03-14T20:28:28.677' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-03-14T21:01:42.273' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PASSWORDEXTERNAL', N'IT', N'Password (Esterni)', CAST(N'2021-03-14T20:28:28.697' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-03-14T21:01:42.273' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PASSWORDHASH', N'EN', N'Password Dash', CAST(N'2026-02-16T15:20:55.780' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:25:55.033' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PASSWORDHASH', N'IT', N'Password Dash', CAST(N'2026-02-16T15:20:55.787' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:25:55.593' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PLEASE-SELECT-PARENT-MENU', N'EN', N'Please select parent menu', CAST(N'2025-12-19T13:14:25.603' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:09:26.753' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PLEASE-SELECT-PARENT-MENU', N'IT', N'Seleziona menù principale', CAST(N'2025-12-19T13:14:25.623' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:49.107' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PORT', N'EN', N'Port', CAST(N'2021-02-08T22:52:12.707' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.707' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PORT', N'IT', N'Porta', CAST(N'2021-02-08T22:52:12.710' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.710' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PROFILE', N'EN', N'Profile', CAST(N'2021-02-08T23:39:24.747' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:39:24.747' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PROFILE', N'IT', N'Profilo', CAST(N'2021-02-08T23:39:24.867' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:39:24.867' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PROMOTE-TO-MENU', N'EN', N'Promoto to main menu', CAST(N'2025-12-19T13:13:56.427' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:35:14.870' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PROMOTE-TO-MENU', N'IT', N'Promuovi a menù principale', CAST(N'2025-12-19T13:13:56.450' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:49.670' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PROPERTIES', N'EN', N'Property', CAST(N'2021-02-08T22:52:12.570' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.570' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PROPERTIES', N'IT', N'Proprietà', CAST(N'2021-02-08T22:52:12.687' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.687' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#REMOTEADDRESS', N'EN', N'Remote address', CAST(N'2021-02-08T22:52:12.753' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.753' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#REMOTEADDRESS', N'IT', N'Indirizzo remoto', CAST(N'2021-02-08T22:52:12.760' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.760' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#REORDER', N'EN', N'Reorder', CAST(N'2024-02-29T12:35:16.147' AS DateTime), N'dom1\mauro.rilla', CAST(N'2024-02-29T12:48:25.523' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#REORDER', N'IT', N'Riordina', CAST(N'2024-02-29T12:35:16.290' AS DateTime), N'dom1\mauro.rilla', CAST(N'2024-02-29T12:48:25.523' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#REQUIRED', N'EN', N'Required', CAST(N'2026-02-16T14:03:50.947' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:48:27.307' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#REQUIRED', N'IT', N'Richiesto', CAST(N'2026-02-16T14:03:50.953' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:48:27.307' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ROLE', N'EN', N'ROLE.', CAST(N'2025-12-19T13:13:56.127' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:50.733' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ROLE', N'IT', N'Ruolo.', CAST(N'2025-12-19T13:13:56.160' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:51.237' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ROLEDESCR', N'EN', N'Description', CAST(N'2021-02-07T11:29:36.337' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:39:35.903' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ROLEDESCR', N'IT', N'Descrizione', CAST(N'2021-02-07T11:29:36.340' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:39:39.353' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ROLEID', N'EN', N'Role', CAST(N'2021-02-06T23:40:40.797' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:35:20.343' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ROLEID', N'IT', N'Ruolo', CAST(N'2021-02-06T23:40:40.800' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:35:24.567' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ROLES', N'EN', N'Roles', CAST(N'2021-02-07T11:29:11.563' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:39:42.730' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ROLES', N'IT', N'Ruoli', CAST(N'2021-02-07T11:29:11.573' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:39:46.920' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ROWORDER', N'EN', N'row Order', CAST(N'2021-02-06T22:17:30.157' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:21:47.757' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ROWORDER', N'IT', N'Ordinamento', CAST(N'2021-02-06T22:17:30.163' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:21:52.380' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ROWS', N'EN', N'Rows.', CAST(N'2026-02-16T13:45:59.757' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:51.760' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ROWS', N'IT', N'Righe.', CAST(N'2026-02-16T13:45:59.760' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:52.317' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SAVE', N'EN', N'Save', CAST(N'2021-02-05T19:03:08.957' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:28:36.490' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SAVE', N'IT', N'Salva', CAST(N'2021-02-05T19:03:08.967' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:28:41.953' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SAVED-SUCCESSFULLY', N'EN', N'Saved successfully.', CAST(N'2026-02-16T15:20:34.213' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:25:56.107' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SAVED-SUCCESSFULLY', N'IT', N'Salvataggio avvenuto con successo.', CAST(N'2026-02-16T15:20:34.220' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:25:56.623' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SEARCH', N'EN', N'Search', CAST(N'2021-02-06T11:54:56.177' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T12:51:31.787' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SEARCH', N'IT', N'Cerca', CAST(N'2021-02-06T11:54:56.183' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T12:51:38.193' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SEARCHNAME', N'EN', N'Search name', CAST(N'2026-02-16T13:30:02.407' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:52.877' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SEARCHNAME', N'IT', N'Ricerca nome', CAST(N'2026-02-16T13:30:02.530' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:53.337' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SEARCH-TEXT', N'EN', N'Text to Search', CAST(N'2021-02-06T11:50:55.533' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T12:51:44.923' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SEARCH-TEXT', N'IT', N'Testo da cercare', CAST(N'2021-02-06T11:50:55.667' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T12:51:50.587' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SELECT-FILTER', N'EN', N'Select filter', CAST(N'2021-02-06T11:50:55.727' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T12:51:57.747' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SELECT-FILTER', N'IT', N'Impostare filtri di ricerca', CAST(N'2021-02-06T11:50:55.733' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T12:52:06.733' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SELECT-MENU', N'EN', N'Select menu', CAST(N'2025-12-19T13:13:56.757' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:53.873' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SELECT-MENU', N'IT', N'Seleziona menu', CAST(N'2025-12-19T13:13:56.783' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:54.403' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SELECT-PARENT-MENU', N'EN', N'Select parent menu', CAST(N'2025-12-19T13:13:56.627' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:54.850' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SELECT-PARENT-MENU', N'IT', N'Seleziona menu padre', CAST(N'2025-12-19T13:13:56.660' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:35:15.323' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SERVERADDRESS', N'EN', N'Server Address', CAST(N'2021-02-08T22:52:12.743' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.743' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SERVERADDRESS', N'IT', N'Indirizzo Server', CAST(N'2021-02-08T22:52:12.750' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.750' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SERVERNAME', N'EN', N'Server Name', CAST(N'2021-02-08T22:52:12.693' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.693' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SERVERNAME', N'IT', N'Nome del server', CAST(N'2021-02-08T22:52:12.700' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.700' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SETTING', N'EN', N'Setting', CAST(N'2026-02-16T14:31:11.270' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:33:03.270' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SETTING', N'IT', N'Impostazioni', CAST(N'2026-02-16T14:31:11.327' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:33:03.270' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SETTINGS', N'EN', N'Settings', CAST(N'2026-02-16T09:21:36.420' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:55.407' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SETTINGS', N'IT', N'Impostazioni', CAST(N'2026-02-16T09:21:36.427' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:56.047' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SETTINGSDESCR', N'EN', N'Description', CAST(N'2021-02-06T11:54:09.597' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T12:52:12.100' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SETTINGSDESCR', N'IT', N'Descrizione', CAST(N'2021-02-06T11:54:09.600' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T12:52:17.260' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SETTINGSID', N'EN', N'Settings', CAST(N'2021-02-06T11:54:09.477' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T12:52:24.797' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SETTINGSID', N'IT', N'Impostazioni', CAST(N'2021-02-06T11:54:09.590' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T12:52:31.147' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SETTINGSVALUE', N'EN', N'Value', CAST(N'2021-02-06T11:54:09.607' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T12:52:36.907' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SETTINGSVALUE', N'IT', N'Valore', CAST(N'2021-02-06T11:54:09.610' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T12:52:41.050' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SHOWMENULINE', N'EN', N'Show Menu line', CAST(N'2021-02-07T10:09:50.987' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T10:11:11.673' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SHOWMENULINE', N'IT', N'Mostra linea separazione ', CAST(N'2021-02-07T10:09:50.990' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T10:11:21.280' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SITENAME', N'EN', N'Site', CAST(N'2021-02-08T13:26:46.423' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:29:16.633' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SITENAME', N'IT', N'Url', CAST(N'2021-02-08T13:26:46.427' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:28:43.633' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SMTPPASSWORD', N'EN', N'SMTP Password', CAST(N'2021-02-08T13:32:09.253' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:33:26.607' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SMTPPASSWORD', N'IT', N'SMTP Password', CAST(N'2021-02-08T13:32:09.260' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:33:30.977' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SMTPPORT', N'EN', N'SMTP Port', CAST(N'2021-02-08T13:32:09.230' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:33:41.903' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SMTPPORT', N'IT', N'SMTP Port', CAST(N'2021-02-08T13:32:09.233' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:35:05.447' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SMTPSERVER', N'EN', N'SMTP Server', CAST(N'2021-02-08T13:32:09.213' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:33:56.680' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SMTPSERVER', N'IT', N'SMTP Server', CAST(N'2021-02-08T13:32:09.223' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:34:06.817' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SMTPUSERNAME', N'EN', N'SMTP Username', CAST(N'2021-02-08T13:32:09.243' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:34:28.427' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SMTPUSERNAME', N'IT', N'SMTP Utente', CAST(N'2021-02-08T13:32:09.250' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:34:47.497' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUBMENU', N'EN', N'Submenu', CAST(N'2025-12-19T13:13:56.577' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:56.543' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUBMENU', N'IT', N'Sottomenu', CAST(N'2025-12-19T13:13:56.597' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:57.083' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUBMENUCLASS', N'EN', N'Class', CAST(N'2021-02-07T10:09:50.963' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T10:11:24.630' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUBMENUCLASS', N'IT', N'Icona', CAST(N'2021-02-07T10:09:50.967' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T10:11:29.527' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUBMENUDESCR', N'EN', N'Description', CAST(N'2021-02-07T10:09:50.940' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T10:11:33.983' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUBMENUDESCR', N'IT', N'Descrizione', CAST(N'2021-02-07T10:09:50.943' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T10:11:37.767' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUBMENUID', N'EN', N'Sub Menu', CAST(N'2021-02-07T10:09:30.777' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T10:11:42.157' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUBMENUID', N'IT', N'Sotto Menu', CAST(N'2021-02-07T10:09:30.890' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T10:11:46.343' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUBMENUORDER', N'EN', N'Order', CAST(N'2021-02-07T10:09:50.973' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T10:11:49.750' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUBMENUORDER', N'IT', N'Ordinamento', CAST(N'2021-02-07T10:09:50.977' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T10:11:53.980' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUBMENUPAGE', N'EN', N'Page', CAST(N'2021-02-07T10:09:50.953' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T10:11:57.487' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUBMENUPAGE', N'IT', N'Pagina', CAST(N'2021-02-07T10:09:50.957' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T10:12:00.543' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SURNAME', N'EN', N'Surname', CAST(N'2021-02-06T23:22:47.497' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:35:32.720' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SURNAME', N'IT', N'Cognome', CAST(N'2021-02-06T23:22:47.503' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:00:30.270' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLE', N'EN', N'Table', CAST(N'2026-02-16T13:46:04.963' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:57.627' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLE', N'IT', N'Tabella', CAST(N'2026-02-16T13:46:04.967' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:58.200' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLECODE', N'EN', N'Table Code', CAST(N'2022-05-05T12:45:49.407' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:47:17.213' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLECODE', N'IT', N'Codice Tabella', CAST(N'2022-05-05T12:45:49.437' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:47:17.213' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLEDESCR', N'EN', N'Description', CAST(N'2021-02-06T22:17:30.137' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:21:58.320' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLEDESCR', N'IT', N'Descrizione', CAST(N'2021-02-06T22:17:30.140' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:22:03.710' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLEID', N'EN', N'Table', CAST(N'2021-02-06T22:17:30.020' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:22:08.647' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLEID', N'IT', N'Tabella', CAST(N'2021-02-06T22:17:30.127' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T23:22:11.990' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLEROW', N'EN', N'Tablerow', CAST(N'2026-02-16T13:47:42.807' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:58.703' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLEROW', N'IT', N'Riga tabella', CAST(N'2026-02-16T13:47:42.813' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:59.320' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLEROWDESCR', N'EN', N'Description', CAST(N'2022-05-05T12:46:23.563' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:47:23.773' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLEROWDESCR', N'IT', N'Descrizione', CAST(N'2022-05-05T12:46:23.580' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T12:47:23.773' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLEROWID', N'EN', N'Table Row', CAST(N'2021-02-07T20:11:23.950' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T20:33:42.917' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLEROWID', N'IT', N'Riga Tabella', CAST(N'2021-02-07T20:11:24.060' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T20:33:47.907' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLEROWS', N'EN', N'Table rows', CAST(N'2026-02-16T13:47:39.420' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:24:59.823' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLEROWS', N'IT', N'Righe tabella', CAST(N'2026-02-16T13:47:39.483' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:25:00.360' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLEROWVALUE', N'EN', N'Row Value', CAST(N'2021-02-07T20:11:24.067' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T20:33:55.357' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLEROWVALUE', N'IT', N'Valore riga', CAST(N'2021-02-07T20:11:24.073' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T20:34:00.427' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLES', N'EN', N'Tables', CAST(N'2026-02-16T13:45:59.727' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:48:40.827' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TABLES', N'IT', N'Tabelle', CAST(N'2026-02-16T13:45:59.733' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:48:40.827' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEMPLATE-EMAIL', N'EN', N'Template Email', CAST(N'2021-02-08T23:07:14.617' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:07:14.617' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEMPLATE-EMAIL', N'IT', N'Template Email', CAST(N'2021-02-08T23:07:14.727' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:07:14.727' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEMPLATETEST', N'EN', N'Template Test', CAST(N'2022-05-05T22:16:05.970' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T22:45:20.560' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEMPLATETEST', N'IT', N'Template Test', CAST(N'2022-05-05T22:16:07.063' AS DateTime), N'dom1\mauro.rilla', CAST(N'2022-05-05T22:45:20.560' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEST-EMAIL', N'EN', N'Test Email', CAST(N'2021-02-08T21:49:32.723' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:02:36.720' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEST-EMAIL', N'IT', N'Test Email', CAST(N'2021-02-08T21:49:32.750' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:02:41.130' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEXT', N'EN', N'Text', CAST(N'2026-02-16T13:53:26.313' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:09:26.753' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEXT', N'IT', N'Testo', CAST(N'2026-02-16T13:53:26.317' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:25:01.517' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEXTDESCR', N'EN', N'Description', CAST(N'2021-02-04T23:39:55.283' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.283' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEXTDESCR', N'IT', N'Descrizione', CAST(N'2021-02-04T23:39:55.390' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.390' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEXTEDIT', N'EN', N'Translation Management', CAST(N'2021-02-04T23:43:42.043' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:33:33.783' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEXTEDIT', N'IT', N'Gestione Traduzioni', CAST(N'2021-02-04T23:43:42.047' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T11:35:35.017' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEXTID', N'EN', N'Text ID', CAST(N'2021-02-04T23:39:55.277' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.277' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEXTID', N'IT', N'Codice Testo', CAST(N'2021-02-04T23:39:55.393' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.393' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEXTS', N'EN', N'Texts', CAST(N'2026-02-16T09:39:06.850' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:09:26.753' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TEXTS', N'IT', N'Testi', CAST(N'2026-02-16T09:39:07.083' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:25:02.067' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TIMEAMPM', N'EN', N'Time AM/PM', CAST(N'2021-02-06T23:22:47.557' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:35:38.833' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TIMEAMPM', N'IT', N'Orario PM/AM', CAST(N'2021-02-06T23:22:47.560' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:35:46.537' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TOO-MANY-RESULTS', N'EN', N'Too many result', CAST(N'2021-03-14T20:06:42.037' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-03-14T20:27:07.340' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TOO-MANY-RESULTS', N'IT', N'Troppi risultati', CAST(N'2021-03-14T20:06:42.160' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-03-14T20:27:07.340' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TRANSLATE', N'EN', N'Translate', CAST(N'2026-02-16T14:03:50.690' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:33:52.883' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TRANSLATE', N'IT', N'Traduci', CAST(N'2026-02-16T14:03:50.697' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:33:52.883' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TRANSLATED', N'EN', N'Translated', CAST(N'2026-02-16T14:03:50.970' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:35:30.473' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TRANSLATED', N'IT', N'Tradotti', CAST(N'2026-02-16T14:03:50.977' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:35:30.473' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TRANSLATEPREVIEWDONE', N'EN', N'Preview Done', CAST(N'2026-02-16T14:44:39.493' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:47:14.913' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TRANSLATEPREVIEWDONE', N'IT', N'Anteprima completata', CAST(N'2026-02-16T14:44:39.500' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:47:14.913' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TRANSLATEPREVIEWHINT', N'EN', N'Clic to translate with AI', CAST(N'2026-02-16T14:44:39.253' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:47:58.593' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TRANSLATEPREVIEWHINT', N'IT', N'Fare clic per tradurre le informazioni', CAST(N'2026-02-16T14:44:39.467' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:47:58.593' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TRANSLATEWITHOLLAMA', N'EN', N'Translate text with AI', CAST(N'2026-02-16T14:03:50.547' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:30:36.303' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TRANSLATEWITHOLLAMA', N'IT', N'Traduci con AI', CAST(N'2026-02-16T14:03:50.653' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:30:36.303' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TRANSLATING', N'EN', N'Tranlating', CAST(N'2026-02-16T14:08:37.837' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:34:12.313' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TRANSLATING', N'IT', N'Traduzione', CAST(N'2026-02-16T14:08:37.977' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:34:12.313' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#URL', N'EN', N'URL', CAST(N'2021-02-08T22:52:12.717' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.717' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#URL', N'IT', N'URL', CAST(N'2021-02-08T22:52:12.720' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T22:52:12.720' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USER', N'EN', N'User', CAST(N'2021-02-04T23:39:55.403' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.403' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USER', N'IT', N'Utente', CAST(N'2021-02-04T23:39:55.407' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-04T23:39:55.407' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USER-DASHBOARD', N'EN', N'User Dashboard', CAST(N'2023-04-14T12:15:55.500' AS DateTime), N'dom1\mauro.rilla', CAST(N'2023-04-14T12:16:48.337' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USER-DASHBOARD', N'IT', N'Dashboard Utente', CAST(N'2023-04-14T12:15:55.510' AS DateTime), N'dom1\mauro.rilla', CAST(N'2023-04-14T12:16:48.337' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERID', N'EN', N'User', CAST(N'2021-02-06T23:22:47.477' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:35:55.840' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERID', N'IT', N'Utente', CAST(N'2021-02-06T23:22:47.483' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T00:36:00.270' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERNAME', N'EN', N'Username', CAST(N'2021-02-08T13:26:46.457' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:29:00.353' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERNAME', N'IT', N'Utente', CAST(N'2021-02-08T13:26:46.460' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T13:29:08.893' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERNAMEJOB', N'EN', N'Username Job', CAST(N'2021-02-05T16:45:21.710' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:28:48.200' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERNAMEJOB', N'IT', N'Utente job', CAST(N'2021-02-05T16:45:21.713' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-06T11:28:56.037' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERPROFILE', N'EN', N'User Profile', CAST(N'2021-02-08T23:51:26.720' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:51:26.720' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERPROFILE', N'IT', N'Profilo utente', CAST(N'2021-02-08T23:51:26.833' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-08T23:51:26.833' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERROLEASSIGNEDID', N'EN', N'Roles assigned to user', CAST(N'2021-02-07T19:50:25.013' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T19:57:34.627' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERROLEASSIGNEDID', N'IT', N'Ruoli assegnati all''utente', CAST(N'2021-02-07T19:50:25.050' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T19:57:41.390' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERROLES', N'EN', N'Roles', CAST(N'2021-03-14T21:04:16.283' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-03-14T21:04:47.970' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERROLES', N'IT', N'Ruoli', CAST(N'2021-03-14T21:04:16.287' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-03-14T21:04:47.970' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USER-ROLES', N'EN', N'User Roles', CAST(N'2021-02-07T19:31:58.617' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T19:57:16.413' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USER-ROLES', N'IT', N'Ruoli utente', CAST(N'2021-02-07T19:31:58.727' AS DateTime), N'desktop-teu65i0\mauro', CAST(N'2021-02-07T19:57:25.837' AS DateTime), N'desktop-teu65i0\mauro')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERS', N'EN', N'Users', CAST(N'2026-02-16T13:30:02.567' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:49:13.483' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERS', N'IT', N'Utenti', CAST(N'2026-02-16T13:30:02.570' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:49:13.483' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#VIEW', N'EN', N'View', CAST(N'2023-04-14T12:15:55.523' AS DateTime), N'dom1\mauro.rilla', CAST(N'2023-04-14T12:16:54.237' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#VIEW', N'IT', N'Visualizza', CAST(N'2023-04-14T12:15:55.533' AS DateTime), N'dom1\mauro.rilla', CAST(N'2023-04-14T12:16:54.237' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#WELCOME', N'EN', N'Welcome.', CAST(N'2026-02-16T09:21:00.670' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:25:04.240' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#WELCOME', N'IT', N'Benvenuti.', CAST(N'2026-02-16T09:21:00.780' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:25:04.727' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#WELCOME-MESSAGE', N'EN', N'WELCOME TO OUR SERVICES.', CAST(N'2026-02-16T09:21:00.793' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:09:26.753' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#WELCOME-MESSAGE', N'IT', N'Messaggio di benvenuto.', CAST(N'2026-02-16T09:21:00.797' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T14:25:05.370' AS DateTime), N'dom1\mauro.rilla')
GO
-- AppCompany
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppCompany] WHERE [CompanyID] = N'100')
INSERT [dbo].[AppCompany] ([CompanyID], [CompanyDescr], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'100', N'Autec Srl', 1, CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system')
GO

INSERT [dbo].[AppUser] ([UserID], [Firstname], [Surname], [CompleteName], [Email], [CompanyID], [Language], [DateFormat], [TimeAMPM], [NumberDecimalSeparator], [NumberGroupSeparator], [PasswordExternal], [PasswordHash], [LastAccess], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'dom1\alessandra.oliviero', N'Alessandra', N'Oliviero', N'Alessandra Oliviero', N'alessandra.oliviero@autecsafety.com', N'100', N'IT', N'dd/MM/yyyy', 0, N',', N'.', N'', NULL, NULL, 1, CAST(N'2026-02-16T15:20:51.080' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:20:51.080' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppUser] ([UserID], [Firstname], [Surname], [CompleteName], [Email], [CompanyID], [Language], [DateFormat], [TimeAMPM], [NumberDecimalSeparator], [NumberGroupSeparator], [PasswordExternal], [PasswordHash], [LastAccess], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'dom1\mauro.rilla', N'Mauro', N'Rilla', N'Mauro Rilla', N'mauro.rilla@autecsafety.com', N'100', N'IT', N'dd/MM/yyyy', 0, N',', N'.', NULL, NULL, NULL, 1, CAST(N'2021-01-01T00:00:00.000' AS DateTime), N'.', CAST(N'2025-07-29T12:47:32.217' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppUser] ([UserID], [Firstname], [Surname], [CompleteName], [Email], [CompanyID], [Language], [DateFormat], [TimeAMPM], [NumberDecimalSeparator], [NumberGroupSeparator], [PasswordExternal], [PasswordHash], [LastAccess], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'dom1\maurot', N'Mauro', N'Trevisan', N'Mauro Trevisan', N'mauro.trevisan@autecsafety.com', N'100', N'IT', N'dd/MM/yyyy', 0, N',', N'.', NULL, NULL, NULL, 1, CAST(N'2021-11-15T10:08:36.537' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-11-15T10:08:36.537' AS DateTime), N'dom1\mauro.rilla')
GO
SET IDENTITY_INSERT [dbo].[AppUserRole] ON 
GO
INSERT [dbo].[AppUserRole] ([UserRoleAssignedID], [UserID], [RoleID], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (50, N'dom1\mauro.rilla', N'ADMIN', 1, CAST(N'2021-07-29T08:47:30.957' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-07-29T08:47:30.957' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppUserRole] ([UserRoleAssignedID], [UserID], [RoleID], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (51, N'dom1\mauro.rilla', N'SUPERVISOR', 1, CAST(N'2021-07-29T08:47:30.957' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-07-29T08:47:30.957' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppUserRole] ([UserRoleAssignedID], [UserID], [RoleID], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (52, N'dom1\mauro.rilla', N'USER', 1, CAST(N'2021-07-29T08:47:30.957' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-07-29T08:47:30.957' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppUserRole] ([UserRoleAssignedID], [UserID], [RoleID], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (62, N'dom1\maurot', N'ADMIN', 1, CAST(N'2021-11-15T10:08:49.280' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-11-15T10:08:49.280' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppUserRole] ([UserRoleAssignedID], [UserID], [RoleID], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (63, N'dom1\maurot', N'SUPERVISOR', 1, CAST(N'2021-11-15T10:08:49.280' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-11-15T10:08:49.280' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppUserRole] ([UserRoleAssignedID], [UserID], [RoleID], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (64, N'dom1\maurot', N'USER', 1, CAST(N'2021-11-15T10:08:49.283' AS DateTime), N'dom1\mauro.rilla', CAST(N'2021-11-15T10:08:49.283' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppUserRole] ([UserRoleAssignedID], [UserID], [RoleID], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (66, N'dom1\alessandra.oliviero', N'ADMIN', 1, CAST(N'2026-02-16T15:20:55.837' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:20:55.837' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppUserRole] ([UserRoleAssignedID], [UserID], [RoleID], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (67, N'dom1\alessandra.oliviero', N'SUPERVISOR', 1, CAST(N'2026-02-16T15:20:55.837' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:20:55.837' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppUserRole] ([UserRoleAssignedID], [UserID], [RoleID], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (68, N'dom1\alessandra.oliviero', N'USER', 1, CAST(N'2026-02-16T15:20:55.837' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:20:55.837' AS DateTime), N'dom1\mauro.rilla')
GO
SET IDENTITY_INSERT [dbo].[AppUserRole] OFF
GO
SET IDENTITY_INSERT [dbo].[AppUserSettings] ON 
GO
INSERT [dbo].[AppUserSettings] ([SettingsUserID], [UserID], [UserSettingID], [UserSettingValue], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (1, N'dom1\mauro.rilla', N'APPUSER_SEARCHNAME', N'', CAST(N'2026-02-16T15:20:40.930' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:20:43.180' AS DateTime), N'dom1\mauro.rilla')
GO
INSERT [dbo].[AppUserSettings] ([SettingsUserID], [UserID], [UserSettingID], [UserSettingValue], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (2, N'dom1\mauro.rilla', N'APPUSER_SEARCHROLES', N'USER', CAST(N'2026-02-16T15:20:40.980' AS DateTime), N'dom1\mauro.rilla', CAST(N'2026-02-16T15:21:08.580' AS DateTime), N'dom1\mauro.rilla')
GO
SET IDENTITY_INSERT [dbo].[AppUserSettings] OFF
GO
ALTER TABLE [dbo].[AppEmail] ADD  CONSTRAINT [DF_Table_1_EmailStatusID]  DEFAULT ((0)) FOR [EmailSent]
GO
ALTER TABLE [dbo].[AppMenu] ADD  CONSTRAINT [DF_SYSMENU_ORDER]  DEFAULT ((0)) FOR [MenuOrder]
GO
ALTER TABLE [dbo].[AppMenu] ADD  CONSTRAINT [DF_AppMenu_isLink]  DEFAULT ((0)) FOR [isLink]
GO
ALTER TABLE [dbo].[AppMenuDetail] ADD  CONSTRAINT [DF_SYSMENU_DETAIL_Menu_order]  DEFAULT ((0)) FOR [SubMenuOrder]
GO
ALTER TABLE [dbo].[AppMenuDetail] ADD  CONSTRAINT [DF_AppMenuDetail_ShowMenuLine]  DEFAULT ((0)) FOR [ShowMenuLine]
GO
ALTER TABLE [dbo].[AppMenuDetail] ADD  CONSTRAINT [DF_AppMenuDetail_isLink]  DEFAULT ((0)) FOR [isLink]
GO
ALTER TABLE [dbo].[AppMenuDetail] ADD  CONSTRAINT [DF_AppMenuDetail_ShowOnHome]  DEFAULT ((0)) FOR [ShowOnHome]
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[AppMenuDetail]') AND name = N'ShowOnHome')
    ALTER TABLE [dbo].[AppMenuDetail] ADD [ShowOnHome] [bit] NOT NULL CONSTRAINT [DF_AppMenuDetail_ShowOnHome_Alt] DEFAULT ((0))
GO
ALTER TABLE [dbo].[AppTable] ADD  CONSTRAINT [DF_AppTable_isEnabled]  DEFAULT ((0)) FOR [isEnabled]
GO
ALTER TABLE [dbo].[AppTableRow] ADD  CONSTRAINT [DF_AppTableRow_isEnabled]  DEFAULT ((0)) FOR [isEnabled]
GO
ALTER TABLE [dbo].[AppUser] ADD  CONSTRAINT [DF_AppUser_TimeAMPM]  DEFAULT ((0)) FOR [TimeAMPM]
GO
ALTER TABLE [dbo].[AppUser] ADD  CONSTRAINT [DF_AppUser_LastAccess]  DEFAULT ((0)) FOR [LastAccess]
GO
ALTER TABLE [dbo].[AppEmailAttachment]  WITH CHECK ADD  CONSTRAINT [FK_AppEmailAttachment_AppEmail] FOREIGN KEY([EmailID])
REFERENCES [dbo].[AppEmail] ([EmailID])
GO
ALTER TABLE [dbo].[AppEmailAttachment] CHECK CONSTRAINT [FK_AppEmailAttachment_AppEmail]
GO
ALTER TABLE [dbo].[AppMenu]  WITH CHECK ADD  CONSTRAINT [FK_AppMenu_AppRole] FOREIGN KEY([RoleID])
REFERENCES [dbo].[AppRole] ([RoleID])
GO
ALTER TABLE [dbo].[AppMenu] CHECK CONSTRAINT [FK_AppMenu_AppRole]
GO
ALTER TABLE [dbo].[AppMenuDetail]  WITH CHECK ADD  CONSTRAINT [FK_AppMenuDetail_AppRole] FOREIGN KEY([RoleID])
REFERENCES [dbo].[AppRole] ([RoleID])
GO
ALTER TABLE [dbo].[AppMenuDetail] CHECK CONSTRAINT [FK_AppMenuDetail_AppRole]
GO
ALTER TABLE [dbo].[AppMenuDetail]  WITH CHECK ADD  CONSTRAINT [FK_SYSMENU_DETAIL_SYSMENU] FOREIGN KEY([MenuID])
REFERENCES [dbo].[AppMenu] ([MenuID])
ON UPDATE CASCADE
GO
ALTER TABLE [dbo].[AppMenuDetail] CHECK CONSTRAINT [FK_SYSMENU_DETAIL_SYSMENU]
GO
ALTER TABLE [dbo].[AppTableRow]  WITH CHECK ADD  CONSTRAINT [FK_AppTableRow_AppTable] FOREIGN KEY([TableID])
REFERENCES [dbo].[AppTable] ([TableID])
GO
ALTER TABLE [dbo].[AppTableRow] CHECK CONSTRAINT [FK_AppTableRow_AppTable]
GO
ALTER TABLE [dbo].[AppText]  WITH CHECK ADD  CONSTRAINT [FK_T_Messages_T_Messages_Language] FOREIGN KEY([LanguageID])
REFERENCES [dbo].[AppLanguage] ([LanguageID])
GO
ALTER TABLE [dbo].[AppText] CHECK CONSTRAINT [FK_T_Messages_T_Messages_Language]
GO
ALTER TABLE [dbo].[AppUserRole]  WITH CHECK ADD  CONSTRAINT [FK_AppUserRole_AppRole] FOREIGN KEY([RoleID])
REFERENCES [dbo].[AppRole] ([RoleID])
GO
ALTER TABLE [dbo].[AppUserRole] CHECK CONSTRAINT [FK_AppUserRole_AppRole]
GO
ALTER TABLE [dbo].[AppUserRole]  WITH CHECK ADD  CONSTRAINT [FK_AppUserRole_AppUser] FOREIGN KEY([UserID])
REFERENCES [dbo].[AppUser] ([UserID])
GO
ALTER TABLE [dbo].[AppUserRole] CHECK CONSTRAINT [FK_AppUserRole_AppUser]
GO
ALTER TABLE [dbo].[AppUserSettings]  WITH CHECK ADD  CONSTRAINT [FK_AppUserSettings_AppUser] FOREIGN KEY([UserID])
REFERENCES [dbo].[AppUser] ([UserID])
GO
ALTER TABLE [dbo].[AppUserSettings] CHECK CONSTRAINT [FK_AppUserSettings_AppUser]
GO
ALTER TABLE [dbo].[AppUserSettings]  WITH CHECK ADD  CONSTRAINT [FK_SYSUSERSETTINGS_VALUE_SYSUSERSETTINGS] FOREIGN KEY([UserSettingID])
REFERENCES [dbo].[AppSettingsUser] ([UserSettingID])
GO
ALTER TABLE [dbo].[AppUserSettings] CHECK CONSTRAINT [FK_SYSUSERSETTINGS_VALUE_SYSUSERSETTINGS]
GO

/****** Object:  Table [dbo].[s_EmailTemplateType] ******/
CREATE TABLE [dbo].[s_EmailTemplateType](
	[EmailTemplateTypeID] [int] IDENTITY(1,1) NOT NULL,
	[EmailTemplateTypeDescr] [nvarchar](100) NOT NULL,
	[RowOrder] [int] NOT NULL DEFAULT 0,
	[isEnabled] [bit] NOT NULL DEFAULT 1,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_s_EmailTemplateType] PRIMARY KEY CLUSTERED ([EmailTemplateTypeID] ASC)
) ON [PRIMARY]
GO

/****** Object:  Table [dbo].[s_EmailTemplateField] ******/
CREATE TABLE [dbo].[s_EmailTemplateField](
	[EmailTemplateFieldID] [int] IDENTITY(1,1) NOT NULL,
	[FieldTable] [nvarchar](100) NOT NULL,
	[FieldName] [nvarchar](100) NOT NULL,
	[FieldDescr] [nvarchar](200) NOT NULL,
	[RowOrder] [int] NOT NULL DEFAULT 0,
	[isEnabled] [bit] NOT NULL DEFAULT 1,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_s_EmailTemplateField] PRIMARY KEY CLUSTERED ([EmailTemplateFieldID] ASC)
) ON [PRIMARY]
GO

/****** Object:  Table [dbo].[AppEmailTemplate] ******/
CREATE TABLE [dbo].[AppEmailTemplate](
	[EmailTemplateID] [int] IDENTITY(1,1) NOT NULL,
	[EmailTemplateTypeID] [int] NOT NULL,
	[LanguageID] [nvarchar](2) NOT NULL,
	[EmailTemplateSubject] [nvarchar](500) NOT NULL,
	[EmailTemplateBody] [nvarchar](max) NOT NULL,
	[isEnabled] [bit] NOT NULL DEFAULT 1,
	[Inserted] [datetime] NOT NULL,
	[InsertedBy] [nvarchar](50) NOT NULL,
	[Modified] [datetime] NOT NULL,
	[ModifiedBy] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_AppEmailTemplate] PRIMARY KEY CLUSTERED ([EmailTemplateID] ASC)
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[AppEmailTemplate]  WITH CHECK ADD CONSTRAINT [FK_AppEmailTemplate_s_EmailTemplateType] FOREIGN KEY([EmailTemplateTypeID])
REFERENCES [dbo].[s_EmailTemplateType] ([EmailTemplateTypeID])
GO
ALTER TABLE [dbo].[AppEmailTemplate] CHECK CONSTRAINT [FK_AppEmailTemplate_s_EmailTemplateType]
GO
ALTER TABLE [dbo].[AppEmailTemplate]  WITH CHECK ADD CONSTRAINT [FK_AppEmailTemplate_AppLanguage] FOREIGN KEY([LanguageID])
REFERENCES [dbo].[AppLanguage] ([LanguageID])
GO
ALTER TABLE [dbo].[AppEmailTemplate] CHECK CONSTRAINT [FK_AppEmailTemplate_AppLanguage]
GO

-- Seed: s_EmailTemplateType
SET IDENTITY_INSERT [dbo].[s_EmailTemplateType] ON
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_EmailTemplateType] WHERE [EmailTemplateTypeID] = 1)
INSERT [dbo].[s_EmailTemplateType] ([EmailTemplateTypeID], [EmailTemplateTypeDescr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy])
VALUES (1, N'Welcome Email', 10, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_EmailTemplateType] WHERE [EmailTemplateTypeID] = 2)
INSERT [dbo].[s_EmailTemplateType] ([EmailTemplateTypeID], [EmailTemplateTypeDescr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy])
VALUES (2, N'Password Reset', 20, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_EmailTemplateType] WHERE [EmailTemplateTypeID] = 3)
INSERT [dbo].[s_EmailTemplateType] ([EmailTemplateTypeID], [EmailTemplateTypeDescr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy])
VALUES (3, N'Notification', 30, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
SET IDENTITY_INSERT [dbo].[s_EmailTemplateType] OFF
GO

-- Seed: s_EmailTemplateField
SET IDENTITY_INSERT [dbo].[s_EmailTemplateField] ON
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_EmailTemplateField] WHERE [EmailTemplateFieldID] = 1)
INSERT [dbo].[s_EmailTemplateField] ([EmailTemplateFieldID], [FieldTable], [FieldName], [FieldDescr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy])
VALUES (1, N'AppUser', N'CompleteName', N'Full Name', 10, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_EmailTemplateField] WHERE [EmailTemplateFieldID] = 2)
INSERT [dbo].[s_EmailTemplateField] ([EmailTemplateFieldID], [FieldTable], [FieldName], [FieldDescr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy])
VALUES (2, N'AppUser', N'Firstname', N'First Name', 20, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_EmailTemplateField] WHERE [EmailTemplateFieldID] = 3)
INSERT [dbo].[s_EmailTemplateField] ([EmailTemplateFieldID], [FieldTable], [FieldName], [FieldDescr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy])
VALUES (3, N'AppUser', N'Email', N'Email Address', 30, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_EmailTemplateField] WHERE [EmailTemplateFieldID] = 4)
INSERT [dbo].[s_EmailTemplateField] ([EmailTemplateFieldID], [FieldTable], [FieldName], [FieldDescr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy])
VALUES (4, N'App', N'AppName', N'Application Name', 10, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_EmailTemplateField] WHERE [EmailTemplateFieldID] = 5)
INSERT [dbo].[s_EmailTemplateField] ([EmailTemplateFieldID], [FieldTable], [FieldName], [FieldDescr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy])
VALUES (5, N'App', N'EmailFrom', N'Sender Email', 20, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
SET IDENTITY_INSERT [dbo].[s_EmailTemplateField] OFF
GO

-- Seed: AppEmailTemplate demo data
SET IDENTITY_INSERT [dbo].[AppEmailTemplate] ON
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppEmailTemplate] WHERE [EmailTemplateID] = 1)
INSERT [dbo].[AppEmailTemplate] ([EmailTemplateID], [EmailTemplateTypeID], [LanguageID], [EmailTemplateSubject], [EmailTemplateBody], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy])
VALUES (1, 1, N'EN', N'Welcome to {{App.AppName}}, {{AppUser.Firstname}}!', N'<h2>Welcome!</h2><p>Dear <strong>{{AppUser.CompleteName}}</strong>,</p><p>Your account has been created successfully. You can now log in with your email address.</p><p>Best regards,<br/>The {{App.AppName}} Team</p>', 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppEmailTemplate] WHERE [EmailTemplateID] = 2)
INSERT [dbo].[AppEmailTemplate] ([EmailTemplateID], [EmailTemplateTypeID], [LanguageID], [EmailTemplateSubject], [EmailTemplateBody], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy])
VALUES (2, 2, N'EN', N'Password reset request - {{App.AppName}}', N'<h2>Password Reset</h2><p>Dear <strong>{{AppUser.CompleteName}}</strong>,</p><p>We received a request to reset your password. Click the link below to proceed.</p><p>If you did not request this, please ignore this email.</p><p>Best regards,<br/>The {{App.AppName}} Team</p>', 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
SET IDENTITY_INSERT [dbo].[AppEmailTemplate] OFF
GO


-- AppText translations (EN)
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATE', N'EN', N'Email Template', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATES' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATES', N'EN', N'Email Templates', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATETYPE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATETYPE', N'EN', N'Template Type', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATETYPES' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATETYPES', N'EN', N'Template Types', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATEFIELD' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATEFIELD', N'EN', N'Template Field', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATEFIELDS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATEFIELDS', N'EN', N'Template Fields', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATEID' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATEID', N'EN', N'ID', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATETYPEID' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATETYPEID', N'EN', N'Type ID', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATETYPEDESCR' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATETYPEDESCR', N'EN', N'Type Description', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATEFIELDID' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATEFIELDID', N'EN', N'Field ID', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATESUBJECT' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATESUBJECT', N'EN', N'Subject', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATEBODY' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATEBODY', N'EN', N'Body', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#AVAILABLEFIELDS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#AVAILABLEFIELDS', N'EN', N'Available Fields', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#CLICKTOINSERTFIELD' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CLICKTOINSERTFIELD', N'EN', N'Click a field to insert it', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#MANAGEFIELDS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MANAGEFIELDS', N'EN', N'Manage Fields', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#MANAGETYPES' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MANAGETYPES', N'EN', N'Manage Types', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDTABLE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDTABLE', N'EN', N'Table', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDNAME' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDNAME', N'EN', N'Field', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDDESCR' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDDESCR', N'EN', N'Description', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#PLACEHOLDER' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PLACEHOLDER', N'EN', N'Placeholder', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDFORMATINFO' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDFORMATINFO', N'EN', N'Format: {{Table.Field}}', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#NOFIELDSDEFINED' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NOFIELDSDEFINED', N'EN', N'No fields defined yet. Use Manage Fields.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SUBJECTPLACEHOLDER' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUBJECTPLACEHOLDER', N'EN', N'Enter the email subject...', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#BODYPLACEHOLDER' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#BODYPLACEHOLDER', N'EN', N'Compose your email body here...', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDSDEFINITIONINFO' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDSDEFINITIONINFO', N'EN', N'These fields appear in the editor sidebar. Click to insert {{Table.Field}} placeholders.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDHELPINFO' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDHELPINFO', N'EN', N'How to use fields', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDHELPTEXT' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDHELPTEXT', N'EN', N'Define available merge fields that users can insert into email templates.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDTABLEEXAMPLE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDTABLEEXAMPLE', N'EN', N'The source table name (e.g. AppUser, App)', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDNAMEEXAMPLE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDNAMEEXAMPLE', N'EN', N'The column name (e.g. CompleteName, Email)', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDDESCREXAMPLE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDDESCREXAMPLE', N'EN', N'Human-readable label shown in the editor sidebar', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDDESCRPLACEHOLDER' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDDESCRPLACEHOLDER', N'EN', N'e.g. Full Name, Email Address', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDFORMATEXAMPLE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDFORMATEXAMPLE', N'EN', N'Example', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#CONFIRMDISABLE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CONFIRMDISABLE', N'EN', N'Are you sure you want to disable this record?', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DISABLE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DISABLE', N'EN', N'Disable', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DISABLED' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DISABLED', N'EN', N'Record disabled successfully.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO


-- AppText: AppUser Grid & SyncData keys (EN)
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#APPUSER-GRID' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPUSER-GRID', N'EN', N'User Role Grid', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#APPUSER-GRID' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPUSER-GRID', N'IT', N'Griglia Ruoli Utenti', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SYNC-DATA' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SYNC-DATA', N'EN', N'Sync Data', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SYNC-DATA' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SYNC-DATA', N'IT', N'Sincronizza Dati', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SYNC-DATA-RESULT' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SYNC-DATA-RESULT', N'EN', N'{0} user(s) updated from People system.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SYNC-DATA-RESULT' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SYNC-DATA-RESULT', N'IT', N'{0} utente/i aggiornato/i dal sistema People.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#MULTISELECT-HINT' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MULTISELECT-HINT', N'EN', N'Hold Ctrl to select multiple', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#MULTISELECT-HINT' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MULTISELECT-HINT', N'IT', N'Tieni premuto Ctrl per selezione multipla', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- =====================================================================
-- Missing IT translations for existing EN-only keys (Email Template, Fields, Disable)
-- =====================================================================
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATES' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATES', N'IT', N'Template Email', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATETYPE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATETYPE', N'IT', N'Tipo Template', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATETYPES' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATETYPES', N'IT', N'Tipi Template', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATEFIELD' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATEFIELD', N'IT', N'Campo Template', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATEFIELDS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATEFIELDS', N'IT', N'Campi Template', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATEID' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATEID', N'IT', N'ID', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATETYPEID' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATETYPEID', N'IT', N'ID Tipo', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATETYPEDESCR' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATETYPEDESCR', N'IT', N'Descrizione Tipo', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATEFIELDID' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATEFIELDID', N'IT', N'ID Campo', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATESUBJECT' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATESUBJECT', N'IT', N'Oggetto', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILTEMPLATEBODY' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILTEMPLATEBODY', N'IT', N'Corpo', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#AVAILABLEFIELDS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#AVAILABLEFIELDS', N'IT', N'Campi Disponibili', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#CLICKTOINSERTFIELD' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CLICKTOINSERTFIELD', N'IT', N'Clicca un campo per inserirlo', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#MANAGEFIELDS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MANAGEFIELDS', N'IT', N'Gestisci Campi', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#MANAGETYPES' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#MANAGETYPES', N'IT', N'Gestisci Tipi', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDTABLE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDTABLE', N'IT', N'Tabella', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDNAME' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDNAME', N'IT', N'Campo', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDDESCR' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDDESCR', N'IT', N'Descrizione', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#PLACEHOLDER' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PLACEHOLDER', N'IT', N'Segnaposto', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDFORMATINFO' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDFORMATINFO', N'IT', N'Formato: {{Tabella.Campo}}', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#NOFIELDSDEFINED' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NOFIELDSDEFINED', N'IT', N'Nessun campo definito. Usa Gestisci Campi.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SUBJECTPLACEHOLDER' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUBJECTPLACEHOLDER', N'IT', N'Inserisci l''oggetto dell''email...', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#BODYPLACEHOLDER' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#BODYPLACEHOLDER', N'IT', N'Scrivi il corpo dell''email qui...', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDSDEFINITIONINFO' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDSDEFINITIONINFO', N'IT', N'Questi campi appaiono nella barra laterale. Clicca per inserire il segnaposto {{Tabella.Campo}}.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDHELPINFO' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDHELPINFO', N'IT', N'Come usare i campi', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDHELPTEXT' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDHELPTEXT', N'IT', N'Definisci i campi disponibili che gli utenti possono inserire nei template email.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDTABLEEXAMPLE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDTABLEEXAMPLE', N'IT', N'Il nome della tabella sorgente (es. AppUser, App)', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDNAMEEXAMPLE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDNAMEEXAMPLE', N'IT', N'Il nome della colonna (es. CompleteName, Email)', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDDESCREXAMPLE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDDESCREXAMPLE', N'IT', N'Etichetta leggibile mostrata nella barra laterale', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDDESCRPLACEHOLDER' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDDESCRPLACEHOLDER', N'IT', N'es. Nome Completo, Indirizzo Email', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FIELDFORMATEXAMPLE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FIELDFORMATEXAMPLE', N'IT', N'Esempio', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#CONFIRMDISABLE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CONFIRMDISABLE', N'IT', N'Sei sicuro di voler disabilitare questo record?', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DISABLE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DISABLE', N'IT', N'Disabilita', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DISABLED' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DISABLED', N'IT', N'Record disabilitato con successo.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- =====================================================================
-- New translation keys (EN + IT) missing from all views and controllers
-- =====================================================================

-- AppSettingsUser model fields
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#USERSETTINGID' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERSETTINGID', N'EN', N'Setting ID', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#USERSETTINGID' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERSETTINGID', N'IT', N'ID Impostazione', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#USERSETTINGDESCRIPTION' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERSETTINGDESCRIPTION', N'EN', N'Setting Description', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#USERSETTINGDESCRIPTION' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USERSETTINGDESCRIPTION', N'IT', N'Descrizione Impostazione', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- AppMenu / AppMenuDetail: isLink flag
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ISLINK' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ISLINK', N'EN', N'Is Link', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ISLINK' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ISLINK', N'IT', N'È un link', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- Email filter: date range
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DATEFROM' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DATEFROM', N'EN', N'Date From', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DATEFROM' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DATEFROM', N'IT', N'Data Da', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DATETO' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DATETO', N'EN', N'Date To', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DATETO' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DATETO', N'IT', N'Data A', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- AppEmailController notifications
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILRESENT' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILRESENT', N'EN', N'Email resent successfully.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILRESENT' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILRESENT', N'IT', N'Email reinviata con successo.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- AppEmailTemplateController save notification
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SAVED' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SAVED', N'EN', N'Saved successfully.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SAVED' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SAVED', N'IT', N'Salvato con successo.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- AppUserController error messages
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#CHECK-ENABLED-API-ERROR' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CHECK-ENABLED-API-ERROR', N'EN', N'An error occurred. Please try again.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#CHECK-ENABLED-API-ERROR' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CHECK-ENABLED-API-ERROR', N'IT', N'Si è verificato un errore. Riprova.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#USER-ALREADY-EXISTS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USER-ALREADY-EXISTS', N'EN', N'User already exists.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#USER-ALREADY-EXISTS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#USER-ALREADY-EXISTS', N'IT', N'L''utente esiste già.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#PASSWORD-MISMATCH' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PASSWORD-MISMATCH', N'EN', N'Passwords do not match.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#PASSWORD-MISMATCH' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PASSWORD-MISMATCH', N'IT', N'Le password non coincidono.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#PASSWORD-MIN-LENGTH' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PASSWORD-MIN-LENGTH', N'EN', N'Password must be at least 6 characters.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#PASSWORD-MIN-LENGTH' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PASSWORD-MIN-LENGTH', N'IT', N'La password deve essere di almeno 6 caratteri.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- AppUser views: loading / search results
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#LOADING' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOADING', N'EN', N'Loading...', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#LOADING' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOADING', N'IT', N'Caricamento...', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#NO-RESULTS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NO-RESULTS', N'EN', N'No results found.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#NO-RESULTS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NO-RESULTS', N'IT', N'Nessun risultato trovato.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#COMPANY' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#COMPANY', N'EN', N'Company', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#COMPANY' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#COMPANY', N'IT', N'Azienda', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ADD' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ADD', N'EN', N'Add', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ADD' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ADD', N'IT', N'Aggiungi', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#TYPE-TO-SEARCH' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TYPE-TO-SEARCH', N'EN', N'Type to search for a user...', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#TYPE-TO-SEARCH' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TYPE-TO-SEARCH', N'IT', N'Digita per cercare un utente...', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#NO-ROLES' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NO-ROLES', N'EN', N'No roles assigned.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#NO-ROLES' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NO-ROLES', N'IT', N'Nessun ruolo assegnato.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- AppEmail Detail / Index views
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILDETAIL' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILDETAIL', N'EN', N'Email Detail', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMAILDETAIL' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMAILDETAIL', N'IT', N'Dettaglio Email', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#PENDING' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PENDING', N'EN', N'Pending', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#PENDING' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PENDING', N'IT', N'In attesa', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ATTACHMENTS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ATTACHMENTS', N'EN', N'Attachments', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ATTACHMENTS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ATTACHMENTS', N'IT', N'Allegati', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#RESEND' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#RESEND', N'EN', N'Resend', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#RESEND' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#RESEND', N'IT', N'Reinvia', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#CONFIRMRESEND' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CONFIRMRESEND', N'EN', N'Are you sure you want to resend this email?', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#CONFIRMRESEND' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CONFIRMRESEND', N'IT', N'Sei sicuro di voler reinviare questa email?', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FILTER' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FILTER', N'EN', N'Filter', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FILTER' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FILTER', N'IT', N'Filtro', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SEARCHPLACEHOLDER' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SEARCHPLACEHOLDER', N'EN', N'Search...', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SEARCHPLACEHOLDER' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SEARCHPLACEHOLDER', N'IT', N'Cerca...', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#RECORDS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#RECORDS', N'EN', N'records', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#RECORDS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#RECORDS', N'IT', N'record', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#YES' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#YES', N'EN', N'Yes', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#YES' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#YES', N'IT', N'Sì', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- AppEmailTemplate: select / all dropdown placeholders
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SELECT' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SELECT', N'EN', N'Select', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SELECT' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SELECT', N'IT', N'Seleziona', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ALL' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ALL', N'EN', N'All', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ALL' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ALL', N'IT', N'Tutti', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- ============================================================
-- AppSqlQuery — saved SQL queries for DbBrowser
-- ============================================================
GO
CREATE TABLE [dbo].[AppSqlQuery](
    [SqlQueryID]   [int] IDENTITY(1,1) NOT NULL,
    [SqlQueryDescr] [nvarchar](200) NOT NULL,
    [SqlQueryText]  [nvarchar](max) NOT NULL,
    [Inserted]     [datetime] NOT NULL,
    [InsertedBy]   [nvarchar](50) NOT NULL,
    [Modified]     [datetime] NOT NULL,
    [ModifiedBy]   [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_AppSqlQuery] PRIMARY KEY CLUSTERED ([SqlQueryID] ASC)
) ON [PRIMARY]
GO

-- Seed: demo saved queries
SET IDENTITY_INSERT [dbo].[AppSqlQuery] ON
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppSqlQuery] WHERE [SqlQueryID] = 1)
INSERT [dbo].[AppSqlQuery] ([SqlQueryID], [SqlQueryDescr], [SqlQueryText], [Inserted], [InsertedBy], [Modified], [ModifiedBy])
VALUES (1, N'All active users', N'SELECT UserID, CompleteName, Email FROM AppUser WHERE isEnabled = 1 ORDER BY CompleteName', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppSqlQuery] WHERE [SqlQueryID] = 2)
INSERT [dbo].[AppSqlQuery] ([SqlQueryID], [SqlQueryDescr], [SqlQueryText], [Inserted], [InsertedBy], [Modified], [ModifiedBy])
VALUES (2, N'Recent emails (last 7 days)', N'SELECT EmailID, EmailFrom, EmailFromTo, EmailSubject, EmailSent, Inserted FROM AppEmail WHERE Inserted >= datetime(''now'',''-7 days'') ORDER BY Inserted DESC', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppSqlQuery] WHERE [SqlQueryID] = 3)
INSERT [dbo].[AppSqlQuery] ([SqlQueryID], [SqlQueryDescr], [SqlQueryText], [Inserted], [InsertedBy], [Modified], [ModifiedBy])
VALUES (3, N'Menu structure', N'SELECT m.MenuDescr, d.SubMenuDescr, d.SubMenuPage, d.RoleID, d.SubMenuOrder FROM AppMenu m INNER JOIN AppMenuDetail d ON m.MenuID = d.MenuID ORDER BY m.MenuID, d.SubMenuOrder', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
SET IDENTITY_INSERT [dbo].[AppSqlQuery] OFF
GO

-- AppMenu: confirm button
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#CONFIRM' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CONFIRM', N'EN', N'Confirm', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#CONFIRM' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#CONFIRM', N'IT', N'Conferma', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- SLookup controller translations
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SLOOKUP' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SLOOKUP', N'EN', N'Lookup Tables', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SLOOKUP' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SLOOKUP', N'IT', N'Tabelle di Lookup', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SLOOKUPINFO' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SLOOKUPINFO', N'EN', N'Manage all s_* small lookup tables used throughout the application.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SLOOKUPINFO' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SLOOKUPINFO', N'IT', N'Gestisci tutte le piccole tabelle di lookup s_* usate nell''applicazione.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#TOTAL' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TOTAL', N'EN', N'total', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#TOTAL' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TOTAL', N'IT', N'totale', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ENABLED' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ENABLED', N'EN', N'enabled', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ENABLED' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ENABLED', N'IT', N'abilitati', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- AppDocument translations
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#TOTALDOCUMENTS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TOTALDOCUMENTS', N'EN', N'Total Documents', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#TOTALDOCUMENTS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TOTALDOCUMENTS', N'IT', N'Documenti Totali', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#TOTALSIZE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TOTALSIZE', N'EN', N'Total Size', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#TOTALSIZE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#TOTALSIZE', N'IT', N'Dimensione Totale', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SUMMARYBYTYPE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUMMARYBYTYPE', N'EN', N'Summary by Type', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SUMMARYBYTYPE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUMMARYBYTYPE', N'IT', N'Riepilogo per Tipo', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ENTITYTYPE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ENTITYTYPE', N'EN', N'Entity Type', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ENTITYTYPE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ENTITYTYPE', N'IT', N'Tipo Entità', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ENTITYID' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ENTITYID', N'EN', N'Entity ID', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ENTITYID' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ENTITYID', N'IT', N'ID Entità', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ACTIVE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ACTIVE', N'EN', N'Active', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ACTIVE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ACTIVE', N'IT', N'Attivo', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ACCEPTED' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ACCEPTED', N'EN', N'Accepted', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ACCEPTED' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ACCEPTED', N'IT', N'Accettato', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#REJECTED' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#REJECTED', N'EN', N'Rejected', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#REJECTED' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#REJECTED', N'IT', N'Rifiutato', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#OBSOLETE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#OBSOLETE', N'EN', N'Obsolete', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#OBSOLETE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#OBSOLETE', N'IT', N'Obsoleto', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SEARCHDOCUMENTS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SEARCHDOCUMENTS', N'EN', N'Search Documents', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SEARCHDOCUMENTS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SEARCHDOCUMENTS', N'IT', N'Cerca Documenti', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#STATUS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#STATUS', N'EN', N'Status', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#STATUS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#STATUS', N'IT', N'Stato', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#KEYWORD' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#KEYWORD', N'EN', N'Keyword', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#KEYWORD' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#KEYWORD', N'IT', N'Parola chiave', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FILENAMEORLABEL' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FILENAMEORLABEL', N'EN', N'File name or label...', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FILENAMEORLABEL' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FILENAMEORLABEL', N'IT', N'Nome file o etichetta...', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FILENAME' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FILENAME', N'EN', N'File Name', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#FILENAME' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#FILENAME', N'IT', N'Nome File', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#LABEL' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LABEL', N'EN', N'Label', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#LABEL' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LABEL', N'IT', N'Etichetta', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SIZE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SIZE', N'EN', N'Size', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SIZE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SIZE', N'IT', N'Dimensione', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DOWNLOAD' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DOWNLOAD', N'EN', N'Download', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DOWNLOAD' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DOWNLOAD', N'IT', N'Scarica', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ACTIONS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ACTIONS', N'EN', N'Actions', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ACTIONS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ACTIONS', N'IT', N'Azioni', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SELECTFILE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SELECTFILE', N'EN', N'Select File', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SELECTFILE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SELECTFILE', N'IT', N'Seleziona File', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#OPTIONAL' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#OPTIONAL', N'EN', N'Optional', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#OPTIONAL' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#OPTIONAL', N'IT', N'Facoltativo', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#UPLOAD' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#UPLOAD', N'EN', N'Upload', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#UPLOAD' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#UPLOAD', N'IT', N'Carica', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#NODOCUMENTSFOUND' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NODOCUMENTSFOUND', N'EN', N'No documents found.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#NODOCUMENTSFOUND' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#NODOCUMENTSFOUND', N'IT', N'Nessun documento trovato.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#PLEASESELECTFILE' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PLEASESELECTFILE', N'EN', N'Please select a file to upload.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#PLEASESELECTFILE' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#PLEASESELECTFILE', N'IT', N'Seleziona un file da caricare.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#UPLOADSUCCESS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#UPLOADSUCCESS', N'EN', N'File uploaded successfully.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#UPLOADSUCCESS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#UPLOADSUCCESS', N'IT', N'File caricato con successo.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#UPLOADERROR' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#UPLOADERROR', N'EN', N'An error occurred during upload.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#UPLOADERROR' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#UPLOADERROR', N'IT', N'Si è verificato un errore durante il caricamento.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#LOADERROR' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOADERROR', N'EN', N'Failed to load documents.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#LOADERROR' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOADERROR', N'IT', N'Caricamento documenti non riuscito.', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#WARNING' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#WARNING', N'EN', N'Warning', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#WARNING' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#WARNING', N'IT', N'Attenzione', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SUCCESS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUCCESS', N'EN', N'Success', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SUCCESS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SUCCESS', N'IT', N'Successo', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ERROR' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ERROR', N'EN', N'Error', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ERROR' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ERROR', N'IT', N'Errore', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- AppMenuDetail: ShowOnHome flag
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SHOWONHOME' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SHOWONHOME', N'EN', N'Show on Home', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#SHOWONHOME' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#SHOWONHOME', N'IT', N'Mostra in Home', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- s_DocumentStatus
SET IDENTITY_INSERT [dbo].[s_DocumentStatus] ON
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_DocumentStatus] WHERE [ID] = 1)
INSERT [dbo].[s_DocumentStatus] ([ID], [Descr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (1, N'Active', 10, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_DocumentStatus] WHERE [ID] = 2)
INSERT [dbo].[s_DocumentStatus] ([ID], [Descr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (2, N'Accepted', 20, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_DocumentStatus] WHERE [ID] = 3)
INSERT [dbo].[s_DocumentStatus] ([ID], [Descr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (3, N'Rejected', 30, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_DocumentStatus] WHERE [ID] = 4)
INSERT [dbo].[s_DocumentStatus] ([ID], [Descr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (4, N'Obsolete', 40, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_DocumentStatus] WHERE [ID] = 5)
INSERT [dbo].[s_DocumentStatus] ([ID], [Descr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (5, N'Disabled', 50, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
SET IDENTITY_INSERT [dbo].[s_DocumentStatus] OFF
GO

-- s_EntityType
SET IDENTITY_INSERT [dbo].[s_EntityType] ON
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_EntityType] WHERE [ID] = 1)
INSERT [dbo].[s_EntityType] ([ID], [Descr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (1, N'AppUser', 10, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_EntityType] WHERE [ID] = 2)
INSERT [dbo].[s_EntityType] ([ID], [Descr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (2, N'Contract', 20, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[s_EntityType] WHERE [ID] = 3)
INSERT [dbo].[s_EntityType] ([ID], [Descr], [RowOrder], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (3, N'Invoice', 30, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
SET IDENTITY_INSERT [dbo].[s_EntityType] OFF
GO

-- AppDocument
SET IDENTITY_INSERT [dbo].[AppDocument] ON
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppDocument] WHERE [DocumentID] = 1)
INSERT [dbo].[AppDocument] ([DocumentID], [FileName], [StoredFileName], [SubFolder], [DocumentLabel], [DocumentStatusID], [FileSize], [MimeType], [EntityTypeID], [EntityID], [isEnabled], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (1, N'demo-invoice.pdf', N'demo1234567890abcdef.pdf', N'', N'Demo Invoice', 2, 1024, N'application/pdf', 3, N'1', 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
SET IDENTITY_INSERT [dbo].[AppDocument] OFF
GO

-- AppMenuDetail for Documents
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppMenuDetail] WHERE [SubMenuPage] = N'/AppDocument')
INSERT [dbo].[AppMenuDetail] ([MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (200, N'#DOCUMENTS', N'/AppDocument', N'ri-file-line', 75, 1, N'ADMIN', 0, 1, CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- AppText for Documents
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DOCUMENTS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DOCUMENTS', N'EN', N'Documents', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DOCUMENTS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DOCUMENTS', N'IT', N'Documenti', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DOCUMENTSTATUS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DOCUMENTSTATUS', N'EN', N'Document Status', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DOCUMENTSTATUS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DOCUMENTSTATUS', N'IT', N'Stato Documento', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ENTITYTYPES' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ENTITYTYPES', N'EN', N'Entity Types', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#ENTITYTYPES' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#ENTITYTYPES', N'IT', N'Tipi di Entità', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-22T00:00:00.000' AS DateTime), N'system')
GO

-- AppCompany menu entry
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppMenuDetail] WHERE [SubMenuPage] = N'/AppCompany')
INSERT [dbo].[AppMenuDetail] ([MenuID], [SubMenuDescr], [SubMenuPage], [SubMenuClass], [SubMenuOrder], [ShowMenuLine], [RoleID], [isLink], [ShowOnHome], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (200, N'#APPCOMPANY', N'/AppCompany', N'ri-building-line', 55, 0, N'ADMIN', 0, 1, CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system')
GO

-- AppText for AppCompany
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#APPCOMPANY' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPCOMPANY', N'EN', N'Companies', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#APPCOMPANY' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#APPCOMPANY', N'IT', N'Aziende', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#COMPANYDESCR' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#COMPANYDESCR', N'EN', N'Company Description', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#COMPANYDESCR' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#COMPANYDESCR', N'IT', N'Descrizione Azienda', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#LOCATIONDESCR' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOCATIONDESCR', N'EN', N'Location', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#LOCATIONDESCR' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#LOCATIONDESCR', N'IT', N'Sede', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DEPARTMENTDESCR' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DEPARTMENTDESCR', N'EN', N'Department', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#DEPARTMENTDESCR' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#DEPARTMENTDESCR', N'IT', N'Reparto', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMPLOYEEJOBDESCRIPTION' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMPLOYEEJOBDESCRIPTION', N'EN', N'Job Description', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#EMPLOYEEJOBDESCRIPTION' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#EMPLOYEEJOBDESCRIPTION', N'IT', N'Mansione', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#COMPANYID-EXISTS' AND [LanguageID] = N'EN')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#COMPANYID-EXISTS', N'EN', N'Company ID already exists', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system')
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[AppText] WHERE [TextID] = N'#COMPANYID-EXISTS' AND [LanguageID] = N'IT')
INSERT [dbo].[AppText] ([TextID], [LanguageID], [TextDescr], [Inserted], [InsertedBy], [Modified], [ModifiedBy]) VALUES (N'#COMPANYID-EXISTS', N'IT', N'Il codice azienda esiste già', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system', CAST(N'2026-02-23T00:00:00.000' AS DateTime), N'system')
GO
