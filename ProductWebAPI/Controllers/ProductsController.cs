using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BusinessObjects.Models;
using Services.Interface;
using ProductWebAPI.Models.DTO;
using AutoMapper;

namespace ProductWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductsController(IProductService productService, IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }

        // GET: api/Products
        [HttpGet]
        public async Task<ActionResult> GetCosmeticInformations()
        {
            var products = await _productService.GetAllAsync();
            var productDtos = _mapper.Map<List<ProductDto>>(products);
            return Ok(productDtos);
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetCosmeticInformationById(string id)
        {
            var cosmeticInformation = await _productService.GetByIdAsync(id);

            if (cosmeticInformation == null)
            {
                return NotFound();
            }

            var productDto = _mapper.Map<ProductDto>(cosmeticInformation);

            return Ok(productDto);
        }

        // PUT: api/Products/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCosmeticInformation(string id, [FromBody]UpdateProductRequestDto updateProductRequestDto)
        {
            var product = _mapper.Map<CosmeticInformation>(updateProductRequestDto);
            var updatedProduct = await _productService.UpdateAsync(product, id);
            if (updatedProduct == null)
            {
                return NotFound();
            }
            var productDto = _mapper.Map<ProductDto>(updatedProduct);
            return Ok(productDto);
        }

        // POST: api/Products
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult> PostCosmeticInformation([FromBody] AddProductRequestDto addProductRequestDto)
        {
           var product = _mapper.Map<CosmeticInformation>(addProductRequestDto);
           var createdProduct = await _productService.CreateAsync(product);
           var productDto = _mapper.Map<ProductDto>(createdProduct);
           return Ok(productDto);
        }

        // DELETE: api/Products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCosmeticInformation(string id)
        {
            var cosmeticInformation = await _productService.DeleteAsync(id);
            if (cosmeticInformation == null)
            {
                return NotFound();
            }
            var productDto = _mapper.Map<ProductDto>(cosmeticInformation);

            return Ok(productDto);
        }

        private bool CosmeticInformationExists(string id)
        {
            return _productService.GetByIdAsync(id) != null;
        }
    }
}
