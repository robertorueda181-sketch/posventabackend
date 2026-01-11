using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Filtro;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using System.Globalization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.SERVICES.QuestPDFLibrary
{
    public class CotizacionQuestService : ICotizacionQuestService
    {

        public async Task<(string FileName, string Base64File)> GenerarComprobanteAsync(FiltroGenerarComprobanteCotizacion filtro)
        {
            return await GenerarBoletaFacturaPDFAsync(filtro);
        }

        private async Task<(string FileName, string Base64File)> GenerarBoletaFacturaPDFAsync(FiltroGenerarComprobanteCotizacion filtro)
        {
            using var stream = new MemoryStream();

            string cultureCode = filtro.InformacionNegocio.MONEDA.CULTUREINFO;
            CultureInfo cultureInfo = new CultureInfo(cultureCode);

            byte[] imageData = null;

            if (!string.IsNullOrEmpty(filtro.InformacionNegocio.URLFOTO))
                imageData = await DescargarImagenAsync(filtro.InformacionNegocio?.URLFOTO);

            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            string fechaCotizcionFormateada = filtro.Cotizacion.FECHA_COTIZACION.ToString("dd 'de' MMMM 'del' yyyy 'a las' HH:mm", cultureInfo);
            fechaCotizcionFormateada = char.ToUpper(fechaCotizcionFormateada[0]) + fechaCotizcionFormateada.Substring(1);

            var data = Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Margin(30);

                    page.Header().ShowOnce().Row(row =>
                    {
                        row.ConstantItem(25);

                        if (imageData is not null)
                            row.ConstantItem(45).Image(imageData);

                        row.RelativeItem().Column(col =>
                        {
                            col.Item().AlignCenter().Text(filtro.InformacionNegocio?.RAZON_SOCIAL).Bold().FontSize(10);
                            col.Item().AlignCenter().Text(filtro.InformacionNegocio?.DIRECCION).FontSize(9);
                            col.Item().AlignCenter().Text("Contacto: " + filtro.InformacionNegocio?.CELULAR).FontSize(9);
                            col.Item().AlignCenter().Text("Correo: " + filtro.InformacionNegocio?.CORREO_ELECTRONICO).FontSize(9);
                        });

                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Border(1).BorderColor(filtro.InformacionNegocio?.COLOR_BOLETA_FACTURA)
                            .AlignCenter().Text("RUC " + filtro.InformacionNegocio.RUC);

                            col.Item().Background(filtro.InformacionNegocio?.COLOR_BOLETA_FACTURA).Border(1)
                            .BorderColor(filtro.InformacionNegocio?.COLOR_BOLETA_FACTURA).AlignCenter()
                            .Text("Cotizacion").FontColor("#fff");

                            col.Item().Border(1).BorderColor(filtro.InformacionNegocio?.COLOR_BOLETA_FACTURA).
                            AlignCenter().Text(filtro.Cotizacion.NUMERO_COTIZACION);

                        });
                    });

                    page.Content().PaddingVertical(10).Column(col1 =>
                    {
                        col1.Item().Column(col2 =>
                        {

                            col2.Item().Row(row =>
                            {
                                row.RelativeItem().Text(txt =>
                                {
                                    txt.Span("Nombre: ").SemiBold().FontSize(10);
                                    txt.Span(filtro.InformacionCliente?.NOMBRES + " " + filtro.InformacionCliente?.APELLIDOS).FontSize(10);
                                });

                                row.RelativeItem().Text(txt =>
                                {
                                    txt.Span("Número de Documento: ").SemiBold().FontSize(10);
                                    txt.Span(filtro.InformacionCliente?.NUMERO_DOCUMENTO).FontSize(10);
                                });
                            });

                            col2.Item().Row(row =>
                            {
                                row.RelativeItem().Text(txt =>
                                {
                                    txt.Span("Dirección: ").SemiBold().FontSize(10);
                                    txt.Span(filtro.InformacionCliente?.DIRECCION).FontSize(10);
                                });

                                row.RelativeItem().Text(txt =>
                                {
                                    txt.Span("Número de Contacto: ").SemiBold().FontSize(10);
                                    txt.Span(filtro.InformacionCliente?.CELULAR).FontSize(10);
                                });
                            });
                        });


                        col1.Item().LineHorizontal(0.5f);

                        col1.Item().Table(tabla =>
                        {
                            tabla.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn(3);
                                columns.RelativeColumn();
                                columns.RelativeColumn();

                            });

                            tabla.Header(header =>
                            {
                                header.Cell().Background(filtro.InformacionNegocio?.COLOR_BOLETA_FACTURA)
                                .Padding(2).Text("CANT.").FontColor("#fff");

                                header.Cell().Background(filtro.InformacionNegocio?.COLOR_BOLETA_FACTURA)
                                .Padding(2).Text("PRODUCTO").FontColor("#fff");

                                header.Cell().Background(filtro.InformacionNegocio?.COLOR_BOLETA_FACTURA)
                               .Padding(2).Text("P.UNITARIO").FontColor("#fff");

                                header.Cell().Background(filtro.InformacionNegocio?.COLOR_BOLETA_FACTURA)
                               .Padding(2).Text("TOTAL").FontColor("#fff");
                            });

                            foreach (var detalleVenta in filtro.LstDetalleCotizacion)
                            {
                                tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9")
                                .Padding(2).Text(detalleVenta.CANTIDAD.ToString()).FontSize(10);

                                tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9")
                                .Padding(2).Text(detalleVenta.NOMBRE_PRODUCTO.ToString()).FontSize(10);

                                tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9")
                                .Padding(2).Text(detalleVenta.PRECIO_UNITARIO.ToString("C", cultureInfo)).FontSize(10);

                                tabla.Cell().BorderBottom(0.5f).BorderColor("#D9D9D9")
                                .Padding(2).AlignRight().Text(detalleVenta.PRECIO_TOTAL.ToString("C", cultureInfo)).FontSize(10);
                            }
                        });

                        col1.Item().AlignRight().Text(filtro.Cotizacion.PRECIO_TOTAL.ToString("C", cultureInfo)).FontSize(12);


                        if (!string.IsNullOrWhiteSpace(filtro.Cotizacion.NOTA_ADICIONAL))
                        {
                            col1.Item().Background(Colors.Grey.Lighten3).Padding(10)
                            .Column(column =>
                            {
                                column.Item().Text("Nota Adicional").Bold();
                                column.Item().Text(filtro.Cotizacion.NOTA_ADICIONAL).FontSize(10);
                            });
                        }

                        // Fecha formateada
                        string fechaCotizacionFormateada = filtro.Cotizacion.FECHA_COTIZACION.ToString("dd 'de' MMMM 'del' yyyy", cultureInfo);
                        fechaCotizacionFormateada = char.ToUpper(fechaCotizacionFormateada[0]) + fechaCotizacionFormateada.Substring(1);

                        // Fecha de vencimiento formateada (integrada sin alterar el resto del código)
                        string fechaVencimientoFormateada = filtro.Cotizacion.FECHA_VENCIMIENTO.ToString("dd 'de' MMMM 'del' yyyy", cultureInfo);
                        fechaVencimientoFormateada = char.ToUpper(fechaVencimientoFormateada[0]) + fechaVencimientoFormateada.Substring(1);

                        // Mostrar fecha de emisión y fecha de vencimiento alineadas a la derecha
                        col1.Item().Row(row =>
                        {
                            row.RelativeItem().AlignRight().Text($"Fecha de emisión: {fechaCotizacionFormateada}").FontSize(10);
                        });

                        col1.Item().Row(row =>
                        {
                            row.RelativeItem().AlignRight().Text($"Fecha de vencimiento: {fechaVencimientoFormateada}").FontSize(10);
                        });

                        col1.Spacing(10);
                         
                        page.Footer()
                        .AlignRight()
                        .Text(txt =>
                        {
                            txt.Span("Pagina ").FontSize(10);
                            txt.CurrentPageNumber().FontSize(10);
                            txt.Span(" de ").FontSize(10);
                            txt.TotalPages().FontSize(10);
                        });
                    });
                });
            });

            data.GeneratePdf(stream);
            byte[] pdfBytes = stream.ToArray();
            string base64Pdf = Convert.ToBase64String(pdfBytes);
            string fileName = $"Cotizacion_{filtro.Cotizacion.NUMERO_COTIZACION}.pdf";

            return (fileName, base64Pdf);
        }

        public async Task<byte[]> DescargarImagenAsync(string url)
        {
            using var httpClient = new HttpClient();
            return await httpClient.GetByteArrayAsync(url);
        }

    }
}
