using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.EntityFrameworkCore.Repositories;
using LbI.DailyCashes.Dto;
using LbI.Entities;
using LbI.ManualDailyCashes.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace LbI.ManualDailyCashes
{
    public class ManualDailyCashAppService : LbIAppServiceBase, IManualDailyCashAppService
    {
        private readonly IRepository<ManualDailyCash> _dailyCashRepo;
        private readonly IRepository<ManualDailyCashIncomeDetail> _incomeDetailsRepository;
        private readonly IRepository<ManualDailyCashExpenseDetail> _expenseDetailsRepository;
        private readonly IRepository<DueReceivedHistory> _dueReceivedHistoryRepo;
        private readonly IRepository<Customer> _customerRepo;
        public ManualDailyCashAppService(
            IRepository<ManualDailyCash> dailyCashRepo,
            IRepository<ManualDailyCashIncomeDetail> incomeDetailsRepository,
            IRepository<ManualDailyCashExpenseDetail> expenseDetailsRepository,
            IRepository<DueReceivedHistory> dueReceivedHistoryRepo,
            IRepository<Customer> customerRepo
            )
        {
            _dailyCashRepo = dailyCashRepo;
            _incomeDetailsRepository = incomeDetailsRepository;
            _expenseDetailsRepository = expenseDetailsRepository;
            _dueReceivedHistoryRepo = dueReceivedHistoryRepo;
            _customerRepo = customerRepo;
        }

        public async Task<PagedResultDto<ManualDailyCashDto>> GetPaginatedDailyCashAsync(DailyCashFilterDto filter)
        {
            var query = await _dailyCashRepo.GetAllAsync();

            if (filter.StartDate.HasValue && filter.EndDate.HasValue)
            {

            }

            var data = await query.OrderByDescending(o => o.Date).Skip(filter.Skip).Take(filter.Take).ToListAsync();

            return new PagedResultDto<ManualDailyCashDto>()
            {
                Items = ObjectMapper.Map<List<ManualDailyCashDto>>(data),
                TotalCount = query.Count()
            };
        }

        public async Task<ManualDailyCashEntryDto> GetAsync(int? id)
        {
            if (!id.HasValue)
            {
                var date = await GetLastEntryDateAsync();
                date = date.HasValue ? date.Value.AddDays(1) : new DateTime(2026, 12, 1);
                var lastDayBalance = (await _dailyCashRepo.FirstOrDefaultAsync(f => f.Date == date.Value.AddDays(-1)))?.Balance ?? 0;
                var incomeDetails = await GetCustomersIncomeRecordsAsync(date.Value);
                incomeDetails.Add(new ManualDailyCashIncomeDetailsDto()
                {
                    IncomeId = -1,
                    Type = "EXTRA",
                    Head = "Miscellaneous",
                    Amount = 0
                });
                var totalIncome = incomeDetails.Sum(s => s.Amount);
                var incomeGrandTotal = totalIncome + lastDayBalance;
                return new ManualDailyCashEntryDto()
                {
                    DailyCash = new ManualDailyCashDto()
                    {
                        Date = date.Value,
                        TotalIncome = totalIncome,
                        PreviousCash = lastDayBalance,
                        IncomeGrandTotal = incomeGrandTotal,
                        CashAvailable = incomeGrandTotal,
                        Balance = incomeGrandTotal
                    },
                    IncomeDetails = incomeDetails,
                    ExpenseDetails = new List<ManualDailyCashExpenseDetailsDto>()
                };
            }
            else
            {
                var dailyCash = await _dailyCashRepo.GetAsync(id.Value);
                var incomeDetails = await _incomeDetailsRepository.GetAllListAsync(x => x.ManualDailyCashId == id.Value);
                var expenseDetails = await _expenseDetailsRepository.GetAllListAsync(x => x.ManualDailyCashId == id.Value);

                return new ManualDailyCashEntryDto()
                {
                    DailyCash = ObjectMapper.Map<ManualDailyCashDto>(dailyCash),
                    IncomeDetails = ObjectMapper.Map<List<ManualDailyCashIncomeDetailsDto>>(incomeDetails).Select(x =>
                    {
                        x.Uid = Guid.NewGuid();
                        return x;
                    }).ToList(),
                    ExpenseDetails = ObjectMapper.Map<List<ManualDailyCashExpenseDetailsDto>>(expenseDetails).Select(x =>
                    {
                        x.Uid = Guid.NewGuid();
                        return x;
                    }).ToList()
                };
            }
        }


        public async Task<bool> CheckByDate(DateTime date)
        {
            var count = await _dailyCashRepo.CountAsync(x => x.Date.Day == date.Day);
            return count > 0;
        }

        public async Task<DateTime?> GetLastEntryDateAsync()
        {
            var lastDate = (await _dailyCashRepo.GetAllAsync()).OrderByDescending(x => x.Date).FirstOrDefault()?.Date;
            return lastDate;
        }

        [UnitOfWork]
        public async Task<int> CreateOrUpdateDailyCashAsync(ManualDailyCashEntryDto input)
        {
            var id = input.DailyCash.Id;
            if (id.HasValue)
            {
                var dailyCash = await _dailyCashRepo.GetAsync(id.Value);
                ObjectMapper.Map(input.DailyCash, dailyCash);

                await _incomeDetailsRepository.BatchDeleteAsync(x => x.ManualDailyCashId == id);
                await _expenseDetailsRepository.BatchDeleteAsync(x => x.ManualDailyCashId == id);

                await _dailyCashRepo.UpdateAsync(dailyCash);
            }
            else
            {
                var dailyCash = ObjectMapper.Map<ManualDailyCash>(input.DailyCash);
                id = await _dailyCashRepo.InsertAndGetIdAsync(dailyCash);
            }

            await InsertDailyCashDetails(input, id.Value);
            return id.Value;
        }

        private async Task InsertDailyCashDetails(ManualDailyCashEntryDto input, int dailyCashId)
        {
            foreach (var inc in input.IncomeDetails)
            {
                await _incomeDetailsRepository.InsertAsync(new ManualDailyCashIncomeDetail()
                {
                    ManualDailyCashId = dailyCashId,
                    IncomeId = inc.IncomeId,
                    Type = inc.Type,
                    Head = inc.Head,
                    Amount = inc.Amount
                });
            }

            foreach (var exp in input.ExpenseDetails)
            {
                await _expenseDetailsRepository.InsertAsync(new ManualDailyCashExpenseDetail()
                {
                    ManualDailyCashId = dailyCashId,
                    ExpenseId = exp.ExpenseId,
                    Type = exp.Type,
                    Head = exp.Head,
                    Amount = exp.Amount
                });
            }

        }

        private async Task<List<ManualDailyCashIncomeDetailsDto>> GetCustomersIncomeRecordsAsync(DateTime date)
        {
            var output = new List<ManualDailyCashIncomeDetailsDto>();
            var dueCollectionHistories = (from h in (await _dueReceivedHistoryRepo.GetAllAsync())
                             .Where(x => x.ReceiveDate.Date == date.Date && !x.Default && x.TotalPaid > 0).GroupBy(t => t.CustomerId)
                             .Select(g => new
                             {
                                 CustomerId = g.Key,
                                 TotalPaid = g.Sum(s => s.TotalPaid)
                             })
                                          join c in await _customerRepo.GetAllAsync() on h.CustomerId equals c.Id
                                          select new
                                          {
                                              h.CustomerId,
                                              CustomerName = c.Name,
                                              h.TotalPaid
                                          }).ToList();
            var cashCollectionHistories = (from h in (await _dueReceivedHistoryRepo.GetAllAsync())
                             .Where(x => x.ReceiveDate.Date == date.Date && x.Default && x.TotalPaid > 0).GroupBy(t => t.CustomerId)
                             .Select(g => new
                             {
                                 CustomerId = g.Key,
                                 TotalPaid = g.Sum(s => s.TotalPaid)
                             })
                                           join c in await _customerRepo.GetAllAsync() on h.CustomerId equals c.Id
                                           select new
                                           {
                                               h.CustomerId,
                                               CustomerName = c.Name,
                                               h.TotalPaid
                                           }).ToList();

            if (!dueCollectionHistories.Any() && !cashCollectionHistories.Any())
                return new List<ManualDailyCashIncomeDetailsDto>();

            // var distinctCustomerIds = dueCollectionHistories.Select(x => x.CustomerId)
            //.Union(cashCollectionHistories.Select(x => x.CustomerId))
            //.ToList();

            var combinedCollection = dueCollectionHistories.Concat(cashCollectionHistories)
                                .GroupBy(x => x.CustomerId)
                                .Select(g => new ManualDailyCashIncomeDetailsDto()
                                {
                                    Type = "CLIENT",
                                    IncomeId = g.Key,
                                    Head = g.First().CustomerName,
                                    Amount = g.Sum(x => x.TotalPaid),
                                    Uid = Guid.NewGuid()
                                }).ToList();
            return combinedCollection;

        }

        [UnitOfWork]
        public async Task DailyCashRemoveAsync(int id)
        {
            await _dailyCashRepo.DeleteAsync(id);
            await _incomeDetailsRepository.BatchDeleteAsync(x => x.ManualDailyCashId == id);
            await _expenseDetailsRepository.BatchDeleteAsync(x => x.ManualDailyCashId == id);
        }

        public async Task<List<EmployeePaidSalaryDto>> GetEmployeesPaidSalaryInfoAsync(int month, int year)
        {
            var dailyCashIds = (await _dailyCashRepo.GetAllAsync()).Where(f=> f.Date.Year == year && f.Date.Month == month).Select(s=> s.Id).ToList();
            if (!dailyCashIds.Any()) return new List<EmployeePaidSalaryDto>();

            return (await _expenseDetailsRepository.GetAllAsync()).Where(x => dailyCashIds.Contains(x.ManualDailyCashId) && x.Type == "SALARY")
                .GroupBy(e => e.ExpenseId)
                .Select(g => new EmployeePaidSalaryDto()
            {
                EmployeeId = g.First().ExpenseId,
                TotalPaid = g.Sum(s=> s.Amount)
            }).ToList();
        }

    }
}
