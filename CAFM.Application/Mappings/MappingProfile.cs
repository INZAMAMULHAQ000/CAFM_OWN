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
using CAFM.Application.DTOs.Ppm;
using CAFM.Application.DTOs.Complaint;
using CAFM.Application.DTOs.ComplaintComment;
using CAFM.Application.DTOs.ComplaintAttachment;
using CAFM.Application.DTOs.SpareCategory;
using CAFM.Application.DTOs.SparePart;
using CAFM.Application.DTOs.InventoryStock;
using CAFM.Application.DTOs.InventoryTransaction;
using CAFM.Application.DTOs.WorkOrderSpare;
using CAFM.Application.DTOs.Vendor;
using CAFM.Application.DTOs.Contract;
using CAFM.Application.DTOs.ContractAsset;
using CAFM.Application.DTOs.ContractServiceScope;
using CAFM.Application.DTOs.ContractDocument;
using CAFM.Application.DTOs;
using CAFM.Application.DTOs.PredictiveMaintenance;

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
            
            CreateMap<Asset, MobileAssetResponseDto>()
                .ForMember(dest => dest.AssetCategoryName, opt => opt.MapFrom(src => src.AssetCategory != null ? src.AssetCategory.Name : string.Empty))
                .ForMember(dest => dest.AssetSubCategoryName, opt => opt.MapFrom(src => src.AssetSubCategory != null ? src.AssetSubCategory.Name : null))
                .ForMember(dest => dest.LocationName, opt => opt.MapFrom(src => src.Location != null ? src.Location.Name : string.Empty));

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
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.Name : null))
                .ForMember(dest => dest.VendorId, opt => opt.MapFrom(src => src.VendorId))
                .ForMember(dest => dest.VendorName, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.Name : null));

            CreateMap<CreateWorkOrderDto, WorkOrder>();
            CreateMap<UpdateWorkOrderDto, WorkOrder>();

            // Mobile WorkOrder
            CreateMap<WorkOrder, MobileWorkOrderResponseDto>()
                .ForMember(dest => dest.AssetName, opt => opt.MapFrom(src => src.Asset != null ? src.Asset.Name : null))
                .ForMember(dest => dest.AssetCode, opt => opt.MapFrom(src => src.Asset != null ? src.Asset.AssetCode : null))
                .ForMember(dest => dest.LocationName, opt => opt.MapFrom(src => src.Location != null ? src.Location.Name : null))
                .ForMember(dest => dest.PriorityName, opt => opt.MapFrom(src => src.Priority != null ? src.Priority.Name : null))
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.Name : null))
                .ForMember(dest => dest.VendorName, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.Name : null))
                .ForMember(dest => dest.WorkOrderType, opt => opt.MapFrom(src => (int)src.WorkOrderType));

            // WorkOrderTask
            CreateMap<WorkOrderTask, WorkOrderTaskResponseDto>();
            CreateMap<WorkOrderTask, MobileWorkOrderTaskResponseDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (int)src.Status));
            CreateMap<CreateWorkOrderTaskDto, WorkOrderTask>();
            CreateMap<UpdateWorkOrderTaskDto, WorkOrderTask>();

            // WorkOrderComment
            CreateMap<WorkOrderComment, WorkOrderCommentResponseDto>();
            CreateMap<CreateWorkOrderCommentDto, WorkOrderComment>();

            // WorkOrderAttachment
            CreateMap<WorkOrderAttachment, WorkOrderAttachmentResponseDto>();
            CreateMap<CreateWorkOrderAttachmentDto, WorkOrderAttachment>();

            // PPM
            CreateMap<PpmPlan, PpmPlanResponseDto>()
                .ForMember(dest => dest.AssetName, opt => opt.MapFrom(src => src.Asset != null ? src.Asset.Name : string.Empty))
                .ForMember(dest => dest.PriorityName, opt => opt.MapFrom(src => src.Priority != null ? src.Priority.Name : string.Empty));
            CreateMap<CreatePpmPlanDto, PpmPlan>();
            CreateMap<UpdatePpmPlanDto, PpmPlan>();

            CreateMap<PpmChecklistItem, PpmChecklistItemResponseDto>();
            CreateMap<CreatePpmChecklistItemDto, PpmChecklistItem>();
            CreateMap<UpdatePpmChecklistItemDto, PpmChecklistItem>();

            CreateMap<PpmSchedule, PpmScheduleResponseDto>()
                .ForMember(dest => dest.WorkOrderNumber, opt => opt.MapFrom(src => src.WorkOrder != null ? src.WorkOrder.WorkOrderNumber : string.Empty));

            // Complaint Management
            CreateMap<Complaint, ComplaintResponseDto>()
                .ForMember(dest => dest.LocationName, opt => opt.MapFrom(src => src.Location != null ? src.Location.Name : string.Empty))
                .ForMember(dest => dest.AssetName, opt => opt.MapFrom(src => src.Asset != null ? src.Asset.Name : null))
                .ForMember(dest => dest.PriorityName, opt => opt.MapFrom(src => src.Priority != null ? src.Priority.Name : string.Empty))
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.Name : string.Empty))
                .ForMember(dest => dest.WorkOrderNumber, opt => opt.MapFrom(src => src.WorkOrder != null ? src.WorkOrder.WorkOrderNumber : null))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category.ToString()))
                .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments))
                .ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => src.Attachments));

            CreateMap<CreateComplaintDto, Complaint>();
            CreateMap<UpdateComplaintDto, Complaint>();

            CreateMap<ComplaintComment, ComplaintCommentResponseDto>();
            CreateMap<CreateComplaintCommentDto, ComplaintComment>();

            CreateMap<ComplaintAttachment, ComplaintAttachmentResponseDto>();
            CreateMap<CreateComplaintAttachmentDto, ComplaintAttachment>();

            // Inventory Management
            
            // SpareCategory
            CreateMap<SpareCategory, SpareCategoryResponseDto>();
            CreateMap<CreateSpareCategoryDto, SpareCategory>();
            CreateMap<UpdateSpareCategoryDto, SpareCategory>();
            
            // SparePart
            CreateMap<SparePart, SparePartResponseDto>();
            CreateMap<CreateSparePartDto, SparePart>();
            CreateMap<UpdateSparePartDto, SparePart>();
            
            // InventoryStock
            CreateMap<InventoryStock, InventoryStockResponseDto>();
            CreateMap<CreateInventoryStockDto, InventoryStock>();
            CreateMap<UpdateInventoryStockDto, InventoryStock>();
            
            // InventoryTransaction
            CreateMap<InventoryTransaction, InventoryTransactionResponseDto>();
            CreateMap<CreateInventoryTransactionDto, InventoryTransaction>();
            CreateMap<UpdateInventoryTransactionDto, InventoryTransaction>();
            
            // WorkOrderSpare
            CreateMap<WorkOrderSpare, WorkOrderSpareResponseDto>();
            CreateMap<CreateWorkOrderSpareDto, WorkOrderSpare>();
            CreateMap<UpdateWorkOrderSpareDto, WorkOrderSpare>();
            
            // Vendor Management
            
            // Vendor
            CreateMap<Vendor, VendorResponseDto>();
            CreateMap<CreateVendorDto, Vendor>();
            CreateMap<UpdateVendorDto, Vendor>();
            
            // Contract
            CreateMap<Contract, ContractResponseDto>()
                .ForMember(dest => dest.ContractType, opt => opt.MapFrom(src => src.ContractType.ToString()))
                .ForMember(dest => dest.VendorName, opt => opt.Ignore());
            CreateMap<CreateContractDto, Contract>();
            CreateMap<UpdateContractDto, Contract>();
            
            // ContractAsset
            CreateMap<ContractAsset, ContractAssetResponseDto>()
                .ForMember(dest => dest.ContractNumber, opt => opt.Ignore())
                .ForMember(dest => dest.AssetName, opt => opt.Ignore());
            CreateMap<CreateContractAssetDto, ContractAsset>();
            CreateMap<UpdateContractAssetDto, ContractAsset>();
            
            // ContractServiceScope
            CreateMap<ContractServiceScope, ContractServiceScopeResponseDto>()
                .ForMember(dest => dest.ContractNumber, opt => opt.Ignore());
            CreateMap<CreateContractServiceScopeDto, ContractServiceScope>();
            CreateMap<UpdateContractServiceScopeDto, ContractServiceScope>();
            
            // ContractDocument
            CreateMap<ContractDocument, ContractDocumentResponseDto>()
                .ForMember(dest => dest.ContractNumber, opt => opt.Ignore());
            CreateMap<CreateContractDocumentDto, ContractDocument>();
            CreateMap<UpdateContractDocumentDto, ContractDocument>();
            
            // User and Authentication
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.TenantName, opt => opt.MapFrom(src => src.Tenant.Name));
            CreateMap<CreateUserDto, User>();
            CreateMap<UpdateUserDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());
            
            // Predictive Maintenance
                        
            // AssetFailure
            CreateMap<AssetFailure, AssetFailureDto>();
            CreateMap<CreateAssetFailureDto, AssetFailure>();
            CreateMap<UpdateAssetFailureDto, AssetFailure>();
                        
            // AssetConditionReading
            CreateMap<AssetConditionReading, AssetConditionReadingDto>();
            CreateMap<CreateAssetConditionReadingDto, AssetConditionReading>();
            CreateMap<UpdateAssetConditionReadingDto, AssetConditionReading>();
                        
            // AssetPredictiveSignal
            CreateMap<AssetPredictiveSignal, AssetPredictiveSignalDto>();
            CreateMap<CreateAssetPredictiveSignalDto, AssetPredictiveSignal>();
            CreateMap<UpdateAssetPredictiveSignalDto, AssetPredictiveSignal>();
                        
            // Alert
            CreateMap<Alert, AlertDto>();
            CreateMap<CreateAlertDto, Alert>();
            CreateMap<UpdateAlertDto, Alert>();
            CreateMap<ResolveAlertDto, Alert>();
                        
            // FailureHistory
            CreateMap<AssetFailure, FailureHistoryDto>();
        }
    }
}
