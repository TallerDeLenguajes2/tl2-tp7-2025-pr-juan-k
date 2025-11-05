using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class PresupuestosController : ControllerBase
{
    Presupuestos presupuesto;
    PresupuestosRepository presuRepo;
    public PresupuestosController()
    {
        presupuesto = new Presupuestos();
        presuRepo = new PresupuestosRepository();   

    }
    [HttpPost("Add/{nombreDestinatarioP}/{fecaPresoupuesto}")]
    public IActionResult addPresupuesto(string nombreDestinatarioP, string fecaPresoupuesto)
    {
        presupuesto.NombreDestinatario = nombreDestinatarioP;
        presupuesto.FechaCreacion = fecaPresoupuesto;
        presuRepo.newPresupuesto(presupuesto);
        return Ok($"Se aggrego a {nombreDestinatarioP}");
    }
    [HttpGet("ListaPresupuestos")]
    public IActionResult listaPresupuestos()
    {
        List<Presupuestos> listaPresupuestos = presuRepo.getPresupuestos();
        if (listaPresupuestos != null)
        {
            return Ok(listaPresupuestos);
        }
        else
        {
            return NotFound("No se a encontrado una lista");
        }
    }
    [HttpGet("porId/{idP}")]
    public IActionResult buscoPorId(int idP)
    {
        PresupuestosDetalle presupuestoDetall = presuRepo.presupuestoPoId(idP);
        if (presupuestoDetall.cantidad > 0)
        {
            return Ok(presupuestoDetall);
        }
        else
        {
            return NotFound($"no se a encontrado el id:{idP}");
        }

    }
    [HttpPost("Prsupuesto/{idPresupuesto}Producto/{idProducto}cantidad/{cantidadP}")]
    public IActionResult addPresupuesto(int idPresupuesto,int idProducto,int cantidadP)
    {
        bool cargado = presuRepo.addPresupuesto(idPresupuesto,idProducto, cantidadP);
        if (cargado)
        {
            return Ok("Agregado");
        }
        else
        {
            return NotFound($"el id:{idProducto} no existe para agregar");
        }
    }

}