using ClosedXML.Excel;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cliente.Consulta;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cliente.Filtro;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Structure;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.CROSSCUTTING.Extensions;
using Serilog;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.SERVICES.Reportes.Cliente
{
    public class ClienteInfrastructureService : IClienteInfrastructureService
    {
        public async Task<byte[]> GenerarPlantillaImportarClientesAsync()
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Plantilla Clientes");

            // Encabezados
            worksheet.Cell(1, 1).Value = "TIPO DE DOCUMENTO";
            worksheet.Cell(1, 2).Value = "NÚMERO DE DOCUMENTO";
            worksheet.Cell(1, 3).Value = "NOMBRES";
            worksheet.Cell(1, 4).Value = "APELLIDOS";
            worksheet.Cell(1, 5).Value = "GÉNERO (M | F)";
            worksheet.Cell(1, 6).Value = "CORREO ELECTRÓNICO";
            worksheet.Cell(1, 7).Value = "CELULAR";
            worksheet.Cell(1, 8).Value = "DIRECCIÓN";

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

        public async Task<RespuestaProcesarImportarClientes> ProcesarImporteClientesAsync(FiltroProcesarImportarClientes filtro, string destinationTimeZoneId)
        {
            var respuesta = new RespuestaProcesarImportarClientes();
            var clientes = new List<RespuestaImportarListaClientes>();
            var fechaRegistro = DateTime.UtcNow.ConvertDateTimeClient(destinationTimeZoneId);

            await using var stream = new MemoryStream(filtro.Archivo);
            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheet(1);

            // Validar encabezados
            var expectedHeaders = new[] { "TIPO DE DOCUMENTO", "NÚMERO DE DOCUMENTO", "NOMBRES", "APELLIDOS", "GÉNERO (M | F)", "CORREO ELECTRÓNICO", "CELULAR", "DIRECCIÓN" };
            for (int i = 1; i <= expectedHeaders.Length; i++)
            {
                if (worksheet.Cell(1, i).GetString().Trim() != expectedHeaders[i - 1])
                {
                    respuesta.SuccessArchivo = Flags.False;
                    Log.Error($"El encabezado de la columna {i} no es válido.");
                    return respuesta;
                }
            }

            // Última columna existente y nueva columna "Validación"
            int lastColumn = worksheet.LastColumnUsed()?.ColumnNumber() ?? 8;
            int validacionColumnIndex = lastColumn + 1;

            worksheet.Cell(1, validacionColumnIndex).Value = "Validación";
            worksheet.Cell(1, validacionColumnIndex).Style.Font.Bold = true;
            worksheet.Cell(1, validacionColumnIndex).Style.Fill.BackgroundColor = XLColor.LightGray;

            var rowNumber = 2;

            // HashSets para detectar duplicados dentro del archivo
            var numeroDocumentoSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var correoSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            while (!worksheet.Row(rowNumber).IsEmpty())
            {
                var tipoDocumento = worksheet.Cell(rowNumber, 1).GetString().Trim();
                var numeroDocumento = worksheet.Cell(rowNumber, 2).GetString().Trim();
                var nombres = worksheet.Cell(rowNumber, 3).GetString().Trim();
                var apellidos = worksheet.Cell(rowNumber, 4).GetString().Trim();
                var genero = worksheet.Cell(rowNumber, 5).GetString().Trim();
                var correoElectronico = worksheet.Cell(rowNumber, 6).GetString().Trim();
                var celular = worksheet.Cell(rowNumber, 7).GetString().Trim();
                var direccion = worksheet.Cell(rowNumber, 8).GetString().Trim();

                string mensajeError = null;
                int? idTipoDocumento = null;
                int? idGenero = null;

                // ===== VALIDACIÓN DE OBLIGATORIOS =====
                if (string.IsNullOrWhiteSpace(tipoDocumento) ||
                    string.IsNullOrWhiteSpace(numeroDocumento) ||
                    string.IsNullOrWhiteSpace(nombres) ||
                    string.IsNullOrWhiteSpace(apellidos) ||
                    string.IsNullOrWhiteSpace(genero) ||
                    string.IsNullOrWhiteSpace(correoElectronico))
                {
                    var camposFaltantes = new List<string>();
                    if (string.IsNullOrWhiteSpace(tipoDocumento)) camposFaltantes.Add("TIPO DE DOCUMENTO");
                    if (string.IsNullOrWhiteSpace(numeroDocumento)) camposFaltantes.Add("NÚMERO DE DOCUMENTO");
                    if (string.IsNullOrWhiteSpace(nombres)) camposFaltantes.Add("NOMBRES");
                    if (string.IsNullOrWhiteSpace(apellidos)) camposFaltantes.Add("APELLIDOS");
                    if (string.IsNullOrWhiteSpace(genero)) camposFaltantes.Add("GÉNERO (M | F)");
                    if (string.IsNullOrWhiteSpace(correoElectronico)) camposFaltantes.Add("CORREO ELECTRONICO");

                    mensajeError = $"Los siguientes campos son obligatorios: {string.Join(", ", camposFaltantes)}";
                }

                // ===== VALIDACIÓN DE DUPLICADOS EN ARCHIVO =====
                if (!numeroDocumentoSet.Add(numeroDocumento))
                {
                    mensajeError = $"El Número de Documento '{numeroDocumento}' está repetido en el archivo.";
                }
                else if (!correoSet.Add(correoElectronico))
                {
                    mensajeError = $"El Correo Electrónico '{correoElectronico}' está repetido en el archivo.";
                }
                // ===== VALIDACIÓN CONTRA BD (filtro) =====
                else if (filtro.NumerosDocumentos.Contains(numeroDocumento))
                {
                    mensajeError = $"El Número de Documento: '{numeroDocumento}' ya existe en la BD.";
                }
                else if (filtro.CorreosElectronicos.Contains(correoElectronico))
                {
                    mensajeError = $"El Correo Electrónico: '{correoElectronico}' ya existe en la BD.";
                }


                // ===== MAPEO DE TIPO DE DOCUMENTO =====
                var tipoDocumentoObj = filtro.LstTipoDocumento.FirstOrDefault(td =>
                    td.DESCRIPCION.Equals(tipoDocumento, StringComparison.OrdinalIgnoreCase) ||
                    td.CODIGO.Equals(tipoDocumento, StringComparison.OrdinalIgnoreCase) ||
                    (tipoDocumento.Equals("DNI", StringComparison.OrdinalIgnoreCase) && td.DESCRIPCION.Contains("DNI", StringComparison.OrdinalIgnoreCase)) ||
                    (tipoDocumento.Equals("CE", StringComparison.OrdinalIgnoreCase) && td.DESCRIPCION.Contains("extranjer", StringComparison.OrdinalIgnoreCase)) ||
                    (tipoDocumento.Equals("P", StringComparison.OrdinalIgnoreCase) && td.DESCRIPCION.Contains("Pasaporte", StringComparison.OrdinalIgnoreCase))
                );

                idTipoDocumento = tipoDocumentoObj?.ID;

                // ===== MAPEO DE GÉNERO =====

                if (genero.Equals("M", StringComparison.OrdinalIgnoreCase) || genero.Equals("Masculino", StringComparison.OrdinalIgnoreCase))
                {
                    idGenero = filtro.LstGenero.FirstOrDefault(g => g.DESCRIPCION.Equals("Masculino", StringComparison.OrdinalIgnoreCase))?.ID;
                }
                else if (genero.Equals("F", StringComparison.OrdinalIgnoreCase) || genero.Equals("Femenino", StringComparison.OrdinalIgnoreCase))
                {
                    idGenero = filtro.LstGenero.FirstOrDefault(g => g.DESCRIPCION.Equals("Femenino", StringComparison.OrdinalIgnoreCase))?.ID;
                }
                else if (genero.Equals("O", StringComparison.OrdinalIgnoreCase) || genero.Equals("Otros", StringComparison.OrdinalIgnoreCase))
                {
                    idGenero = filtro.LstGenero.FirstOrDefault(g => g.DESCRIPCION.Equals("Otros", StringComparison.OrdinalIgnoreCase))?.ID;
                }

                // ===== VALIDAR MAPEO =====
                if (idTipoDocumento == null)
                {
                    mensajeError = $"El Tipo de Documento '{tipoDocumento}' no es válido. Use: DNI, Carnet de extranjería o Pasaporte.";
                }
                else if (idGenero == null)
                {
                    mensajeError = $"El Género '{genero}' no es válido. Use: M, F u O.";
                }

                // ===== VALIDACIÓN FINAL DE ERRORES =====
                if (mensajeError != null)
                {
                    worksheet.Cell(rowNumber, validacionColumnIndex).Value = mensajeError;
                    worksheet.Cell(rowNumber, validacionColumnIndex).Style.Font.FontColor = XLColor.Red;

                    clientes.Add(new RespuestaImportarListaClientes
                    {
                        FechaRegistro = fechaRegistro,
                        TipoDocumento = tipoDocumento,
                        IdTipoDocumento = idTipoDocumento ?? 0,
                        NumeroDocumento = numeroDocumento,
                        Nombres = nombres,
                        Apellidos = apellidos,
                        IdGenero = idGenero ?? 0,
                        Genero = genero,
                        CorreosElectronico = correoElectronico,
                        Celular = celular,
                        Direccion = direccion,
                        SuccessCliente = Flags.False,
                        MensajeValidacion = mensajeError
                    });

                    rowNumber++;
                    continue;
                }

                // ===== SI TODO OK =====   
                clientes.Add(new RespuestaImportarListaClientes
                {
                    FechaRegistro = fechaRegistro,
                    TipoDocumento = tipoDocumento,
                    IdTipoDocumento = idTipoDocumento ?? 0,
                    NumeroDocumento = numeroDocumento,
                    Nombres = nombres,
                    Apellidos = apellidos,
                    IdGenero = idGenero ?? 0,
                    Genero = genero,
                    CorreosElectronico = correoElectronico,
                    Celular = celular,
                    Direccion = direccion,
                    SuccessCliente = Flags.True,
                    MensajeValidacion = $"Cliente: '{numeroDocumento}' validado correctamente."
                });

                worksheet.Cell(rowNumber, validacionColumnIndex).Value = "Cliente validado correctamente";
                worksheet.Cell(rowNumber, validacionColumnIndex).Style.Font.FontColor = XLColor.Green;

                rowNumber++;
            }

            numeroDocumentoSet.Clear();
            correoSet.Clear();

            worksheet.Columns().AdjustToContents();

            await using var outputStream = new MemoryStream();
            workbook.SaveAs(outputStream);
            respuesta.ArchivoValidado = outputStream.ToArray();
            respuesta.LstClientesResultado = clientes;
            respuesta.SuccessArchivo = Flags.True;

            return respuesta;
        }

    }
}
