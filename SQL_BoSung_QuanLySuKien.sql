USE schoolEvents;
GO

IF OBJECT_ID(N'dbo.Events', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Events
    (
        EventID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Events PRIMARY KEY,
        EventName NVARCHAR(200) NOT NULL,
        Description NVARCHAR(MAX) NULL,
        EventDate DATETIME NOT NULL,
        Location NVARCHAR(200) NULL,
        Image NVARCHAR(300) NULL,
        MaxParticipants INT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Events_IsActive DEFAULT (1),
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_Events_CreatedAt DEFAULT (GETDATE())
    );
END;
GO

IF OBJECT_ID(N'dbo.EventRegistrations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EventRegistrations
    (
        RegistrationID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EventRegistrations PRIMARY KEY,
        EventID INT NOT NULL,
        StudentCode NVARCHAR(30) NULL,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NULL,
        Phone NVARCHAR(20) NULL,
        RegisteredAt DATETIME NOT NULL CONSTRAINT DF_EventRegistrations_RegisteredAt DEFAULT (GETDATE()),
        AttendanceStatus NVARCHAR(30) NOT NULL CONSTRAINT DF_EventRegistrations_Status DEFAULT (N'Chưa điểm danh'),
        CONSTRAINT FK_EventRegistrations_Events FOREIGN KEY (EventID) REFERENCES dbo.Events(EventID)
    );
END;
GO

-- Gắn hai mục menu có sẵn vào đúng màn hình quản lý.
UPDATE dbo.AdminMenu
SET ControllerName = N'Events', ActionName = N'Index', AreaName = N'Admin'
WHERE AdminMenuID = 4;

UPDATE dbo.AdminMenu
SET ControllerName = N'EventRegistrations', ActionName = N'Index', AreaName = N'Admin'
WHERE AdminMenuID = 5;
GO

-- Có thể bỏ chú thích để thêm dữ liệu minh họa sau khi tạo bảng.
-- INSERT dbo.Events(EventName, Description, EventDate, Location, MaxParticipants, IsActive)
-- VALUES (N'Ngày hội sinh viên', N'Hoạt động giao lưu sinh viên toàn trường.', DATEADD(day, 14, GETDATE()), N'Hội trường lớn', 200, 1);
