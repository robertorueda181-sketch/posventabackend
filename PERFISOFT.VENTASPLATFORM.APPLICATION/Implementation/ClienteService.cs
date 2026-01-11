using AutoMapper;
using Microsoft.AspNetCore.Http;
using PERFISOFT.VENTASPLATFORM.APPLICATION.Interface;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Interface;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cliente.Filtro;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Structure;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.CROSSCUTTING.Extensions;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cliente.Request;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cliente.Response;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.SERVICES.Reportes.Cliente;
using Serilog;
using GE = PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Resource.DictionaryErrors;
using GS = PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Resource.Dictionary;

namespace PERFISOFT.VENTASPLATFORM.APPLICATION.Implementation
{
    public class ClienteService : IClienteService
    {
        private readonly IMapper _mapper;
        private readonly IClienteRepository _clienteRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IParametrosGeneralesRepository _parametrosGeneralesRepository;
        private readonly IToolService _toolService;
        private readonly IClienteInfrastructureService _clienteInfrastructureService;

        public ClienteService(IMapper mapper,
                              IClienteRepository clienteRepository,
                              IUsuarioRepository usuarioRepository,
            IHttpContextAccessor httpContextAccessor,
            IToolService toolService,
            IParametrosGeneralesRepository parametrosGeneralesRepository,
            IClienteInfrastructureService clienteInfrastructureService
            )
        {
            _mapper = mapper;
            _clienteRepository = clienteRepository;
            _usuarioRepository = usuarioRepository;
            _toolService = toolService;
            _parametrosGeneralesRepository = parametrosGeneralesRepository;
            _clienteInfrastructureService = clienteInfrastructureService;
        }

        public async Task<IList<ClienteDTO>> GetAllByFilterAsync(ObtenerClienteRequest request)
        {
            return _mapper.Map<List<ClienteDTO>>(await _clienteRepository.SelectAllByFilterAsync(_mapper.Map<FiltroConsultaCliente>(request)));
        }

        public async Task<ResponseDTO> ExistCorreoAsync(ExistCorreoClienteRequest request)
        {
            Log.Information(LogMessages.Cliente.ExistCorreoAsync.Initial, request.Correo);

            if (await _clienteRepository.ExistCorreoAsync(request.Correo))
            {
                Log.Warning(LogMessages.Cliente.ExistCorreoAsync.ClienteExiste, request.Correo);
                return _toolService.CreateResponse(ErrorCodigo.Advertencia, Flags.Existe, string.Format(LogMessages.Cliente.ExistCorreoAsync.ClienteExiste, request.Correo), string.Empty);
            }

            return _toolService.CreateResponse(string.Empty, Flags.NoExiste, string.Empty, string.Empty);
        }

        public async Task<ResponseDTO> ExistNumeroDocumentoAsync(ExistNumeroDocumentoClienteRequest request)
        {
            Log.Information(LogMessages.Cliente.ExistNumeroDocumentoAsync.Initial, request.NumeroDocumento);

            if (await _clienteRepository.ExistNumeroDocumentoAsync(request.NumeroDocumento))
            {
                Log.Warning(LogMessages.Cliente.ExistNumeroDocumentoAsync.ClienteExiste, request.NumeroDocumento);
                return _toolService.CreateResponse(ErrorCodigo.Advertencia, Flags.Existe, string.Format(LogMessages.Cliente.ExistNumeroDocumentoAsync.ClienteExiste, request.NumeroDocumento), string.Empty);
            }

            return _toolService.CreateResponse(string.Empty, Flags.NoExiste, string.Empty, string.Empty);
        }

        public async Task<ClienteDTO> GetByNumDocumentoCorreoAsync(ObtenerClientePorNumDocumentoCorreoRequest request)
        {
            return _mapper.Map<ClienteDTO>(await _clienteRepository.SelectByNumDocumentoCorreoAsync(request.Parametro));
        }

        public async Task<ResponseDTO> InsertAsync(RegistrarClienteRequest request)
        {
            Log.Information(LogMessages.Cliente.InsertAsync.Initial);

            var idUsuario = await GetIdUsuarioByGuid(request.IdUsuarioGuid);

            if (idUsuario is Numeracion.Cero)
            {
                Log.Error(LogMessages.Cliente.InsertAsync.UsuarioNoExiste, request.IdUsuarioGuid);
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }

            if (await _clienteRepository.ExistCorreoAsync(request.CorreoElectronico.Trim()))
            {
                Log.Warning(LogMessages.Cliente.ExistCorreoAsync.ClienteExiste, request.CorreoElectronico);
                return _toolService.CreateResponse(ErrorCodigo.Advertencia, Flags.WarningTransaction, string.Format(LogMessages.Cliente.ExistCorreoAsync.ClienteExiste, request.CorreoElectronico), string.Empty);
            }

            if (await _clienteRepository.ExistNumeroDocumentoAsync(request.NumeroDocumento.Trim()))
            {
                Log.Warning(LogMessages.Cliente.ExistNumeroDocumentoAsync.ClienteExiste, request.NumeroDocumento);
                return _toolService.CreateResponse(ErrorCodigo.Advertencia, Flags.WarningTransaction, string.Format(LogMessages.Cliente.ExistNumeroDocumentoAsync.ClienteExiste, request.NumeroDocumento), string.Empty);
            }

            var response = _mapper.Map<ResponseDTO>(await _clienteRepository.InsertAsync(_mapper.Map<Cliente>(request)));

            Log.Information(LogMessages.Cliente.InsertAsync.Finish, request.IdUsuarioGuid);

            return response;
        }

        public async Task<ResponseDTO> UpdateAsync(ActualizarClienteRequest request)
        {
            Log.Information(LogMessages.Cliente.UpdateAsync.Initial, request.IdUsuarioGuid);

            var idUsuario = await GetIdUsuarioByGuid(request.IdUsuarioGuid);

            if (idUsuario is Numeracion.Cero)
            {
                Log.Error(LogMessages.Cliente.UpdateAsync.UsuarioNoExiste, request.IdUsuarioGuid);
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }

            var clienteEntity = await _clienteRepository.SelectByIdAsync(request.Id);

            if (clienteEntity is null)
            {
                Log.Error(LogMessages.Cliente.UpdateAsync.ClienteNoExiste, request.Id);
                return CreateErrorEntityResponse(request.Id);
            }

            clienteEntity.NOMBRES = request.Nombres.Trim() ?? string.Empty;
            clienteEntity.APELLIDOS = request.Apellidos.Trim() ?? string.Empty;
            clienteEntity.CELULAR = request.Celular.Trim() ?? string.Empty;
            clienteEntity.DIRECCION = request.Direccion.Trim() ?? string.Empty;
            clienteEntity.FECHA_ACTUALIZACION = DateTime.UtcNow.ConvertDateTimeClient(request.DestinationTimeZoneIdActualizacion);

            var updateCliente = await _clienteRepository.UpdateAsync(clienteEntity);

            Log.Information(LogMessages.Cliente.UpdateAsync.Finish, request.IdUsuarioGuid);

            return CreateSuccessResponse(updateCliente.ID);
        }

        public async Task<ResponseDTO> DeleteAsync(EliminarClienteRequest request)
        {
            Log.Information(LogMessages.Cliente.DeleteAsync.Initial, request.IdUsuarioGuid);

            var idUsuario = await GetIdUsuarioByGuid(request.IdUsuarioGuid);

            if (idUsuario is Numeracion.Cero)
            {
                Log.Error(LogMessages.Cliente.DeleteAsync.UsuarioNoExiste, request.IdUsuarioGuid);
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }

            var clienteEntity = await _clienteRepository.SelectByIdAsync(request.Id);

            if (clienteEntity is null)
            {
                Log.Error(LogMessages.Cliente.DeleteAsync.ClienteNoExiste, request.Id);
                return CreateErrorEntityResponse(request.Id);
            }

            clienteEntity.ESTADO = Flags.Deshabilitar;
            clienteEntity.FECHA_ANULACION = DateTime.UtcNow.ConvertDateTimeClient(request.DestinationTimeZoneIdActualizacion);
            clienteEntity.MOTIVO_ANULACION = request.MotivoAnulacion ?? string.Empty;

            var modifyGastoCategoriaEntity = await _clienteRepository.UpdateAsync(clienteEntity);

            Log.Information(LogMessages.Cliente.DeleteAsync.Finish, request.IdUsuarioGuid);

            return CreateSuccessResponse(modifyGastoCategoriaEntity.ID);
        }

        public async Task<ResponseDTO> UpdateActivoAsync(ActualizarActivoClienteRequest request)
        {
            Log.Information(LogMessages.Cliente.UpdateActivoAsync.Initial, request.IdUsuarioGuid);

            var idUsuario = await GetIdUsuarioByGuid(request.IdUsuarioGuid);

            if (idUsuario is Numeracion.Cero)
            {
                Log.Error(LogMessages.Cliente.UpdateActivoAsync.UsuarioNoExiste, request.IdUsuarioGuid);
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }

            var clienteEntity = await _clienteRepository.SelectByIdAsync(request.Id);

            if (clienteEntity is null)
            {
                Log.Error(LogMessages.Cliente.UpdateActivoAsync.ClienteNoExiste, request.Id);
                return CreateErrorEntityResponse(request.Id);
            }

            await _clienteRepository.UpdateActivoAsync(clienteEntity.ID, request.Activo);

            Log.Information(LogMessages.Cliente.UpdateActivoAsync.Finish, request.IdUsuarioGuid);

            return CreateSuccessResponse(clienteEntity.ID);
        }

        public async Task<ImportarClientesDTO> ImportarClientesAsync(ImportarClienteRequest request)
        {
            Log.Information(LogMessages.Cliente.ImportarClienteAsync.Initial, request.IdUsuario);

            var idUsuario = await GetIdUsuarioByGuid(request.IdUsuario);

            if (idUsuario is Numeracion.Cero)
            {
                Log.Error(LogMessages.Cliente.ImportarClienteAsync.UsuarioNoExiste, request.IdUsuario);
                return new ImportarClientesDTO
                {
                    Code = ErrorCodigo.Error,
                    Success = Flags.ErrorTransaction,
                    TitleMessage = GE.ErrorTitleTransaction,
                    Message = GE.ErrorTransaction
                };
            }

            var allNumerosDocumentos = await _clienteRepository.SelectAllNumeroDocumentoAsync();
            var allCorreosElectronicos = await _clienteRepository.SelectAllCorreoAsync();
            var allTipoDocumento = await _parametrosGeneralesRepository.GetAllTipoDocumentoAsync();
            var allGeneros = await _parametrosGeneralesRepository.GetAllGeneroAsync();

            var filtro = new FiltroProcesarImportarClientes();

            filtro.NumerosDocumentos = allNumerosDocumentos;
            filtro.CorreosElectronicos = allCorreosElectronicos;
            filtro.Archivo = await ConvertIFormFileToByteArray(request.Archivo);
            filtro.LstTipoDocumento = allTipoDocumento;
            filtro.LstGenero = allGeneros;

            var procesarArchivoResponse = _mapper.Map<ImportarClientesDTO>(await _clienteInfrastructureService.ProcesarImporteClientesAsync(filtro, request.DestinationTimeZoneIdRegistro));

            if (!procesarArchivoResponse.SuccessArchivo)
            {
                Log.Error(LogMessages.Cliente.ImportarClienteAsync.ArchivoNoValido, request.IdUsuario);
                return new ImportarClientesDTO
                {
                    Code = ErrorCodigo.Advertencia,
                    SuccessArchivo = Flags.WarningTransaction,
                    TitleMessage = GE.ErrorTitleTransaction,
                    Message = ResponseMessages.Cliente.ArchivoNoValido
                };
            }

            var clientesExitosos = procesarArchivoResponse.LstClientesResultado
                .Where(p => p.SuccessCliente)
                .ToList();

            if (!clientesExitosos.Any())
            {
                Log.Warning(LogMessages.Cliente.ImportarClienteAsync.ClientesInvalidos);
                return new ImportarClientesDTO
                {
                    ArchivoValidado = procesarArchivoResponse.ArchivoValidado,
                    LstClientesResultado = procesarArchivoResponse.LstClientesResultado,
                    Code = ErrorCodigo.Advertencia,
                    SuccessArchivo = Flags.WarningTransaction,
                    TitleMessage = GE.ErrorTitleTransaction,
                    Message = ResponseMessages.Cliente.ClientesInvalidos
                };
            }

            await _clienteRepository.InsertAsync(_mapper.Map<List<Cliente>>(clientesExitosos));

            Log.Information(LogMessages.Cliente.ImportarClienteAsync.Finish, idUsuario);

            return new ImportarClientesDTO
            {
                ArchivoValidado = procesarArchivoResponse.ArchivoValidado,
                LstClientesResultado = procesarArchivoResponse.LstClientesResultado,
                Success = Flags.SuccessTransaction,
                TitleMessage = GS.SuccessTitleTransaction,
                Message = ResponseMessages.Cliente.ImportacionCompletada
            };
        }

        public async Task<ResponseDTO> GetPlantillaImportarClientesAsync()
        {
            var reportePorProducto = await _clienteInfrastructureService.GenerarPlantillaImportarClientesAsync();

            return new ResponseDTO
            {
                Success = Flags.SuccessTransaction,
                ArrayValue = reportePorProducto
            };
        }

        #region PRIVATE METHODS

        private static async Task<byte[]> ConvertIFormFileToByteArray(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                Log.Information("El archivo está vacío o es nulo.");
                throw new ArgumentException("El archivo está vacío o es nulo.");

            }

            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                return memoryStream.ToArray();
            }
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

        private ResponseDTO CreateSuccessResponse(int id)
        {
            return new ResponseDTO
            {
                Id = id,
                Success = Flags.SuccessTransaction,
                TitleMessage = GS.SuccessTitleTransaction,
                Message = GS.SuccessTransaction
            };
        }

        private async Task<int> GetIdUsuarioByGuid(Guid idUsuario)
        {
            return await _usuarioRepository.GetIdUsuarioByGuid(idUsuario);
        }

        #endregion
    }
}
