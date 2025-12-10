using Business.Dto.Definition;
using Business.Interfaces.Definition;
using Data.Entities;
using Data.Interfaces.Definition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services.Definition
{
  
    public class VendorService : IVendorService
    {
        private readonly IVendorRepository _repo;

        public VendorService(IVendorRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<VendorDto>> GetPagedAsync(int page, int size)
        {
            var vendors = await _repo.GetPagedAsync(page, size);
            return vendors.Select(v => new VendorDto
            {
                VendorId = v.VendorId,
                VendorCode = v.VendorCode,
                VendorName = v.VendorName,
                VendorStatus = v.VendorStatus,
                Country = v.Country
            });
        }

        public async Task<VendorDto?> GetByIdAsync(int id)
        {
            var v = await _repo.GetByIdAsync(id);
            if (v == null) return null;

            return new VendorDto
            {
                VendorId = v.VendorId,
                VendorCode = v.VendorCode,
                VendorName = v.VendorName,
                VendorStatus = v.VendorStatus,
                Country = v.Country
            };
        }

        public async Task<VendorDto> CreateAsync(CreateVendorDto dto)
        {
            var vendor = new Vendors
            {
                VendorCode = dto.VendorCode,
                VendorName = dto.VendorName,
                LegalName = dto.LegalName,
                VendorType = dto.VendorType,
                TaxId = dto.TaxId,
                Website = dto.Website,
                AddressLine1 = dto.AddressLine1,
                AddressLine2 = dto.AddressLine2,
                City = dto.City,
                StateProvince = dto.StateProvince,
                PostalCode = dto.PostalCode,
                Country = dto.Country,
                PrimaryPhone = dto.PrimaryPhone,
                PrimaryEmail = dto.PrimaryEmail,
                PaymentTerms = dto.PaymentTerms,
                PreferredCurrency = dto.PreferredCurrency,
                BankName = dto.BankName,
                BankAccountNumber = dto.BankAccountNumber,
                BankRoutingNumber = dto.BankRoutingNumber,
                VendorStatus = dto.VendorStatus,
                VendorRating = dto.VendorRating,
                IsPreferredVendor = dto.IsPreferredVendor,
                InsuranceExpiryDate = dto.InsuranceExpiryDate,
                CertificationDetails = dto.CertificationDetails,
                Services = dto.Services,
                Notes = dto.Notes,
                CreatedBy = dto.CreatedBy,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repo.CreateAsync(vendor);

            return new VendorDto
            {
                VendorId = created.VendorId,
                VendorCode = created.VendorCode,
                VendorName = created.VendorName,
                VendorStatus = created.VendorStatus,
                Country = created.Country
            };
        }

        public async Task<VendorDto?> UpdateAsync(int id, UpdateVendorDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return null;

            existing.VendorCode = dto.VendorCode;
            existing.VendorName = dto.VendorName;
            existing.LegalName = dto.LegalName;
            existing.VendorType = dto.VendorType;
            existing.TaxId = dto.TaxId;
            existing.Website = dto.Website;
            existing.AddressLine1 = dto.AddressLine1;
            existing.AddressLine2 = dto.AddressLine2;
            existing.City = dto.City;
            existing.StateProvince = dto.StateProvince;
            existing.PostalCode = dto.PostalCode;
            existing.Country = dto.Country;
            existing.PrimaryPhone = dto.PrimaryPhone;
            existing.PrimaryEmail = dto.PrimaryEmail;
            existing.PaymentTerms = dto.PaymentTerms;
            existing.PreferredCurrency = dto.PreferredCurrency;
            existing.BankName = dto.BankName;
            existing.BankAccountNumber = dto.BankAccountNumber;
            existing.BankRoutingNumber = dto.BankRoutingNumber;
            existing.VendorStatus = dto.VendorStatus;
            existing.VendorRating = dto.VendorRating;
            existing.IsPreferredVendor = dto.IsPreferredVendor;
            existing.InsuranceExpiryDate = dto.InsuranceExpiryDate;
            existing.CertificationDetails = dto.CertificationDetails;
            existing.Services = dto.Services;
            existing.Notes = dto.Notes;
            existing.ModifiedBy = dto.ModifiedBy;
            existing.ModifiedDate = DateTime.UtcNow;

            var updated = await _repo.UpdateAsync(existing);

            return new VendorDto
            {
                VendorId = updated!.VendorId,
                VendorCode = updated.VendorCode,
                VendorName = updated.VendorName,
                VendorStatus = updated.VendorStatus,
                Country = updated.Country
            };
        }

        public async Task<bool> DeleteAsync(int id, int deletedBy)
        {
            return await _repo.DeleteAsync(id, deletedBy);
        }
    }
}

