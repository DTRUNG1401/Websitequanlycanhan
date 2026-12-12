USE master;
GO

IF DB_ID(N'TodoListDB') IS NOT NULL
BEGIN
    ALTER DATABASE TodoListDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE TodoListDB;
END
GO

CREATE DATABASE TodoListDB COLLATE Vietnamese_CI_AI;
GO

USE TodoListDB;
GO

CREATE TABLE dbo.Account
(
    AccountId   INT            IDENTITY(1,1) NOT NULL,
    Username    NVARCHAR(50)   NOT NULL,
    Password    VARCHAR(64)    NOT NULL,
    Salt        VARCHAR(32)    NOT NULL,
    FullName    NVARCHAR(100)  NOT NULL,
    Email       NVARCHAR(100)  NOT NULL,
    IsAdmin     BIT            NOT NULL CONSTRAINT DF_Account_IsAdmin DEFAULT (0),
    IsLocked    BIT            NOT NULL CONSTRAINT DF_Account_IsLocked DEFAULT (0),
    CreatedDate DATETIME       NOT NULL CONSTRAINT DF_Account_CreatedDate DEFAULT (GETDATE()),

    CONSTRAINT PK_Account PRIMARY KEY (AccountId),
    CONSTRAINT UQ_Account_Username UNIQUE (Username),
    CONSTRAINT UQ_Account_Email UNIQUE (Email)
);
GO

CREATE TABLE dbo.Category
(
    CategoryId   INT            IDENTITY(1,1) NOT NULL,
    AccountId    INT            NOT NULL,
    CategoryName NVARCHAR(100)  NOT NULL,
    Color        VARCHAR(7)     NOT NULL CONSTRAINT DF_Category_Color DEFAULT ('#2563EB'),
    CreatedDate  DATETIME       NOT NULL CONSTRAINT DF_Category_CreatedDate DEFAULT (GETDATE()),

    CONSTRAINT PK_Category PRIMARY KEY (CategoryId),
    CONSTRAINT FK_Category_Account FOREIGN KEY (AccountId)
        REFERENCES dbo.Account (AccountId) ON DELETE CASCADE,
    CONSTRAINT UQ_Category_Account_Name UNIQUE (AccountId, CategoryName),
    CONSTRAINT CK_Category_Color CHECK (Color LIKE '#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]')
);
GO

CREATE TABLE dbo.TodoItem
(
    TodoId        INT            IDENTITY(1,1) NOT NULL,
    CategoryId    INT            NOT NULL,
    Title         NVARCHAR(200)  NOT NULL,
    Description   NVARCHAR(MAX)  NULL,
    DueDate       DATETIME       NULL,
    Priority      NVARCHAR(20)   NOT NULL CONSTRAINT DF_TodoItem_Priority DEFAULT (N'Trung bình'),
    Status        NVARCHAR(20)   NOT NULL CONSTRAINT DF_TodoItem_Status DEFAULT (N'Chưa làm'),
    CreatedDate   DATETIME       NOT NULL CONSTRAINT DF_TodoItem_CreatedDate DEFAULT (GETDATE()),
    CompletedDate DATETIME       NULL,
    RepeatType    NVARCHAR(20)   NULL,

    CONSTRAINT PK_TodoItem PRIMARY KEY (TodoId),
    CONSTRAINT FK_TodoItem_Category FOREIGN KEY (CategoryId)
        REFERENCES dbo.Category (CategoryId) ON DELETE CASCADE,
    CONSTRAINT CK_TodoItem_Priority CHECK (Priority IN (N'Thấp', N'Trung bình', N'Cao')),
    CONSTRAINT CK_TodoItem_Status CHECK (Status IN (N'Chưa làm', N'Đang làm', N'Hoàn thành')),
    CONSTRAINT CK_TodoItem_CompletedDate CHECK (
        (Status = N'Hoàn thành' AND CompletedDate IS NOT NULL) OR
        (Status <> N'Hoàn thành' AND CompletedDate IS NULL)),
    -- Việc lặp lại (gói Pro) phải có ngày hạn để tính lần kế tiếp
    CONSTRAINT CK_TodoItem_RepeatType CHECK (RepeatType IS NULL OR
        (RepeatType IN (N'Hằng ngày', N'Hằng tuần', N'Hằng tháng') AND DueDate IS NOT NULL))
);
GO

CREATE NONCLUSTERED INDEX IX_TodoItem_CategoryId ON dbo.TodoItem (CategoryId);
CREATE NONCLUSTERED INDEX IX_TodoItem_DueDate ON dbo.TodoItem (DueDate);
GO

CREATE TABLE dbo.SubTask
(
    SubTaskId   INT            IDENTITY(1,1) NOT NULL,
    TodoId      INT            NOT NULL,
    Title       NVARCHAR(200)  NOT NULL,
    IsDone      BIT            NOT NULL CONSTRAINT DF_SubTask_IsDone DEFAULT (0),

    CONSTRAINT PK_SubTask PRIMARY KEY (SubTaskId),
    CONSTRAINT FK_SubTask_TodoItem FOREIGN KEY (TodoId)
        REFERENCES dbo.TodoItem (TodoId) ON DELETE CASCADE
);
GO

CREATE NONCLUSTERED INDEX IX_SubTask_TodoId ON dbo.SubTask (TodoId);
GO

-- Chia sẻ danh sách (gói Pro): chủ danh sách mời tài khoản khác dùng chung
CREATE TABLE dbo.CategoryShare
(
    CategoryShareId INT       IDENTITY(1,1) NOT NULL,
    CategoryId      INT       NOT NULL,
    AccountId       INT       NOT NULL,
    SharedDate      DATETIME  NOT NULL CONSTRAINT DF_CategoryShare_SharedDate DEFAULT (GETDATE()),

    CONSTRAINT PK_CategoryShare PRIMARY KEY (CategoryShareId),
    CONSTRAINT FK_CategoryShare_Category FOREIGN KEY (CategoryId)
        REFERENCES dbo.Category (CategoryId) ON DELETE CASCADE,
    -- Không xóa dây chuyền theo tài khoản: SQL Server không cho hai đường xóa cùng tới một bảng.
    -- Ứng dụng xóa các lượt chia sẻ của tài khoản trước khi xóa tài khoản đó.
    CONSTRAINT FK_CategoryShare_Account FOREIGN KEY (AccountId)
        REFERENCES dbo.Account (AccountId),
    CONSTRAINT UQ_CategoryShare_Category_Account UNIQUE (CategoryId, AccountId)
);
GO

CREATE NONCLUSTERED INDEX IX_CategoryShare_AccountId ON dbo.CategoryShare (AccountId);
GO

CREATE TABLE dbo.ServicePlan
(
    PlanId        INT            IDENTITY(1,1) NOT NULL,
    PlanName      NVARCHAR(100)  NOT NULL,
    Months        INT            NOT NULL,
    Price         DECIMAL(18,0)  NOT NULL,
    Description   NVARCHAR(500)  NULL,
    IsActive      BIT            NOT NULL CONSTRAINT DF_ServicePlan_IsActive DEFAULT (1),

    CONSTRAINT PK_ServicePlan PRIMARY KEY (PlanId),
    CONSTRAINT UQ_ServicePlan_PlanName UNIQUE (PlanName),
    CONSTRAINT CK_ServicePlan_Months CHECK (Months BETWEEN 1 AND 36),
    CONSTRAINT CK_ServicePlan_Price CHECK (Price >= 0)
);
GO

CREATE TABLE dbo.Subscription
(
    SubscriptionId INT           IDENTITY(1,1) NOT NULL,
    AccountId     INT            NOT NULL,
    PlanId        INT            NOT NULL,
    RegisterDate  DATETIME       NOT NULL CONSTRAINT DF_Subscription_RegisterDate DEFAULT (GETDATE()),
    Months        INT            NOT NULL,
    Price         DECIMAL(18,0)  NOT NULL,
    Status        NVARCHAR(30)   NOT NULL CONSTRAINT DF_Subscription_Status DEFAULT (N'Chờ xác nhận'),
    StartDate     DATETIME       NULL,
    EndDate       DATETIME       NULL,

    CONSTRAINT PK_Subscription PRIMARY KEY (SubscriptionId),
    CONSTRAINT FK_Subscription_Account FOREIGN KEY (AccountId)
        REFERENCES dbo.Account (AccountId) ON DELETE CASCADE,
    CONSTRAINT FK_Subscription_ServicePlan FOREIGN KEY (PlanId)
        REFERENCES dbo.ServicePlan (PlanId),
    CONSTRAINT CK_Subscription_Months CHECK (Months > 0),
    CONSTRAINT CK_Subscription_Price CHECK (Price >= 0),
    CONSTRAINT CK_Subscription_Status CHECK (Status IN (N'Chờ xác nhận', N'Đã xác nhận', N'Đã hủy')),
    CONSTRAINT CK_Subscription_Dates CHECK (
        (Status = N'Đã xác nhận' AND StartDate IS NOT NULL AND EndDate > StartDate) OR
        (Status <> N'Đã xác nhận' AND StartDate IS NULL AND EndDate IS NULL))
);
GO

CREATE NONCLUSTERED INDEX IX_Subscription_AccountId ON dbo.Subscription (AccountId);
CREATE NONCLUSTERED INDEX IX_Subscription_PlanId ON dbo.Subscription (PlanId);
GO

CREATE TABLE dbo.SupportTicket
(
    TicketId      INT            IDENTITY(1,1) NOT NULL,
    AccountId     INT            NOT NULL,
    Subject       NVARCHAR(200)  NOT NULL,
    Content       NVARCHAR(2000) NOT NULL,
    IsPriority    BIT            NOT NULL CONSTRAINT DF_SupportTicket_IsPriority DEFAULT (0),
    Status        NVARCHAR(30)   NOT NULL CONSTRAINT DF_SupportTicket_Status DEFAULT (N'Chờ trả lời'),
    CreatedDate   DATETIME       NOT NULL CONSTRAINT DF_SupportTicket_CreatedDate DEFAULT (GETDATE()),
    Reply         NVARCHAR(2000) NULL,
    ReplyDate     DATETIME       NULL,

    CONSTRAINT PK_SupportTicket PRIMARY KEY (TicketId),
    CONSTRAINT FK_SupportTicket_Account FOREIGN KEY (AccountId)
        REFERENCES dbo.Account (AccountId) ON DELETE CASCADE,
    CONSTRAINT CK_SupportTicket_Status CHECK (Status IN (N'Chờ trả lời', N'Đã trả lời', N'Đã đóng')),
    CONSTRAINT CK_SupportTicket_Reply CHECK (
        (Reply IS NULL AND ReplyDate IS NULL AND Status <> N'Đã trả lời') OR
        (Reply IS NOT NULL AND ReplyDate IS NOT NULL))
);
GO

CREATE NONCLUSTERED INDEX IX_SupportTicket_AccountId ON dbo.SupportTicket (AccountId);
GO

/* ---- Tài khoản (mật khẩu mẫu: 123456) ---- */
SET IDENTITY_INSERT dbo.Account ON;
INSERT INTO dbo.Account (AccountId, Username, Password, Salt, FullName, Email, IsAdmin, IsLocked, CreatedDate) VALUES
(1, N'admin', '121b0b3499bec1b1dfc7f0a727b7209dcf36e6d496cec0f19c54c8a32d781b6e', '581A8160C6ABA09CA866148958D1FFB1',
    N'Quản trị viên', N'admin@todolist.vn', 1, 0, DATEADD(DAY, -60, GETDATE())),
(2, N'demo', '96daed2d27b33bcddfb6a8e017cbea953024b29277233c2b0f20f502e25a7bd4', '465CC7CA6904DC7880FF14406A039BD8',
    N'Nguyễn Minh Anh', N'minhanh@example.com', 0, 0, DATEADD(DAY, -30, GETDATE())),
(3, N'lan', '2b0f652cf27c8f4086f45ad1e3a5c83f670a6f9920efdf1364e889326d962191', '9E3F98088A846BB0B468DE782E089229',
    N'Trần Thị Lan', N'lan.tran@example.com', 0, 1, DATEADD(DAY, -3, GETDATE())),
(4, N'binh', '8c2c61682eca79dababfede7effdad2476bd55367a190decb5b89e39bfc8428d', 'C41D7E09B2A65F38D0E1A9C47B3F2865',
    N'Lê Văn Bình', N'binh.le@example.com', 0, 0, DATEADD(DAY, -41, GETDATE()));
SET IDENTITY_INSERT dbo.Account OFF;
GO

/* ---- Danh sách công việc ---- */
SET IDENTITY_INSERT dbo.Category ON;
INSERT INTO dbo.Category (CategoryId, AccountId, CategoryName, Color, CreatedDate) VALUES
(1, 2, N'Học tập',   '#2563EB', DATEADD(DAY, -30, GETDATE())),
(2, 2, N'Công việc', '#7C3AED', DATEADD(DAY, -30, GETDATE())),
(3, 2, N'Cá nhân',   '#16A34A', DATEADD(DAY, -29, GETDATE())),
(4, 2, N'Mua sắm',   '#D97706', DATEADD(DAY, -20, GETDATE())),
(5, 1, N'Việc chung', '#475569', DATEADD(DAY, -60, GETDATE())),
(6, 3, N'Việc chung', '#475569', DATEADD(DAY, -3, GETDATE())),
(7, 3, N'Gia đình',  '#DB2777', DATEADD(DAY, -3, GETDATE())),
(8, 4, N'Việc chung', '#475569', DATEADD(DAY, -41, GETDATE())),
(9, 4, N'Đồ án môn Web', '#0891B2', DATEADD(DAY, -12, GETDATE()));
SET IDENTITY_INSERT dbo.Category OFF;
GO

/* ---- Công việc ---- */
SET IDENTITY_INSERT dbo.TodoItem ON;
INSERT INTO dbo.TodoItem (TodoId, CategoryId, Title, Description, DueDate, Priority, Status, CreatedDate, CompletedDate) VALUES
-- Học tập
(1, 1, N'Ôn tập chương 3 môn Lập trình web',
    N'Ôn lại mô hình MVC, Entity Framework và cách viết Controller.
Làm lại ví dụ CRUD trên lớp để chuẩn bị kiểm tra giữa kỳ.',
    DATEADD(HOUR, 21, CAST(CAST(GETDATE() AS DATE) AS DATETIME)), N'Cao', N'Đang làm', DATEADD(DAY, -4, GETDATE()), NULL),
(2, 1, N'Nộp báo cáo đồ án Lập trình web',
    N'Nộp bản in và file PDF cho giảng viên. Kiểm tra lại mục lục, hình chụp chương 3.',
    DATEADD(MINUTE, 1439, CAST(CAST(DATEADD(DAY, 3, GETDATE()) AS DATE) AS DATETIME)), N'Cao', N'Chưa làm', DATEADD(DAY, -10, GETDATE()), NULL),
(3, 1, N'Học từ vựng tiếng Anh Unit 5',
    N'30 từ mới, làm bài tập trang 42–43.',
    DATEADD(HOUR, 20, CAST(CAST(DATEADD(DAY, -1, GETDATE()) AS DATE) AS DATETIME)), N'Trung bình', N'Chưa làm', DATEADD(DAY, -5, GETDATE()), NULL),
(4, 1, N'Đăng ký học phần học kỳ 2',
    NULL,
    DATEADD(HOUR, 17, CAST(CAST(DATEADD(DAY, -5, GETDATE()) AS DATE) AS DATETIME)), N'Cao', N'Hoàn thành', DATEADD(DAY, -12, GETDATE()), DATEADD(DAY, -6, GETDATE())),
-- Công việc
(5, 2, N'Gửi báo cáo tuần cho trưởng nhóm',
    N'Tổng hợp các việc đã làm trong tuần, khó khăn và kế hoạch tuần sau.',
    DATEADD(HOUR, 17, CAST(CAST(GETDATE() AS DATE) AS DATETIME)), N'Cao', N'Chưa làm', DATEADD(DAY, -2, GETDATE()), NULL),
(6, 2, N'Chuẩn bị slide họp dự án',
    N'Slide khoảng 10 trang: tiến độ, demo, rủi ro.',
    DATEADD(HOUR, 9, CAST(CAST(DATEADD(DAY, 1, GETDATE()) AS DATE) AS DATETIME)), N'Trung bình', N'Đang làm', DATEADD(DAY, -3, GETDATE()), NULL),
(7, 2, N'Cập nhật CV và hồ sơ LinkedIn',
    NULL,
    DATEADD(HOUR, 22, CAST(CAST(DATEADD(DAY, 7, GETDATE()) AS DATE) AS DATETIME)), N'Thấp', N'Chưa làm', DATEADD(DAY, -8, GETDATE()), NULL),
(8, 2, N'Trả lời email khách hàng về tiến độ',
    NULL,
    DATEADD(HOUR, 10, CAST(CAST(DATEADD(DAY, -2, GETDATE()) AS DATE) AS DATETIME)), N'Trung bình', N'Hoàn thành', DATEADD(DAY, -4, GETDATE()), DATEADD(DAY, -2, GETDATE())),
-- Cá nhân
(9, 3, N'Tập thể dục 30 phút',
    N'Chạy bộ quanh công viên hoặc tập ở nhà.',
    DATEADD(MINUTE, 390, CAST(CAST(GETDATE() AS DATE) AS DATETIME)), N'Trung bình', N'Hoàn thành', DATEADD(DAY, -1, GETDATE()), DATEADD(HOUR, -3, GETDATE())),
(10, 3, N'Đóng tiền điện tháng này',
    N'Thanh toán qua ứng dụng ngân hàng, lưu lại biên lai.',
    DATEADD(HOUR, 18, CAST(CAST(DATEADD(DAY, -3, GETDATE()) AS DATE) AS DATETIME)), N'Cao', N'Chưa làm', DATEADD(DAY, -9, GETDATE()), NULL),
(11, 3, N'Gọi điện về cho gia đình',
    NULL,
    DATEADD(HOUR, 20, CAST(CAST(DATEADD(DAY, 2, GETDATE()) AS DATE) AS DATETIME)), N'Trung bình', N'Chưa làm', DATEADD(DAY, -1, GETDATE()), NULL),
(12, 3, N'Đặt lịch khám răng định kỳ',
    N'Chưa chốt ngày, gọi phòng khám hỏi lịch trống.',
    NULL, N'Thấp', N'Chưa làm', DATEADD(DAY, -6, GETDATE()), NULL),
-- Mua sắm
(13, 4, N'Mua quà sinh nhật cho Hoa',
    N'Ngân sách khoảng 300.000 đ.',
    DATEADD(HOUR, 19, CAST(CAST(DATEADD(DAY, 5, GETDATE()) AS DATE) AS DATETIME)), N'Trung bình', N'Chưa làm', DATEADD(DAY, -2, GETDATE()), NULL),
(14, 4, N'Mua đồ dùng học tập',
    NULL,
    DATEADD(HOUR, 16, CAST(CAST(DATEADD(DAY, -8, GETDATE()) AS DATE) AS DATETIME)), N'Thấp', N'Hoàn thành', DATEADD(DAY, -15, GETDATE()), DATEADD(DAY, -9, GETDATE())),
(15, 4, N'Đi chợ cuối tuần',
    NULL,
    DATEADD(HOUR, 8, CAST(CAST(DATEADD(DAY, 4, GETDATE()) AS DATE) AS DATETIME)), N'Thấp', N'Chưa làm', DATEADD(DAY, -1, GETDATE()), NULL),
-- Tài khoản admin
(16, 5, N'Kiểm tra các tài khoản mới đăng ký',
    NULL,
    DATEADD(HOUR, 16, CAST(CAST(DATEADD(DAY, 1, GETDATE()) AS DATE) AS DATETIME)), N'Trung bình', N'Chưa làm', DATEADD(DAY, -1, GETDATE()), NULL),
(17, 5, N'Sao lưu cơ sở dữ liệu TodoListDB',
    NULL,
    DATEADD(HOUR, 22, CAST(CAST(DATEADD(DAY, -1, GETDATE()) AS DATE) AS DATETIME)), N'Cao', N'Hoàn thành', DATEADD(DAY, -7, GETDATE()), DATEADD(DAY, -1, GETDATE())),
-- Tài khoản lan (đang bị khóa)
(18, 6, N'Hoàn thành bài tập nhóm',
    NULL,
    DATEADD(HOUR, 21, CAST(CAST(DATEADD(DAY, 2, GETDATE()) AS DATE) AS DATETIME)), N'Cao', N'Đang làm', DATEADD(DAY, -2, GETDATE()), NULL),
(19, 7, N'Đón em ở trường',
    NULL,
    DATEADD(HOUR, 17, CAST(CAST(GETDATE() AS DATE) AS DATETIME)), N'Trung bình', N'Chưa làm', DATEADD(DAY, -1, GETDATE()), NULL),
-- Tài khoản binh (Pro): danh sách Đồ án môn Web được chia sẻ với demo
(20, 9, N'Chốt giao diện trang chủ',
    NULL,
    DATEADD(HOUR, 17, CAST(CAST(DATEADD(DAY, -1, GETDATE()) AS DATE) AS DATETIME)), N'Cao', N'Hoàn thành', DATEADD(DAY, -10, GETDATE()), DATEADD(DAY, -2, GETDATE())),
(21, 9, N'Viết phần Entity Framework trong báo cáo',
    N'Bình viết phần cấu hình DbContext, Minh Anh viết phần truy vấn LINQ.',
    DATEADD(HOUR, 21, CAST(CAST(DATEADD(DAY, 3, GETDATE()) AS DATE) AS DATETIME)), N'Cao', N'Đang làm', DATEADD(DAY, -6, GETDATE()), NULL),
(22, 9, N'Làm slide thuyết trình',
    NULL,
    DATEADD(HOUR, 20, CAST(CAST(DATEADD(DAY, 6, GETDATE()) AS DATE) AS DATETIME)), N'Trung bình', N'Chưa làm', DATEADD(DAY, -3, GETDATE()), NULL),
(23, 9, N'Kiểm thử chức năng đăng nhập',
    NULL,
    DATEADD(HOUR, 22, CAST(CAST(DATEADD(DAY, 1, GETDATE()) AS DATE) AS DATETIME)), N'Trung bình', N'Chưa làm', DATEADD(DAY, -2, GETDATE()), NULL),
(24, 8, N'Gia hạn thẻ thư viện',
    NULL,
    DATEADD(HOUR, 11, CAST(CAST(DATEADD(DAY, 5, GETDATE()) AS DATE) AS DATETIME)), N'Thấp', N'Chưa làm', DATEADD(DAY, -4, GETDATE()), NULL);
SET IDENTITY_INSERT dbo.TodoItem OFF;
GO

/* ---- Việc con ---- */
INSERT INTO dbo.SubTask (TodoId, Title, IsDone) VALUES
(1, N'Đọc lại slide bài giảng', 1),
(1, N'Làm bài tập về Controller và View', 1),
(1, N'Ôn Entity Framework', 0),
(1, N'Tự làm lại ví dụ CRUD', 0),
(2, N'Chụp hình chương 3', 0),
(2, N'Viết chương 4 – Kết luận', 0),
(2, N'In và đóng quyển', 0),
(6, N'Tổng hợp tiến độ các thành viên', 1),
(6, N'Quay video demo', 0),
(6, N'Liệt kê rủi ro và hướng xử lý', 0),
(13, N'Chọn quà', 0),
(13, N'Gói quà và viết thiệp', 0),
(15, N'Rau xanh', 0),
(15, N'Thịt, cá', 0),
(15, N'Trứng, sữa', 0),
(18, N'Phân công phần việc', 1),
(18, N'Ghép báo cáo', 0),
(21, N'Mô tả cấu hình DbContext', 1),
(21, N'Viết phần truy vấn LINQ', 0),
(22, N'Dàn ý 10 slide', 1),
(22, N'Chèn hình chụp màn hình demo', 0);
GO

/* ---- Gói dịch vụ Pro ---- */
SET IDENTITY_INSERT dbo.ServicePlan ON;
INSERT INTO dbo.ServicePlan (PlanId, PlanName, Months, Price, Description, IsActive) VALUES
(1, N'Pro 1 tháng', 1, 29000, N'Dùng thử đầy đủ quyền lợi Pro trong 1 tháng.', 1),
(2, N'Pro 6 tháng', 6, 149000, N'Phù hợp cho một học kỳ.', 1),
(3, N'Pro 12 tháng', 12, 249000, N'Tiết kiệm nhất, dùng cho cả năm học.', 1);
SET IDENTITY_INSERT dbo.ServicePlan OFF;
GO

/* ---- Đăng ký gói: demo đã dùng hết gói 1 tháng, đang chờ xác nhận gói 6 tháng; binh đang dùng gói 12 tháng ---- */
SET IDENTITY_INSERT dbo.Subscription ON;
INSERT INTO dbo.Subscription (SubscriptionId, AccountId, PlanId, RegisterDate, Months, Price, Status, StartDate, EndDate) VALUES
(1, 2, 1, DATEADD(DAY, -61, GETDATE()), 1, 29000, N'Đã xác nhận', DATEADD(DAY, -60, GETDATE()), DATEADD(MONTH, 1, DATEADD(DAY, -60, GETDATE()))),
(2, 2, 2, DATEADD(HOUR, -26, GETDATE()), 6, 149000, N'Chờ xác nhận', NULL, NULL),
(3, 4, 3, DATEADD(DAY, -41, GETDATE()), 12, 249000, N'Đã xác nhận', DATEADD(DAY, -40, GETDATE()), DATEADD(MONTH, 12, DATEADD(DAY, -40, GETDATE())));
SET IDENTITY_INSERT dbo.Subscription OFF;
GO

/* ---- Yêu cầu hỗ trợ ---- */
SET IDENTITY_INSERT dbo.SupportTicket ON;
INSERT INTO dbo.SupportTicket (TicketId, AccountId, Subject, Content, IsPriority, Status, CreatedDate, Reply, ReplyDate) VALUES
(1, 2, N'Làm sao xuất danh sách công việc ra Excel?',
    N'Mình muốn xuất các việc của danh sách Học tập ra Excel để in ra giấy. Làm thế nào ạ?',
    1, N'Đã đóng', DATEADD(DAY, -45, GETDATE()),
    N'Bạn mở danh sách Học tập, chọn tab cần xuất (ví dụ Chưa xong) rồi bấm nút Xuất Excel ở góc phải. File tải về mở được bằng Excel.',
    DATEADD(HOUR, 2, DATEADD(DAY, -45, GETDATE()))),
(2, 2, N'Có giới hạn số danh sách không?',
    N'Tài khoản miễn phí tạo được bao nhiêu danh sách? Mình muốn chia công việc thành nhiều danh sách hơn.',
    0, N'Đã trả lời', DATEADD(DAY, -5, GETDATE()),
    N'Tài khoản miễn phí tạo được tối đa 5 danh sách. Bạn có thể gộp bớt danh sách hoặc nâng cấp gói Pro để tạo không giới hạn.',
    DATEADD(HOUR, 5, DATEADD(DAY, -5, GETDATE()))),
(3, 2, N'Có cách nào cho công việc tự lặp lại hằng tuần không?',
    N'Thứ Sáu nào mình cũng phải gửi báo cáo tuần. Có cách nào để công việc này tự tạo lại mỗi tuần, không phải gõ lại không ạ?',
    0, N'Chờ trả lời', DATEADD(HOUR, -3, GETDATE()), NULL, NULL);
SET IDENTITY_INSERT dbo.SupportTicket OFF;
GO

/* ---- Chia sẻ danh sách: binh chia sẻ "Đồ án môn Web" với demo ---- */
SET IDENTITY_INSERT dbo.CategoryShare ON;
INSERT INTO dbo.CategoryShare (CategoryShareId, CategoryId, AccountId, SharedDate) VALUES
(1, 9, 2, DATEADD(DAY, -9, GETDATE()));
SET IDENTITY_INSERT dbo.CategoryShare OFF;
GO

/* ---- Kiểm tra nhanh ---- */
SELECT N'Account' AS [Bảng], COUNT(*) AS [Số dòng] FROM dbo.Account
UNION ALL SELECT N'Category', COUNT(*) FROM dbo.Category
UNION ALL SELECT N'TodoItem', COUNT(*) FROM dbo.TodoItem
UNION ALL SELECT N'SubTask', COUNT(*) FROM dbo.SubTask
UNION ALL SELECT N'CategoryShare', COUNT(*) FROM dbo.CategoryShare
UNION ALL SELECT N'ServicePlan', COUNT(*) FROM dbo.ServicePlan
UNION ALL SELECT N'Subscription', COUNT(*) FROM dbo.Subscription
UNION ALL SELECT N'SupportTicket', COUNT(*) FROM dbo.SupportTicket;
GO
