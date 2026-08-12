using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Text.Json;
using ValidadorDocumentosIA.Data;
using ValidadorDocumentosIA.Models;
using ValidadorDocumentosIA.Services;

namespace ValidadorDocumentosIA.Controllers;

public class DocumentosController : Controller
{
    private readonly AppDbContext _db;
    private readonly ValidacionOrquestadorService _orquestador;

    public DocumentosController(AppDbContext db, ValidacionOrquestadorService orquestador)
    {
        _db = db;
        _orquestador = orquestador;
    }

    [HttpGet]
    public async Task<IActionResult> Cargar()
    {
        var modelo = new CargarDocumentoViewModel
        {
            PersonasDisponibles = await _db.Personas.ToListAsync(),
            PlantillasDisponibles = await _db.Plantillas.ToListAsync()
        };
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cargar(CargarDocumentoViewModel modelo)
    {
        var persona = await _db.Personas.FindAsync(modelo.PersonaId);
        var plantilla = await _db.Plantillas.FindAsync(modelo.PlantillaId);

        if (persona is null || plantilla is null || modelo.ArchivoDocumento is null || modelo.ArchivoDocumento.Length == 0)
        {
            ModelState.AddModelError(string.Empty, "Selecciona persona, plantilla y un archivo PDF válido.");
            modelo.PersonasDisponibles = await _db.Personas.ToListAsync();
            modelo.PlantillasDisponibles = await _db.Plantillas.ToListAsync();
            return View(modelo);
        }

        using var ms = new MemoryStream();
        await modelo.ArchivoDocumento.CopyToAsync(ms);

        var (textoExtraido, resultado) = await _orquestador.ValidarDocumentoAsync(
            ms.ToArray(), plantilla.EstructuraExtraida, persona);

        var documento = new DocumentoPersona
        {
            PersonaId = persona.Id,
            PlantillaId = plantilla.Id,
            NombreArchivoOriginal = modelo.ArchivoDocumento.FileName,
            TextoExtraido = textoExtraido,
            ResultadoValidacionJson = JsonSerializer.Serialize(resultado)
        };

        _db.Documentos.Add(documento);
        await _db.SaveChangesAsync();

        return View("Resultado", resultado);
    }
}