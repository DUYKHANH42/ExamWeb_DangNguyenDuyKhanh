using ExamWeb_DangNguyenDuyKhanh.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ExamWeb_DangNguyenDuyKhanh.Controllers
{
    public class MusicController : Controller
    {
        private readonly AppDbContext _context;
        public MusicController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var diaNhacList = _context.DiaNhac.ToList();
            var SoCD = _context.DiaNhac.Count();
            var LoaiCD = _context.DiaNhac.Count(d => d.TrongNuoc);
            TempData["SoCD"] = SoCD;
            TempData["LoaiCD"] = LoaiCD;
            return View(diaNhacList);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]

        public IActionResult Create(DiaNhac diaNhac)
        {
            if (ModelState.IsValid)
            {
                _context.DiaNhac.Add(diaNhac);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Thêm CD thành công!";
                return RedirectToAction("Index");
            }
            return View(diaNhac);
        }
        public IActionResult Edit(int id)
        {
            var CD = _context.DiaNhac.Find(id);
            if (CD == null)
            {
                return NotFound();
            }
            return View(CD);
        }
        [HttpPost]
        public IActionResult Edit(DiaNhac diaNhac)
        {
            if (ModelState.IsValid)
            {
                _context.DiaNhac.Update(diaNhac);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Cập nhật CD thành công!";
                return RedirectToAction("Index");
            }
            return View(diaNhac);
        }
        public IActionResult Delete(int id)
        {
            var diaNhac = _context.DiaNhac.Find(id);
            if (diaNhac != null)
            {
                _context.DiaNhac.Remove(diaNhac);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Xóa CD thành công!";
            }
            return RedirectToAction("Index");
        }
        
    }
}
