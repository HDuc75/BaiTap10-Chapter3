using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.IO;
using Microsoft.AspNetCore.Http;
using BaiTap10_Chapter3.Models; // Import Model

namespace BaiTap10_Chapter3.Pages
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public StudentModel Student { get; set; }
        [BindProperty]
        public IFormFile? AvatarFile { get; set; }
        public bool IsRegistered { get; set; } = false;
        public void OnGet()
        {
        }


        
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            // Xử lý upload ảnh
            if (AvatarFile != null)
            {
                var uploadsFolder = Path.Combine("wwwroot", "uploads");
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + AvatarFile.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    AvatarFile.CopyTo(fileStream);
                }
                Student.AvatarPath = "/uploads/" + uniqueFileName;
            }

           
                IsRegistered = true;
                  
                return Page();
            
           
            
        }
    }
}
