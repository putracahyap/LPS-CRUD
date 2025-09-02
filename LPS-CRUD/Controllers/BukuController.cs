using LPS_CRUD.Data;
using LPS_CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LPS_CRUD.Controllers;

public class BukuController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var data = context.Bukus.Include(x => x.JenisBuku);
        return View(await data.ToListAsync());
    }

    public IActionResult Create()
    {
        ViewData["JenisBukuId"] = new SelectList(context.JenisBukus, "Id", "Jenis");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Buku buku)
    {
        ViewData["JenisBukuId"] = new SelectList(context.JenisBukus, "Id", "Jenis", buku.JenisBukuId);
        context.Bukus.Add(buku);
        await context.SaveChangesAsync();
        return RedirectToAction("Index");
    }
    
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        
        var buku = await context.Bukus.FindAsync(id);
        if (buku == null) return NotFound();
        
        ViewData["JenisBukuId"] = new SelectList(context.JenisBukus, "Id", "Jenis", buku.JenisBukuId);
        return View(buku);
    }
    
    [HttpPost]
    public async Task<IActionResult> Edit(int id, Buku buku)
    {
        if (id != buku.Id) return NotFound();
        
        if (ModelState.IsValid)
        {
            context.Update(buku);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        ViewData["JenisBukuId"] = new SelectList(context.JenisBukus, "Id", "Jenis", buku.JenisBukuId);
        return View(buku);
    }
    
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        
        var buku = await context.Bukus.Include(x => x.JenisBuku).FirstOrDefaultAsync(y => y.Id == id);
        if (buku == null) return NotFound();
        
        return View(buku);
    }
    
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var buku = await context.Bukus.FindAsync(id);
        if (buku != null)
        {
            context.Bukus.Remove(buku);
            await context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }
}