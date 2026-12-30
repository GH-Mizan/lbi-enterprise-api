using Abp.Domain.Repositories;
using LbI.AccountLedgers.Dto;
using LbI.Entities;
using LbI.Enums;
using LbI.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LbI.AccountLedgers
{
    public class LedgerAppService : LbIAppServiceBase, ILedgerAppService
    {
        private readonly IRepository<ManualDailyCash> _dailyCashRepository;
        private readonly IRepository<ManualDailyCashIncomeDetail> _dailyCashIncomeRepository;
        private readonly IRepository<ManualDailyCashExpenseDetail> _dailyCashExpenseRepository;
        private readonly IRepository<AccountHead> _accountHeadRepository;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IRepository<Employee> _employeeRepository;
        public LedgerAppService(
            IRepository<ManualDailyCash> dailyCashRepository,
            IRepository<ManualDailyCashIncomeDetail> dailyCashIncomeRepository,
            IRepository<ManualDailyCashExpenseDetail> dailyCashExpenseRepository,
            IRepository<AccountHead> accountHeadRepository,
            IRepository<Customer> customerRepository,
            IRepository<Employee> employeeRepository
            )
        {
            _dailyCashRepository = dailyCashRepository;
            _dailyCashIncomeRepository = dailyCashIncomeRepository;
            _dailyCashExpenseRepository = dailyCashExpenseRepository;
            _accountHeadRepository = accountHeadRepository;
            _customerRepository = customerRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<List<AccountLedgerOutputDto>> GetAccountLedgersAsync(AccountLedgerInputDto input)
        {
            try
            {
                var output = new List<AccountLedgerOutputDto>();
                //var details = new List<AccountLedgerDetailsOutputDto>();
                var dailyCashIds = (await _dailyCashRepository.GetAllAsync())
                    .Where(x => x.Date.Date >= input.FromDate.Date && x.Date.Date <= input.ToDate.Date)
                    .Select(s => s.Id).ToList();


                if (input.AccountType == "EXPENSE")
                {
                    var expenses = (from ex in await _dailyCashExpenseRepository.GetAllAsync()
                                    join dc in await _dailyCashRepository.GetAllAsync() on ex.ManualDailyCashId equals dc.Id
                                    where dailyCashIds.Contains(dc.Id) && input.HeadIds.Contains(ex.ExpenseId) && ex.Type == "EXPENSE"
                                    select new
                                    {
                                        DailyCashId = dc.Id,
                                        dc.Date.Date,
                                        AccountHeadId = ex.ExpenseId,
                                        ex.Amount
                                    }).ToList();

                    var details = (from expense in expenses
                                   group expense by new
                                   {
                                       expense.Date,
                                       expense.AccountHeadId
                                   } into g
                                   join head in await _accountHeadRepository.GetAllAsync()
                                       on g.Key.AccountHeadId equals head.Id
                                   orderby g.Key.Date descending
                                   select new AccountLedgerDetailsOutputDto()
                                   {
                                       Date = g.Key.Date,
                                       AccountHeadId = g.Key.AccountHeadId,
                                       AccountHead = head.Name,
                                       Amount = g.Sum(x => x.Amount)
                                   }).ToList();

                    

                    foreach (var id in details.Select(s => s.AccountHeadId).Distinct().ToList())
                    {
                        var d = details.Where(x => x.AccountHeadId == id).ToList();
                        
                        var item = new AccountLedgerOutputDto()
                        {
                            AccountHeadId = d.First().AccountHeadId,
                            AccountHead = d.First().AccountHead,
                            Details = d
                        };

                        decimal balance = 0;
                        foreach (var dt in item.Details)
                        {
                            balance += dt.Amount;
                            dt.Balance = balance;
                        }
                        output.Add(item);
                    }
                }
                else
                {
                    var incomes = (from inc in await _dailyCashIncomeRepository.GetAllAsync()
                                   join dc in await _dailyCashRepository.GetAllAsync() on inc.ManualDailyCashId equals dc.Id
                                   where dailyCashIds.Contains(dc.Id) && input.HeadIds.Contains(inc.IncomeId)
                                   select new
                                   {
                                       DailyCashId = dc.Id,
                                       dc.Date.Date,
                                       AccountHeadId = inc.IncomeId,
                                       inc.Amount
                                   }).AsQueryable();

                    var details = (from income in incomes
                                   group income by new
                                   {
                                       income.Date,
                                       income.AccountHeadId
                                   } into g
                                   join c in await _customerRepository.GetAllAsync()
                                       on g.Key.AccountHeadId equals c.Id
                                   orderby g.Key.Date descending
                                   select new AccountLedgerDetailsOutputDto()
                                   {
                                       Date = g.Key.Date,
                                       AccountHeadId = g.Key.AccountHeadId,
                                       AccountHead = c.Name,
                                       Amount = g.Sum(x => x.Amount)
                                   }).ToList();

                    foreach (var id in details.Select(s => s.AccountHeadId).Distinct().ToList())
                    {
                        var d = details.Where(x => x.AccountHeadId == id).ToList();
                        var item = new AccountLedgerOutputDto()
                        {
                            AccountHeadId = d.First().AccountHeadId,
                            AccountHead = d.First().AccountHead,
                            Details = d
                        };
                        decimal balance = 0;
                        foreach (var dt in item.Details)
                        {
                            balance += dt.Amount;
                            dt.Balance = balance;
                        }
                        output.Add(item);
                    }
                }
                return output;
            }
            catch(Exception ex)
            {
                throw ex;
            }
            
        }

        public async Task<List<AccountLedgerSummaryOutputDto>> GetAccountLedgersSummaryAsync(AccountLedgersSummaryInputDto input)
        {
            var output = new List<AccountLedgerSummaryOutputDto>();
            try
            {
                var dailyCashIds = (await _dailyCashRepository.GetAllAsync())
                    .Where(x => x.Date.Date >= input.FromDate.Date && x.Date.Date <= input.ToDate.Date)
                    .Select(s => s.Id).ToList();

                var acconHeadsQuery = (await _accountHeadRepository.GetAllAsync()).Where(x => (input.ParentHeadId == null || x.ParentHead == (ParentAccountHead)input.ParentHeadId.Value)).AsQueryable();
                if (input.Type != "PARENT" && input.ChildIds != null && input.ChildIds.Any())
                {
                    acconHeadsQuery = acconHeadsQuery.Where(x => input.ChildIds.Contains(x.Id)).AsQueryable();
                }

                var mainData = (from ex in await _dailyCashExpenseRepository.GetAllAsync()
                                join dc in await _dailyCashRepository.GetAllAsync() on ex.ManualDailyCashId equals dc.Id
                                where dailyCashIds.Contains(dc.Id)
                                select new
                                {
                                    ex.ExpenseId,
                                    ex.Type,
                                    ex.Amount
                                }).AsQueryable();

                var data = (from main in mainData
                            join ah in acconHeadsQuery on main.ExpenseId equals ah.Id
                            where main.Type == "EXPENSE"
                            select new
                            {
                                ah.ParentHead,
                                HeadId = main.ExpenseId,
                                ah.Name,
                                main.Amount
                            }).ToList();
                var salary = (from main in mainData
                              join em in await _employeeRepository.GetAllAsync() on main.ExpenseId equals em.Id
                              where main.Type == "SALARY"
                              select new
                              {
                                  em.Name,
                                  HeadId = main.ExpenseId,
                                  main.Amount
                              }).ToList();

                if (input.Type == "PARENT")
                {
                    output = (from p in data
                              group p by p.ParentHead into g
                              select new AccountLedgerSummaryOutputDto()
                              {
                                  ParentId = g.First().ParentHead,
                                  Amount = g.Sum(x => x.Amount)
                              }).ToList();

                    output.Add(new AccountLedgerSummaryOutputDto()
                    {
                        ParentHead = "Salary",
                        HeadId = -100,
                        Amount = salary.Sum(x => x.Amount)
                    });
                }
                else
                {
                    output = (from c in data
                              group c by c.HeadId into g
                              select new AccountLedgerSummaryOutputDto()
                              {
                                  ParentId = g.First().ParentHead,
                                  Amount = g.Sum(x => x.Amount),
                                  HeadId = g.First().HeadId,
                                  AccountHead = g.First().Name
                              }).ToList();

                    if(input.ChildIds == null || !input.ChildIds.Any())
                    {
                        output.AddRange(salary.Select(s => new AccountLedgerSummaryOutputDto()
                        {
                            ParentHead = "Salary",
                            Amount = s.Amount,
                            HeadId = s.HeadId,
                            AccountHead = s.Name
                        }));
                    }
                }

                foreach (var item in output.Where(x=> x.ParentHead != "Salary"))
                {
                    item.ParentHead = item.ParentId.DisplayName();
                }

                return output;
            }
            catch(Exception ex)
            {
                throw ex;
            }
            


        }
    }
}
