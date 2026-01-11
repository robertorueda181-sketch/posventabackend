using AutoMapper;
using PERFISOFT.VENTASPLATFORM.APPLICATION.Interface;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Interface;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cotizacion.Request;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cotizacion.Response;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.SERVICES.Reportes.Categorias;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.SERVICES.Reportes.Marcas;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.SERVICES.Reportes.Productos;

namespace PERFISOFT.VENTASPLATFORM.APPLICATION.Implementation
{
    public class DetalleCotizacionService : IDetalleCotizacionService
    {
        private readonly IMapper _mapper;
        private readonly IDetalleCotizacionRepository _detalleCotizacionRepository;

        public DetalleCotizacionService(IMapper mapper,
                                   IDetalleCotizacionRepository detalleCotizacionRepository,
                                   ICategoriasInfrastructureService categoriasInfrastructureService,
                                   IMarcasInfrastructureService marcasInfrastructureService,
                                   IProductosInfrastructureService productosInfrastructureService,
                                   IParametrosGeneralesRepository parametrosGeneralesRepository,
                                   ICotizacionRepository cotiRepository,
                                   IClienteRepository clienteRepository,
                                   IProductoRepository productoRepository
                                   )
        {
            _mapper = mapper;
            _detalleCotizacionRepository = detalleCotizacionRepository;
        }

        public async Task<IList<DetalleCotizacionDTO>> GetDetalleAsync(ObtenerDetalleCotizacionRequest request)
        {
            return _mapper.Map<IList<DetalleCotizacionDTO>>(await _detalleCotizacionRepository.SelectDetalleAsync(request.IdCotizacion));
        }
    }
}
