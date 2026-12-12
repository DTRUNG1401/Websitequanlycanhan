using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Areas.Admin.Controllers
{
    // Loại sản phẩm của cửa hàng: thêm, sửa tên, xóa loại chưa có sản phẩm
    public class ProductTypeController : AdminBaseController
    {
        // GET: /Admin/ProductType
        public ActionResult Index()
        {
            var rows = db.ProductTypes
                .OrderBy(t => t.ProductTypeId)
                .Select(t => new ProductTypeRow
                {
                    ProductTypeId = t.ProductTypeId,
                    TypeName = t.TypeName,
                    ProductCount = t.Products.Count(),
                    OnSaleCount = t.Products.Count(p => p.IsActive)
                })
                .ToList();
            return View(rows);
        }

        // GET: /Admin/ProductType/Create
        public ActionResult Create()
        {
            return View(new ProductTypeFormViewModel());
        }

        // POST: /Admin/ProductType/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductTypeFormViewModel model)
        {
            model.ProductTypeId = 0;
            ValidateForm(model);
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var type = new ProductType { TypeName = model.TypeName.Trim() };
            db.ProductTypes.Add(type);
            db.SaveChanges();

            SetSuccess("Đã thêm loại \"" + type.TypeName + "\".");
            return RedirectToAction("Index");
        }

        // GET: /Admin/ProductType/Edit/1
        public ActionResult Edit(int id)
        {
            ProductType type = db.ProductTypes.Find(id);
            if (type == null)
            {
                return HttpNotFound();
            }
            return View(new ProductTypeFormViewModel { ProductTypeId = type.ProductTypeId, TypeName = type.TypeName });
        }

        // POST: /Admin/ProductType/Edit/1 - Đổi tên loại, các sản phẩm bên trong giữ nguyên
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductTypeFormViewModel model)
        {
            ProductType type = db.ProductTypes.Find(model.ProductTypeId);
            if (type == null)
            {
                return HttpNotFound();
            }
            ValidateForm(model);
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            type.TypeName = model.TypeName.Trim();
            db.SaveChanges();

            SetSuccess("Đã lưu loại \"" + type.TypeName + "\".");
            return RedirectToAction("Index");
        }

        // POST: /Admin/ProductType/Delete/1 - Chỉ xóa được loại không còn sản phẩm nào
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            ProductType type = db.ProductTypes.Find(id);
            if (type == null)
            {
                return HttpNotFound();
            }

            int count = db.Products.Count(p => p.ProductTypeId == id);
            if (count > 0)
            {
                SetError("Loại \"" + type.TypeName + "\" còn " + count + " sản phẩm nên không xóa được. Hãy chuyển các sản phẩm sang loại khác trước.");
                return RedirectToAction("Index");
            }

            string name = type.TypeName;
            db.ProductTypes.Remove(type);
            db.SaveChanges();
            SetSuccess("Đã xóa loại \"" + name + "\".");
            return RedirectToAction("Index");
        }

        // Tên loại không được trùng (không phân biệt hoa thường, dấu theo collation của database)
        private void ValidateForm(ProductTypeFormViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.TypeName))
            {
                return;
            }
            string name = model.TypeName.Trim();
            int id = model.ProductTypeId;
            if (db.ProductTypes.Any(t => t.TypeName == name && t.ProductTypeId != id))
            {
                ModelState.AddModelError("TypeName", "Tên loại này đã có.");
            }
        }
    }
}
