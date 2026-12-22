using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.UI;
using LbI.AdditionalParties.Dto;
using LbI.Entities;
using LbI.Salaries.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace LbI.Salaries
{
    public class SalaryAppService(
        IRepository<Salary> salaryRepository,
        IRepository<SalaryAdvance> salaryAdvanceRepository,
        IRepository<SalaryAdvanceHistory> salaryAdvanceHistoryRepository,
        IRepository<Employee> employeeRepository,
        IRepository<AdditionalPartiesAdvance> additionalPartiesAdvanceRepository,
        IRepository<SalaryBreakdown> salaryBreakdownRepository,
        IRepository<SalaryBreakdownDetails> salaryBreakdownDetailsRepository,
        IRepository<CurrentSalary> currentSalaryRepository,
        IRepository<CurrentSalaryHistory> currentSalaryHistoryRepository,
        IRepository<SalaryMaster> salaryMasterRepository,
        IRepository<SalaryDetails> salaryDetailsRepository
            ) : LbIAppServiceBase, ISalaryAppService
    {
        private readonly IRepository<Salary> _salaryRepository = salaryRepository;
        private readonly IRepository<SalaryAdvance> _salaryAdvanceRepository = salaryAdvanceRepository;
        private readonly IRepository<SalaryAdvanceHistory> _salaryAdvanceHistoryRepository = salaryAdvanceHistoryRepository;
        private readonly IRepository<Employee> _employeeRepository = employeeRepository;
        private readonly IRepository<AdditionalPartiesAdvance> _additionalPartiesAdvanceRepository = additionalPartiesAdvanceRepository;
        private readonly IRepository<SalaryBreakdown> _salaryBreakdownRepository = salaryBreakdownRepository;
        private readonly IRepository<SalaryBreakdownDetails> _salaryBreakdownDetailsRepository = salaryBreakdownDetailsRepository;
        private readonly IRepository<CurrentSalary> _currentSalaryRepository = currentSalaryRepository;
        private readonly IRepository<CurrentSalaryHistory> _currentSalaryHistoryRepository = currentSalaryHistoryRepository;
        private readonly IRepository<SalaryMaster> _salaryMasterRepository = salaryMasterRepository;
        private readonly IRepository<SalaryDetails> _salaryDetailsRepository = salaryDetailsRepository;

        public async Task<SalaryAdvanceOutputDto> GetSalaryAdvanceListAsync()
        {
            var output = new SalaryAdvanceOutputDto()
            {
                Advances = (from e in await _employeeRepository.GetAllAsync()
                            join sa in await _salaryAdvanceRepository.GetAllAsync() on e.Id equals sa.EmployeeId into advances
                            from sa in advances.DefaultIfEmpty()
                            where e.ActiveStatus
                            select new SalaryAdvanceDto()
                            {
                                Id = sa.Id,
                                EmployeeId = e.Id,
                                EmployeeName = e.Name,
                                PreviousSalary = sa == null ? 0 : sa.PreviousSalary,
                                CurrentSalary = sa == null ? 0 : sa.CurrentSalary,
                                Advance = sa == null ? 0 : sa.Advance,
                                LoanFromCompany = sa == null ? 0 : sa.LoanToCompany,
                                LoanToCompany = sa == null ? 0 : sa.LoanToCompany,
                                IncrementDate = sa.IncrementDate,
                                FromUi = true
                            }).ToList(),
                AdditionalParitesAdvances = (await _additionalPartiesAdvanceRepository.GetAllAsync()).Select(s=> new AdditionalPartyOutputDto()
                {
                    Id = s.Id,
                    PartyName = s.PartyName,
                    Advance = s.Advance
                }).ToList()
            };
            output.TotalAdvance = output.Advances.Sum(s => s.Advance);
            output.TotalLoan = output.Advances.Sum(s => s.LoanFromCompany);
            output.TotalBorrowing = output.Advances.Sum(s => s.LoanToCompany);
            output.TotalAdditionalPartiesAdvance = output.AdditionalParitesAdvances.Sum(s => s.Advance);

            return output;
        }

        public async Task<PagedResultDto<SalaryOutputDto>> GetPaginatedSalaryListAsync(SalariesFlterDto filter)
        {
            var query = (await _salaryRepository.GetAllAsync()).Where(x=> filter.EmployeeId == null || x.EmployeeId == filter.EmployeeId).GroupBy(t=> t.EmployeeId).Select(g=> new SalaryOutputDto()
            {
                EmployeeId = g.Key,
                Date = g.OrderByDescending(o => o.Date).FirstOrDefault().Date,
                Year = g.FirstOrDefault().Year,
                Month = g.FirstOrDefault().Month,
                Amount = g.Sum(s=> s.Amount),
                WorkingDays = g.FirstOrDefault().WorkingDays,
                Payable = g.FirstOrDefault().Payable,
                FullPaid= g.Any(x=> x.FullPaid)
            });
            var output = query.Skip(filter.Skip).Take(filter.Take).ToList();

            var employeeIds = output.Select(x => x.EmployeeId).ToList();

            var salaryAdvance = (from e in await _employeeRepository.GetAllAsync()
                                 join sa in await _salaryAdvanceRepository.GetAllAsync() on e.Id equals sa.EmployeeId
                                 where employeeIds.Contains(e.Id)
                                 select new
                                 {
                                     EmployeeId = e.Id,
                                     e.Name,
                                     sa.CurrentSalary
                                 }).ToList();

            foreach (var item in output)
            {
                var sa = salaryAdvance.FirstOrDefault(f => f.EmployeeId == item.EmployeeId);
                item.MonthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(item.Month);
                item.EmployeeName = sa.Name;
                item.CurrentSalary = sa.CurrentSalary;
            }
            return new PagedResultDto<SalaryOutputDto>()
            {
                Items = output,
                TotalCount = query.Count()
            };

            //var query = (from s in await _salaryRepository.GetAllAsync()
            //             join e in await _employeeRepository.GetAllAsync() on s.EmployeeId equals e.Id
            //             join sa in await _salaryAdvanceRepository.GetAllAsync() on e.Id equals sa.EmployeeId
            //             where filter.EmployeeId == null || s.EmployeeId == filter.EmployeeId
            //             select new SalaryOutputDto()
            //             {
            //                 Id = s.Id,
            //                 EmployeeId = e.Id,
            //                 EmployeeName = e.Name,
            //                 Date = s.Date,
            //                 Year = s.Year,
            //                 Month = s.Month,
            //                 Amount = s.Amount,
            //                 CurrentSalary = sa.CurrentSalary,
            //                 WorkingDays = s.WorkingDays,
            //                 Payable = s.Payable,
            //                 FullPaid = s.FullPaid
            //             })
            //             .OrderByDescending(o => o.Year).ThenByDescending(t => t.Month).ThenByDescending(t => t.EmployeeId)
            //             .AsQueryable();

        }

        public async Task<List<SalaryEntryOutputDto>> GetSalaryEntryInfoAsync()
        {
            //var output = (await _employeeRepository.GetAllAsync()).Where(x => x.ActiveStatus).Select(s => new SalaryEntryOutputDto()
            //{
            //    EmployeeId = s.Id,
            //    EmployeeName = s.Name
            //}).ToList();

            var salaryInfo = (await _salaryRepository.GetAllAsync()).GroupBy(t => t.EmployeeId).Select(g => new
            {
                EmployeeId = g.Key,
                g.OrderByDescending(g=> g.Year).ThenByDescending(g=> g.Month).FirstOrDefault().Month,
                g.OrderByDescending(g => g.Year).ThenByDescending(g => g.Month).FirstOrDefault().Year,
                //LastTotalAmount = g.OrderByDescending(g => g.Year).ThenByDescending(g => g.Month).Sum(s=> s.Amount), // ***
                LastTotalAmount = g.Where(x=> x.Year == g.OrderByDescending(g => g.Year).ThenByDescending(g => g.Month).FirstOrDefault().Year && x.Month == g.OrderByDescending(g => g.Year).ThenByDescending(g => g.Month).FirstOrDefault().Month).Sum(s => s.Amount),
                FullPaid = g.Any(x=> x.FullPaid),
                g.FirstOrDefault().Payable,
                g.FirstOrDefault().WorkingDays
            });

            var output = (from e in await _employeeRepository.GetAllAsync()
                     join sa in await _salaryAdvanceRepository.GetAllAsync() on e.Id equals sa.EmployeeId
                     select new SalaryEntryOutputDto()
                     {
                         EmployeeId = e.Id,
                         EmployeeName = e.Name,
                         CurrentSalary = sa.CurrentSalary,
                         Advance = sa.Advance,
                         SalaryDate = DateTime.UtcNow.Date
                     }).ToList();

            foreach (var item in output) 
            {
                var thisSalaryInfo = salaryInfo.FirstOrDefault(t => t.EmployeeId == item.EmployeeId);
                if(thisSalaryInfo != null)
                {
                    var lm = thisSalaryInfo.Month;
                    var ly = thisSalaryInfo.Year;
                    item.LastSalaryMonth = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(lm) + " " + ly;
                    item.LastSalaryAmount = item.CurrentSalary == thisSalaryInfo.LastTotalAmount ? 0 : thisSalaryInfo.LastTotalAmount;
                    item.Paid = item.LastSalaryAmount;
                    item.FullPaid = thisSalaryInfo.FullPaid;
                    item.Payable = thisSalaryInfo.Payable;
                    item.Due = item.LastSalaryAmount == 0 ? 0 : item.Payable - item.Paid;
                    item.WorkingDays = thisSalaryInfo.WorkingDays;
                    if (item.Due == 0)
                    {
                        var lastMonthStart = new DateTime(ly, lm, 1);
                        var nextMonthStart = lastMonthStart.AddMonths(1);
                        item.Year = nextMonthStart.Year;
                        item.Month = nextMonthStart.Month;
                    }
                    else
                    {
                        item.Year = ly;
                        item.Month = lm;
                    }
                }
                else
                {
                    item.Year = DateTime.UtcNow.Year;
                    item.Month = DateTime.UtcNow.Month;
                    item.WorkingDays = DateTime.DaysInMonth(item.Year, item.Month.Value);
                    item.Payable = item.CurrentSalary;
                }
                item.TotalDays = DateTime.DaysInMonth(item.Year, item.Month.Value);
            }
            return output;
        }

        [UnitOfWork]
        public async Task CreateOrUpdateBulkSalaryAsync(List<SalaryEntryInputDto> input)
        {
            foreach (var item in input)
            {
                await CreateOrUpdateSalaryAsync(item); ;
            }
        }

        public async Task CreateOrUpdateSalaryAsync(SalaryEntryInputDto input)
        {
            if (input.Id.HasValue)
            {
                var entity = await _salaryRepository.SingleAsync(x => x.Id == input.Id);
                ObjectMapper.Map(input, entity);
                await _salaryRepository.UpdateAsync(entity);
            }
            else
            {
                var entity = ObjectMapper.Map<Salary>(input);
                await _salaryRepository.InsertAsync(entity);
            }
        }

        [UnitOfWork]
        public async Task CreateOrUpdateBulkSalaryAdvanceAsync(List<SalaryAdvanceDto> input)
        {
            foreach (var item in input) 
            { 
                await CreateOrUpdateSalaryAdvanceAsync(item); ;
            }
        }

        [UnitOfWork]
        public async Task CreateOrUpdateSalaryAdvanceAsync(SalaryAdvanceDto input)
        {
            var salaryAdvanceId = input.Id;
            if(input.PreviousSalary < input.CurrentSalary) input.IncrementDate = DateTime.UtcNow;
            if(input.Id.HasValue)
            {
                var entity = await _salaryAdvanceRepository.SingleAsync(x=> x.Id == input.Id);
                ObjectMapper.Map(input, entity);
                await _salaryAdvanceRepository.UpdateAsync(entity);
            }
            else
            {
                var entity = ObjectMapper.Map<SalaryAdvance>(input);
                salaryAdvanceId = await _salaryAdvanceRepository.InsertAndGetIdAsync(entity);
            }
            input.Id = null;
            var salaryAdvanceHistory = ObjectMapper.Map<SalaryAdvanceHistory>(input);
            salaryAdvanceHistory.SalaryAdvanceId = salaryAdvanceId.Value;
            await _salaryAdvanceHistoryRepository.InsertAsync(salaryAdvanceHistory);

        }

        public async Task<YearMonthDto> GetSalaryProcessMonthYearAsync()
        {
            var lastData = (await _salaryMasterRepository.GetAllAsync()).OrderByDescending(o => o.Year).ThenByDescending(t => t.Month).FirstOrDefault();
            if (lastData != null) {
                var newDate = new DateTime(lastData.Year, lastData.Month, 1);
                newDate = newDate.AddMonths(1); 
                return new YearMonthDto()
                {
                    Year = newDate.Year,
                    Month = newDate.Month
                }; 
            }
            else return new YearMonthDto()
            {
                Year = 2026,
                Month = 11
            };
        }

        public async Task<PagedResultDto<SalaryMasterDto>> GetPaginatedSalariesAsync(SalariesFlterDto filter)
        {
            var searchText = string.IsNullOrEmpty(filter.SearchText) ? null : filter.SearchText.ToLower();

            var query = (await _salaryMasterRepository.GetAllAsync())
                .Where(x => (filter.Year == null || x.Year == filter.Year) && (filter.Month == null || x.Month == filter.Month))
                .Select(s=> new SalaryMasterDto()
                {
                    Id = s.Id,
                    Month = s.Month,
                    Year = s.Year,
                    GrandTotal = s.GrandTotal,
                    TotalDays = s.TotalDays,
                    Remarks = s.Remarks,
                })
                .AsQueryable();


            if (searchText != null)
            {
                query = query.Where(x =>
                x.Remarks.ToLower().Contains(searchText) || x.Remarks.ToLower().Contains(searchText));
            }

            return new PagedResultDto<SalaryMasterDto>()
            {
                Items = query.OrderByDescending(o=> o.Year).ThenByDescending(t=> t.Month).Skip(filter.Skip).Take(filter.Take).ToList(),
                TotalCount = query.Count()
            };
        }

        public async Task<SalaryDetailsViewDto> ViewSalaryDetailsAsync(int id)
        {
            var entity = await _salaryMasterRepository.GetAsync(id);
            var output = new SalaryDetailsViewDto()
            {
                MonthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(entity.Month),
                Year = entity.Year
            };

            output.Details = (from sd in await _salaryDetailsRepository.GetAllAsync()
                                 join e in await _employeeRepository.GetAllAsync() on sd.EmployeeId equals e.Id
                                 where sd.SalaryMasterId == id
                                 select new SalaryDetailsDto()
                                 {
                                     SalaryMasterId = id,
                                     EmployeeId = sd.EmployeeId,
                                     EmployeeName = e.Name,
                                     CurrentSalary = sd.CurrentSalary,
                                     TotalDays = entity.TotalDays,
                                     WorkingDays = sd.WorkingDays,
                                     ActualSalary = sd.ActualSalary,
                                     PaidSalary = sd.PaidSalary,
                                     PayableSalary = sd.PayableSalary,
                                     AdvanceSalary = sd.AdvanceSalary,
                                     FullPaid = sd.FullPaid,
                                     Remarks = sd.Remarks
                                 }).ToList();
            return output;

        }

        [UnitOfWork]
        public async Task SalaryRemoveAsync(int id)
        {
            await _salaryDetailsRepository.HardDeleteAsync(x => x.SalaryMasterId == id);
            await _salaryMasterRepository.HardDeleteAsync(x => x.Id == id);
        }
        public async Task<PagedResultDto<CurrentSalaryDto>> GetPaginatedCurrentSalariesAsync(CurrentSalariesFilterDto filter)
        {
            var searchText = string.IsNullOrEmpty(filter.SearchText) ? null : filter.SearchText.ToLower();
            //var query = (from s in await _currentSalaryRepository.GetAllAsync()
            //             join e in await _employeeRepository.GetAllAsync() on s.EmployeeId equals e.Id into employees
            //             from e in employees.DefaultIfEmpty()
            //             select new CurrentSalaryDto()
            //             {
            //                 Id = s.Id,
            //                 EmployeeId = s.EmployeeId,
            //                 EmployeeName = e.Name,
            //                 Salary = s.Salary,
            //                 Remarks = e.Remarks,
            //             }).AsQueryable();

            var query = (from e in await _employeeRepository.GetAllAsync()
                         join s in await _currentSalaryRepository.GetAllAsync() on e.Id equals s.EmployeeId into salaries
                         from s in salaries.DefaultIfEmpty()
                         where e.ActiveStatus
                         select new CurrentSalaryDto()
                         {
                             Id = s != null ? s.Id : 0,
                             EmployeeId = e.Id,
                             EmployeeName = e.Name,
                             Salary = s != null ? s.Salary : 0,
                             Remarks = s != null ? s.Remarks : "",
                         }).AsQueryable();

            if (searchText != null)
            {
                query = query.Where(x =>
                x.EmployeeName.ToLower().Contains(searchText) || x.Remarks.ToLower().Contains(searchText));
            }

            return new PagedResultDto<CurrentSalaryDto>()
            {
                Items = query.Skip(filter.Skip).Take(filter.Take).ToList(),
                TotalCount = query.Count()
            };
        }

        public async Task<List<SalaryProcessOutputDto>> GetSalaryProcessDataAsync(SalaryProcessInputDto filter)
        {
            var searchText = string.IsNullOrEmpty(filter.SearchText) ? null : filter.SearchText.ToLower();
            var prevMonth = new DateTime(filter.Year, filter.Month, 1).AddMonths(-1);

            var salaryMaster = await _salaryMasterRepository.FirstOrDefaultAsync(f=> f.Year == filter.Year && f.Month == filter.Month);
            var salaryAdvanceInfo = (from sm in await _salaryMasterRepository.GetAllAsync()
                                     join sd in await _salaryDetailsRepository.GetAllAsync() on sm.Id equals sd.SalaryMasterId
                                     where sm.Year == prevMonth.Year && sm.Month == prevMonth.Month
                                     select new SalaryDetailsDto()
                                     {
                                         SalaryMasterId = sm.Id,
                                         EmployeeId = sd.EmployeeId,
                                         AdvanceSalary = sd.AdvanceSalary
                                     }).ToList();

            IQueryable<SalaryProcessOutputDto> query;

            if (salaryMaster == null) 
            {
                var totalDays = DateTime.DaysInMonth(filter.Year, filter.Month);
                query = (from e in await _employeeRepository.GetAllAsync()
                         join cs in await _currentSalaryRepository.GetAllAsync() on e.Id equals cs.EmployeeId into salaries
                         from cs in salaries.DefaultIfEmpty()
                         where e.ActiveStatus
                         select new SalaryProcessOutputDto()
                         {
                             EmployeeId = e.Id,
                             EmployeeName = e.Name,
                             TotalDays = totalDays,
                             WorkingDays = totalDays,
                             CurrentSalary = cs.Salary,
                             ActualSalary = cs.Salary,
                             PayableSalary = cs.Salary
                         }).AsQueryable();
            } 
            else
            {
                var salaryDetails = (from sd in await _salaryDetailsRepository.GetAllAsync() 
                                         where sd.SalaryMasterId == salaryMaster.Id
                                         select new SalaryDetailsDto()
                                         {
                                             SalaryMasterId = salaryMaster.Id,
                                             EmployeeId = sd.EmployeeId,
                                             CurrentSalary = sd.CurrentSalary,
                                             WorkingDays = sd.WorkingDays,
                                             ActualSalary = sd.ActualSalary,
                                             PaidSalary = sd.PaidSalary,
                                             PayableSalary = sd.PayableSalary,
                                             AdvanceSalary = sd.AdvanceSalary,
                                             FullPaid = sd.FullPaid,
                                             Remarks = sd.Remarks
                                         }).AsQueryable();

                query = (from e in await _employeeRepository.GetAllAsync()
                         join sd in salaryDetails on e.Id equals sd.EmployeeId into salaries
                         from sd in salaries.DefaultIfEmpty()
                         where e.ActiveStatus
                         select new SalaryProcessOutputDto()
                         {
                             EmployeeId = e.Id,
                             EmployeeName = e.Name,
                             CurrentSalary = sd.CurrentSalary,
                             TotalDays = salaryMaster.TotalDays,
                             WorkingDays = sd.WorkingDays,
                             ActualSalary = sd.ActualSalary,
                             PaidSalary = sd.PaidSalary,
                             PayableSalary = sd.PayableSalary,
                             AdvanceSalary = sd.AdvanceSalary,
                             FullPaid = sd.FullPaid,
                             Remarks = sd.Remarks
                         }).AsQueryable();
            }
            var data = query.ToList();
            if(salaryAdvanceInfo.Any())
            {
                foreach (var d in data) 
                {
                    var record = salaryAdvanceInfo.FirstOrDefault(f => f.EmployeeId == d.EmployeeId);
                    if(record != null)
                    {
                        if(record.AdvanceSalary > 0)
                        {
                            d.AdvanceSalary = record.AdvanceSalary;
                            if(d.AdvanceSalary > d.ActualSalary)
                            {
                                d.PaidSalary = d.ActualSalary;
                                d.AdvanceSalary = d.AdvanceSalary - d.ActualSalary;
                                d.PayableSalary = null;
                            }
                            else if (d.AdvanceSalary < d.ActualSalary)
                            {
                                d.PaidSalary = d.AdvanceSalary;
                                d.AdvanceSalary = null;
                                d.PayableSalary = d.ActualSalary - d.PaidSalary;
                            }
                            else
                            {
                                d.PaidSalary = d.AdvanceSalary;
                                d.AdvanceSalary = null;
                                d.PayableSalary = null;
                                d.FullPaid = true;
                            }
                        }
                    }

                    d.InitialActualSalary = d.ActualSalary;
                    d.InitialPaidSalary = d.PaidSalary;
                    d.InitialPayableSalary = d.PayableSalary;
                    d.InitialAdvanceSalary = d.AdvanceSalary;

                }
            }
            return data;

            //if (searchText != null)
            //{
            //    query = query.Where(x =>
            //    x.EmployeeName.ToLower().Contains(searchText) || x.Remarks.ToLower().Contains(searchText));
            //}

            //return new PagedResultDto<SalaryProcessOutputDto>()
            //{
            //    Items = query.Skip(filter.Skip).Take(filter.Take).ToList(),
            //    TotalCount = query.Count()
            //};
        }

        [UnitOfWork]
        public async Task SaveSalaryProcessedDataAsync(SalaryProcessSaveInputDto input)
        {
            var salaryMaster = await _salaryMasterRepository.FirstOrDefaultAsync(f => f.Year == input.Year && f.Month == input.Month);
            var grandTotal = input.Items.Sum(s => s.PaidSalary ?? 0);
            var totalDays = DateTime.DaysInMonth(input.Year, input.Month);
            var id = salaryMaster?.Id;
            if (salaryMaster == null) 
            {
                var entity = new SalaryMaster()
                {
                    Month = input.Month,
                    Year = input.Year,
                    GrandTotal = grandTotal,
                    TotalDays = totalDays,
                    Remarks = input.Remarks
                };
                id = await _salaryMasterRepository.InsertAndGetIdAsync(entity);
            }
            else
            {
                salaryMaster.GrandTotal = grandTotal;
                salaryMaster.TotalDays = totalDays;
                await _salaryMasterRepository.UpdateAsync(salaryMaster);
                await _salaryDetailsRepository.HardDeleteAsync(x=> x.SalaryMasterId == id);
            }

            await InsertSalaryDetails(input.Items, id.Value);
        }

        private async Task InsertSalaryDetails(List<SalaryProcessOutputDto> items, int id)
        {
            try
            {
                foreach (var item in items)
                {
                    var entity = new SalaryDetails()
                    {
                        SalaryMasterId = id,
                        EmployeeId = item.EmployeeId,
                        CurrentSalary = item.CurrentSalary.Value,
                        WorkingDays = item.WorkingDays.Value,
                        ActualSalary = item.ActualSalary.Value,
                        PaidSalary = item.PaidSalary ?? 0,
                        PayableSalary = item.PayableSalary ?? 0,
                        AdvanceSalary = item.AdvanceSalary ?? 0,
                        FullPaid = item.FullPaid,
                        Remarks = item.Remarks
                    };
                    await _salaryDetailsRepository.InsertAsync(entity);
                }
            }
            catch(Exception ex)
            {
                throw new UserFriendlyException(ex.Message);
            }
            
        }

        public async Task<CurrentSalaryDto> GetAsync(int id)
        {
            var entity = await _currentSalaryRepository.GetAsync(id);
            return new CurrentSalaryDto()
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                Salary = entity.Salary,
                Remarks = entity.Remarks
            };
        }

        [UnitOfWork]
        public async Task CreateOrUpdateAsync(CurrentSalaryDto input)
        {
            if (input.Id == 0) input.Id = null;
            if (input.Id.HasValue)
            {
                var salary = await _currentSalaryRepository.GetAsync(input.Id.Value);
                salary.Salary = input.Salary;
                salary.Remarks = input.Remarks;
                await _currentSalaryRepository.UpdateAsync(salary);

                await _currentSalaryHistoryRepository.InsertAsync(new CurrentSalaryHistory()
                {
                    CurrentSalaryId = salary.Id,
                    EmployeeId = input.EmployeeId,
                    Salary = input.Salary,
                    Remarks = input.Remarks
                });
            }
            else
            {
                var id = await _currentSalaryRepository.InsertAndGetIdAsync(new CurrentSalary()
                {
                    EmployeeId = input.EmployeeId,
                    Salary = input.Salary,
                    Remarks=input.Remarks
                });

                await _currentSalaryHistoryRepository.InsertAsync(new CurrentSalaryHistory()
                {
                    CurrentSalaryId = id,
                    EmployeeId = input.EmployeeId,
                    Salary = input.Salary,
                    Remarks = input.Remarks
                });
            }
        }





        public async Task<SalaryBreakdownDto> GetSalaryBreakdownAsync(int year, int month)
        {
            var output = new SalaryBreakdownDto();
            var entity = await _salaryBreakdownRepository.FirstOrDefaultAsync(f=> f.Year == year && f.Month == month);
            if (entity != null)
            {
                output.Id = entity.Id;
                output.Year = year;
                output.Month = month;
                output.GrandTotal = entity.GrandTotal;
                output.Remarks = entity.Remarks;

                var details = (await _salaryBreakdownDetailsRepository.GetAllAsync()).Where(x => x.SalaryBreakdownId == entity.Id).Select(s => new SalaryBreakdownDetailsDto()
                {
                    SalaryBreakdownId = s.SalaryBreakdownId,
                    Day1 = s.Day1,
                    Day2 = s.Day2,
                    Day3 = s.Day3,
                    Day4 = s.Day4,
                    Day5 = s.Day5,
                    Day6 = s.Day6,
                    Day7 = s.Day7,
                    Day8 = s.Day8,
                    Day9 = s.Day9,
                    Day10 = s.Day10,
                    Day11 = s.Day11,
                    Day12 = s.Day12,
                    Day13 = s.Day13,
                    Day14 = s.Day14,
                    Day15 = s.Day15,
                    Day16 = s.Day16,
                    Day17 = s.Day17,
                    Day18 = s.Day18,
                    Day19 = s.Day19,
                    Day20 = s.Day20,
                    Day21 = s.Day21,
                    Day22 = s.Day22,
                    Day23 = s.Day23,
                    Day24 = s.Day24,
                    Day25 = s.Day25,
                    Day26 = s.Day26,
                    Day27 = s.Day27,
                    Day28 = s.Day28,
                    Day29 = s.Day29,
                    Day30 = s.Day30,
                    Day31 = s.Day31,
                    Total = s.Total
                }).ToList();
            }
            else
            {
                var employees = await _employeeRepository.GetAllListAsync(x => x.ActiveStatus);
                output = new SalaryBreakdownDto()
                {
                    Month = month,
                    Year = year,
                    Details = (await _employeeRepository.GetAllAsync()).Where(x => x.ActiveStatus).Select(s => new SalaryBreakdownDetailsDto()
                    {
                        EmployeeId = s.Id,
                        EmployeeName = s.Name
                    }).ToList()
                };

            }
            return output;
        }

        public async Task<PagedResultDto<SalaryBreakdownDetailsDto>> GetPaginatedSalaryBreakdownDetaisAsync(SalaryBreakdownsFilterDto filter)
        {
            var salaryBreakdownId = (await _salaryBreakdownRepository.GetAllAsync()).FirstOrDefault(f => f.Year == filter.Year && f.Month == filter.Month)?.Id;
            var employees = (await _employeeRepository.GetAllAsync()).Where(x => x.ActiveStatus).Select((s, index) => new SalaryBreakdownDetailsDto()
            {
                SerialNo = index + 1,
                EmployeeId = s.Id,
                EmployeeName = s.Name
            }).OrderBy(o=>o.EmployeeId).ToList();

            if (salaryBreakdownId.HasValue)
            {
                var breakdownDetails = await _salaryBreakdownDetailsRepository.GetAllListAsync(x => x.SalaryBreakdownId == salaryBreakdownId);
                var data = (from e in employees
                            join b in breakdownDetails on e.EmployeeId equals b.Id into emps
                            from b in employees.DefaultIfEmpty()
                            select new SalaryBreakdownDetailsDto()
                            {
                                SerialNo = e.SerialNo,
                                SalaryBreakdownId = b.SalaryBreakdownId,
                                EmployeeId = e.EmployeeId,
                                EmployeeName = e.EmployeeName,
                                Day1 = b.Day1,
                                Day2 = b.Day2,
                                Day3 = b.Day3,
                                Day4 = b.Day4,
                                Day5 = b.Day5,
                                Day6 = b.Day6,
                                Day7 = b.Day7,
                                Day8 = b.Day8,
                                Day9 = b.Day9,
                                Day10 = b.Day10,
                                Day11 = b.Day11,
                                Day12 = b.Day12,
                                Day13 = b.Day13,
                                Day14 = b.Day14,
                                Day15 = b.Day15,
                                Day16 = b.Day16,
                                Day17 = b.Day17,
                                Day18 = b.Day18,
                                Day19 = b.Day19,
                                Day20 = b.Day20,
                                Day21 = b.Day21,
                                Day22 = b.Day22,
                                Day23 = b.Day23,
                                Day24 = b.Day24,
                                Day25 = b.Day25,
                                Day26 = b.Day26,
                                Day27 = b.Day27,
                                Day28 = b.Day28,
                                Day29 = b.Day29,
                                Day30 = b.Day30,
                                Day31 = b.Day31,
                                Total = b.Total
                            }).ToList();
                return new PagedResultDto<SalaryBreakdownDetailsDto>()
                {
                    Items = data.OrderBy(o => o.EmployeeId).Skip(filter.Skip).Take(filter.Take).ToList(),
                    TotalCount = data.Count()
                };
            }
            else
            {
                return new PagedResultDto<SalaryBreakdownDetailsDto>()
                {
                    Items = employees.Skip(filter.Skip).Take(filter.Take).ToList(),
                    TotalCount = employees.Count()
                };
            }
        }

        public async Task<PagedResultDto<SalaryBreakdownDto>> GetPaginatedSalaryBreakdownsAsync(SalaryBreakdownsFilterDto filter)
        {
            var query = (await _salaryBreakdownRepository.GetAllAsync()).Where(x => (filter.Month == null || x.Month == filter.Month) && (filter.Year == null || x.Year == filter.Year)).Select(s => new SalaryBreakdownDto()
            {
                Id = s.Id,
                Month = s.Month,
                Year = s.Year,
                GrandTotal = s.GrandTotal,
                Remarks = s.Remarks,
            });
            var output = query.Skip(filter.Skip).Take(filter.Take).ToList();

           
            return new PagedResultDto<SalaryBreakdownDto>()
            {
                Items = output,
                TotalCount = query.Count()
            };

            //var query = (from s in await _salaryRepository.GetAllAsync()
            //             join e in await _employeeRepository.GetAllAsync() on s.EmployeeId equals e.Id
            //             join sa in await _salaryAdvanceRepository.GetAllAsync() on e.Id equals sa.EmployeeId
            //             where filter.EmployeeId == null || s.EmployeeId == filter.EmployeeId
            //             select new SalaryOutputDto()
            //             {
            //                 Id = s.Id,
            //                 EmployeeId = e.Id,
            //                 EmployeeName = e.Name,
            //                 Date = s.Date,
            //                 Year = s.Year,
            //                 Month = s.Month,
            //                 Amount = s.Amount,
            //                 CurrentSalary = sa.CurrentSalary,
            //                 WorkingDays = s.WorkingDays,
            //                 Payable = s.Payable,
            //                 FullPaid = s.FullPaid
            //             })
            //             .OrderByDescending(o => o.Year).ThenByDescending(t => t.Month).ThenByDescending(t => t.EmployeeId)
            //             .AsQueryable();

        }


        public async Task CreateUpdateSalaryBreakdownAsync(List<SalaryBreakdownAdjustmentDto> input)
        {
            var month = input.First().Month;
            var year = input.First().Year;
            var entity = await _salaryBreakdownRepository.FirstOrDefaultAsync(f => f.Year == year && f.Month == month);
            var entityDetails = await _salaryBreakdownDetailsRepository.GetAllListAsync(f => f.SalaryBreakdownId == entity.Id);
            var salaries = await _salaryRepository.GetAllListAsync();
            if (entity == null)
            {

            }
            else
            {
                foreach (var sb in input)
                {
                    var totalGivenSalary = 0;
                    var salaryRecord = entityDetails.FirstOrDefault(x => x.EmployeeId == sb.EmployeeId);
                    var employeeSalary = salaries.FirstOrDefault(f => f.EmployeeId == sb.EmployeeId)?.Amount ?? 0;
                    if (salaryRecord != null) 
                    {
                        totalGivenSalary = new int?[]
                        {
                            salaryRecord.Day1, salaryRecord.Day2, salaryRecord.Day3, salaryRecord.Day4, salaryRecord.Day5,
                            salaryRecord.Day6, salaryRecord.Day7, salaryRecord.Day8, salaryRecord.Day9, salaryRecord.Day10,
                            salaryRecord.Day11, salaryRecord.Day12, salaryRecord.Day13, salaryRecord.Day14, salaryRecord.Day15,
                            salaryRecord.Day16, salaryRecord.Day17, salaryRecord.Day18, salaryRecord.Day19, salaryRecord.Day20,
                            salaryRecord.Day21, salaryRecord.Day22, salaryRecord.Day23, salaryRecord.Day24, salaryRecord.Day25,
                            salaryRecord.Day26, salaryRecord.Day27, salaryRecord.Day28, salaryRecord.Day29, salaryRecord.Day30,
                            salaryRecord.Day31
                        }.Sum(x => x ?? 0);

                        if(totalGivenSalary + sb.Amount > employeeSalary)
                        {
                            var extraSalary = totalGivenSalary + sb.Amount - employeeSalary;
                            if(extraSalary > employeeSalary)
                            {
                                throw new UserFriendlyException("Sorry!, Salary Limition exceed."); 
                            }
                        }
                    }

                    
                    
                }
            }
            

            foreach (var sb in input)
            {

            }
            //foreach (var sb in salaryBreakdowns) 
            //{
            //    var entity = await _salaryBreakdownRepository.FirstOrDefaultAsync(f=> f.EmployeeId == sb.EmployeeId && f.Year == sb.Year && f.Month == sb.Month);
            //    if(entity != null)
            //    {
            //        entity.Day1 = sb.Day1;
            //        entity.Day2 = sb.Day2;
            //        entity.Day3 = sb.Day3;
            //        entity.Day4 = sb.Day4;
            //        entity.Day5 = sb.Day5;
            //        entity.Day6 = sb.Day6;
            //        entity.Day7 = sb.Day7;
            //        entity.Day8 = sb.Day8;
            //        entity.Day9 = sb.Day9;
            //        entity.Day10 = sb.Day10;
            //        entity.Day11 = sb.Day11;
            //        entity.Day12 = sb.Day12;
            //        entity.Day13 = sb.Day13;
            //        entity.Day14 = sb.Day14;
            //        entity.Day15 = sb.Day15;
            //        entity.Day16 = sb.Day16;
            //        entity.Day17 = sb.Day17;
            //        entity.Day18 = sb.Day18;
            //        entity.Day19 = sb.Day19;
            //        entity.Day20 = sb.Day20;
            //        entity.Day21 = sb.Day21;
            //        entity.Day22 = sb.Day22;
            //        entity.Day23 = sb.Day23;
            //        entity.Day24 = sb.Day24;
            //        entity.Day25 = sb.Day25;
            //        entity.Day26 = sb.Day26;
            //        entity.Day27 = sb.Day27;
            //        entity.Day28 = sb.Day28;
            //        entity.Day29 = sb.Day29;
            //        entity.Day30 = sb.Day30;
            //        entity.Day31 = sb.Day31;
            //        entity.Total = sb.Total;
            //        await _salaryBreakdownRepository.UpdateAsync(entity);
            //    }
            //    else
            //    {
            //        entity = new SalaryBreakdown()
            //        {
            //            EmployeeId = sb.EmployeeId,
            //            Year = sb.Year,
            //            Month = sb.Month,
            //            Day1 = sb.Day1,
            //            Day2 = sb.Day2,
            //            Day3 = sb.Day3,
            //            Day4 = sb.Day4,
            //            Day5 = sb.Day5,
            //            Day6 = sb.Day6,
            //            Day7 = sb.Day7,
            //            Day8 = sb.Day8,
            //            Day9 = sb.Day9,
            //            Day10 = sb.Day10,
            //            Day11 = sb.Day11,
            //            Day12 = sb.Day12,
            //            Day13 = sb.Day13,
            //            Day14 = sb.Day14,
            //            Day15 = sb.Day15,
            //            Day16 = sb.Day16,
            //            Day17 = sb.Day17,
            //            Day18 = sb.Day18,
            //            Day19 = sb.Day19,
            //            Day20 = sb.Day20,
            //            Day21 = sb.Day21,
            //            Day22 = sb.Day22,
            //            Day23 = sb.Day23,
            //            Day24 = sb.Day24,
            //            Day25 = sb.Day25,
            //            Day26 = sb.Day26,
            //            Day27 = sb.Day27,
            //            Day28 = sb.Day28,
            //            Day29 = sb.Day29,
            //            Day30 = sb.Day30,
            //            Day31 = sb.Day31,
            //            Total = sb.Total
            //        };
            //        await _salaryBreakdownRepository.InsertAsync(entity);
            //    }
            //}
        }
    }
}
