using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Ticket9.Contexts;
using Ticket9.Models;
using Ticket9.ViewModels.BranchVM;

namespace Ticket9.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BranchController(AppDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var branches = _context.Branches.Select(x => new BranchVM
            {
                Id = x.Id,
                Name = x.Name
            }).ToList();
            return View(branches);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAsync(BranchVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            Branch branch = new()
            {
                Name = vm.Name
            };

            await _context.Branches.AddAsync(branch);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int id)
        {
            var existbranch = _context.Branches.Find(id);
            if (existbranch is null)
            {
                return NotFound();
            }

            _context.Branches.Remove(existbranch);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public IActionResult Update(int id)
        {
            var existbranch = _context.Branches.Find(id);
            if (existbranch is null)
            {
                return NotFound();
            }

            BranchVM branch = new()
            {
                Name = existbranch.Name,
                Id = existbranch.Id
            };

            return View(branch);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(BranchVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var existbranch = _context.Branches.Find(vm.Id);
            if (existbranch is null)
            {
                return NotFound();
            }

            existbranch.Name = vm.Name;
            existbranch.Id = vm.Id;

            _context.Branches.Update(existbranch);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }
    }
}
