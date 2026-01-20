using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Ticket9.Contexts;
using Ticket9.Helpers;
using Ticket9.Models;
using Ticket9.ViewModels.EmployeeVM;

namespace Ticket9.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EmployeeController(AppDbContext _context, IWebHostEnvironment _environment) : Controller
    {
        public async Task<IActionResult> IndexAsync()
        {
            var employees = await _context.Employees.Select(e => new EmployeeGetVM
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                ImageUrl = e.ImageUrl,
                BranchName = e.Branch.Name
            }).ToListAsync();
            return View(employees);
        }

        public async Task<IActionResult> CreateAsync()
        {
            await SendBranchesWithViewBag();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAsync(EmployeeCreateVM vm)
        {
            await SendBranchesWithViewBag();

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var existBranch = _context.Branches.Any(x => x.Id == vm.BranchId);
            if (!existBranch)
            {
                ModelState.AddModelError("BranchId", "Invalid branch...");
                return View(vm);
            }

            if (vm.ImageFile is { })
            {
                if (!vm.ImageFile.CheckType("image/"))
                {
                    ModelState.AddModelError("ImageFile", "Invalid Image...");
                    return View(vm);
                }
                if (!vm.ImageFile.CheckSize(2))
                {
                    ModelState.AddModelError("ImageFile", "Invalid Image...");
                    return View(vm);
                }
            }
            string folderpath = Path.Combine(_environment.WebRootPath, "assets", "images");
            string imageurl = await vm.ImageFile.SaveFile(folderpath);


            Employee employee = new()
            {
                Name = vm.Name,
                BranchId = vm.BranchId,
                Description = vm.Description,
                ImageUrl = imageurl
            };

            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DeleteAsync(int id)
        {
            await SendBranchesWithViewBag();

            var existEmployee = _context.Employees.Find(id);
            if (existEmployee is null)
            {
                return NotFound();
            }

            _context.Employees.Remove(existEmployee);
            await _context.SaveChangesAsync();

            string folderpath = Path.Combine(_environment.WebRootPath, "assets", "images");
            string imagepath = Path.Combine(folderpath, existEmployee.ImageUrl);
            if (System.IO.File.Exists(imagepath))
                System.IO.File.Delete(imagepath);

            return RedirectToAction(nameof(Index));

        }


        public async Task<IActionResult> UpdateAsync(int id)
        {
            var existEmployee = _context.Employees.Find(id);
            if (existEmployee is null)
            {
                return NotFound();
            }

            EmployeeUpdateVM vm = new EmployeeUpdateVM()
            {
                Id = existEmployee.Id,
                Name = existEmployee.Name,
                Description = existEmployee.Description,
                BranchId = existEmployee.BranchId
            };
            await SendBranchesWithViewBag();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAsync(EmployeeUpdateVM vm)
        {
            await SendBranchesWithViewBag();

            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var existEmployee = _context.Employees.Find(vm.Id);
            if (existEmployee is null)
            {
                return NotFound();
            }
            var existBranch = _context.Branches.Any(x => x.Id == vm.BranchId);
            if (!existBranch)
            {
                ModelState.AddModelError("BranchId", "Invalid branch...");
                return View(vm);
            }

            if (vm.ImageFile is { })
            {
                if (!vm.ImageFile.CheckType("image/"))
                {
                    ModelState.AddModelError("ImageFile", "Invalid Image...");
                    return View(vm);
                }
                if (!vm.ImageFile.CheckSize(2))
                {
                    ModelState.AddModelError("ImageFile", "Invalid Image...");
                    return View(vm);
                }
                string folderpath = Path.Combine(_environment.WebRootPath, "assets", "images");
                string newimagePath = await vm.ImageFile.SaveFile(folderpath);
                string oldImagePath = Path.Combine(folderpath, existEmployee.ImageUrl);
                if (System.IO.File.Exists(oldImagePath))
                    System.IO.File.Delete(oldImagePath);

                existEmployee.ImageUrl = newimagePath;
            }

            existEmployee.Name = vm.Name;
            existEmployee.Description = vm.Description;
            existEmployee.BranchId = vm.BranchId;

            _context.Employees.Update(existEmployee);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(IndexAsync));

        }


        private async Task SendBranchesWithViewBag()
        {
            var branches = await _context.Branches.Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.Id.ToString()
            }).ToListAsync();
            ViewBag.Branches = branches;
        }
    }
}
