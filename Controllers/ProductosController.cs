using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class ProductosController : ControllerBase
{
    ProductosRepository products;
    public ProductosController()
    {
        products = new ProductosRepository();
    }
    [HttpPut("actualizar/{idP}")]
    public IActionResult updateProduc(int idP, string descripcionP,float precioP)
    {
        if (products.upbdateProduc(idP,descripcionP,precioP))
        {
            return Ok("Se actualizo correctamente");
        }else
        {
            return NotFound("no se encontro el id");
        }
    }
    
    [HttpPost("Add/{descripcion}")]
    public void newProductos(string descripcion,float precio)
    {
        products.addNewProducto(descripcion, precio);
    }
    [HttpGet("Lista Productos")]
    public IActionResult getProductos()
    {
        List<Productos> productosListado = products.productosList();
        if (productosListado != null)
        {
            return Ok(productosListado);
        }
        else
        {
            return NotFound("Lista vacia");
        }

    }
    [HttpGet("Buscar/{idP}")]
    public IActionResult buscarProducto(int idP)
    {
        Productos encontrado = products.buscar(idP);
        if (encontrado.Descripcion != null)
        {
            return Ok(encontrado);
        }
        else
        {
            return NotFound("NO se a encontrado un producto con ese id");
        }
    }
    [HttpDelete("Delete/{idP}")]
    public IActionResult deleteProducto(int idP)
    {
        bool eliminado = products.deleteProducto(idP);
        if (eliminado)
        {
            return Ok("Se a eliminado");
        }else
        {
            return NotFound("No se a encontrado el id a eliminar");
        }
    }
}