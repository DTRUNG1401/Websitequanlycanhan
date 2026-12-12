using System;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Areas.Admin.Controllers
{
    public class ProductController : AdminBaseController
    {
        private const int PageSize = 10;

        // GET: /Admin/Product?keyword=...&type=1&filter=het-hang&page=1
        public ActionResult Index(string keyword, int? type, string filter, int page = 1)
        {
            IQueryable<Product> products = db.Products.ApplyKeyword(keyword);
            if (type.HasValue)
            {
                int typeId = type.Value;
                products = products.Where(p => p.ProductTypeId == typeId);
            }
            if (filter == "dang-ban")
            {
                products = products.Where(p => p.IsActive && p.Stock > 0);
            }
            else if (filter == "het-hang")
            {
                products = products.Where(p => p.IsActive && p.Stock == 0);
            }
            else if (filter == "ngung-ban")
            {
                products = products.Where(p => !p.IsActive);
            }
            else
            {
                filter = null;
            }

            var rows = products
                .OrderByDescending(p => p.CreatedDate)
                .ThenByDescending(p => p.ProductId)
                .Select(p => new ProductRow
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    TypeName = p.ProductType.TypeName,
                    Price = p.Price,
                    Stock = p.Stock,
                    ImageFile = p.ImageFile,
                    IsActive = p.IsActive,
                    Sold = p.OrderDetails.Where(d => d.ShopOrder.Status != OrderStatus.Cancelled).Sum(d => (int?)d.Quantity) ?? 0
                });

            var model = new AdminProductListViewModel
            {
                Keyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim(),
                TypeId = type,
                Filter = filter,
                Types = db.ProductTypes.OrderBy(t => t.ProductTypeId).ToList(),
                Products = new PagedList<ProductRow>(rows, page, PageSize),
                TotalCount = db.Products.Count(),
                OnSaleCount = db.Products.Count(p => p.IsActive && p.Stock > 0),
                OutOfStockCount = db.Products.Count(p => p.IsActive && p.Stock == 0),
                HiddenCount = db.Products.Count(p => !p.IsActive)
            };
            return View(model);
        }

        // GET: /Admin/Product/Create
        public ActionResult Create()
        {
            LoadTypes();
            return View(new ProductFormViewModel { IsActive = true, Stock = 0 });
        }

        // POST: /Admin/Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductFormViewModel model)
        {
            model.ProductId = 0;
            ValidateForm(model);
            if (!ModelState.IsValid)
            {
                LoadTypes();
                return View(model);
            }

            var product = new Product { CreatedDate = DateTime.Now };
            CopyToEntity(model, product);
            if (model.ImageUpload != null && model.ImageUpload.ContentLength > 0)
            {
                product.ImageFile = ImageUpload.Save(model.ImageUpload, Server);
            }
            db.Products.Add(product);
            db.SaveChanges();

            SetSuccess("Đã thêm sản phẩm \"" + product.ProductName + "\".");
            return RedirectToAction("Index");
        }

        // GET: /Admin/Product/Edit/5
        public ActionResult Edit(int id)
        {
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            LoadTypes();
            return View(new ProductFormViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                ProductTypeId = product.ProductTypeId,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                IsActive = product.IsActive,
                ImageFile = product.ImageFile
            });
        }

        // POST: /Admin/Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductFormViewModel model)
        {
            Product product = db.Products.Find(model.ProductId);
            if (product == null)
            {
                return HttpNotFound();
            }

            model.ImageFile = product.ImageFile;
            ValidateForm(model);
            if (!ModelState.IsValid)
            {
                LoadTypes();
                return View(model);
            }

            CopyToEntity(model, product);
            if (model.ImageUpload != null && model.ImageUpload.ContentLength > 0)
            {
                ImageUpload.Delete(product.ImageFile, Server);
                product.ImageFile = ImageUpload.Save(model.ImageUpload, Server);
            }
            else if (model.RemoveImage)
            {
                ImageUpload.Delete(product.ImageFile, Server);
                product.ImageFile = null;
            }
            db.SaveChanges();

            SetSuccess("Đã cập nhật sản phẩm \"" + product.ProductName + "\".");
            return RedirectToAction("Index");
        }

        // POST: /Admin/Product/ToggleActive/5 - Ngừng bán / bán lại
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleActive(int id, string returnUrl)
        {
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            product.IsActive = !product.IsActive;
            db.SaveChanges();
            SetSuccess((product.IsActive ? "Đã mở bán lại" : "Đã ngừng bán") + " \"" + product.ProductName + "\".");
            return RedirectToLocal(returnUrl, "Index");
        }

        // POST: /Admin/Product/Delete/5
        // Sản phẩm đã có trong đơn hàng thì chỉ ngừng bán, không xóa để giữ lịch sử đơn hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, string returnUrl)
        {
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            if (db.OrderDetails.Any(d => d.ProductId == id))
            {
                product.IsActive = false;
                db.SaveChanges();
                SetError("\"" + product.ProductName + "\" đã có trong đơn hàng nên không xóa được. Sản phẩm đã được chuyển sang ngừng bán.");
                return RedirectToLocal(returnUrl, "Index");
            }

            string name = product.ProductName;
            string image = product.ImageFile;
            db.Products.Remove(product);
            db.SaveChanges();
            ImageUpload.Delete(image, Server);
            SetSuccess("Đã xóa sản phẩm \"" + name + "\".");
            return RedirectToLocal(returnUrl, "Index");
        }

        private void LoadTypes()
        {
            ViewBag.Types = new SelectList(db.ProductTypes.OrderBy(t => t.ProductTypeId).ToList(), "ProductTypeId", "TypeName");
        }

        private void ValidateForm(ProductFormViewModel model)
        {
            if (model.ProductTypeId.HasValue)
            {
                int typeId = model.ProductTypeId.Value;
                if (!db.ProductTypes.Any(t => t.ProductTypeId == typeId))
                {
                    ModelState.AddModelError("ProductTypeId", "Loại sản phẩm không hợp lệ.");
                }
            }
            if (model.Price.HasValue && model.Price.Value != Math.Round(model.Price.Value))
            {
                ModelState.AddModelError("Price", "Giá bán là số nguyên (đồng).");
            }
            string imageError = ImageUpload.Validate(model.ImageUpload);
            if (imageError != null)
            {
                ModelState.AddModelError("ImageUpload", imageError);
            }
        }

        private static void CopyToEntity(ProductFormViewModel model, Product product)
        {
            product.ProductName = model.ProductName.Trim();
            product.ProductTypeId = model.ProductTypeId.Value;
            product.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
            product.Price = model.Price.Value;
            product.Stock = model.Stock.Value;
            product.IsActive = model.IsActive;
        }
    }
}
