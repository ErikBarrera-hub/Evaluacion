using Microsoft.AspNetCore.Mvc;
using TuProyecto.Data;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using System.IO;
using System.Linq;

namespace TuProyecto.Controllers
{
    public class ReporteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReporteController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 📄 REPORTE DE HOTELES
        public IActionResult HotelesPDF()
        {
            using (MemoryStream ms = new MemoryStream())
            {
                var writer = new PdfWriter(ms);
                var pdf = new PdfDocument(writer);
                var doc = new Document(pdf);

                // 🏷️ Título
                doc.Add(new Paragraph("REPORTE DE HOTELES")
                    .SetBold()
                    .SetFontSize(18));

                doc.Add(new Paragraph("\n"));

                // 📊 Tabla
                Table table = new Table(4);

                table.AddHeaderCell("Nombre");
                table.AddHeaderCell("Dirección");
                table.AddHeaderCell("Precio");
                table.AddHeaderCell("Descripción");

                var hoteles = _context.Hoteles.ToList();

                foreach (var h in hoteles)
                {
                    table.AddCell(h.Nombre);
                    table.AddCell(h.Direccion);
                    table.AddCell(h.PrecioPorNoche.ToString());
                    table.AddCell(h.Descripcion ?? "");
                }

                doc.Add(table);

                doc.Close();

                return File(ms.ToArray(), "application/pdf", "Hoteles.pdf");
            }
        }
    }
}