using Microsoft.AspNetCore.Mvc.Formatters;
using ProductWebAPI.Models.DTO;
using System.Text;

namespace ProductWebAPI.Formatters
{
    //Chuyển đổi dữ liệu từ đối tượng C# (ProductDto hoặc List<ProductDto>) sang định dạng CSV.
    public class CsvOutputFormatter : TextOutputFormatter
    {
        public CsvOutputFormatter()
        {
            SupportedMediaTypes.Add("text/csv");
            SupportedEncodings.Add(Encoding.UTF8);
            SupportedEncodings.Add(Encoding.Unicode);
        }

        protected override bool CanWriteType(Type? type)
        {
            return typeof(IEnumerable<ProductDto>).IsAssignableFrom(type)
                || typeof(ProductDto).IsAssignableFrom(type);
        }

        //Xuất nội dung thành CSV
        public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding)
        {
            var response = context.HttpContext.Response;
            var buffer = new StringBuilder();

            if (context.Object is List<ProductDto> products)
            {
                foreach (var p in products)
                    buffer.AppendLine($"{p.CosmeticId},{p.CosmeticName}, {p.SkinType}, {p.ExpirationDate}, {p.CosmeticSize}, {p.DollarPrice}, {p.Category?.CategoryName}");
            }
            else if (context.Object is ProductDto p)
            {
                buffer.AppendLine($"{p.CosmeticId},{p.CosmeticName}, {p.SkinType}, {p.ExpirationDate}, {p.CosmeticSize}, {p.DollarPrice}, {p.Category?.CategoryName}");
            }

            await response.WriteAsync(buffer.ToString(), selectedEncoding);
        }

    }
}
