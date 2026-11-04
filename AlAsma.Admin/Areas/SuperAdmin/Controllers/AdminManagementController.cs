using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AlAsma.Admin.DTOs.Author;
using AlAsma.Admin.Interfaces;

namespace AlAsma.Admin.Areas.SuperAdmin.Controllers
{
    [Area("SuperAdmin")]
    [Authorize(Roles = "SuperAdmin")]
    public class AdminManagementController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthorService _authorService;

        public AdminManagementController(IUnitOfWork unitOfWork, IAuthorService authorService)
        {
            _unitOfWork = unitOfWork;
            _authorService = authorService;
        }

        // GET: SuperAdmin/AdminManagement
        public async Task<IActionResult> Index()
        {
            var allAuthors = await _unitOfWork.Authors.GetAllAsync();
            var admins = allAuthors
                .Where(a => a.Role == "Admin" && !a.IsDeleted)
                .Select(a => new AuthorListDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Code = a.Code,
                    ContractStart = a.ContractStart,
                    ContractEnd = a.ContractEnd,
                    BasicFees = a.BasicFees,
                    ContractStatus = a.ContractStatus,
                    DaysRemaining = a.DaysRemaining
                }).ToList();
            return View(admins);
        }

        // GET: SuperAdmin/AdminManagement/Create
        public IActionResult Create()
        {
            return View(new AuthorCreateDto());
        }

        // POST: SuperAdmin/AdminManagement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AuthorCreateDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            if (!await _authorService.IsCodeUniqueAsync(dto.Code))
            {
                ModelState.AddModelError("Code", "هذا الكود موجود بالفعل يجب إدخال كود آخر ");
                return View(dto);
            }

            // Create admin: same as author but Role = "Admin" hardcoded
            var admin = new AlAsma.Admin.Models.Author
            {
                Name = dto.Name,
                Code = dto.Code.ToUpper(),
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "Admin", // ALWAYS hardcoded — never from form
                // Admins have no contract and no fees: ignore anything posted for them
                ContractStart = null,
                ContractEnd = null,
                BasicFees = 0m,
                IsDeleted = false
            };

            await _unitOfWork.Authors.AddAsync(admin);
            
            try
            {
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                // Catch cases where code exists in soft-deleted records or other DB-level unique constraints
                ModelState.AddModelError("Code", "هذا الكود موجود بالفعل يجب إدخال كود آخر ");
                return View(dto);
            }

            TempData["Success"] = "تم إنشاء Admin جديد بنجاح";
            return RedirectToAction(nameof(Index));
        }

        // GET: SuperAdmin/AdminManagement/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var author = await _unitOfWork.Authors.GetByIdAsync(id);
            if (author == null || author.Role != "Admin") return NotFound();

            var dto = new AlAsma.Admin.DTOs.Author.AuthorEditDto
            {
                Id = author.Id,
                Name = author.Name,
                ContractStart = author.ContractStart,
                ContractEnd = author.ContractEnd,
                BasicFees = author.BasicFees
            };
            ViewBag.Code = author.Code;
            return View(dto);
        }

        // POST: SuperAdmin/AdminManagement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AlAsma.Admin.DTOs.Author.AuthorEditDto dto)
        {
            if (!ModelState.IsValid)
            {
                var a = await _unitOfWork.Authors.GetByIdAsync(dto.Id);
                ViewBag.Code = a?.Code;
                return View(dto);
            }

            var author = await _unitOfWork.Authors.GetByIdAsync(dto.Id);
            if (author == null || author.Role != "Admin") return NotFound();

            // Only the name (and optionally the password) can change; contract/fees do not apply to admins
            author.Name = dto.Name;

            if (!string.IsNullOrWhiteSpace(dto.Password))
                author.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            _unitOfWork.Authors.Update(author);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "تم تعديل بيانات المدير بنجاح";
            return RedirectToAction(nameof(Index));
        }

        // GET: SuperAdmin/AdminManagement/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var author = await _unitOfWork.Authors.GetByIdAsync(id);
            if (author == null || author.Role != "Admin") return NotFound();

            var dto = new AuthorListDto
            {
                Id = author.Id,
                Name = author.Name,
                Code = author.Code,
                BasicFees = author.BasicFees,
                ContractStatus = author.ContractStatus
            };
            return View(dto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var author = await _unitOfWork.Authors.GetByIdAsync(id);
            if (author == null || author.Role != "Admin") return NotFound();

            author.IsDeleted = true;
            _unitOfWork.Authors.Update(author);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "تم حذف الـ Admin بنجاح";
            return RedirectToAction(nameof(Index));
        }
    }
}
