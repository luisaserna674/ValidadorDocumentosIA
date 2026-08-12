using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using ValidadorDocumentosIA.Data;
using ValidadorDocumentosIA.Models;

namespace ValidadorDocumentosIA.Controllers;

public class PersonasController : Controller
{
    private readonly AppDbContext _db;

    public PersonasController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
        => View(await _db.Personas.Include(p => p.Documentos).ToListAsync());

    [HttpGet]
    public IActionResult Crear() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Persona persona)
    {
        if (!ModelState.IsValid) return View(persona);

        _db.Personas.Add(persona);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}