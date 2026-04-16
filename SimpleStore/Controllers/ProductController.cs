using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleStore.Models;
using SimpleStore.Service;

namespace SimpleStore.Controllers
{
    //[Authorize]
    public class ProductController : Controller
    {

        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        public IActionResult Index()
        {
            List<ProductDTO> productDTOs = _productService.GetAllProducts();
            //return Ok(productDTOs);
            return View(productDTOs);
        }

        public IActionResult DetailOfProduct(int id)
        {
            try
            {
                ProductDTO productDTO = _productService.GetProductById(id);
                return Ok(productDTO);
                //return View();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        //Attribute routing
        //[Route("wow/hehe")]
        public IActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddProduct(ProductDTO product)
        {
            if (ModelState.IsValid)
            {
                _productService.AddProduct(product);
                return RedirectToAction("Index");
            }
            return BadRequest(ModelState);
        }

        public IActionResult UpdateProduct(int id)
        {
            try
            {
                ProductDTO productDTO = _productService.GetProductById(id);
                return View(productDTO);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult UpdateProduct(ProductDTO productDTO)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _productService.UpdateProduct(productDTO);
                    return RedirectToAction("Index");
                }
                catch (KeyNotFoundException ex)
                {
                    return NotFound(ex.Message);
                }
            }
            return BadRequest(ModelState);

        }

        [ActionName("DeleteProduct")]
        public IActionResult DeleteProduct(int id)
        {
            try
            {
                _productService.DeleteProduct(id);
                return RedirectToAction("Index");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
        
    }
}
