using MVCLab09.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace MVCLab09.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        public ActionResult Index()
        {
            if (Session["ProductModel"] == null)
            {
                Session["ProductModel"] = new List<ProductModel>();
            }

            var products = (List<ProductModel>)Session["ProductModel"];
            return View(products);
        }


        // GET: Product/Details/5
        public ActionResult Details(int id)
        {
            var products = (List<ProductModel>)Session["ProductModel"];
            var product = products.FirstOrDefault(p => p.Id == id);
            return View(product);
        }

        // GET: Product/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        public ActionResult Create(ProductModel product)
        {
            try
            {
                var products = Session["ProductModel"] as List<ProductModel>;
                if (products == null)
                {
                    products = new List<ProductModel>();
                }

                if (products.Count == 0)
                {
                    product.Id = 1;
                }
                else
                {
                    product.Id = products.Max(p => p.Id) + 1;
                }

                products.Add(product);
                Session["ProductModel"] = products;

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }



        // GET: Product/Edit/5
        public ActionResult Edit(int id)
        {
            var products = (List<ProductModel>)Session["ProductModel"];
            var product = products.FirstOrDefault(p => p.Id == id);
            return View(product);
        }

        // POST: Product/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, ProductModel collection)
        {

            try
            {

                var products = (List<ProductModel>)Session["ProductModel"];
                var product = products.FirstOrDefault(p => p.Id == id);

                if (product != null)
                {
                    product.Price = collection.Price;
                    product.Name = collection.Name;
                    product.DateExpiration = collection.DateExpiration;
                    product.Description = collection.Description;
                    Session["ProductModel"] = products;
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Product/Delete/5
        public ActionResult Delete(int id)
        {
            var products = (List<ProductModel>)Session["ProductModel"];
            var product = products.FirstOrDefault(p => p.Id == id);
            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, ProductModel collection)
        {
            try
            {
                var products = (List<ProductModel>)Session["ProductModel"];
                var product = products.FirstOrDefault(p => p.Id == id);

                if (product != null)
                {
                    products.Remove(product);
                    Session["ProductModel"] = products;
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
