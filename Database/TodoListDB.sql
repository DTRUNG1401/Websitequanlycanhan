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

    CONSTRAINT PK_TodoItem PRIMARY KEY (TodoId),
    CONSTRAINT FK_TodoItem_Category FOREIGN KEY (CategoryId)
        REFERENCES dbo.Category (CategoryId) ON DELETE CASCADE,
    CONSTRAINT CK_TodoItem_Priority CHECK (Priority IN (N'Thấp', N'Trung bình', N'Cao')),
    CONSTRAINT CK_TodoItem_Status CHECK (Status IN (N'Chưa làm', N'Đang làm', N'Hoàn thành')),
    CONSTRAINT CK_TodoItem_CompletedDate CHECK (
        (Status = N'Hoàn thành' AND CompletedDate IS NOT NULL) OR
        (Status <> N'Hoàn thành' AND CompletedDate IS NULL))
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

/* ---- Cửa hàng ---- */
CREATE TABLE dbo.ProductType
(
    ProductTypeId INT            IDENTITY(1,1) NOT NULL,
    TypeName      NVARCHAR(100)  NOT NULL,

    CONSTRAINT PK_ProductType PRIMARY KEY (ProductTypeId),
    CONSTRAINT UQ_ProductType_TypeName UNIQUE (TypeName)
);
GO

CREATE TABLE dbo.Product
(
    ProductId     INT            IDENTITY(1,1) NOT NULL,
    ProductTypeId INT            NOT NULL,
    ProductName   NVARCHAR(200)  NOT NULL,
    Description   NVARCHAR(MAX)  NULL,
    Price         DECIMAL(18,0)  NOT NULL,
    Stock         INT            NOT NULL CONSTRAINT DF_Product_Stock DEFAULT (0),
    ImageFile     NVARCHAR(200)  NULL,
    IsActive      BIT            NOT NULL CONSTRAINT DF_Product_IsActive DEFAULT (1),
    CreatedDate   DATETIME       NOT NULL CONSTRAINT DF_Product_CreatedDate DEFAULT (GETDATE()),

    CONSTRAINT PK_Product PRIMARY KEY (ProductId),
    CONSTRAINT FK_Product_ProductType FOREIGN KEY (ProductTypeId)
        REFERENCES dbo.ProductType (ProductTypeId),
    CONSTRAINT CK_Product_Price CHECK (Price >= 0),
    CONSTRAINT CK_Product_Stock CHECK (Stock >= 0)
);
GO

CREATE NONCLUSTERED INDEX IX_Product_ProductTypeId ON dbo.Product (ProductTypeId);
GO

CREATE TABLE dbo.ShopOrder
(
    OrderId       INT            IDENTITY(1,1) NOT NULL,
    AccountId     INT            NOT NULL,
    OrderDate     DATETIME       NOT NULL CONSTRAINT DF_ShopOrder_OrderDate DEFAULT (GETDATE()),
    ReceiverName  NVARCHAR(100)  NOT NULL,
    Phone         VARCHAR(15)    NOT NULL,
    Address       NVARCHAR(300)  NOT NULL,
    Note          NVARCHAR(500)  NULL,
    PaymentMethod NVARCHAR(50)   NOT NULL,
    Status        NVARCHAR(30)   NOT NULL CONSTRAINT DF_ShopOrder_Status DEFAULT (N'Chờ xác nhận'),
    DiscountAmount DECIMAL(18,0) NOT NULL CONSTRAINT DF_ShopOrder_DiscountAmount DEFAULT (0),
    TotalAmount   DECIMAL(18,0)  NOT NULL,

    CONSTRAINT PK_ShopOrder PRIMARY KEY (OrderId),
    CONSTRAINT FK_ShopOrder_Account FOREIGN KEY (AccountId)
        REFERENCES dbo.Account (AccountId) ON DELETE CASCADE,
    CONSTRAINT CK_ShopOrder_PaymentMethod CHECK (PaymentMethod IN (N'Thanh toán khi nhận hàng', N'Chuyển khoản ngân hàng')),
    CONSTRAINT CK_ShopOrder_Status CHECK (Status IN (N'Chờ xác nhận', N'Đang giao', N'Đã giao', N'Đã hủy')),
    CONSTRAINT CK_ShopOrder_DiscountAmount CHECK (DiscountAmount >= 0),
    CONSTRAINT CK_ShopOrder_TotalAmount CHECK (TotalAmount >= 0)
);
GO

CREATE NONCLUSTERED INDEX IX_ShopOrder_AccountId ON dbo.ShopOrder (AccountId);
GO

CREATE TABLE dbo.OrderDetail
(
    OrderDetailId INT            IDENTITY(1,1) NOT NULL,
    OrderId       INT            NOT NULL,
    ProductId     INT            NOT NULL,
    Quantity      INT            NOT NULL,
    UnitPrice     DECIMAL(18,0)  NOT NULL,

    CONSTRAINT PK_OrderDetail PRIMARY KEY (OrderDetailId),
    CONSTRAINT FK_OrderDetail_ShopOrder FOREIGN KEY (OrderId)
        REFERENCES dbo.ShopOrder (OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderDetail_Product FOREIGN KEY (ProductId)
        REFERENCES dbo.Product (ProductId),
    CONSTRAINT UQ_OrderDetail_Order_Product UNIQUE (OrderId, ProductId),
    CONSTRAINT CK_OrderDetail_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_OrderDetail_UnitPrice CHECK (UnitPrice >= 0)
);
GO

CREATE NONCLUSTERED INDEX IX_OrderDetail_ProductId ON dbo.OrderDetail (ProductId);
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
    N'Trần Thị Lan', N'lan.tran@example.com', 0, 1, DATEADD(DAY, -3, GETDATE()));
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
(7, 3, N'Gia đình',  '#DB2777', DATEADD(DAY, -3, GETDATE()));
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
    DATEADD(HOUR, 17, CAST(CAST(GETDATE() AS DATE) AS DATETIME)), N'Trung bình', N'Chưa làm', DATEADD(DAY, -1, GETDATE()), NULL);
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
(18, N'Ghép báo cáo', 0);
GO

/* ---- Loại sản phẩm ---- */
SET IDENTITY_INSERT dbo.ProductType ON;
INSERT INTO dbo.ProductType (ProductTypeId, TypeName) VALUES
(1, N'Sổ và giấy ghi chú'),
(2, N'Bút và dụng cụ'),
(3, N'Lịch và bảng kế hoạch');
SET IDENTITY_INSERT dbo.ProductType OFF;
GO

/* ---- Sản phẩm ---- */
SET IDENTITY_INSERT dbo.Product ON;
INSERT INTO dbo.Product (ProductId, ProductTypeId, ProductName, Description, Price, Stock, ImageFile, IsActive, CreatedDate) VALUES
(1, 1, N'Sổ kế hoạch A5 bìa da',
    N'Sổ khổ A5, 200 trang giấy kẻ chấm, bìa da mềm có dây buộc. Phù hợp để ghi việc cần làm, ghi chú bài học và lên kế hoạch tuần.',
    89000, 48, N'images/products/so-ke-hoach-a5.svg', 1, DATEADD(DAY, -40, GETDATE())),
(2, 1, N'Sổ planner tuần 2027',
    N'Mỗi trang đôi là một tuần: bên trái chia 7 ngày, bên phải là ô mục tiêu và việc quan trọng. Có lịch năm và trang tổng kết tháng.',
    119000, 30, N'images/products/so-planner-tuan.svg', 1, DATEADD(DAY, -35, GETDATE())),
(3, 1, N'Giấy note 5 màu (500 tờ)',
    N'Giấy ghi chú dán được, 5 màu pastel, mỗi màu 100 tờ. Dán lên màn hình, sách vở để nhắc việc.',
    25000, 118, N'images/products/giay-note.svg', 1, DATEADD(DAY, -30, GETDATE())),
(4, 2, N'Bộ bút highlight pastel 6 màu',
    N'Bút dạ quang đầu dẹt, mực màu pastel không lem. Dùng để đánh dấu việc ưu tiên trong sổ kế hoạch.',
    45000, 79, N'images/products/but-highlight.svg', 1, DATEADD(DAY, -28, GETDATE())),
(5, 2, N'Hộp bút gel 0.5 mm (10 cây)',
    N'Bút gel ngòi 0.5 mm, mực đen viết êm, khô nhanh. Hộp 10 cây.',
    55000, 60, N'images/products/but-gel.svg', 1, DATEADD(DAY, -20, GETDATE())),
(6, 2, N'Đồng hồ hẹn giờ Pomodoro',
    N'Đồng hồ đếm ngược 60 phút, xoay để hẹn giờ, chuông báo khi hết giờ. Giúp tập trung làm việc theo từng khoảng 25 phút.',
    99000, 25, N'images/products/dong-ho-pomodoro.svg', 1, DATEADD(DAY, -15, GETDATE())),
(7, 3, N'Lịch để bàn 2027',
    N'Lịch để bàn 12 tháng, mỗi tháng có ô trống để ghi lịch hẹn và hạn nộp bài.',
    65000, 40, N'images/products/lich-de-ban.svg', 1, DATEADD(DAY, -12, GETDATE())),
(8, 3, N'Bảng kế hoạch tuần từ tính',
    N'Bảng từ tính dán tủ lạnh, kẻ sẵn 7 ngày, kèm 1 bút lông viết bảng xóa được.',
    159000, 14, N'images/products/bang-tu-tinh.svg', 1, DATEADD(DAY, -10, GETDATE())),
(9, 1, N'Bộ nhãn dán đánh dấu trang',
    N'240 nhãn dán nhỏ 6 màu để đánh dấu trang sách, chia mục trong sổ.',
    19000, 0, N'images/products/nhan-dan.svg', 1, DATEADD(DAY, -5, GETDATE()));
SET IDENTITY_INSERT dbo.Product OFF;
GO

/* ---- Đơn hàng mẫu ---- */
SET IDENTITY_INSERT dbo.ShopOrder ON;
INSERT INTO dbo.ShopOrder (OrderId, AccountId, OrderDate, ReceiverName, Phone, Address, Note, PaymentMethod, Status, TotalAmount) VALUES
(1, 2, DATEADD(DAY, -10, GETDATE()), N'Nguyễn Minh Anh', '0901234567', N'12 Nguyễn Tất Thành, Phường 13, Quận 4, TP. Hồ Chí Minh',
    NULL, N'Thanh toán khi nhận hàng', N'Đã giao', 134000),
(2, 2, DATEADD(HOUR, -20, GETDATE()), N'Nguyễn Minh Anh', '0901234567', N'12 Nguyễn Tất Thành, Phường 13, Quận 4, TP. Hồ Chí Minh',
    N'Giao giờ hành chính', N'Chuyển khoản ngân hàng', N'Chờ xác nhận', 209000);
SET IDENTITY_INSERT dbo.ShopOrder OFF;
GO

INSERT INTO dbo.OrderDetail (OrderId, ProductId, Quantity, UnitPrice) VALUES
(1, 1, 1, 89000),
(1, 4, 1, 45000),
(2, 8, 1, 159000),
(2, 3, 2, 25000);
GO

/* ---- Gói dịch vụ Pro ---- */
SET IDENTITY_INSERT dbo.ServicePlan ON;
INSERT INTO dbo.ServicePlan (PlanId, PlanName, Months, Price, Description, IsActive) VALUES
(1, N'Pro 1 tháng', 1, 29000, N'Dùng thử đầy đủ quyền lợi Pro trong 1 tháng.', 1),
(2, N'Pro 6 tháng', 6, 149000, N'Phù hợp cho một học kỳ.', 1),
(3, N'Pro 12 tháng', 12, 249000, N'Tiết kiệm nhất, dùng cho cả năm học.', 1);
SET IDENTITY_INSERT dbo.ServicePlan OFF;
GO

/* ---- Đăng ký gói: demo đã dùng hết gói 1 tháng, đang chờ xác nhận gói 6 tháng ---- */
SET IDENTITY_INSERT dbo.Subscription ON;
INSERT INTO dbo.Subscription (SubscriptionId, AccountId, PlanId, RegisterDate, Months, Price, Status, StartDate, EndDate) VALUES
(1, 2, 1, DATEADD(DAY, -61, GETDATE()), 1, 29000, N'Đã xác nhận', DATEADD(DAY, -60, GETDATE()), DATEADD(MONTH, 1, DATEADD(DAY, -60, GETDATE()))),
(2, 2, 2, DATEADD(HOUR, -26, GETDATE()), 6, 149000, N'Chờ xác nhận', NULL, NULL);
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
(3, 2, N'Đơn hàng DH00002 khi nào được giao?',
    N'Mình đặt hàng hôm qua, chọn chuyển khoản và đã chuyển tiền. Khi nào đơn được xác nhận và giao ạ?',
    0, N'Chờ trả lời', DATEADD(HOUR, -3, GETDATE()), NULL, NULL);
SET IDENTITY_INSERT dbo.SupportTicket OFF;
GO

/* ---- Kiểm tra nhanh ---- */
SELECT N'Account' AS [Bảng], COUNT(*) AS [Số dòng] FROM dbo.Account
UNION ALL SELECT N'Category', COUNT(*) FROM dbo.Category
UNION ALL SELECT N'TodoItem', COUNT(*) FROM dbo.TodoItem
UNION ALL SELECT N'SubTask', COUNT(*) FROM dbo.SubTask
UNION ALL SELECT N'ProductType', COUNT(*) FROM dbo.ProductType
UNION ALL SELECT N'Product', COUNT(*) FROM dbo.Product
UNION ALL SELECT N'ShopOrder', COUNT(*) FROM dbo.ShopOrder
UNION ALL SELECT N'OrderDetail', COUNT(*) FROM dbo.OrderDetail
UNION ALL SELECT N'ServicePlan', COUNT(*) FROM dbo.ServicePlan
UNION ALL SELECT N'Subscription', COUNT(*) FROM dbo.Subscription
UNION ALL SELECT N'SupportTicket', COUNT(*) FROM dbo.SupportTicket;
GO
