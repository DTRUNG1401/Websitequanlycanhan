# TodoListMVC – Website quản lý danh sách công việc cá nhân

Đồ án môn **Lập trình web**: xây dựng ứng dụng web quản lý danh sách công việc cá nhân bằng **ASP.NET MVC 5**,
**Entity Framework 6 (Database First)** và **SQL Server**.

- **Người dùng** (đăng ký tài khoản riêng): tạo danh sách công việc theo chủ đề, thêm / sửa / xóa công việc với hạn hoàn thành,
  mức ưu tiên, trạng thái, việc con; đánh dấu hoàn thành bằng một cú bấm; lọc Hôm nay / 7 ngày tới / Quá hạn / Đã xong,
  tìm kiếm, sắp xếp, phân trang; trang tổng quan, lịch tháng, xuất Excel; sửa thông tin cá nhân, đổi mật khẩu;
  **nâng cấp gói Pro** và **gửi yêu cầu hỗ trợ**.
- **Gói Pro**: danh sách và việc con không giới hạn, **việc lặp lại** (hằng ngày / tuần / tháng), **lịch theo tuần**,
  **thống kê năng suất**, **chia sẻ danh sách** cho người khác cùng làm, yêu cầu hỗ trợ được trả lời trước.
  Tài khoản mới được **dùng thử Pro miễn phí 14 ngày** kể từ lúc đăng ký.
- **Quản trị viên** (Area `Admin`): số liệu toàn hệ thống, quản lý tài khoản (khóa / mở khóa, cấp / bỏ quyền quản trị,
  đặt lại mật khẩu, xóa), **xác nhận đăng ký gói Pro**, sửa bảng giá gói và **trả lời yêu cầu hỗ trợ**.
  Quản trị viên **không xem được nội dung công việc** của người dùng.

> Phiên bản trước của repo là đề tài "Website cho thuê nhà" (RentHouseMVC) – đã được thay bằng đề tài đúng này.
> Mã nguồn cũ vẫn nằm trong lịch sử Git (commit `3784965`) nếu cần xem lại.

---

## 1. Công nghệ sử dụng

| Thành phần | Phiên bản / ghi chú |
|---|---|
| Ngôn ngữ | C# (.NET Framework **4.8**) |
| Framework web | **ASP.NET MVC 5.2.9** (Razor 3.2.9, WebPages 3.2.9) |
| ORM | **Entity Framework 6.4.4** – kiểu *Database First*: database tạo bằng script SQL, entity class và `TodoListDBContext` viết tay khớp đúng script |
| Cơ sở dữ liệu | **SQL Server Express** (database `TodoListDB`) |
| Giao diện | **Bootstrap 5.3.3** (tùy biến bằng biến CSS trong `Content/theme.css`), **Bootstrap Icons 1.11.3**, font **Be Vietnam Pro** – tất cả copy thẳng vào project, lấy từ npm, không dùng CDN |
| Kiểm tra dữ liệu phía client | jQuery 3.7.1, jQuery Validation 1.19.5, jQuery Validation Unobtrusive 4.0.0 |
| Biên dịch view C# mới | Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1 |
| IDE | Visual Studio 2022, chạy bằng IIS Express |

Gói NuGet (khai báo trong `TodoListMVC/packages.config`, Visual Studio tự tải về thư mục `packages/` khi Build – thư mục này không được đưa lên GitHub):
`EntityFramework 6.4.4`, `Microsoft.AspNet.Mvc 5.2.9`, `Microsoft.AspNet.Razor 3.2.9`, `Microsoft.AspNet.WebPages 3.2.9`,
`Microsoft.Web.Infrastructure 2.0.0`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1`.

---

## 2. Cấu trúc thư mục

```
TodoListMVC.sln                   <- mở file này bằng Visual Studio 2022
Database/
  TodoListDB.sql                  <- script tạo database + dữ liệu mẫu
TodoListMVC/
  App_Start/                      <- RouteConfig, FilterConfig (đăng ký 2 filter toàn cục)
  App_GlobalResources/            <- thông báo lỗi kiểu dữ liệu bằng tiếng Việt
  Areas/Admin/                    <- trang quản trị (Dashboard, Account, Subscription, Plan, Support, _AdminLayout)
  Content/                        <- bootstrap, bootstrap-icons, theme.css, app.css, admin.css, fonts, favicon
  Controllers/                    <- Home, Account, Dashboard, Todo, Category, Stats, Service, Support, Error
                                     (+ AppController lớp cha)
  Filters/                        <- LoginRequiredAttribute (bắt đăng nhập), AdminOnlyAttribute (phân quyền Admin)
  Helpers/                        <- PasswordHelper (SHA256 + salt), PagedList (phân trang tự viết),
                                     TodoQuery (lọc / sắp xếp), DisplayHelper (định dạng ngày, hạn),
                                     AttemptLimiter (khóa đăng nhập), ExcelExporter (xuất .xlsx),
                                     ProHelper (kiểm tra tài khoản Pro), RepeatHelper (tạo lần lặp kế tiếp),
                                     ShareHelper (danh sách được chia sẻ)...
  Models/                         <- Account, Category, TodoItem, SubTask, CategoryShare,
                                     ServicePlan, Subscription, SupportTicket, TodoListDBContext
    ViewModels/                   <- các lớp dữ liệu cho View / form
    TodoListClassDiagram.cd       <- Class Diagram của Visual Studio
  Scripts/                        <- jquery, bootstrap.bundle, validation, app.js
  Views/                          <- Home, Account, Dashboard, Todo, Category, Stats, Service, Support, Error,
                                     Shared (_Layout, _PublicLayout, partial)
  Global.asax, Web.config, packages.config, TodoListMVC.csproj
```

---

## 3. Hướng dẫn cài đặt và chạy (từng bước)

### Bước 1 – Cài Visual Studio 2022
1. Tải **Visual Studio 2022 Community** (miễn phí) tại https://visualstudio.microsoft.com/vs/
2. Trong *Visual Studio Installer*, tab **Workloads**, tích chọn **ASP.NET and web development**.
3. Tab **Individual components**, kiểm tra đã tích:
   - **.NET Framework 4.8 targeting pack**
   - **Class Designer** (để mở file Class Diagram `.cd` khi làm báo cáo)
4. Bấm **Install** và chờ cài xong.

### Bước 2 – Cài SQL Server Express và SSMS
1. Tải **SQL Server 2022 Express** tại https://www.microsoft.com/sql-server/sql-server-downloads → chọn kiểu cài **Basic**.
   Tên instance mặc định là `SQLEXPRESS` → tên server là `.\SQLEXPRESS` (hoặc `TEN-MAY\SQLEXPRESS`).
2. Tải **SQL Server Management Studio (SSMS)** tại https://aka.ms/ssmsfullsetup và cài đặt.

### Bước 3 – Tải source code
- Cách 1: trên trang GitHub của repo bấm **Code → Download ZIP**, rồi giải nén.
- Cách 2: `git clone <link repo>`. Đã clone từ trước thì trong Visual Studio chọn **Git → Pull**.

> Nên đặt project ở đường dẫn ngắn, **không có dấu tiếng Việt và khoảng trắng**, ví dụ `D:\DoAn\TodoListMVC`.

### Bước 4 – Tạo database bằng script SQL
1. Mở **SSMS** → *Server name*: `.\SQLEXPRESS` → *Authentication*: **Windows Authentication** → **Connect**.
2. Menu **File → Open → File...** → chọn `Database\TodoListDB.sql`.
3. Bấm **Execute** (F5). Script sẽ xóa database `TodoListDB` cũ (nếu có), tạo lại 8 bảng và thêm dữ liệu mẫu.
4. Cuối script có bảng kiểm tra: `Account 4`, `Category 9`, `TodoItem 24`, `SubTask 21`, `CategoryShare 1`,
   `ServicePlan 3`, `Subscription 3`, `SupportTicket 3` là thành công.

> Hạn của các công việc mẫu được tính theo **ngày chạy script** (có việc quá hạn, việc hôm nay, việc sắp tới).
> Muốn dữ liệu mẫu "mới" lại cho đúng ngày thì chạy lại script.

### Bước 5 – Đổi tên server trong chuỗi kết nối (nếu cần)
Mở `TodoListMVC\Web.config`, tìm:

```xml
<add name="TodoListDBContext" connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=TodoListDB;Integrated Security=True" providerName="System.Data.SqlClient" />
```

Nếu ở Bước 4 bạn kết nối SSMS bằng tên server khác thì sửa phần `Data Source` cho giống, ví dụ:

| Bạn cài | Data Source |
|---|---|
| SQL Server Express (mặc định) | `.\SQLEXPRESS` |
| SQL Server bản Developer/Standard (instance mặc định) | `.` hoặc `localhost` |
| LocalDB đi kèm Visual Studio | `(localdb)\MSSQLLocalDB` |
| Instance có tên khác | `TEN-MAY\TEN-INSTANCE` |

### Bước 6 – Mở project, Build và chạy
1. Mở file **`TodoListMVC.sln`** bằng Visual Studio 2022.
2. Menu **Build → Build Solution** (Ctrl+Shift+B). Lần đầu Visual Studio sẽ **tự tải các gói NuGet** về thư mục `packages` (cần Internet).
   Nếu không tự tải: chuột phải vào Solution → **Restore NuGet Packages**, rồi Build lại.
3. Bấm **F5** (hoặc Ctrl+F5) để chạy bằng IIS Express. Trình duyệt mở trang giới thiệu `http://localhost:50790/`.

### Bước 7 – Đăng nhập
| Vai trò | Tên đăng nhập | Mật khẩu | Ghi chú |
|---|---|---|---|
| Người dùng có sẵn dữ liệu mẫu | `demo` | `123456` | Tài khoản miễn phí: 4 danh sách, 15 công việc, được `binh` chia sẻ danh sách "Đồ án môn Web", 2 lần đăng ký gói Pro (1 đã hết hạn, 1 đang chờ xác nhận), 3 yêu cầu hỗ trợ |
| Người dùng gói Pro | `binh` | `123456` | Đang dùng Pro 12 tháng: thử lịch tuần, thống kê, việc lặp lại, trang chia sẻ danh sách |
| Quản trị viên | `admin` | `123456` | Vào trang quản trị: menu tên người dùng → **Trang quản trị**, hoặc `http://localhost:50790/Admin` |
| Người dùng đang bị khóa | `lan` | `123456` | Đăng nhập sẽ bị từ chối – dùng để thử chức năng khóa / mở khóa (tài khoản tạo 3 ngày trước nên đang trong thời gian dùng thử) |

Hoặc bấm **Đăng ký dùng thử 14 ngày miễn phí** để tạo tài khoản mới (tự có sẵn danh sách "Việc chung", dùng được mọi tính năng Pro trong 14 ngày).

---

## 4. Xử lý lỗi thường gặp

| Lỗi | Cách xử lý |
|---|---|
| `Could not find a part of the path '...\bin\roslyn\csc.exe'` | Project có bước tự chép bộ biên dịch sau khi Build. Chọn **Build → Rebuild Solution** rồi F5 lại. Nếu vẫn lỗi: đóng hẳn Visual Studio, mở lại `TodoListMVC.sln`, Rebuild. Cách thủ công: chép toàn bộ file trong `packages\Microsoft.CodeDom.Providers.DotNetCompilerPlatform.2.0.1\tools\RoslynLatest\` vào `TodoListMVC\bin\roslyn\`. |
| `This project references NuGet package(s) that are missing...` | Chuột phải Solution → **Restore NuGet Packages** → Build lại. Kiểm tra máy có Internet. |
| Trang lỗi 500 với chi tiết *A network-related or instance-specific error... SQL Server* | Sai `Data Source` (Bước 5) hoặc dịch vụ SQL Server chưa chạy: mở `services.msc` → **SQL Server (SQLEXPRESS)** → *Start*. |
| *Cannot open database "TodoListDB" requested by the login* | Chưa chạy script SQL (Bước 4) hoặc đang kết nối nhầm server. |
| Port 50790 đã bị chương trình khác dùng | Chuột phải project → **Properties → Web** → đổi số port ở *Project Url* → **Create Virtual Directory**. |
| Tiếng Việt trong SSMS bị lỗi font | File script lưu dạng UTF-8 có BOM; hãy mở bằng **File → Open** của SSMS, không copy qua trình soạn thảo khác. |
| Đăng nhập báo "Bạn đã nhập sai quá 5 lần" | Chờ 5 phút, hoặc dừng rồi chạy lại website (bộ đếm nằm trong bộ nhớ). |

Khi chạy trên máy cá nhân (localhost), trang lỗi 500 hiển thị thêm dòng *Chi tiết kỹ thuật* để dễ tìm nguyên nhân.

---

## 5. Chức năng chính

**Trang công khai** (không cần đăng nhập)
1. Trang giới thiệu website (`/`): giới thiệu ngắn, 6 chức năng chính, khối gói Pro và dùng thử 14 ngày, 3 bước bắt đầu. Trang Giới thiệu, Liên hệ; đăng ký dùng thử, đăng nhập. Đã đăng nhập thì `/` chuyển thẳng vào trang Tổng quan.

**Người dùng** (phải đăng nhập)
1. **Tổng quan** (`/Dashboard`): lời chào theo giờ, 4 ô số liệu (cần làm hôm nay, quá hạn, đang làm, xong trong tuần), danh sách việc Hôm nay / Quá hạn / 7 ngày tới, tiến độ chung, tiến độ từng danh sách, việc vừa hoàn thành.
2. **Danh sách công việc** (`/Todo/Index/{id}`): `id` là mã danh sách (của mình hoặc được chia sẻ), bỏ trống = tất cả danh sách của mình. Tab Tất cả / Chưa xong / Hôm nay / 7 ngày tới / Quá hạn / Đã xong (kèm số lượng); tìm trong tên và ghi chú (không phân biệt dấu); lọc mức ưu tiên; sắp xếp theo hạn, ưu tiên, ngày tạo, tên; phân trang 10 việc/trang (tự viết `PagedList<T>`); **ô thêm nhanh** (gõ tên rồi Enter); bấm **ô tròn** để đánh dấu hoàn thành / mở lại; xuất Excel.
3. **Chi tiết công việc** (`/Todo/Details/{id}`): tên, trạng thái, mức ưu tiên, nhãn Quá hạn, danh sách, hạn, kiểu lặp lại, ngày tạo, ngày hoàn thành, ghi chú; nút đổi trạng thái Chưa làm / Đang làm / Hoàn thành; **việc con**: thêm ngay trong trang, đánh dấu xong, xóa, thanh tiến độ (tài khoản miễn phí tối đa 5 việc con mỗi công việc).
4. **Thêm / sửa / xóa công việc**: tên, danh sách, ghi chú, ngày hạn + giờ (không chọn giờ = cả ngày), mức ưu tiên, trạng thái, lặp lại (Pro). Xóa công việc thì xóa luôn việc con.
5. **Danh sách** (`/Category`): thẻ từng danh sách với màu, số việc, số việc quá hạn, % hoàn thành, số người dùng chung; tạo / sửa (tên + chọn 1 trong 8 màu) / xóa. Khi xóa chọn **chuyển công việc sang danh sách khác** hoặc **xóa luôn**; không xóa được danh sách cuối cùng. Bên dưới là mục **Được chia sẻ với tôi**.
6. **Lịch** (`/Todo/Calendar`): lịch tháng bắt đầu từ thứ 2, mỗi ngày hiện tối đa 3 công việc (màu theo danh sách), bấm ngày để xem tất cả việc của ngày đó; trên điện thoại hiện dạng danh sách theo ngày. Nút **Tháng / Tuần** để chuyển sang lịch tuần.
7. **Thông tin cá nhân** (`/Account/Profile`): sửa họ tên, email (không trùng); số liệu hoạt động. **Đổi mật khẩu**.
8. Menu trái: Tổng quan, Hôm nay, 7 ngày tới, Quá hạn (kèm số việc), Tất cả, Lịch, Thống kê, Đã hoàn thành, các danh sách (kèm số việc chưa xong), nhóm **Được chia sẻ với tôi**, nhóm Dịch vụ (Gói Pro, Hỗ trợ). Ô tìm kiếm trên thanh đầu trang; phím tắt **N** để nhảy vào ô thêm nhanh.

**Quyền lợi gói Pro** (tài khoản miễn phí thấy trang giới thiệu và nút nâng cấp)

Dùng thử: 14 ngày đầu kể từ ngày tạo tài khoản (`Account.CreatedDate`) được tính là Pro, không cần đăng ký gói, không thêm bảng hay cột nào. Hết 14 ngày tài khoản tự về mức miễn phí, dữ liệu giữ nguyên. Đăng ký gói trong lúc dùng thử thì gói được nối tiếp sau ngày hết dùng thử. Trang Gói Pro và Gói của tôi hiện "Đang dùng thử Pro" và số ngày còn lại; trang tổng quan quản trị hiện số tài khoản đang dùng thử.

1. **Không giới hạn** số danh sách (miễn phí tối đa 5) và số việc con trong mỗi công việc (miễn phí tối đa 5).
2. **Việc lặp lại**: chọn Hằng ngày / Hằng tuần / Hằng tháng cho công việc có hạn. Khi đánh dấu xong, website tự tạo lần kế tiếp với hạn mới (luôn sau thời điểm hiện tại), chép theo các việc con ở trạng thái chưa xong.
3. **Lịch tuần** (`/Todo/Week`): mỗi ngày một cột từ thứ 2 đến chủ nhật, công việc xếp theo giờ hạn, nút thêm việc cho từng ngày, chuyển tuần trước / tuần sau; điện thoại xem dạng danh sách theo ngày.
4. **Thống kê năng suất** (`/Stats`): việc xong tuần này so với tuần trước, tỉ lệ xong đúng hạn 30 ngày, trung bình mỗi tuần, việc đang quá hạn; biểu đồ cột 8 tuần gần nhất (có đường trung bình, xem được dạng bảng); tiến độ từng danh sách; việc chưa xong theo mức ưu tiên.
5. **Chia sẻ danh sách** (`/Category/Share/{id}`): chủ danh sách mời người khác bằng tên đăng nhập hoặc email, tối đa 10 người mỗi danh sách, bỏ chia sẻ lúc nào cũng được. Người được mời (không cần Pro) xem, thêm, sửa, đánh dấu xong công việc trong danh sách đó và tự **rời danh sách** được; chỉ chủ danh sách mới đổi tên, xóa hoặc chia sẻ danh sách. Danh sách chỉ mở được khi chủ còn dùng Pro.

**Dịch vụ** (phải đăng nhập)
1. **Gói Pro** (`/Service`): 3 gói 1 / 6 / 12 tháng (kèm giá mỗi tháng và phần trăm tiết kiệm), bảng so sánh quyền lợi Miễn phí và Pro (9 dòng), câu hỏi thường gặp. Quyền lợi Pro như mục trên, thêm **yêu cầu hỗ trợ được ưu tiên** và nhãn **PRO** cạnh tên.
2. **Đăng ký gói** (`/Service/Register/{id}`): hiện thông tin chuyển khoản (thông tin mẫu) và nội dung chuyển khoản `PRO <tên đăng nhập>`; bấm Gửi đăng ký thì tạo đăng ký **Chờ xác nhận**. Mỗi lúc chỉ có một đăng ký đang chờ.
3. **Gói của tôi** (`/Service/My`): tình trạng hiện tại (Pro đến ngày nào, còn bao nhiêu ngày), quyền lợi đang dùng, lịch sử đăng ký với tình trạng Chờ xác nhận / Chờ đến lượt / Đang dùng / Hết hạn / Đã hủy; tự hủy đăng ký khi còn chờ.
4. **Hỗ trợ** (`/Support`): gửi câu hỏi (tiêu đề + nội dung), tab Chờ trả lời / Đã trả lời / Đã đóng, xem câu trả lời của quản trị viên, đóng yêu cầu khi đã xong. Tài khoản Pro gửi thì yêu cầu được đánh dấu **Ưu tiên**.

**Quản trị viên** (`/Admin`)
1. Tổng quan hệ thống: số tài khoản, số tài khoản bị khóa, số công việc, tỉ lệ hoàn thành, hoạt động 7 ngày (số việc tạo / hoàn thành mỗi ngày), tài khoản mới nhất; số liệu dịch vụ (tài khoản Pro, đăng ký chờ xác nhận, doanh thu gói Pro, yêu cầu chờ trả lời) và 5 đăng ký gói Pro mới nhất.
2. Tài khoản người dùng: tìm theo tên đăng nhập / họ tên / email, lọc Bị khóa / Quản trị viên, phân trang; **khóa / mở khóa**, **cấp / bỏ quyền quản trị**, **đặt lại mật khẩu** (hiện mật khẩu tạm 8 ký tự), **xóa tài khoản** (xóa luôn dữ liệu của tài khoản và các lượt được chia sẻ). Không thao tác được trên chính mình; phải bỏ quyền quản trị trước khi khóa / xóa.
3. Đăng ký gói Pro (`/Admin/Subscription`): tab Chờ xác nhận / Đang dùng / Hết hạn / Đã hủy, tìm theo mã đăng ký (VD `DK00002`), tên đăng nhập, họ tên; **xác nhận** (gói bắt đầu tính từ lúc xác nhận, nếu tài khoản còn hạn Pro thì nối tiếp sau ngày hết hạn) hoặc **từ chối**.
4. Bảng giá gói (`/Admin/Plan`): số người đang dùng và đã mua từng gói; sửa giá, mô tả, tạm ngừng bán.
5. Yêu cầu hỗ trợ (`/Admin/Support`): yêu cầu chờ trả lời lên đầu, yêu cầu ưu tiên đứng trước; tìm theo mã (VD `HT00003`), tiêu đề, tài khoản; **trả lời** (sửa lại được) và **đóng yêu cầu**.

---

## 6. Bảo mật đã áp dụng
- **Đăng nhập bằng Session**; filter `LoginRequiredAttribute` đăng ký toàn cục bắt đăng nhập cho mọi trang (chỉ trang giới thiệu, đăng nhập, đăng ký, trang lỗi có `[AllowAnonymous]`). Mỗi request kiểm tra lại tài khoản còn hoạt động: bị khóa / bị xóa là **đăng xuất ngay**.
- **Phân quyền**: filter `AdminOnlyAttribute` chỉ cho tài khoản `IsAdmin = 1` vào Area Admin. Route mặc định giới hạn namespace (`UseNamespaceFallback = false`).
- **Chống xem / sửa dữ liệu của người khác (IDOR)**: mọi truy vấn công việc, danh sách, việc con đều đi qua `MyTodos` / `MyCategories` (của mình) hoặc `AccessibleTodos` / `AccessibleCategories` (của mình + danh sách được chia sẻ khi chủ còn dùng Pro, `Helpers/ShareHelper.cs`); gõ mã công việc của người khác lên URL chỉ nhận trang 404. Đổi tên, xóa, chia sẻ danh sách chỉ dùng `MyCategories` nên người được mời không làm được.
- **Mật khẩu** lưu dạng `SHA256(Salt + mật khẩu)`, mỗi tài khoản một salt ngẫu nhiên 16 byte (`RNGCryptoServiceProvider`); đổi mật khẩu thì đổi luôn salt; so sánh chuỗi băm với thời gian không đổi.
- **Khóa đăng nhập tạm thời**: sai 5 lần trong 15 phút (theo tên đăng nhập + IP) thì khóa 5 phút (`Helpers/AttemptLimiter.cs`).
- `[ValidateAntiForgeryToken]` cho **mọi** action POST, `@Html.AntiForgeryToken()` trong mọi form POST (kể cả nút Đăng xuất, đánh dấu hoàn thành).
- Kiểm tra dữ liệu ở **cả client** (jQuery Validation Unobtrusive) **và server** (DataAnnotations + kiểm tra bổ sung: danh sách thuộc về mình hoặc được chia sẻ, màu thuộc bảng màu, trạng thái / ưu tiên / kiểu lặp lại hợp lệ, tên danh sách không trùng, email / tên đăng nhập không trùng).
- Dùng ViewModel riêng cho mọi form để chống overposting (`AccountId`, `CreatedDate`, `CompletedDate`, `IsAdmin` do server gán).
- Mọi truy vấn đi qua Entity Framework (LINQ, có tham số), **không ghép chuỗi SQL**; không dùng `Html.Raw` (ghi chú giữ xuống dòng bằng CSS `white-space: pre-line`).
- Chống Open Redirect với `Url.IsLocalUrl`; cookie `HttpOnly`; ẩn header phiên bản; `X-Frame-Options`, `X-Content-Type-Options`; trang lỗi 404 / 500 thân thiện.
- File Excel ghi chữ dạng *inline string* nên Excel không chạy chuỗi người dùng nhập dạng công thức (`=...`).
- **Gói Pro**: số tháng và số tiền được chép từ gói vào đăng ký lúc đăng ký (đổi giá sau không ảnh hưởng đăng ký cũ); quyền lợi Pro luôn kiểm tra lại ở server mỗi lần dùng (giới hạn danh sách và việc con, đặt lặp lại, tạo lần lặp kế tiếp, lịch tuần, thống kê, mời người dùng chung, đánh dấu ưu tiên), không tin dữ liệu gửi từ form. Trong một danh sách, quyền lợi tính theo **chủ danh sách**. `CHECK` bảo đảm gói đã xác nhận mới có ngày bắt đầu / hết hạn và yêu cầu đã trả lời phải có nội dung trả lời.
- **Chia sẻ danh sách**: mời bằng tên đăng nhập hoặc email phải đúng tài khoản có thật, không bị khóa, không phải chính mình, chưa được mời; tối đa 10 người; `UNIQUE (CategoryId, AccountId)` chặn mời trùng ở mức database. Người được mời không chuyển được công việc ra khỏi danh sách chung.

---

## 7. Các lựa chọn thiết kế (tự quyết định)

| Vấn đề | Lựa chọn | Lý do |
|---|---|---|
| Kiểu EF | Database First viết tay (không EDMX, không Migrations) | Code entity rõ ràng, dễ chụp hình báo cáo. `Database.SetInitializer<TodoListDBContext>(null)` đặt trong static constructor của DbContext. |
| Bảng | `Account`, `Category` (danh sách), `TodoItem` (công việc), `SubTask` (việc con) | Quan hệ một chuỗi Account 1–n Category 1–n TodoItem 1–n SubTask, đều `ON DELETE CASCADE` nên xóa tài khoản / danh sách / công việc là xóa sạch dữ liệu con, không có nhiều đường cascade. |
| Chia sẻ danh sách | Bảng `CategoryShare` (CategoryId, AccountId, SharedDate); xóa danh sách thì xóa lượt chia sẻ (CASCADE), phía tài khoản **không** cascade | SQL Server không cho hai đường xóa dây chuyền cùng tới một bảng (Account → Category → CategoryShare và Account → CategoryShare), nên trang quản trị xóa lượt chia sẻ của tài khoản trước khi xóa tài khoản. Không lưu cờ "đang chia sẻ": quyền mở danh sách tính lúc truy vấn theo gói Pro của chủ. |
| Việc lặp lại | Cột `TodoItem.RepeatType` (NULL = không lặp), `CHECK` bắt buộc có hạn | Đánh dấu xong thì tạo **một công việc mới** cho lần kế tiếp (`Helpers/RepeatHelper.cs`) và bỏ lặp ở công việc cũ, nên lịch sử từng lần vẫn còn để thống kê. |
| Lịch tuần, thống kê | Không thêm bảng, tính từ `DueDate` / `CompletedDate` lúc mở trang | Số liệu luôn đúng với dữ liệu hiện tại; biểu đồ cột vẽ bằng HTML + CSS, không cần thư viện. |
| Dịch vụ | 3 bảng `ServicePlan` 1–n `Subscription` n–1 `Account`, `Account` 1–n `SupportTicket` | Tình trạng Đang dùng / Hết hạn / Chờ đến lượt **tính từ ngày bắt đầu và hết hạn**, database chỉ lưu Chờ xác nhận / Đã xác nhận / Đã hủy nên không bao giờ sai theo thời gian. Xóa gói không cascade để giữ lịch sử đăng ký. |
| Công việc thuộc tài khoản nào | Qua danh sách (`TodoItem.CategoryId` → `Category.AccountId`) | Mọi công việc bắt buộc thuộc một danh sách; không cần lưu trùng `AccountId` ở công việc. Đăng ký tài khoản tự tạo danh sách "Việc chung". |
| Xóa danh sách | Chọn chuyển công việc sang danh sách khác (gói trong 1 giao tác) hoặc xóa luôn; không xóa được danh sách cuối cùng | Không mất dữ liệu ngoài ý muốn; luôn có chỗ cho ô thêm nhanh. |
| Hạn hoàn thành | `DueDate` cho phép NULL; form có ngày + giờ, không chọn giờ thì lưu 23:59 và hiện "cả ngày" | Việc không có hạn vẫn được; việc "trong ngày" không cần chọn giờ. |
| Trạng thái, ưu tiên | Chuỗi tiếng Việt cố định + `CHECK`; `CompletedDate` chỉ có khi Hoàn thành (`CK_TodoItem_CompletedDate`) | Dữ liệu luôn nhất quán ngay ở mức database; hiển thị trực tiếp không cần bảng phụ. |
| Quá hạn | Tính lúc truy vấn (`Status <> 'Hoàn thành' AND DueDate < GETDATE()`), không lưu cột | Không bao giờ sai lệch theo thời gian. |
| Mật khẩu | SHA256 + salt riêng | Đơn giản, dễ giải thích trong báo cáo, an toàn hơn SHA256 thuần (2 người cùng mật khẩu vẫn khác chuỗi băm). |
| Màu danh sách | 8 màu cố định (`CategoryColors`), kiểm tra ở server + `CHECK` dạng `#RRGGBB` | Đủ tương phản, không cho chèn CSS tùy ý. |
| Phân trang | Tự viết `PagedList<T>` + partial `_Pager` | Không cài thêm thư viện. 10 dòng / trang. |
| Xuất Excel | File `.xlsx` tự tạo bằng `ZipArchive` + `XmlWriter` (`Helpers/ExcelExporter.cs`) | Không cài thêm thư viện; Excel mở đúng tiếng Việt và đúng cột trên mọi máy. |
| Layout | `_PublicLayout` (trang công khai), `_Layout` (người dùng: thanh trên + menu trái), `_AdminLayout` (quản trị) | Mỗi nhóm trang có bố cục phù hợp; menu trái do child action `Category/Sidebar` dựng. |
| Định dạng | `globalization culture="en-US"`, ngày hiển thị `dd/MM/yyyy` bằng `DisplayHelper` | Client và server đọc ngày `yyyy-MM-dd` giống nhau. |
| Đăng xuất | Form POST có AntiForgeryToken | Tránh bị đăng xuất bằng link giả mạo (CSRF). |
| HTTPS, port | Tắt SSL của IIS Express, port cố định `50790` | Chạy được ngay; tài liệu nhất quán. Khi publish thật nên bật HTTPS. |

---

## 8. Kiểm tra trước khi đẩy lên GitHub
Project được viết trên Linux (không có Visual Studio/MSBuild cho .NET Framework), nên đã kiểm tra bằng các bước tự động:
- Biên dịch **toàn bộ code C# và cả 50 file view Razor** (sinh code bằng chính Razor 3 của MVC 5) trên reference assemblies .NET Framework 4.8 với đúng các DLL NuGet: **0 lỗi, 0 cảnh báo**.
- Phân tích cú pháp script SQL bằng T-SQL ScriptDom của Microsoft: 0 lỗi; số giá trị trong mọi lệnh INSERT khớp số cột.
- Cho Entity Framework 6.4.4 tự dựng mô hình từ `TodoListDBContext` rồi so khớp với script: tên 8 bảng, tên / kiểu / độ dài / NULL / decimal(18,0) của từng cột, 8 khóa ngoại và `ON DELETE CASCADE` **khớp hoàn toàn**; 73 truy vấn LINQ (6 tab × 4 cách sắp xếp, tổng quan, lịch tháng, lịch tuần, thống kê, chia sẻ danh sách, thống kê quản trị, gói Pro, hỗ trợ...) dịch được sang SQL có tham số.
- Chạy thử: mật khẩu `123456` của 4 tài khoản mẫu kiểm tra đúng với salt trong script; hàm hiển thị hạn, ghép ngày + giờ, cập nhật ngày hoàn thành cho kết quả đúng; tính hạn lần lặp kế tiếp (hằng ngày, hằng tuần khi xong sớm / xong trễ, hằng tháng vào ngày 31) đúng; phần trăm tiết kiệm của gói, tình trạng gói (chờ đến lượt / đang dùng / hết hạn), các tab lọc đăng ký cho kết quả đúng.
- Chụp các trang ở bề rộng 375px, 768px, 1280px trên bản xem trước dựng từ đúng CSS và markup của các view, thử đăng nhập, thêm nhanh, đánh dấu hoàn thành, việc con, lịch, khóa tài khoản: không lỗi JavaScript, không trang nào cuộn ngang.
- Chụp các trang lịch tuần, thống kê, chia sẻ danh sách, danh sách được chia sẻ (cả khi chưa có Pro) ở 375px và 1280px: không trang nào cuộn ngang.
- Chụp các trang Gói Pro, đăng ký gói, Gói của tôi, Hỗ trợ, quản trị đăng ký gói / trả lời hỗ trợ ở 375px và 1280px: không trang nào cuộn ngang.
- Rà toàn bộ 268 liên kết `Url.Action` / `Html.BeginForm` / `RedirectToAction` đều trỏ tới action có thật; mọi action POST có `[ValidateAntiForgeryToken]`; mọi file đều có trong `.csproj`.

Do không chạy được IIS Express + SQL Server trên Linux, bạn hãy chạy thử theo **Bước 6** trên Windows; nếu gặp lỗi xem mục 4.

---

## 9. Giao diện

| Thành phần | Quy ước |
|---|---|
| Màu | Navy `#1F3B66` cho thanh trên, nút chính, liên kết. Vàng `#F2B544` **chỉ** cho nút quan trọng (Thêm công việc, Đăng ký). Đỏ = quá hạn / ưu tiên cao / xóa, cam = ưu tiên trung bình, xanh lá = hoàn thành. Mỗi danh sách có màu riêng (chấm màu). |
| Chữ | Be Vietnam Pro, chữ thường 16px, giãn dòng 1.6; tiêu đề đậm 600–700. |
| Bố cục | Máy tính: thanh trên + menu trái cố định; điện thoại: menu trượt (nút ☰), lịch chuyển thành danh sách theo ngày. |
| Dòng công việc | Ô tròn hoàn thành · tên · dòng thông tin (danh sách, hạn, việc con 2/4, Đang làm) · mức ưu tiên bên phải. Việc xong bị gạch ngang. |
| Trợ năng | Tương phản chữ đạt WCAG AA, viền focus navy 2px, liên kết "Bỏ qua đến nội dung chính", nút chỉ có biểu tượng đều có chữ ẩn cho trình đọc màn hình. |

File CSS: `Content/theme.css` (biến màu, font, tùy biến Bootstrap – dùng chung), `Content/app.css` (trang công khai + trang người dùng),
`Content/admin.css` (trang quản trị). Font **Be Vietnam Pro** dùng giấy phép SIL Open Font License 1.1 (`Content/fonts/OFL.txt`).
