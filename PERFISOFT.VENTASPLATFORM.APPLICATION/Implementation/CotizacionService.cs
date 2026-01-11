using AutoMapper;
using PERFISOFT.VENTASPLATFORM.APPLICATION.COMMON;
using PERFISOFT.VENTASPLATFORM.APPLICATION.Interface;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Interface;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Filtro;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Structure;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.CROSSCUTTING.Extensions;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cotizacion.Request;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cotizacion.Response;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Usuario.Response;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.SERVICES.CloudinaryService;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.SERVICES.QuestPDFLibrary;
using PERFISOFT.VENTASPLATFORM.SEEDWORK.DOMAIN;
using Serilog;
using GE = PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Resource.DictionaryErrors;
using GS = PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Resource.Dictionary;

namespace PERFISOFT.VENTASPLATFORM.APPLICATION.Implementation
{
    public class CotizacionService : ICotizacionService
    {
        private readonly IMapper _mapper;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IProductoRepository _productoRepository;
        private readonly ICotizacionNumeroCorrelativoRepository _cotiNumeroCorrelativoRepository;
        private readonly ICotizacionQuestService _cotizacionQuestService;
        private readonly ICotizacionRepository _cotizacionRepository;
        private readonly IDetalleCotizacionRepository _detalleCotizacionRepository;
        private readonly IParametrosGeneralesRepository _parametroRepository;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;

        public CotizacionService(IMapper mapper,
                            ICotizacionNumeroCorrelativoRepository cotiNumeroCorrelativoRepository,
                            ICotizacionRepository cotizacionRepository,
                            ICotizacionQuestService cotizacionQuestService,
                            IDetalleCotizacionRepository detalleCotizacionRepository,
                            IUnitOfWork unitOfWork,
                            IUsuarioRepository usuarioRepository,
                            IProductoRepository productoRepository,
                            ICloudinaryService cloudinaryService,
                            IParametrosGeneralesRepository parametrosGeneralesRepository,
                            IClienteRepository clienteRepository,
                            IEmailService emailService
            )
        {
            _mapper = mapper;
            _cotiNumeroCorrelativoRepository = cotiNumeroCorrelativoRepository;
            _cotizacionRepository = cotizacionRepository;
            _detalleCotizacionRepository = detalleCotizacionRepository;
            _unitOfWork = unitOfWork;
            _usuarioRepository = usuarioRepository;
            _productoRepository = productoRepository;
            _cotizacionQuestService = cotizacionQuestService;
            _cloudinaryService = cloudinaryService;
            _parametroRepository = parametrosGeneralesRepository;
            _emailService = emailService;
        }

        public async Task<IList<CotizacionDTO>> GetAllByFilterAsync(ObtenerCotizacionRequest request)
        {
            return _mapper.Map<IList<CotizacionDTO>>(await _cotizacionRepository.SelectAllByFilterAsync(_mapper.Map<FiltroObtenerCotizacion>(request)));
        }

        public async Task<ResponseDTO> UpdateVencidasAsync(ObtenerCotizacionesVencidasRequest request)
        {
            var lstcoticionesactivas = await _cotizacionRepository.SelectActivasAssync(request.DestinationTimeZoneId);

            if (!lstcoticionesactivas.HasItems())
                return CreateSuccessResponse(Numeracion.Cero,string.Empty,string.Empty);
           
            foreach (var cotizacionVencidas in lstcoticionesactivas)
            {
                cotizacionVencidas.CODIGO_ESTADO = Parametros.CodigoCotizacion.VENCIDA;
                cotizacionVencidas.FECHA_ACTUALIZACION = DateTime.UtcNow.ConvertDateTimeClient(request.DestinationTimeZoneId);
            }

            await _cotizacionRepository.UpdateAsync(lstcoticionesactivas);

            return new ResponseDTO
            {
                Code = ErrorCodigo.Advertencia,
                Success = Flags.SuccessTransaction,
                Message = ResponseMessages.Cotizaciones.SuccessCotizacionVencida,
            };
        }

        public async Task<IList<UsuarioDTO>> GetAllUsuariosAsync()
        {
            return _mapper.Map<IList<UsuarioDTO>>(await _usuarioRepository.SelectAllAsync());
        }

        public async Task<ResponseDTO> InsertAsync(RegistrarCotizacionRequest request)
        {
            Log.Information(LogMessages.Cotizacion.InsertAsync.Initial, request.IdUsuarioGuid);

            var idUsuario = await GetIdUsuarioByGuid(request.IdUsuarioGuid);

            if (idUsuario is Numeracion.Cero)
            {
                Log.Error(LogMessages.Cotizacion.InsertAsync.UsuarioNoExiste, request.IdUsuarioGuid);
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }
             
            if (request.FechaVencimientoCotizacion <= request.FechaRegistroCotizacion)
            {
                Log.Warning(LogMessages.Cotizacion.InsertAsync.FechaVencimientoMenorFechaActual, request.FechaVencimientoCotizacion, request.FechaRegistroCotizacion);
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }
             
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var correlativo = await _cotiNumeroCorrelativoRepository.SelectNextCorrelativoAsync(Parametros.SerieCotizacion);

                var numeroCotizacion = GenerarNumeroCotizacion(correlativo.NUMERO, correlativo.SERIE);

                var filtroRegistroCotizacion = ObtenerFiltroRegistrarCotizacion(request, idUsuario, numeroCotizacion);

                var cotizacionGenerada = await _cotizacionRepository.InsertAsync(_mapper.Map<Cotizacion>(filtroRegistroCotizacion));
          
                var filtroRegistroDetalleCotizacion = ObtenerFiltroRegistrarDetalleCotizacion(request.LstDetalleCotizacion, cotizacionGenerada.ID, request.DestinationTimeZoneIdRegistro, request.FechaRegistroCotizacion);

                var detalleCotizacion = await _detalleCotizacionRepository.InsertAsync(_mapper.Map<List<DetalleCotizacion>>(filtroRegistroDetalleCotizacion));

                await _cotiNumeroCorrelativoRepository.UpdateCorrelativoAsync(correlativo.SERIE);

                var negocio = await _parametroRepository.GetNegocioAsync();

                var filtroGenerarComprobante = new FiltroGenerarComprobanteCotizacion();

                filtroGenerarComprobante.InformacionNegocio = negocio;
                filtroGenerarComprobante.InformacionCliente = cotizacionGenerada.CLIENTE;
                filtroGenerarComprobante.Cotizacion = cotizacionGenerada;
                filtroGenerarComprobante.LstDetalleCotizacion = detalleCotizacion;

                var (fileName, base64File) = await _cotizacionQuestService.GenerarComprobanteAsync(filtroGenerarComprobante);

                var boletaFacturaResponse = await _cloudinaryService.UploadFileAsync(fileName, base64File, Parametros.FolderCotizacion);

                if (request.FlgEnviarComprobante && !string.IsNullOrEmpty(cotizacionGenerada.CLIENTE?.CORREO_ELECTRONICO))
                {
                    var asunto = "Comprobante de Cotizacion - " + cotizacionGenerada.NUMERO_COTIZACION;
                    var mensaje = $@"Estimado/a {cotizacionGenerada.CLIENTE.NOMBRES},<br/><br/>Gracias por su compra. Adjunto encontrará su cotizacion.<br/><br/>Saludos,<br/>El equipo de cotizacion.";

                    byte[] pdfBytes = Convert.FromBase64String(base64File);

                    Log.Information("Enviando comprobante al correo: {Correo} con asunto: {Asunto}", cotizacionGenerada.CLIENTE.CORREO_ELECTRONICO, asunto);

                    await _emailService.SendWithAttachmentAsync(
                        cotizacionGenerada.CLIENTE.CORREO_ELECTRONICO,
                        asunto,
                        mensaje,
                        $"{cotizacionGenerada.NUMERO_COTIZACION}.pdf",
                        pdfBytes
                    );

                    Log.Information("Comprobante enviado exitosamente al correo: {Correo}", cotizacionGenerada.CLIENTE.CORREO_ELECTRONICO);
                }

                cotizacionGenerada.ID_COMPROBANTECOTIZACION = boletaFacturaResponse.PublicId;
                cotizacionGenerada.URLCOMPROBANTECOTIZACION = boletaFacturaResponse.SecureURL;
                cotizacionGenerada.FECHA_ACTUALIZACION = DateTime.UtcNow.ConvertDateTimeClient(request.DestinationTimeZoneIdRegistro);

                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitTransactionAsync();

                return CreateSuccessResponse(cotizacionGenerada.ID, string.Format(ResponseMessages.Cotizaciones.SuccessCotizacion, cotizacionGenerada.NUMERO_COTIZACION), boletaFacturaResponse.SecureURL);
            }
            catch (Exception ex)
            {
                Log.Error(LogMessages.Cotizacion.InsertAsync.Error + ex.InnerException);
                await _unitOfWork.RollbackTransactionAsync();
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }

        }

        public async Task<ResponseDTO> AnulaAsync(AnularCotizacionRequest request)
        {
            Log.Information(LogMessages.Cotizacion.AnulaAsync.Initial, request.IdUsuarioGuid);

            var idUsuario = await GetIdUsuarioByGuid(request.IdUsuarioGuid);

            if (idUsuario is Numeracion.Cero)
            {
                Log.Error(LogMessages.Cotizacion.AnulaAsync.UsuarioNoExiste, request.IdUsuarioGuid);
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }

            var cotizacionEntity = await _cotizacionRepository.SelectByIdAsync(request.Id);

            if (cotizacionEntity is null)
            {
                Log.Error(LogMessages.Cotizacion.AnulaAsync.CotizacionNoExiste, request.Id);
                return CreateErrorEntityResponse(request.Id);
            }

            Log.Information("Anulando cotizacion con ID: {CotizacionId}, Número: {NumeroCotizacion}", cotizacionEntity.ID, cotizacionEntity.NUMERO_COTIZACION);

            cotizacionEntity.CODIGO_ESTADO = Parametros.CodigoCotizacion.ANULADA;
            cotizacionEntity.ESTADO = Flags.Deshabilitar;
            cotizacionEntity.FECHA_ANULACION = DateTime.UtcNow.ConvertDateTimeClient(request.DestinationTimeZoneIdActualizacion);
             
            Log.Information("Guardando cambios de anulación de cotizacion ID: {VentaId}", cotizacionEntity.ID);

            await _cotizacionRepository.UpdateAsync(cotizacionEntity);
            await _unitOfWork.SaveAsync();

            Log.Information(LogMessages.Cotizacion.AnulaAsync.Finish, request.IdUsuarioGuid);

            return CreateSuccessResponse(
                cotizacionEntity.ID,
                string.Format(ResponseMessages.Venta.SuccessAnulacionVenta, cotizacionEntity.NUMERO_COTIZACION),
                null
            );
        }

        #region PRIVATE METHODS

        private FiltroRegistrarCotizacion ObtenerFiltroRegistrarCotizacion(RegistrarCotizacionRequest request, int idUsuarioRegistro, string numeroCotizacion)
        {
            var precioTotal = request.LstDetalleCotizacion.Sum(d => d.PrecioUnitario * d.Cantidad);

            return new FiltroRegistrarCotizacion
            {
                IdUsuario = idUsuarioRegistro,
                IdCliente = request.IdCliente,
                NumeroCotizacion = numeroCotizacion,
                PrecioTotal = precioTotal,
                NotaAdicional = request.NotaAdicional?.Trim(),
                FechaCotizacion = request.FechaRegistroCotizacion.ConvertDateTimeClient(request.DestinationTimeZoneIdRegistro),
                FechaVencimiento = request.FechaVencimientoCotizacion.ConvertDateTimeClient(request.DestinationTimeZoneIdRegistro),
                Estado = Flags.Habilitar,
                FechaRegistro = DateTime.UtcNow.ConvertDateTimeClient(request.DestinationTimeZoneIdRegistro),
            };
        }

        private List<FiltroRegistrarDetalleCotizacion> ObtenerFiltroRegistrarDetalleCotizacion(List<RegistrarDetalleCotizacionRequest> request, int idCotizacion, string timeZone, DateTime fechaCotizacion)
        {
            return request.Select(detalle => new FiltroRegistrarDetalleCotizacion
            {
                IdCotizacion = idCotizacion,
                IdProducto = detalle.IdProducto,
                UrlFotoProducto = detalle.UrlFotoProducto,
                NombreProducto = detalle.NombreProducto,
                ColorProducto = detalle.ColorProducto,
                NombreCategoria = detalle.NombreCategoria,
                ColorCategoria = detalle.ColorCategoria,
                NombreMarca = detalle.NombreMarca,
                ColorMarca = detalle.ColorMarca,
                Cantidad = detalle.Cantidad,
                PrecioCompra = detalle.PrecioCompra,
                PrecioUnitario = detalle.PrecioUnitario,
                PrecioTotal = detalle.Cantidad * detalle.PrecioUnitario,
                Estado = Flags.Habilitar,
                FechaRegistro = fechaCotizacion.ConvertDateTimeClient(timeZone)
            }).ToList();
        }

        private string GenerarNumeroCotizacion(int numero, string serie)
        {
            var nuevoCorrelativo = numero + Numeracion.Uno;
            var numeroCotizacion = $"{serie}-{nuevoCorrelativo:D6}";

            return numeroCotizacion;
        }

        private ResponseDTO CreateErrorEntityResponse(int idEntity)
        {
            return new ResponseDTO
            {
                Id = idEntity,
                Code = ErrorCodigo.Error,
                Success = Flags.ErrorTransaction,
                TitleMessage = GE.ErrorTitleTransaction,
                Message = GE.ErrorTransaction
            };
        }

        private ResponseDTO CreateErrorUserResponse(Guid idUsuario)
        {
            return new ResponseDTO
            {
                IdUsuario = idUsuario,
                Code = ErrorCodigo.Error,
                Success = Flags.ErrorTransaction,
                TitleMessage = GE.ErrorTitleTransaction,
                Message = GE.ErrorTransaction
            };
        }

        private ResponseDTO CreateSuccessResponse(int id, string message, string value)
        {
            return new ResponseDTO
            {
                Id = id,
                Success = Flags.SuccessTransaction,
                TitleMessage = GS.SuccessTitleTransaction,
                Message = message,
                Value = value
            };
        }

        private async Task<int> GetIdUsuarioByGuid(Guid idUsuario)
        {
            return await _usuarioRepository.GetIdUsuarioByGuid(idUsuario);
        }

        #endregion
    }
}
