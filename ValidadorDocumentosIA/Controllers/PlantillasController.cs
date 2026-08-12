using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using ValidadorDocumentosIA.Data;
using ValidadorDocumentosIA.Models;
using ValidadorDocumentosIA.Services;

namespace ValidadorDocumentosIA.Controllers;

public class PlantillasController : Controller
{
    private readonly AppDbContext _db;
    private readonly ValidacionOrquestadorService _orquestador;

    public PlantillasController(AppDbContext db, ValidacionOrquestadorService orquestador)
    {
        _db = db;
        _orquestador = orquestador;
    }

    public async Task<IActionResult> Index()
        => View(await _db.Plantillas.ToListAsync());

    [HttpGet]
    public IActionResult Cargar() => View(new CargarPlantillaViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cargar(CargarPlantillaViewModel modelo)
    {
        if (modelo.ArchivoPlantilla is null || modelo.ArchivoPlantilla.Length == 0)
        {
            ModelState.AddModelError(string.Empty, "Debes seleccionar el PDF de la plantilla.");
            return View(modelo);
        }

        using var ms = new MemoryStream();
        await modelo.ArchivoPlantilla.CopyToAsync(ms);
        var estructura = await _orquestador.ExtraerEstructuraPlantillaAsync(ms.ToArray());

        var plantilla = new PlantillaDocumento
        {
            Nombre = modelo.Nombre,
            NombreArchivoOriginal = modelo.ArchivoPlantilla.FileName,
            EstructuraExtraida = estructura
        };

        _db.Plantillas.Add(plantilla);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}