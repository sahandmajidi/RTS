using System.ComponentModel.DataAnnotations;

namespace Entities.Common.Users;

public enum UserType
{
    [Display(Name = Glossary.Unknown)] Unknown = 0,
    [Display(Name = Glossary.SysAdmin)] SysAdmin = 1,
    [Display(Name = Glossary.Admin)] Admin = 2,
    [Display(Name = Glossary.ContentManager)] ContentManager = 3,
    [Display(Name = Glossary.SalesManager)] SalesManager = 4,
    [Display(Name = Glossary.MarketingManager)] MarketingManager = 5,
    [Display(Name = Glossary.FinanceManager)] FinanceManager = 6,
    [Display(Name = Glossary.CrmSpecialist)] CrmSpecialist = 7,
    [Display(Name = Glossary.PricingManager)] PricingManager = 8,
    [Display(Name = Glossary.EventManager)] EventManager = 9
}
