using Lab10.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lab10.Controllers
{
    public class ProductFinalController : Controller
    {
        // GET: ProductFinal
        public ActionResult Index()
        {
            if (Session["products"] == null)
            {
                List<ProductModel> products = new List<ProductModel>();

                products.Add(new ProductModel { Id = 1, Name = "Laptop", Price = 999.99m });
                products.Add(new ProductModel { Id = 2, Name = "Smartphone", Price = 499.99m });
                products.Add(new ProductModel { Id = 3, Name = "Tablet", Price = 299.99m });

                Session["products"] = products;
            }

            return View(Session["products"]);
        }

        // GET: ProductFinal/Details/5
        public ActionResult Details(int id)
        {
            var products = (List<ProductModel>)Session["products"];
            var product = products.FirstOrDefault(p => p.Id == id);

            return View(product);
        }

        // GET: ProductFinal/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProductFinal/Create
        [HttpPost]
        public ActionResult Create(ProductModel model)
        {
            try
            {
                ((List<ProductModel>)Session["products"]).Add(model);

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: ProductFinal/Edit/5
        public ActionResult Edit(int id)
        {
            var products = (List<ProductModel>)Session["products"];
            var product = products.FirstOrDefault(p => p.Id == id);

            return View(product);
        }

        // POST: ProductFinal/Edit/5
        [HttpPost]
        public ActionResult Edit(ProductModel model)
        {
            try
            {
                var products = (List<ProductModel>)Session["products"];

                var product = products.FirstOrDefault(p => p.Id == model.Id);

                if (product != null)
                {
                    product.Name = model.Name;
                    product.Price = model.Price;
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: ProductFinal/Delete/5
        public ActionResult Delete(int id)
        {
            var products = (List<ProductModel>)Session["products"];
            var product = products.FirstOrDefault(p => p.Id == id);

            return View(product);
        }

        // POST: ProductFinal/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, ProductModel model)
        {
            try
            {
                var products = (List<ProductModel>)Session["products"];

                var product = products.FirstOrDefault(p => p.Id == id);

                if (product != null)
                {
                    products.Remove(product);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}