USE [master];
GO

IF DB_ID('FUNewsManagement') IS NOT NULL
BEGIN
    ALTER DATABASE [FUNewsManagement] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [FUNewsManagement];
END
GO

-- Tạo database mới
CREATE DATABASE [FUNewsManagement];
GO

USE [FUNewsManagement];
GO

-- ================================================
-- 1️⃣ BẢNG CATEGORY
-- ================================================
CREATE TABLE [dbo].[Category](
    [CategoryID] SMALLINT IDENTITY(1,1) PRIMARY KEY,
    [CategoryName] NVARCHAR(100) NOT NULL,
    [CategoryDesciption] NVARCHAR(250) NOT NULL,
    [ParentCategoryID] SMALLINT NULL,
    [IsActive] BIT NULL
);
GO

-- ================================================
-- 2️⃣ BẢNG SYSTEMACCOUNT
-- ================================================
CREATE TABLE [dbo].[SystemAccount](
    [AccountID] SMALLINT PRIMARY KEY,
    [AccountName] NVARCHAR(100),
    [AccountEmail] NVARCHAR(70),
    [AccountRole] INT,
    [AccountPassword] NVARCHAR(70)
);
GO

-- ================================================
-- 3️⃣ BẢNG NEWSARTICLE
-- ================================================
CREATE TABLE [dbo].[NewsArticle](
    [NewsArticleID] NVARCHAR(20) PRIMARY KEY,
    [NewsTitle] NVARCHAR(400),
    [Headline] NVARCHAR(150) NOT NULL,
    [CreatedDate] DATETIME,
    [NewsContent] NVARCHAR(4000),
    [NewsSource] NVARCHAR(400),
    [CategoryID] SMALLINT NULL,
    [NewsStatus] BIT,
    [CreatedByID] SMALLINT,
    [UpdatedByID] SMALLINT,
    [ModifiedDate] DATETIME
);
GO

-- ================================================
-- 4️⃣ BẢNG TAG
-- ================================================
CREATE TABLE [dbo].[Tag](
    [TagID] INT PRIMARY KEY,
    [TagName] NVARCHAR(50),
    [Note] NVARCHAR(400)
);
GO

-- ================================================
-- 5️⃣ BẢNG NEWSTAG (LIÊN KẾT N-N)
-- ================================================
CREATE TABLE [dbo].[NewsTag](
    [NewsArticleID] NVARCHAR(20) NOT NULL,
    [TagID] INT NOT NULL,
    PRIMARY KEY ([NewsArticleID], [TagID])
);
GO

-- ================================================
-- 6️⃣ BẢNG COMMENT (BỔ SUNG)
-- ================================================
CREATE TABLE [dbo].[Comment](
    [CommentId] INT IDENTITY(1,1) PRIMARY KEY,
    [NewsArticleId] NVARCHAR(20) NOT NULL,
    [AuthorId] SMALLINT NOT NULL,
    [Content] NVARCHAR(1000) NOT NULL,
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    CONSTRAINT [FK_Comment_NewsArticle] FOREIGN KEY ([NewsArticleId])
        REFERENCES [dbo].[NewsArticle]([NewsArticleID])
        ON DELETE CASCADE
        ON UPDATE CASCADE,
    CONSTRAINT [FK_Comment_SystemAccount] FOREIGN KEY ([AuthorId])
        REFERENCES [dbo].[SystemAccount]([AccountID])
        ON DELETE NO ACTION
        ON UPDATE NO ACTION
);
GO

-- ================================================
-- 🔗 THÊM CÁC RÀNG BUỘC NGOẠI KHÓA CÒN LẠI
-- ================================================
ALTER TABLE [dbo].[Category]
ADD CONSTRAINT [FK_Category_Category] FOREIGN KEY([ParentCategoryID])
REFERENCES [dbo].[Category]([CategoryID]);
GO

ALTER TABLE [dbo].[NewsArticle]
ADD CONSTRAINT [FK_NewsArticle_Category] FOREIGN KEY([CategoryID])
REFERENCES [dbo].[Category]([CategoryID])
ON UPDATE CASCADE
ON DELETE CASCADE;
GO

ALTER TABLE [dbo].[NewsArticle]
ADD CONSTRAINT [FK_NewsArticle_SystemAccount] FOREIGN KEY([CreatedByID])
REFERENCES [dbo].[SystemAccount]([AccountID])
ON UPDATE CASCADE
ON DELETE CASCADE;
GO

ALTER TABLE [dbo].[NewsTag]
ADD CONSTRAINT [FK_NewsTag_NewsArticle] FOREIGN KEY([NewsArticleID])
REFERENCES [dbo].[NewsArticle]([NewsArticleID]);
GO

ALTER TABLE [dbo].[NewsTag]
ADD CONSTRAINT [FK_NewsTag_Tag] FOREIGN KEY([TagID])
REFERENCES [dbo].[Tag]([TagID]);
GO

-- ================================================
-- 7️⃣ DỮ LIỆU MẪU
-- ================================================
SET IDENTITY_INSERT [dbo].[Category] ON;
INSERT [dbo].[Category] ([CategoryID], [CategoryName], [CategoryDesciption], [ParentCategoryID], [IsActive]) VALUES
(1, N'Academic news', N'This category can include articles about research findings, faculty appointments and promotions, and other academic-related announcements.', 1, 1),
(2, N'Student Affairs', N'This category can include articles about student activities, events, and initiatives, such as student clubs, organizations and sports.', 2, 1),
(3, N'Campus Safety', N'This category can include articles about incidents and safety measures implemented on campus to ensure the safety of students and faculty.', 3, 1),
(4, N'Alumni News', N'This category can include articles about the achievements and accomplishments of former students and alumni, such as graduations, job promotions and career successes.', 4, 1),
(5, N'Capstone Project News', N'This category is typically a comprehensive and detailed report created as part of an academic or professional capstone project.', 5, 0);
SET IDENTITY_INSERT [dbo].[Category] OFF;
GO

INSERT [dbo].[SystemAccount] ([AccountID], [AccountName], [AccountEmail], [AccountRole], [AccountPassword]) VALUES
(1, N'Emma William', N'EmmaWilliam@FUNewsManagement.org', 2, N'@1'),
(2, N'Olivia James', N'OliviaJames@FUNewsManagement.org', 2, N'@1'),
(3, N'Isabella David', N'IsabellaDavid@FUNewsManagement.org', 1, N'@1'),
(4, N'Michael Charlotte', N'MichaelCharlotte@FUNewsManagement.org', 1, N'@1'),
(5, N'Steve Paris', N'SteveParis@FUNewsManagement.org', 1, N'@1');
GO

INSERT [dbo].[Tag] ([TagID], [TagName], [Note]) VALUES
(1, N'Education', N'Education Note'),
(2, N'Technology', N'Technology Note'),
(3, N'Research', N'Research Note'),
(4, N'Innovation', N'Innovation Note'),
(5, N'Campus Life', N'Campus Life Note'),
(6, N'Faculty', N'Faculty Achievements'),
(7, N'Alumni', N'Alumni News'),
(8, N'Events', N'University Events'),
(9, N'Resources', N'Campus Resources');
GO

INSERT [dbo].[NewsArticle] ([NewsArticleID], [NewsTitle], [Headline], [CreatedDate], [NewsContent], [NewsSource], [CategoryID], [NewsStatus], [CreatedByID], [UpdatedByID], [ModifiedDate]) VALUES
(N'1', N'University FU Celebrates Success of Alumni in Various Fields', N'University FU Celebrates Success of Alumni in Various Fields', '2024-05-05', N'...', N'N/A', 4, 1, 1, 1, '2024-05-05'),
(N'2', N'Alumni Association Launches Mentorship Program for Recent Graduates', N'Alumni Association Launches Mentorship Program for Recent Graduates', '2024-05-05', N'...', N'Internet', 4, 1, 1, 1, '2024-05-05'),
(N'3', N'Academic Department Announces Groundbreaking Initiatives and Program Enhancements', N'Academic Department Announces Groundbreaking Initiatives and Program Enhancements', '2024-05-05', N'...', N'N/A', 1, 1, 2, 2, '2024-05-05'),
(N'4', N'Renowned Scholar Appointed as Head of AI Department at FU', N'Renowned Scholar Appointed as Head of AI Department at FU', '2024-05-05', N'...', N'N/A', 1, 1, 2, 2, '2024-05-05'),
(N'5', N'New Research Findings Shed Light on STEM', N'New Research Findings Shed Light on STEM', '2024-05-05', N'...', N'N/A', 1, 1, 2, 2, '2024-05-05');
GO

INSERT [dbo].[NewsTag] ([NewsArticleID], [TagID]) VALUES
('1',5),('1',7),('1',9),
('2',5),('2',7),('2',8),('2',9),
('3',1),('3',8),('3',9),
('4',1),('4',4),('4',8),('4',9),
('5',2),('5',3),('5',4),('5',6);
GO

-- ================================================
-- 8️⃣ TEST COMMENT
-- ================================================
INSERT INTO [dbo].[Comment] (NewsArticleId, AuthorId, Content)
VALUES ('1', 3, N'This is a great article!'),
       ('1', 4, N'I totally agree with this point.'),
       ('2', 5, N'This mentorship program sounds amazing!');
GO

