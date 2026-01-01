using AutoMapper;
using CAFM.Domain.Entities;
using CAFM.Application.DTOs.Client;
using CAFM.Application.DTOs.Site;
using CAFM.Application.DTOs.Building;
using CAFM.Application.DTOs.Floor;
using CAFM.Application.DTOs.Location;
using CAFM.Application.DTOs.AssetCategory;
using CAFM.Application.DTOs.AssetSubCategory;
using CAFM.Application.DTOs.Asset;
using CAFM.Application.DTOs.AssetWarranty;
using CAFM.Application.DTOs.AssetDocument;
using CAFM.Application.DTOs.Priority;
using CAFM.Application.DTOs.Status;
using CAFM.Application.DTOs.WorkOrder;
using CAFM.Application.DTOs.WorkOrderTask;
using CAFM.Application.DTOs.WorkOrderComment;
using CAFM.Application.DTOs.WorkOrderAttachment;

namespace CAFM.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Client
            CreateMap<Client, ClientResponseDto>();
            CreateMap<CreateClientDto, Client>();
            CreateMap<UpdateClientDto, Client>();

            // Site
            CreateMap<Site, SiteResponseDto>();
            CreateMap<CreateSiteDto, Site>();
            CreateMap<UpdateSiteDto, Site>();

            // Building
            CreateMap<Building, BuildingResponseDto>();
            CreateMap<CreateBuildingDto, Building>();
            CreateMap<UpdateBuildingDto, Building>();

            // Floor
            CreateMap<Floor, FloorResponseDto>();
            CreateMap<CreateFloorDto, Floor>();
            CreateMap<UpdateFloorDto, Floor>();

            // Location
            CreateMap<Location, LocationResponseDto>();
            CreateMap<CreateLocationDto, Location>();
            CreateMap<UpdateLocationDto, Location>();

            // Asset Management

            // AssetCategory
            CreateMap<AssetCategory, AssetCategoryResponseDto>();
            CreateMap<CreateAssetCategoryDto, AssetCategory>();
            CreateMap<UpdateAssetCategoryDto, AssetCategory>();

            // AssetSubCategory
            CreateMap<AssetSubCategory, AssetSubCategoryResponseDto>();
            CreateMap<CreateAssetSubCategoryDto, AssetSubCategory>();
            CreateMap<UpdateAssetSubCategoryDto, AssetSubCategory>();

            // Asset
            CreateMap<Asset, AssetResponseDto>()
                // We'll map names manually in service or use Include in repo, 
                // but for basic mapping ignoring complex nav props if needed
                .ForMember(dest => dest.AssetCategoryName, opt => opt.Ignore())
                .ForMember(dest => dest.AssetSubCategoryName, opt => opt.Ignore())
                .ForMember(dest => dest.LocationName, opt => opt.Ignore())
                .ForMember(dest => dest.QrCodeUrl, opt => opt.Ignore());

            CreateMap<CreateAssetDto, Asset>();
            CreateMap<UpdateAssetDto, Asset>();

            // AssetWarranty
            CreateMap<AssetWarranty, AssetWarrantyResponseDto>()
                .ForMember(dest => dest.WarrantyType, opt => opt.MapFrom(src => src.WarrantyType.ToString()));
            CreateMap<CreateAssetWarrantyDto, AssetWarranty>();
            CreateMap<UpdateAssetWarrantyDto, AssetWarranty>();

            // AssetDocument
            CreateMap<AssetDocument, AssetDocumentResponseDto>()
                .ForMember(dest => dest.DocumentType, opt => opt.MapFrom(src => src.DocumentType.ToString()));
            CreateMap<CreateAssetDocumentDto, AssetDocument>();
            CreateMap<UpdateAssetDocumentDto, AssetDocument>();

            // Work Order Management

            // Priority
            CreateMap<Priority, PriorityResponseDto>();
            CreateMap<CreatePriorityDto, Priority>();
            CreateMap<UpdatePriorityDto, Priority>();

            // Status
            CreateMap<Status, StatusResponseDto>();
            CreateMap<CreateStatusDto, Status>();
            CreateMap<UpdateStatusDto, Status>();

            // WorkOrder
            CreateMap<WorkOrder, WorkOrderResponseDto>()
                .ForMember(dest => dest.AssetName, opt => opt.MapFrom(src => src.Asset != null ? src.Asset.Name : null))
                .ForMember(dest => dest.LocationName, opt => opt.MapFrom(src => src.Location != null ? src.Location.Name : null))
                .ForMember(dest => dest.PriorityName, opt => opt.MapFrom(src => src.Priority != null ? src.Priority.Name : null))
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.Name : null));

            CreateMap<CreateWorkOrderDto, WorkOrder>();
            CreateMap<UpdateWorkOrderDto, WorkOrder>();

            // WorkOrderTask
            CreateMap<WorkOrderTask, WorkOrderTaskResponseDto>();
            CreateMap<CreateWorkOrderTaskDto, WorkOrderTask>();
            CreateMap<UpdateWorkOrderTaskDto, WorkOrderTask>();

            // WorkOrderComment
            CreateMap<WorkOrderComment, WorkOrderCommentResponseDto>();
            CreateMap<CreateWorkOrderCommentDto, WorkOrderComment>();

            // WorkOrderAttachment
            CreateMap<WorkOrderAttachment, WorkOrderAttachmentResponseDto>();
            CreateMap<CreateWorkOrderAttachmentDto, WorkOrderAttachment>();
        }
    }
}
