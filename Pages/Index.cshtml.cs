using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Web.Pages
{
    public class IndexModel : PageModel
    {
        private HttpClient _httpClient;
        private Options _options;

        public IndexModel(HttpClient httpClient, Options options)
        {
            _httpClient = httpClient;
            _options = options;
        }

        [BindProperty]
        public List<string> ImageList { get; private set; }

        [BindProperty]
        public IFormFile Upload { get; set; }

        public async Task OnGetAsync()
        {
            var imagesUrl = _options.ApiUrl;

            string imagesJson = await _httpClient.GetStringAsync(imagesUrl);

            IEnumerable<string> imagesList = JsonConvert.DeserializeObject<IEnumerable<string>>(imagesJson);

            this.ImageList = imagesList.ToList<string>();
        }

        public async Task<IActionResult> OnPostAsync()
        {

            if (Upload == null || Upload.Length == 0)
            {
                ModelState.AddModelError("Upload", "โปรดเลือกไฟล์รูปเพื่ออัพโหลด");
                return Page();
            }

            // ตรวจสอบขนาดไฟล์ไม่เกิน 10MB
            const long maxFileSize = 10 * 1024 * 1024; // 10MB
            if (Upload.Length > maxFileSize)
            {
                ModelState.AddModelError("Upload", "ไม่ได้นะ ต้องอัพไฟล์ขนาดน้อยกว่า 10mb");
                return Page();
            }

            // ตรวจสอบนามสกุลไฟล์เท่านั้น
            var allowedExt = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".tiff", ".tif" };
            var ext = System.IO.Path.GetExtension(Upload.FileName)?.ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !allowedExt.Contains(ext))
            {
            ModelState.AddModelError("Upload", "นามสกุลไฟล์ไม่รองรับ");
            return Page();
            }

            // อัพโหลดจริง
            var imagesUrl = _options.ApiUrl;
            using (var imageContent = new StreamContent(Upload.OpenReadStream()))
            {
            if (!string.IsNullOrEmpty(Upload.ContentType))
            {
                imageContent.Headers.ContentType = new MediaTypeHeaderValue(Upload.ContentType);
            }
            var response = await _httpClient.PostAsync(imagesUrl, imageContent);
            }

            return RedirectToPage("/Index");
        }                
    }
}