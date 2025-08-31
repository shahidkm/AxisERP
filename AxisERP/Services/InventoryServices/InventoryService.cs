using AxisERP.DTOs.InventoryDtos;
using AxisERP.Models;
using AxisERP.Repositories.InventoryRepositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AxisERP.Services.InventoryServices
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _repository;

        public InventoryService(IInventoryRepository repository)
        {
            _repository = repository;
        }

        // ---------------- Ledger Groups ----------------

        public async Task<IEnumerable<LedgerGroup>> GetAllLedgerGroupAsync()
        {
            return await _repository.GetAllLedgerGroupAsync();
        }

        public async Task<LedgerGroup?> GetLedgerGroupByIdAsync(int id)
        {
            return await _repository.GetLedgerGroupByIdAsync(id);
        }

        public async Task<string> AddLedgerGroupAsync(CreateLedgerGroupDto dto)
        {
            var ledgerGroup = new LedgerGroup
            {
                Name = dto.Name,
                ParentGroupId = dto.ParentGroupId,
                Nature = dto.Nature,
                EntryBy = dto.EntryBy
            };

            return await _repository.AddLedgerGroupAsync(ledgerGroup);
        }

        public async Task<string> UpdateLedgerGroupAsync(UpdateLedgerGroupDto dto)
        {
            var ledgerGroup = new LedgerGroup
            {
                Id = dto.Id,
                Name = dto.Name,
                ParentGroupId = dto.ParentGroupId,
                Nature = dto.Nature,
                EntryBy = dto.EntryBy
            };

            return await _repository.UpdateLedgerGroupAsync(ledgerGroup);
        }

        public async Task<string> DeleteLedgerGroupAsync(int id)
        {
            return await _repository.DeleteLedgerGroupAsync(id);
        }

        // ---------------- Ledgers ----------------

        public async Task<IEnumerable<Ledger>> GetAllLedgerAsync()
        {
            return await _repository.GetAllLedgerAsync();
        }

        public async Task<Ledger?> GetLedgerByIdAsync(int id)
        {
            return await _repository.GetLedgerByIdAsync(id);
        }

        public async Task<string> AddLedgerAsync(CreateLedgerDto dto)
        {
            var ledger = new Ledger
            {
                Name = dto.Name,
                Alias = dto.Alias,
                LedgerGroupId = dto.LedgerGroupId,
                OpeningBalance = dto.OpeningBalance,
                OpeningType = dto.OpeningType,
                IsTaxLedger = dto.IsTaxLedger,
                TaxType = dto.TaxType,
                TaxPercentage = dto.TaxPercentage,
                TaxRegistrationNumber = dto.TaxRegistrationNumber,
                BankName = dto.BankName,
                AccountNumber = dto.AccountNumber,
                IFSC = dto.IFSC,
                Branch = dto.Branch,
                ContactPerson = dto.ContactPerson,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address,
                GSTIN = dto.GSTIN,
                PAN = dto.PAN,
                Country = dto.Country,
                State = dto.State,
                CreditLimit = dto.CreditLimit,
                CreditDays = dto.CreditDays,
                IsActive = dto.IsActive ?? true,
                IsSystemLedger = dto.IsSystemLedger ?? false,
                CreatedDate = DateTime.UtcNow
            };


            return await _repository.AddLedgerAsync(ledger);
        }

        public async Task<string> UpdateLedgerAsync(UpdateLedgerDto dto)
        {
            var ledger = new Ledger
            {
                Id = dto.Id,
                Name = dto.Name,
                Alias = dto.Alias,
                LedgerGroupId = dto.LedgerGroupId,
                OpeningBalance = dto.OpeningBalance,
                OpeningType = dto.OpeningType,
                IsTaxLedger = dto.IsTaxLedger,
                TaxType = dto.TaxType,
                TaxPercentage = dto.TaxPercentage,
                TaxRegistrationNumber = dto.TaxRegistrationNumber,
                BankName = dto.BankName,
                AccountNumber = dto.AccountNumber,
                IFSC = dto.IFSC,
                Branch = dto.Branch,
                ContactPerson = dto.ContactPerson,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address,
                GSTIN = dto.GSTIN,
                PAN = dto.PAN,
                Country = dto.Country,
                State = dto.State,
                CreditLimit = dto.CreditLimit,
                CreditDays = dto.CreditDays,
                IsActive = dto.IsActive ?? true,
                IsSystemLedger = dto.IsSystemLedger ?? false,
                UpdatedDate = dto.UpdatedDate ?? DateTime.UtcNow
            };


            var response= await _repository.UpdateLedgerAsync(ledger);
            return response;
        }

        public async Task<string> DeleteLedgerAsync(int id)
        {
            return await _repository.DeleteLedgerAsync(id);
        }
    }
}
