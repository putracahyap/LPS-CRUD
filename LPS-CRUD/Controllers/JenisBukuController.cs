using LPS_CRUD.Data;
using LPS_CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LPS_CRUD.Controllers;

public class JenisBukuController(AppDbContext context) : Controller
{
    public IActionResult Index()
    {
        var data = context.JenisBukus.ToList();
        return View(data);
    }

    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(JenisBuku buku)
    {
        if (ModelState.IsValid)
        {
            context.JenisBukus.Add(buku);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(buku);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        
        var jenisBuku = await context.JenisBukus.FindAsync(id);
        if (jenisBuku == null) return NotFound();
        
        return View(jenisBuku);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, JenisBuku buku)
    {
        if (id != buku.Id) return NotFound();

        if (ModelState.IsValid)
        {
            context.Update(buku);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        
        return View(buku);
    }
    
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        
        var jenisBuku = await context.JenisBukus.FirstOrDefaultAsync(x => x.Id == id);
        if (jenisBuku == null) return NotFound();
        
        return View(jenisBuku);
    }
    
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var jenisBuku = await context.JenisBukus.FindAsync(id);
        if (jenisBuku != null)
        {
            context.JenisBukus.Remove(jenisBuku);
            await context.SaveChangesAsync();
        }
        
        return RedirectToAction("Index");
    }
}