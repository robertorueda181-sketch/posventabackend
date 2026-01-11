using ClosedXML.Excel;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Marca.Consulta;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Marca.Filtro;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Venta.Filtro;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Structure;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.CROSSCUTTING.Extensions;
using Serilog;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.SERVICES.Reportes.Marcas
{
    public class MarcasInfrastructureService : IMarcasInfrastructureService
    {

        public async Task<byte[]> GenerarPlantillaImportarMarcaAsync()
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Plantilla Clientes");

            // Encabezados
            worksheet.Cell(1, 1).Value = "NOMBRE";
            worksheet.Cell(1, 2).Value = "DESCRIPCION";
            worksheet.Cell(1, 3).Value = "COLOR";
            worksheet.Cell(1, 4).Value = "ORDEN";

            // Formato de encabezados
            var headerRange = worksheet.Range("A1:H1");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.PaleAqua;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Ajustar tamaño de columnas automáticamente
            worksheet.Columns().AdjustToContents();

            // Guardar el archivo en memoria
            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                stream.Position = 0;
                return await Task.FromResult(stream.ToArray());
            }

        }

        public async Task<RespuestaProcesarImportarMarcas> ProcesarImporteMarcasAsync(FiltroProcesarImportarMarcas filtro, string destinationTimeZoneId)
        {
            var respuesta = new RespuestaProcesarImportarMarcas();
            var marcas = new List<RespuestaImportarListaMarcas>();
            var fechaRegistro = DateTime.UtcNow.ConvertDateTimeClient(destinationTimeZoneId);

            await using var stream = new MemoryStream(filtro.Archivo);
            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheet(1);

            // Validar encabezados
            var expectedHeaders = new[] { "NOMBRE", "DESCRIPCION", "COLOR", "ORDEN" };
            for (int i = 1; i <= expectedHeaders.Length; i++)
            {
                if (worksheet.Cell(1, i).GetString().Trim().ToUpper() != expectedHeaders[i - 1])
                {
                    respuesta.SuccessArchivo = Flags.False;
                    Log.Error($"El encabezado de la columna {i} no es válido. Se esperaba '{expectedHeaders[i - 1]}'");
                    return respuesta;
                }
            }

            // Última columna usada y nueva columna de validación
            int lastColumn = worksheet.LastColumnUsed()?.ColumnNumber() ?? 4;
            int validacionColumnIndex = lastColumn + 1;

            worksheet.Cell(1, validacionColumnIndex).Value = "VALIDACIÓN";
            worksheet.Cell(1, validacionColumnIndex).Style.Font.Bold = true;
            worksheet.Cell(1, validacionColumnIndex).Style.Fill.BackgroundColor = XLColor.LightGray;

            var nombreSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int rowNumber = 2;

            while (!worksheet.Row(rowNumber).IsEmpty())
            {
                var nombre = worksheet.Cell(rowNumber, 1).GetString().Trim();
                var descripcion = worksheet.Cell(rowNumber, 2).GetString().Trim();
                var color = worksheet.Cell(rowNumber, 3).GetString().Trim();
                var ordenStr = worksheet.Cell(rowNumber, 4).GetString().Trim();

                string mensajeError = null;
                int orden = 0;

                // ===== VALIDACIÓN DE CAMPOS OBLIGATORIOS =====
                if (string.IsNullOrWhiteSpace(nombre))
                {
                    mensajeError = "El campo 'NOMBRE' es obligatorio.";
                }

                // ===== VALIDACIÓN DE DUPLICADOS EN EL ARCHIVO =====
                else if (!nombreSet.Add(nombre))
                {
                    mensajeError = $"El nombre '{nombre}' está duplicado en el archivo.";
                }

                // ===== VALIDACIÓN DE DUPLICADOS EN BD =====
                else if (filtro.NombresMarcas.Contains(nombre, StringComparer.OrdinalIgnoreCase))
                {
                    mensajeError = $"La marca '{nombre}' ya existe en la base de datos.";
                }

                // ===== VALIDACIÓN DE ORDEN NUMÉRICO =====
                else if (!int.TryParse(ordenStr, out orden))
                {
                    mensajeError = "El campo 'ORDEN' debe ser un número entero.";
                }

                // ===== REGISTRO DE RESULTADOS =====
                if (mensajeError != null)
                {
                    worksheet.Cell(rowNumber, validacionColumnIndex).Value = mensajeError;
                    worksheet.Cell(rowNumber, validacionColumnIndex).Style.Font.FontColor = XLColor.Red;

                    marcas.Add(new RespuestaImportarListaMarcas
                    {
                        FechaRegistro = fechaRegistro,
                        Nombre = nombre,
                        Descripcion = descripcion,
                        Color = color,
                        Orden = Convert.ToInt32(ordenStr),
                        SuccessMarca = Flags.False,
                        MensajeValidacion = mensajeError
                    });

                    rowNumber++;
                    continue;
                }

                // ===== TODO OK =====
                worksheet.Cell(rowNumber, validacionColumnIndex).Value = "Marca validada correctamente.";
                worksheet.Cell(rowNumber, validacionColumnIndex).Style.Font.FontColor = XLColor.Green;

                marcas.Add(new RespuestaImportarListaMarcas
                {
                    FechaRegistro = fechaRegistro,
                    Nombre = nombre,
                    Descripcion = descripcion,
                    Color = color,
                    Orden = orden,
                    SuccessMarca = Flags.True,
                    MensajeValidacion = $"Marca '{nombre}' validada correctamente."
                });

                rowNumber++;
            }

            // Ajustar columnas
            worksheet.Columns().AdjustToContents();

            // Guardar resultado
            await using var outputStream = new MemoryStream();
            workbook.SaveAs(outputStream);
            respuesta.ArchivoValidado = outputStream.ToArray();
            respuesta.LstMarcasResultado = marcas;
            respuesta.SuccessArchivo = Flags.True;

            return respuesta;
        }

        public async Task<byte[]> GenerarReportePorMarcasAsync(FiltroReportePorMarcas filtro)
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "templates", "reportes", "ventas", "porMarcas.xlsx");

            if (!File.Exists(filePath))
                Log.Error(LogMessages.Venta.Reporte.TemplateNoEncontradoError, filePath);

            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheet("Marcas");

                //// Titulo Resumen Desde
                worksheet.Range("B4:B5").Merge(); // Fusiona B4 y B5
                worksheet.Range("B4:B5").Value = filtro.FechaDesde?.Date;

                ////// Titulo Resumen Hasta
                worksheet.Range("B6:B7").Merge(); // Fusiona B6 y B7
                worksheet.Range("b6:B7").Value = filtro.FechaHasta?.Date;

                // Llenar ventas de la marca en A27 y montos en B27
                int rowInitial = 27;
                int rowNext = 30;
                foreach (var detalleVentaMarca in filtro.LstDetalleTotalMarcas)
                {
                    if (rowInitial > rowNext) // Si la fila actual excede la fila 30 
                    {
                        rowNext = rowInitial;
                        worksheet.Row(rowNext).InsertRowsBelow(1); // Insertar una fila adicional
                    }

                    worksheet.Cell(rowInitial, 1).Value = detalleVentaMarca.NombreMarca; // Columna A
                    worksheet.Cell(rowInitial, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left; // Columna A
                    worksheet.Cell(rowInitial, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center; // Columna A

                    worksheet.Cell(rowInitial, 2).Value = detalleVentaMarca.TotalVenta; // Columna B
                    worksheet.Cell(rowInitial, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left; // Columna B
                    worksheet.Cell(rowInitial, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center; // Columna B
                    worksheet.Cell(rowInitial, 2).Style.NumberFormat.Format = $"\"{filtro.CodigoMoneda}\" #,##0.00"; // Columna B
                    rowInitial++;
                }

                // Ordenar las marcas por TotalVentas de mayor a menor
                var marcasOrdenadas = filtro.LstDetalleTotalMarcas
                    .OrderBy(c => c.TotalVenta)
                    .ToList();

                // Llenar ventas de la marcas en A27 y montos en B27
                rowInitial = 27;
                foreach (var marca in marcasOrdenadas)
                {
                    if (rowInitial > rowNext) // Si la fila actual excede la fila 30 
                    {
                        rowNext = rowInitial;
                        worksheet.Row(rowNext).InsertRowsBelow(1); // Insertar una fila adicional
                    }

                    worksheet.Cell(rowInitial, 4).Value = marca.NombreMarca; // Columna D
                    worksheet.Cell(rowInitial, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left; // Columna D
                    worksheet.Cell(rowInitial, 4).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center; // Columna D

                    worksheet.Cell(rowInitial, 5).Value = marca.TotalVenta; // Columna E
                    worksheet.Cell(rowInitial, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left; // Columna E
                    worksheet.Cell(rowInitial, 5).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center; // Columna E
                    worksheet.Cell(rowInitial, 5).Style.NumberFormat.Format = $"\"{filtro.CodigoMoneda}\" #,##0.00"; // Columna E
                    rowInitial++;
                }

                // Agrupar las marcas por Fecha y sumar los totales
                var ventasAgrupadosPorFecha = filtro.LstDetalleVenta
                    .GroupBy(marca => marca.FECHA_REGISTRO.Date) // Agrupa por fecha
                    .Select(grupoMarca => new
                    {
                        Fecha = grupoMarca.Key,
                        TotalVenta = grupoMarca.Sum(x => x.PRECIO_TOTAL)
                    })
                    .OrderBy(grupo => grupo.Fecha) // Ordenar por fecha ascendente
                    .ToList();


                // Llenar los datos agrupados en las filas del Excel
                rowInitial = 27;
                foreach (var detalleVenta in ventasAgrupadosPorFecha)
                {
                    if (rowInitial > rowNext) // Si la fila actual excede la fila 30 
                    {
                        rowNext = rowInitial;
                        worksheet.Row(rowNext).InsertRowsBelow(1); // Insertar una fila adicional
                    }

                    worksheet.Cell(rowInitial, 7).Value = detalleVenta.Fecha.ToString("dd/MM/yyyy"); // Columna A
                    worksheet.Cell(rowInitial, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left; // Columna A
                    worksheet.Cell(rowInitial, 7).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center; // Columna A

                    worksheet.Cell(rowInitial, 8).Value = detalleVenta.TotalVenta; // Columna B
                    worksheet.Cell(rowInitial, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right; // Columna B
                    worksheet.Cell(rowInitial, 8).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center; // Columna B
                    worksheet.Cell(rowInitial, 8).Style.NumberFormat.Format = $"\"{filtro.CodigoMoneda}\" #,##0.00"; // Columna B
                    rowInitial++;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    return await Task.FromResult(stream.ToArray());
                }
            }
        }
    }
}
