using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Web.Custom1.Models;

namespace LimitedEditionOfferPlugin.Factories;

public interface ILimitedEditionOfferFactory
{
    /// <summary>
    /// Used to fetch Products based on pageSize and pageIndex
    /// </summary>
    /// <param name="pageIndex"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    Task<LimitedEditionOfferModel> PrepareLimitedEditionOfferModelAsync(int pageIndex = 0);


}
