using AutoMapper;
using Microsoft.AspNetCore.Http;
using PERFISOFT.VENTASPLATFORM.APPLICATION.Interface;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Interface;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Proveedor.Filtro;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Structure;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.CROSSCUTTING.Extensions;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Proveedor.Reponse;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Proveedor.Request;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.SERVICES.CloudinaryService;
using Serilog;
using GE = PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Resource.DictionaryErrors;
using GS = PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Resource.Dictionary;

namespace PERFISOFT.VENTASPLATFORM.APPLICATION.Implementation
{
    public class ProveedorService : IProveedorService
    {
        private readonly IMapper _mapper;
        private readonly IProveedorRepository _proveedorRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IToolService _toolService;

        public ProveedorService(IMapper mapper,
                              IProveedorRepository proveedorRepository,
                              IUsuarioRepository usuarioRepository,
                              IHttpContextAccessor httpContextAccessor,
                              IToolService toolService,
                              ICloudinaryService cloudinaryService

            )
        {
            _mapper = mapper;
            _proveedorRepository = proveedorRepository;
            _usuarioRepository = usuarioRepository;
            _toolService = toolService;
            _cloudinaryService = cloudinaryService;
        }

        private async Task GestionarFoto(Proveedor proveedor, string nuevaFotoBase64, string nombreArchivoFoto)
        {
            if (string.IsNullOrEmpty(nuevaFotoBase64))
            {
                if (!string.IsNullOrEmpty(proveedor.URLLOGO))
                {
                    await _cloudinaryService.DeleteImageAsync(proveedor.ID_FOTO);
                    proveedor.ID_FOTO = string.Empty;
                    proveedor.URLLOGO = string.Empty;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(proveedor.URLLOGO) && _toolService.EsBase64(nuevaFotoBase64))
                {
                    var fotoResponse = await _cloudinaryService.UploadImageAsync(nombreArchivoFoto, nuevaFotoBase64, Parametros.FolderProveedor);
                    proveedor.ID_FOTO = fotoResponse.PublicId;
                    proveedor.URLLOGO = fotoResponse.SecureURL;
                }
                else
                {
                    if (nuevaFotoBase64 != proveedor.URLLOGO && !string.IsNullOrEmpty(proveedor.URLLOGO))
                    {
                        await _cloudinaryService.DeleteImageAsync(proveedor.ID_FOTO);

                        var fotoResponse = await _cloudinaryService.UploadImageAsync(nombreArchivoFoto, nuevaFotoBase64, Parametros.FolderProveedor);
                        proveedor.ID_FOTO = fotoResponse.PublicId;
                        proveedor.URLLOGO = fotoResponse.SecureURL;
                    }
                    else
                    {
                        var fotoResponse = await _cloudinaryService.UploadImageAsync(nombreArchivoFoto, nuevaFotoBase64, Parametros.FolderProveedor);
                        proveedor.ID_FOTO = fotoResponse.PublicId;
                        proveedor.URLLOGO = fotoResponse.SecureURL;
                    }

                }
            }
        }

        public async Task<IList<ProveedorDTO>> GetAllByFilterAsync(ObtenerProveedorRequest request)
        {
            return _mapper.Map<List<ProveedorDTO>>(await _proveedorRepository.SelectAllByFilterAsync(_mapper.Map<FiltroConsultaProveedor>(request)));
        }

        public async Task<ResponseDTO> ExistCorreoAsync(ExistCorreoProveedorRequest request)
        {
            Log.Information(LogMessages.Proveedor.ExistCorreoAsync.Initial, request.Correo);

            if (await _proveedorRepository.ExistCorreoAsync(request.Correo))
            {
                Log.Warning(LogMessages.Proveedor.ExistCorreoAsync.ProveedorExiste, request.Correo);
                return _toolService.CreateResponse(ErrorCodigo.Advertencia, Flags.Existe, string.Format(LogMessages.Proveedor.ExistCorreoAsync.ProveedorExiste, request.Correo), string.Empty);
            }

            return _toolService.CreateResponse(string.Empty, Flags.NoExiste, string.Empty, string.Empty);
        }

        public async Task<ResponseDTO> ExistNumeroDocumentoAsync(ExistNumeroDocumentoProveedorRequest request)
        {
            Log.Information(LogMessages.Proveedor.ExistNumeroDocumentoAsync.Initial, request.NumeroDocumento);

            if (await _proveedorRepository.ExistNumeroDocumentoAsync(request.NumeroDocumento))
            {
                Log.Warning(LogMessages.Proveedor.ExistNumeroDocumentoAsync.ProveedorExiste, request.NumeroDocumento);
                return _toolService.CreateResponse(ErrorCodigo.Advertencia, Flags.Existe, string.Format(LogMessages.Proveedor.ExistNumeroDocumentoAsync.ProveedorExiste, request.NumeroDocumento), string.Empty);
            }

            return _toolService.CreateResponse(string.Empty, Flags.NoExiste, string.Empty, string.Empty);
        }

        public async Task<ProveedorDTO> GetByNumDocumentoCorreoAsync(ObtenerProveedorPorNumDocumentoCorreoRequest request)
        {
            return _mapper.Map<ProveedorDTO>(await _proveedorRepository.SelectByNumDocumentoCorreoAsync(request.Parametro));
        }

        public async Task<ResponseDTO> InsertProveedorAsync(RegistrarProveedorRequest request)
        {
            Log.Information(LogMessages.Proveedor.InsertAsync.Initial);

            var idUsuario = await GetIdUsuarioByGuid(request.IdUsuarioGuid);

            if (idUsuario is Numeracion.Cero)
            {
                Log.Error(LogMessages.Proveedor.InsertAsync.UsuarioNoExiste, request.IdUsuarioGuid);
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }

            if (await _proveedorRepository.ExistCorreoAsync(request.CorreoElectronico.Trim()))
            {
                Log.Warning(LogMessages.Proveedor.ExistCorreoAsync.ProveedorExiste, request.CorreoElectronico);
                return _toolService.CreateResponse(ErrorCodigo.Advertencia, Flags.WarningTransaction, string.Format(LogMessages.Proveedor.ExistCorreoAsync.ProveedorExiste, request.CorreoElectronico), string.Empty);
            }

            if (await _proveedorRepository.ExistNumeroDocumentoAsync(request.NumeroDocumento.Trim()))
            {
                Log.Warning(LogMessages.Proveedor.ExistNumeroDocumentoAsync.ProveedorExiste, request.NumeroDocumento);
                return _toolService.CreateResponse(ErrorCodigo.Advertencia, Flags.WarningTransaction, string.Format(LogMessages.Proveedor.ExistNumeroDocumentoAsync.ProveedorExiste, request.NumeroDocumento), string.Empty);
            }

            if (!string.IsNullOrEmpty(request.FotoBase64))
            {
                Log.Information(LogMessages.Proveedor.InsertAsync.SubiendoFoto, request.IdUsuarioGuid);
                var fotoResponse = await _cloudinaryService.UploadImageAsync(request.NombreArchivo, request.FotoBase64, Parametros.FolderProveedor);
                request.IdFoto = fotoResponse.PublicId;
                request.UrlLogo = fotoResponse.SecureURL;
                Log.Information(LogMessages.Proveedor.InsertAsync.FotoCargadaCorrectamente, fotoResponse.PublicId);
            }

            var response = _mapper.Map<ResponseDTO>(await _proveedorRepository.InsertAsync(_mapper.Map<Proveedor>(request)));

            Log.Information(LogMessages.Proveedor.InsertAsync.Finish, request.IdUsuarioGuid);

            return response;
        }

        public async Task<ResponseDTO> UpdateAsync(ActualizarProveedorRequest request)
        {
            Log.Information(LogMessages.Proveedor.UpdateAsync.Initial, request.IdUsuarioGuid);

            var idUsuario = await GetIdUsuarioByGuid(request.IdUsuarioGuid);

            if (idUsuario is Numeracion.Cero)
            {
                Log.Error(LogMessages.Proveedor.UpdateAsync.UsuarioNoExiste, request.IdUsuarioGuid);
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }

            var proveedorEntity = await _proveedorRepository.SelectByIdAsync(request.Id);

            if (proveedorEntity is null)
            {
                Log.Error(LogMessages.Proveedor.UpdateAsync.ProveedorNoExiste, request.Id);
                return CreateErrorEntityResponse(request.Id);
            }

            proveedorEntity.NOMBRE_COMERCIAL = request.Nombre_Comercial.Trim() ?? string.Empty;
            proveedorEntity.RAZON_SOCIAL = request.Razon_Social.Trim() ?? string.Empty;
            proveedorEntity.CELULAR = request.Celular.Trim() ?? string.Empty;
            proveedorEntity.DIRECCION = request.Direccion.Trim() ?? string.Empty;
            proveedorEntity.FECHA_ACTUALIZACION = DateTime.UtcNow.ConvertDateTimeClient(request.DestinationTimeZoneIdActualizacion);

            if (request.Foto != proveedorEntity.URLLOGO)
                await GestionarFoto(proveedorEntity, request.Foto, request.NombreArchivo);

            var updateProveedor = await _proveedorRepository.UpdateAsync(proveedorEntity);

            Log.Information(LogMessages.Proveedor.UpdateAsync.Finish, request.IdUsuarioGuid);

            return CreateSuccessResponse(updateProveedor.ID);
        }

        public async Task<ResponseDTO> DeleteAsync(EliminarProveedorRequest request)
        {
            Log.Information(LogMessages.Proveedor.DeleteAsync.Initial, request.IdUsuarioGuid);

            var idUsuario = await GetIdUsuarioByGuid(request.IdUsuarioGuid);

            if (idUsuario is Numeracion.Cero)
            {
                Log.Error(LogMessages.Proveedor.DeleteAsync.UsuarioNoExiste, request.IdUsuarioGuid);
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }

            var clienteEntity = await _proveedorRepository.SelectByIdAsync(request.Id);

            if (clienteEntity is null)
            {
                Log.Error(LogMessages.Proveedor.DeleteAsync.ProveedorNoExiste, request.Id);
                return CreateErrorEntityResponse(request.Id);
            }

            clienteEntity.ESTADO = Flags.Deshabilitar;
            clienteEntity.FECHA_ANULACION = DateTime.UtcNow.ConvertDateTimeClient(request.DestinationTimeZoneIdActualizacion);
            clienteEntity.MOTIVO_ANULACION = request.MotivoAnulacion ?? string.Empty;

            var modifyGastoCategoriaEntity = await _proveedorRepository.UpdateAsync(clienteEntity);

            Log.Information(LogMessages.Proveedor.DeleteAsync.Finish, request.IdUsuarioGuid);

            return CreateSuccessResponse(modifyGastoCategoriaEntity.ID);
        }

        public async Task<ResponseDTO> UpdateActivoAsync(ActualizarActivoProveedorRequest request)
        {
            Log.Information(LogMessages.Proveedor.UpdateActivoAsync.Initial, request.IdUsuarioGuid);

            var idUsuario = await GetIdUsuarioByGuid(request.IdUsuarioGuid);

            if (idUsuario is Numeracion.Cero)
            {
                Log.Error(LogMessages.Proveedor.UpdateActivoAsync.UsuarioNoExiste, request.IdUsuarioGuid);
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }

            var proveedorEntity = await _proveedorRepository.SelectByIdAsync(request.Id);

            if (proveedorEntity is null)
            {
                Log.Error(LogMessages.Proveedor.UpdateActivoAsync.ProveedorNoExiste, request.Id);
                return CreateErrorEntityResponse(request.Id);
            }

            await _proveedorRepository.UpdateActivoAsync(proveedorEntity.ID, request.Activo);

            Log.Information(LogMessages.Proveedor.UpdateActivoAsync.Finish, request.IdUsuarioGuid);

            return CreateSuccessResponse(proveedorEntity.ID);
        }

        #region PRIVATE METHODS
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
