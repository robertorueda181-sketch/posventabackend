using AutoMapper;
using Microsoft.AspNetCore.Http;
using PERFISOFT.VENTASPLATFORM.APPLICATION.Interface;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Interface;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Structure;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.CROSSCUTTING.Extensions;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.MetodoPago.Request;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.MetodoPago.Response;
using Serilog;
using GE = PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Resource.DictionaryErrors;
using GS = PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Resource.Dictionary;

namespace PERFISOFT.VENTASPLATFORM.APPLICATION.Implementation
{
    public class MetodoPagoService : IMetodoPagoService
    {
        private readonly IMapper _mapper;
        private readonly IMetodoPagoRepository _metodopagoRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IToolService _toolService;

        public MetodoPagoService(IMapper mapper,
                      IMetodoPagoRepository metodopagoRepository,
                      IUsuarioRepository usuarioRepository,
             IHttpContextAccessor httpContextAccessor,
             IToolService toolService

    )
        {
            _mapper = mapper;
            _metodopagoRepository = metodopagoRepository;
            _usuarioRepository = usuarioRepository;
            _toolService = toolService;
        }

        public async Task<IList<MetodoPagosDTO>> GetAllByFilterAsync(ObtenerMetodoPagoRequest request)
        {
            return _mapper.Map<List<MetodoPagosDTO>>(await _metodopagoRepository.SelectAllByNameAsync(request.Nombre));
        }

        public async Task<IList<MetodoPagosDTO>> GetAllForComboBoxAsync()
        {
            return _mapper.Map<List<MetodoPagosDTO>>(await _metodopagoRepository.SelectAllForComboBoxAsync());
        }

        public async Task<ResponseDTO> InsertAsync(RegistrarMetodoPagoRequest request)
        {
            Log.Information(LogMessages.MetodoPagos.InsertMetodoPagosAsync.Initial, request.IdUsuarioGuid);

            var idUsuario = await GetIdUsuarioByGuid(request.IdUsuarioGuid);

            if (idUsuario is Numeracion.Cero)
            {
                Log.Error(LogMessages.MetodoPagos.InsertMetodoPagosAsync.UsuarioNoExiste, request.IdUsuarioGuid);
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }

            var response = _mapper.Map<ResponseDTO>(await _metodopagoRepository.InsertAsync(_mapper.Map<MetodoPago>(request)));

            Log.Information(LogMessages.MetodoPagos.InsertMetodoPagosAsync.Finish, request.IdUsuarioGuid);

            return response;
        }

        public async Task<ResponseDTO> UpdateAsync(ActualizarMetodoPagoRequest request)
        {
            Log.Information(LogMessages.MetodoPagos.UpdateMetodoPagosAsync.Initial, request.IdUsuarioGuid);

            var idUsuario = await GetIdUsuarioByGuid(request.IdUsuarioGuid);

            if (idUsuario is Numeracion.Cero)
            {
                Log.Error(LogMessages.MetodoPagos.UpdateMetodoPagosAsync.UsuarioNoExiste, request.IdUsuarioGuid);
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }

            var metodopagoEntity = await _metodopagoRepository.SelectByIdAsync(request.Id);

            if (metodopagoEntity is null)
            {
                Log.Error(LogMessages.MetodoPagos.UpdateMetodoPagosAsync.MetodoPagoNoExiste, request.Id);
                return CreateErrorEntityResponse(request.Id);
            }

            metodopagoEntity.NOMBRE = request.Nombre.Trim();
            metodopagoEntity.DESCRIPCION = request.Descripcion.Trim() ?? string.Empty;
            metodopagoEntity.COLOR = request.Color;
            metodopagoEntity.ORDEN = request.Orden;
            metodopagoEntity.FECHA_ACTUALIZACION = DateTime.UtcNow.ConvertDateTimeClient(request.DestinationTimeZoneIdActualizacion);
            metodopagoEntity.ACTIVO = request.Activo;

            var updateMetodoPa = await _metodopagoRepository.UpdateAsync(metodopagoEntity);

            Log.Information(LogMessages.MetodoPagos.UpdateMetodoPagosAsync.Finish, request.IdUsuarioGuid);

            return CreateSuccessResponse(updateMetodoPa.ID);
        }

        public async Task<ResponseDTO> DeleteAsync(EliminarMetodoPagoRequest request)
        {
            Log.Information(LogMessages.MetodoPagos.DeleteMetodoPagosAsync.Initial, request.IdUsuarioGuid);

            var idUsuario = await GetIdUsuarioByGuid(request.IdUsuarioGuid);

            if (idUsuario is Numeracion.Cero)
            {
                Log.Error(LogMessages.MetodoPagos.DeleteMetodoPagosAsync.UsuarioNoExiste, request.IdUsuarioGuid);
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }

            var metodopagoEntity = await _metodopagoRepository.SelectByIdAsync(request.Id);

            if (metodopagoEntity is null)
            {
                Log.Error(LogMessages.MetodoPagos.DeleteMetodoPagosAsync.MetodoPagoNoExiste, request.Id);
                return CreateErrorEntityResponse(request.Id);
            }

            metodopagoEntity.ESTADO = Flags.Deshabilitar;
            metodopagoEntity.FECHA_ANULACION = DateTime.UtcNow.ConvertDateTimeClient(request.DestinationTimeZoneIdActualizacion);
            metodopagoEntity.MOTIVO_ANULACION = request.MotivoAnulacion ?? string.Empty;

            var modifyMetodoPagoEntity = await _metodopagoRepository.UpdateAsync(metodopagoEntity);

            Log.Information(LogMessages.MetodoPagos.DeleteMetodoPagosAsync.Finish, request.IdUsuarioGuid);

            return CreateSuccessResponse(modifyMetodoPagoEntity.ID);
        }

        public async Task<ResponseDTO> UpdateActivoAsync(ActualizarActivoMetodoPagoRequest request)
        {
            Log.Information(LogMessages.MetodoPagos.UpdateActivoMetodoPagosAsync.Initial, request.IdUsuarioGuid);

            var idUsuario = await GetIdUsuarioByGuid(request.IdUsuarioGuid);

            if (idUsuario is Numeracion.Cero)
            {
                Log.Error(LogMessages.MetodoPagos.UpdateActivoMetodoPagosAsync.UsuarioNoExiste, request.IdUsuarioGuid);
                return CreateErrorUserResponse(request.IdUsuarioGuid);
            }

            var metodopagoEntity = await _metodopagoRepository.SelectByIdAsync(request.Id);

            if (metodopagoEntity is null)
            {
                Log.Error(LogMessages.MetodoPagos.UpdateActivoMetodoPagosAsync.MetodoPagoNoExiste, request.Id);
                return CreateErrorEntityResponse(request.Id);
            }

            await _metodopagoRepository.UpdateActivoAsync(metodopagoEntity.ID, request.Activo);

            Log.Information(LogMessages.MetodoPagos.UpdateActivoMetodoPagosAsync.Finish, request.IdUsuarioGuid);

            return CreateSuccessResponse(metodopagoEntity.ID);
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
