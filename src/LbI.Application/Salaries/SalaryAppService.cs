using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.UI;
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
        IRepository<Employee> employeeRepository,
        IRepository<CurrentSalary> currentSalaryRepository,
        IRepository<CurrentSalaryHistory> currentSalaryHistoryRepository,
        IRepository<SalaryMaster> salaryMasterRepository,
        IRepository<SalaryDetails> salaryDetailsRepository
            ) : LbIAppServiceBase, ISalaryAppService
    {
        private readonly IRepository<Employee> _employeeRepository = employeeRepository;
        private readonly IRepository<CurrentSalary> _currentSalaryRepository = currentSalaryRepository;
        private readonly IRepository<CurrentSalaryHistory> _currentSalaryHistoryRepository = currentSalaryHistoryRepository;
        private readonly IRepository<SalaryMaster> _salaryMasterRepository = salaryMasterRepository;
        private readonly IRepository<SalaryDetails> _salaryDetailsRepository = salaryDetailsRepository;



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



    }
}
